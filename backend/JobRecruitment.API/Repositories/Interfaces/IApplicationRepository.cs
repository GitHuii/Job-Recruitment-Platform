using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Enums;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface IApplicationRepository
    {
        Task<Application?> GetByIdAsync(Guid id);
        Task<Application?> GetByIdWithDetailsAsync(Guid id);
        Task<bool> HasAppliedAsync(Guid jobId, Guid candidateId);
        Task<(List<Application> Items, int Total)> GetByCandidateIdAsync(Guid candidateId, int page, int pageSize, ApplicationStatus? status);
        Task<(List<Application> Items, int Total)> GetByJobIdAsync(Guid jobId, int page, int pageSize, ApplicationStatus? status);
        Task AddAsync(Application application);
        Task UpdateAsync(Application application);
    }
}
