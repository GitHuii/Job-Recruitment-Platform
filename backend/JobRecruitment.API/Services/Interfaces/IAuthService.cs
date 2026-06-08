using System.Threading.Tasks;
using JobRecruitment.API.DTOs.Auth;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterRequest request);
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<LoginResponse> RefreshTokenAsync(string refreshToken);
        Task LogoutAsync(string refreshToken);
        Task ChangePasswordAsync(ChangePasswordRequest request);
    }
}
