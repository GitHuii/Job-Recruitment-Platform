using System;
using System.Threading.Tasks;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Auth;
using JobRecruitment.API.DTOs.Company;
using JobRecruitment.API.DTOs.Job;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface IAdminService
    {
        // Users
        Task<PaginationResponse<UserResponse>> GetUsersAsync(int page, int pageSize, string? keyword, string? role, bool? isActive);
        Task<UserResponse> GetUserByIdAsync(Guid id);
        Task LockUserAsync(Guid id);
        Task UnlockUserAsync(Guid id);

        // Companies
        Task<PaginationResponse<CompanyResponse>> GetCompaniesAsync(int page, int pageSize, string? keyword, bool? isVerified, bool? isDisabled);
        Task VerifyCompanyAsync(Guid id);
        Task DisableCompanyAsync(Guid id);
        Task EnableCompanyAsync(Guid id);

        // Jobs
        Task<PaginationResponse<JobResponse>> GetJobsAsync(int page, int pageSize, string? keyword, bool? isHidden);
        Task HideJobAsync(Guid id);
        Task UnhideJobAsync(Guid id);
    }
}
