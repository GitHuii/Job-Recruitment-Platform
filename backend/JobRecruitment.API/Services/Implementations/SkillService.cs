using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JobRecruitment.API.DTOs.Skill;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Services.Implementations
{
    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _skillRepo;
        private readonly IMapper _mapper;

        public SkillService(ISkillRepository skillRepo, IMapper mapper)
        {
            _skillRepo = skillRepo;
            _mapper = mapper;
        }

        public async Task<List<SkillResponse>> GetAllAsync(string? keyword = null)
        {
            var skills = await _skillRepo.GetAllAsync(keyword);
            return _mapper.Map<List<SkillResponse>>(skills);
        }

        public async Task<SkillResponse> GetByIdAsync(int id)
        {
            var skill = await _skillRepo.GetByIdAsync(id);
            if (skill == null) throw new NotFoundException("Skill not found.");
            return _mapper.Map<SkillResponse>(skill);
        }

        public async Task<SkillResponse> CreateAsync(CreateSkillRequest request)
        {
            var exists = await _skillRepo.NameExistsAsync(request.Name);
            if (exists) throw new BusinessException("Skill name already exists.");

            var skill = new Skill { Name = request.Name };
            await _skillRepo.AddAsync(skill);

            return _mapper.Map<SkillResponse>(skill);
        }

        public async Task<SkillResponse> UpdateAsync(int id, UpdateSkillRequest request)
        {
            var skill = await _skillRepo.GetByIdAsync(id);
            if (skill == null) throw new NotFoundException("Skill not found.");

            var exists = await _skillRepo.NameExistsAsync(request.Name, id);
            if (exists) throw new BusinessException("Skill name already exists.");

            skill.Name = request.Name;
            await _skillRepo.UpdateAsync(skill);

            return _mapper.Map<SkillResponse>(skill);
        }

        public async Task DeleteAsync(int id)
        {
            var skill = await _skillRepo.GetByIdAsync(id);
            if (skill == null) throw new NotFoundException("Skill not found.");

            var isUsed = await _skillRepo.IsUsedByJobOrCandidateAsync(id);
            if (isUsed) throw new BusinessException("Cannot delete skill because it is being used by candidates or jobs.");

            await _skillRepo.DeleteAsync(skill);
        }
    }
}
