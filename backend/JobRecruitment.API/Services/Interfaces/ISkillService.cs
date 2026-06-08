using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.DTOs.Skill;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface ISkillService
    {
        Task<List<SkillResponse>> GetAllAsync(string? keyword = null);
        Task<SkillResponse> GetByIdAsync(int id);
        Task<SkillResponse> CreateAsync(CreateSkillRequest request);
        Task<SkillResponse> UpdateAsync(int id, UpdateSkillRequest request);
        Task DeleteAsync(int id);
    }
}
