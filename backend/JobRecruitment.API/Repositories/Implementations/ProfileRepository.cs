using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobRecruitment.API.Data;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Repositories.Interfaces;

namespace JobRecruitment.API.Repositories.Implementations
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public ProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CandidateProfile?> GetByUserIdAsync(Guid userId)
        {
            return await _context.CandidateProfiles
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<CandidateProfile?> GetByUserIdWithDetailsAsync(Guid userId)
        {
            return await _context.CandidateProfiles
                .Include(x => x.User)
                .Include(x => x.CandidateSkills)
                    .ThenInclude(cs => cs.Skill)
                .Include(x => x.CVs)
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task AddAsync(CandidateProfile profile)
        {
            await _context.CandidateProfiles.AddAsync(profile);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CandidateProfile profile)
        {
            _context.CandidateProfiles.Update(profile);
            await _context.SaveChangesAsync();
        }
    }
}
