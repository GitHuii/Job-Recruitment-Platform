using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using JobRecruitment.API.Constants;
using JobRecruitment.API.DTOs.Profile;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Helpers;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Services.Implementations
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _profileRepo;
        private readonly ICvRepository _cvRepo;
        private readonly ISkillRepository _skillRepo;
        private readonly IUserRepository _userRepo;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ProfileService(
            IProfileRepository profileRepo,
            ICvRepository cvRepo,
            ISkillRepository skillRepo,
            IUserRepository userRepo,
            ICurrentUserService currentUser,
            IMapper mapper,
            IWebHostEnvironment env)
        {
            _profileRepo = profileRepo;
            _cvRepo = cvRepo;
            _skillRepo = skillRepo;
            _userRepo = userRepo;
            _currentUser = currentUser;
            _mapper = mapper;
            _env = env;
        }

        private async Task<CandidateProfile> GetOrCreateProfileAsync(Guid userId)
        {
            var profile = await _profileRepo.GetByUserIdWithDetailsAsync(userId);
            if (profile == null)
            {
                var user = await _userRepo.GetByIdAsync(userId);
                if (user == null) throw new UnauthorizedAccessException();

                profile = new CandidateProfile
                {
                    UserId = userId,
                    User = user,
                    CreatedAt = DateTime.UtcNow
                };
                await _profileRepo.AddAsync(profile);
            }
            return profile;
        }

        public async Task<ProfileResponse> GetProfileAsync()
        {
            var userId = _currentUser.UserId;
            var profile = await GetOrCreateProfileAsync(userId);
            return _mapper.Map<ProfileResponse>(profile);
        }

        public async Task<ProfileResponse> UpdateProfileAsync(UpdateProfileRequest request)
        {
            var userId = _currentUser.UserId;
            var profile = await GetOrCreateProfileAsync(userId);

            profile.Address = request.Address;
            profile.Summary = request.Summary;
            profile.Education = request.Education;
            profile.Experience = request.Experience;
            profile.ExperienceYear = request.ExperienceYear;
            profile.ExpectedSalary = request.ExpectedSalary;
            profile.UpdatedAt = DateTime.UtcNow;

            if (profile.User.FullName != request.FullName || profile.User.PhoneNumber != request.PhoneNumber)
            {
                profile.User.FullName = request.FullName;
                profile.User.PhoneNumber = request.PhoneNumber;
                profile.User.UpdatedAt = DateTime.UtcNow;
            }

            await _profileRepo.UpdateAsync(profile);

            return _mapper.Map<ProfileResponse>(profile);
        }

        public async Task<string> UploadAvatarAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new BusinessException("File is empty.");

            if (file.Length > FileSettings.MaxAvatarSize)
                throw new BusinessException("File size exceeds 5MB.");

            if (!FileHelper.IsValidImage(file))
                throw new BusinessException("Invalid image file format. Only JPEG/PNG allowed.");

            var userId = _currentUser.UserId;
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) throw new UnauthorizedAccessException();

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext)) ext = ".jpg"; // fallback

            var fileName = $"{Guid.NewGuid()}{ext}";
            var uploadDir = Path.Combine(_env.WebRootPath, FileSettings.AvatarFolder);
            Directory.CreateDirectory(uploadDir);
            var filePath = Path.Combine(uploadDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Remove old avatar if exists
            if (!string.IsNullOrEmpty(user.AvatarUrl))
            {
                var oldFileName = Path.GetFileName(user.AvatarUrl);
                var oldFilePath = Path.Combine(uploadDir, oldFileName);
                if (File.Exists(oldFilePath)) File.Delete(oldFilePath);
            }

            user.AvatarUrl = $"/{FileSettings.AvatarFolder}/{fileName}";
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);

            return user.AvatarUrl;
        }

        public async Task<CvResponse> UploadCvAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new BusinessException("File is empty.");

            if (file.Length > FileSettings.MaxCvSize)
                throw new BusinessException("File size exceeds 10MB.");

            if (!FileHelper.IsValidCv(file))
                throw new BusinessException("Invalid CV format. Only PDF, DOC, DOCX allowed.");

            var userId = _currentUser.UserId;
            var profile = await GetOrCreateProfileAsync(userId);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid()}{ext}";
            var uploadDir = Path.Combine(_env.WebRootPath, FileSettings.CvFolder);
            Directory.CreateDirectory(uploadDir);
            var filePath = Path.Combine(uploadDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var isFirstCv = !profile.CVs.Any();

            var cv = new CV
            {
                Id = Guid.NewGuid(),
                CandidateProfileId = profile.Id,
                FileName = file.FileName,
                FileUrl = $"/{FileSettings.CvFolder}/{fileName}",
                FileSize = file.Length,
                IsDefault = isFirstCv,
                CreatedAt = DateTime.UtcNow
            };

            await _cvRepo.AddAsync(cv);
            return _mapper.Map<CvResponse>(cv);
        }

        public async Task<List<CvResponse>> GetCvsAsync()
        {
            var userId = _currentUser.UserId;
            var profile = await GetOrCreateProfileAsync(userId);
            var cvs = await _cvRepo.GetByProfileIdAsync(profile.Id);
            return _mapper.Map<List<CvResponse>>(cvs);
        }

        public async Task SetDefaultCvAsync(Guid cvId)
        {
            var cv = await _cvRepo.GetByIdAsync(cvId);
            if (cv == null) throw new NotFoundException("CV not found.");

            var userId = _currentUser.UserId;
            var profile = await GetOrCreateProfileAsync(userId);

            if (cv.CandidateProfileId != profile.Id)
                throw new ForbiddenException("You don't have permission to modify this CV.");

            await _cvRepo.ResetDefaultAsync(profile.Id);
            cv.IsDefault = true;
            await _cvRepo.UpdateAsync(cv);
        }

        public async Task DeleteCvAsync(Guid cvId)
        {
            var cv = await _cvRepo.GetByIdAsync(cvId);
            if (cv == null) throw new NotFoundException("CV not found.");

            var userId = _currentUser.UserId;
            var profile = await GetOrCreateProfileAsync(userId);

            if (cv.CandidateProfileId != profile.Id)
                throw new ForbiddenException("You don't have permission to delete this CV.");

            var isUsed = await _cvRepo.IsUsedInActiveApplicationAsync(cvId);
            if (isUsed)
                throw new BusinessException("Cannot delete CV because it is currently used in an active application.");

            var filePath = Path.Combine(_env.WebRootPath, cv.FileUrl.TrimStart('/'));
            if (File.Exists(filePath)) File.Delete(filePath);

            await _cvRepo.DeleteAsync(cv);

            // If we deleted the default CV, make the newest one default
            if (cv.IsDefault)
            {
                var remainingCvs = await _cvRepo.GetByProfileIdAsync(profile.Id);
                var newestCv = remainingCvs.FirstOrDefault();
                if (newestCv != null)
                {
                    newestCv.IsDefault = true;
                    await _cvRepo.UpdateAsync(newestCv);
                }
            }
        }

        public async Task<(byte[] FileBytes, string FileName, string MimeType)> GetCvFileAsync(Guid cvId)
        {
            var cv = await _cvRepo.GetByIdAsync(cvId);
            if (cv == null) throw new NotFoundException("CV not found.");

            var userId = _currentUser.UserId;
            var role = _currentUser.Role;

            bool isAuthorized = false;

            if (role == "Admin")
            {
                isAuthorized = true;
            }
            else if (role == "Candidate")
            {
                var profile = await GetOrCreateProfileAsync(userId);
                if (cv.CandidateProfileId == profile.Id)
                {
                    isAuthorized = true;
                }
            }
            else if (role == "Employer")
            {
                isAuthorized = await _cvRepo.IsCvAccessibleByEmployerAsync(cvId, userId);
            }

            if (!isAuthorized)
            {
                throw new ForbiddenException("You don't have permission to view this CV.");
            }

            var filePath = Path.Combine(_env.WebRootPath, cv.FileUrl.TrimStart('/'));
            if (!File.Exists(filePath))
            {
                throw new NotFoundException("CV file not found on disk.");
            }

            var fileBytes = await File.ReadAllBytesAsync(filePath);
            var ext = Path.GetExtension(cv.FileName).ToLowerInvariant();
            var mimeType = ext switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };

            return (fileBytes, cv.FileName, mimeType);
        }

        public async Task AddSkillAsync(int skillId)
        {
            var skill = await _skillRepo.GetByIdAsync(skillId);
            if (skill == null) throw new NotFoundException("Skill not found.");

            var userId = _currentUser.UserId;
            var profile = await GetOrCreateProfileAsync(userId);

            if (profile.CandidateSkills.Any(cs => cs.SkillId == skillId))
                throw new BusinessException("Skill is already added to your profile.");

            profile.CandidateSkills.Add(new CandidateSkill
            {
                CandidateProfileId = profile.Id,
                SkillId = skillId
            });

            await _profileRepo.UpdateAsync(profile);
        }

        public async Task RemoveSkillAsync(int skillId)
        {
            var userId = _currentUser.UserId;
            var profile = await GetOrCreateProfileAsync(userId);

            var candidateSkill = profile.CandidateSkills.FirstOrDefault(cs => cs.SkillId == skillId);
            if (candidateSkill == null)
                throw new NotFoundException("Skill not found in your profile.");

            profile.CandidateSkills.Remove(candidateSkill);
            await _profileRepo.UpdateAsync(profile);
        }
    }
}
