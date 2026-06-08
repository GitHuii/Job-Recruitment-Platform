using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Job;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface IJobService
    {
        Task<JobResponse> CreateAsync(CreateJobRequest request);
        Task<JobResponse> UpdateAsync(Guid id, UpdateJobRequest request);
        Task DeleteAsync(Guid id);
        Task<JobDetailResponse> GetByIdAsync(Guid id);
        Task PublishAsync(Guid id);
        Task CloseAsync(Guid id);
        Task<PaginationResponse<JobResponse>> SearchAsync(JobSearchRequest request);
        Task<List<JobResponse>> GetByCompanyIdAsync(Guid companyId);
        Task<List<JobResponse>> GetMyJobsAsync();
    }
}
