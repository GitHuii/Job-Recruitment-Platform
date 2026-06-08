using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.DTOs.Job;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface IJobRepository
    {
        Task<Job?> GetByIdAsync(Guid id);
        Task<Job?> GetByIdWithDetailsAsync(Guid id);
        Task<(List<Job> Items, int Total)> SearchAsync(JobSearchRequest request);
        Task<List<Job>> GetByCompanyIdAsync(Guid companyId);
        Task AddAsync(Job job);
        Task UpdateAsync(Job job);
        Task<bool> HasApplicationsAsync(Guid jobId);
    }
}
