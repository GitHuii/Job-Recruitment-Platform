using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface IFavoriteJobRepository
    {
        Task<bool> IsFavoriteAsync(Guid candidateId, Guid jobId);
        Task<(List<FavoriteJob> Items, int Total)> GetByCandidateIdAsync(Guid candidateId, int page, int pageSize);
        Task AddAsync(FavoriteJob favorite);
        Task RemoveAsync(Guid candidateId, Guid jobId);
    }
}
