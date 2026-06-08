using System;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface IProfileRepository
    {
        Task<CandidateProfile?> GetByUserIdAsync(Guid userId);
        Task<CandidateProfile?> GetByUserIdWithDetailsAsync(Guid userId); // include Skills, CVs
        Task AddAsync(CandidateProfile profile);
        Task UpdateAsync(CandidateProfile profile);
    }
}
