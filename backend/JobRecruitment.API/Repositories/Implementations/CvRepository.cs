using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobRecruitment.API.Data;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Enums;

namespace JobRecruitment.API.Repositories.Implementations
{
    public class CvRepository : ICvRepository
    {
        private readonly ApplicationDbContext _context;

        public CvRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CV>> GetByProfileIdAsync(Guid profileId)
        {
            return await _context.CVs
                .Where(x => x.CandidateProfileId == profileId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<CV?> GetByIdAsync(Guid id)
        {
            return await _context.CVs.FindAsync(id);
        }

        public async Task AddAsync(CV cv)
        {
            await _context.CVs.AddAsync(cv);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CV cv)
        {
            _context.CVs.Update(cv);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(CV cv)
        {
            _context.CVs.Remove(cv);
            await _context.SaveChangesAsync();
        }

        public async Task ResetDefaultAsync(Guid profileId)
        {
            var cvs = await _context.CVs
                .Where(x => x.CandidateProfileId == profileId && x.IsDefault)
                .ToListAsync();

            foreach (var cv in cvs)
            {
                cv.IsDefault = false;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsUsedInActiveApplicationAsync(Guid cvId)
        {
            var activeStatuses = new[] {
                ApplicationStatus.Pending,
                ApplicationStatus.Reviewing,
                ApplicationStatus.Interview
            };
            return await _context.Applications
                .AnyAsync(a => a.CVId == cvId && activeStatuses.Contains(a.Status));
        }

        public async Task<bool> IsCvAccessibleByEmployerAsync(Guid cvId, Guid employerId)
        {
            return await _context.Applications
                .AnyAsync(a => a.CVId == cvId && a.Job.Company.OwnerId == employerId);
        }
    }
}
