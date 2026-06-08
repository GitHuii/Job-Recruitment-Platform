using System;
using System.Threading.Tasks;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Application;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface IApplicationService
    {
        Task<ApplicationResponse> ApplyAsync(ApplyJobRequest request);
        Task<PaginationResponse<ApplicationResponse>> GetMyApplicationsAsync(int page, int pageSize, string? status);
        Task<PaginationResponse<ApplicantResponse>> GetApplicantsByJobAsync(Guid jobId, int page, int pageSize, string? status);
        Task<ApplicationResponse> UpdateStatusAsync(Guid id, UpdateApplicationStatusRequest request);
    }
}
