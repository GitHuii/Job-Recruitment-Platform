using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        // Users
        Task<(List<User> Items, int Total)> GetUsersPagedAsync(int page, int pageSize, string? keyword, string? role, bool? isActive);
        Task<User?> GetUserByIdAsync(Guid id);

        // Companies (admin view — ignores IsDeleted global filter)
        Task<(List<Company> Items, int Total)> GetCompaniesPagedAsync(int page, int pageSize, string? keyword, bool? isVerified, bool? isDisabled);
        Task<Company?> GetCompanyByIdAsync(Guid id);

        // Jobs (admin view — ignores IsDeleted global filter)
        Task<(List<Job> Items, int Total)> GetJobsPagedAsync(int page, int pageSize, string? keyword, bool? isHidden);
        Task<Job?> GetJobByIdAsync(Guid id);
    }
}
