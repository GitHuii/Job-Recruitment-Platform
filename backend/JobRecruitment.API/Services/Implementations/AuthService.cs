using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using JobRecruitment.API.DTOs.Auth;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Helpers;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;
using JobRecruitment.API.Constants;

namespace JobRecruitment.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtHelper _jwtHelper;
        private readonly ICurrentUserService _currentUserService;
        private readonly IConfiguration _configuration;
        private readonly IAuditLogService _auditLog;

        public AuthService(
            IUserRepository userRepository,
            IJwtHelper jwtHelper,
            ICurrentUserService currentUserService,
            IConfiguration configuration,
            IAuditLogService auditLog)
        {
            _userRepository = userRepository;
            _jwtHelper = jwtHelper;
            _currentUserService = currentUserService;
            _configuration = configuration;
            _auditLog = auditLog;
        }

        public async Task RegisterAsync(RegisterRequest request)
        {
            if (await _userRepository.EmailExistsAsync(request.Email))
            {
                throw new BusinessException("Email already exists.");
            }

            int roleId;
            if (request.Role == "Candidate")
            {
                roleId = 3;
            }
            else if (request.Role == "Employer")
            {
                roleId = 2;
            }
            else
            {
                throw new BusinessException("Invalid role. Only 'Candidate' or 'Employer' roles can register.");
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Email = request.Email,
                PasswordHash = passwordHash,
                FullName = request.FullName,
                RoleId = roleId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
            {
                throw new NotFoundException("Email address is not registered.");
            }

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                throw new BusinessException("Incorrect password.");
            }

            if (!user.IsActive)
            {
                throw new BusinessException("Your account is locked. Please contact the administrator.");
            }

            var accessToken = _jwtHelper.GenerateAccessToken(user);
            var refreshTokenString = _jwtHelper.GenerateRefreshToken();

            var expDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7");
            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(expDays),
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddRefreshTokenAsync(refreshToken);

            var accessExpMinutes = int.Parse(_configuration["JwtSettings:AccessTokenExpirationMinutes"] ?? "15");

            // Audit log
            await _auditLog.LogAsync(AuditActions.LOGIN, $"User logged in: {user.Email}", user.Id);

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenString,
                ExpiresIn = accessExpMinutes * 60
            };
        }

        public async Task<LoginResponse> RefreshTokenAsync(string refreshToken)
        {
            var token = await _userRepository.GetRefreshTokenAsync(refreshToken);
            if (token == null)
            {
                throw new NotFoundException("Refresh token not found.");
            }

            if (token.RevokedAt != null)
            {
                throw new BusinessException("Refresh token has been revoked.");
            }

            if (token.ExpiresAt < DateTime.UtcNow)
            {
                throw new BusinessException("Refresh token has expired.");
            }

            var user = token.User;
            if (user == null)
            {
                throw new NotFoundException("User associated with this token was not found.");
            }

            if (!user.IsActive)
            {
                throw new BusinessException("User account is locked.");
            }

            // Rotation: revoke current token
            token.RevokedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user); // saves changes in EF graph

            // Generate new ones
            var newAccessToken = _jwtHelper.GenerateAccessToken(user);
            var newRefreshTokenString = _jwtHelper.GenerateRefreshToken();

            var expDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7");
            var newRefreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(expDays),
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddRefreshTokenAsync(newRefreshToken);

            var accessExpMinutes = int.Parse(_configuration["JwtSettings:AccessTokenExpirationMinutes"] ?? "15");

            return new LoginResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshTokenString,
                ExpiresIn = accessExpMinutes * 60
            };
        }

        public async Task LogoutAsync(string refreshToken)
        {
            var token = await _userRepository.GetRefreshTokenAsync(refreshToken);
            if (token != null && token.RevokedAt == null)
            {
                token.RevokedAt = DateTime.UtcNow;
                await _userRepository.UpdateAsync(token.User);
            }
        }

        public async Task ChangePasswordAsync(ChangePasswordRequest request)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                throw new ForbiddenException("Unauthorized.");
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            {
                throw new BusinessException("Current password is incorrect.");
            }

            if (BCrypt.Net.BCrypt.Verify(request.NewPassword, user.PasswordHash))
            {
                throw new BusinessException("New password cannot be the same as the old password.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            // Revoke all refresh tokens of this user
            await _userRepository.RevokeAllRefreshTokensAsync(userId);

            // Audit log
            await _auditLog.LogAsync(AuditActions.CHANGE_PASSWORD, "Password changed.");
        }
    }
}
