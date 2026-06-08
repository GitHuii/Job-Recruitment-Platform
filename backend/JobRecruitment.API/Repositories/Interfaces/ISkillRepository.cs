using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface ISkillRepository
    {
        Task<List<Skill>> GetAllAsync(string? keyword = null);
        Task<Skill?> GetByIdAsync(int id);
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task AddAsync(Skill skill);
        Task UpdateAsync(Skill skill);
        Task DeleteAsync(Skill skill);
        Task<bool> IsUsedByJobOrCandidateAsync(int skillId);
    }
}
