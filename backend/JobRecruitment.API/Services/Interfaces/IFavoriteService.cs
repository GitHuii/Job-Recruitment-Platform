using System;
using System.Threading.Tasks;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Job;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task AddAsync(Guid jobId);
        Task RemoveAsync(Guid jobId);
        Task<PaginationResponse<JobResponse>> GetMyFavoritesAsync(int page, int pageSize);
    }
}
