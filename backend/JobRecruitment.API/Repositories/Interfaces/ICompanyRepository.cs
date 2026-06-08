using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByIdAsync(Guid id);
        Task<Company?> GetByIdWithOwnerAsync(Guid id);
        Task<List<Company>> GetByOwnerIdAsync(Guid ownerId);
        Task<(List<Company> Items, int Total)> GetPagedAsync(int page, int pageSize, string? keyword);
        Task AddAsync(Company company);
        Task UpdateAsync(Company company);
        Task<bool> HasPublishedJobsAsync(Guid companyId);
        Task<int> GetPublishedJobsCountAsync(Guid companyId);
    }
}
