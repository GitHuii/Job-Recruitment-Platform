using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface ICvRepository
    {
        Task<List<CV>> GetByProfileIdAsync(Guid profileId);
        Task<CV?> GetByIdAsync(Guid id);
        Task AddAsync(CV cv);
        Task UpdateAsync(CV cv);
        Task DeleteAsync(CV cv);
        Task ResetDefaultAsync(Guid profileId);
        Task<bool> IsUsedInActiveApplicationAsync(Guid cvId);
        Task<bool> IsCvAccessibleByEmployerAsync(Guid cvId, Guid employerId);
    }
}
