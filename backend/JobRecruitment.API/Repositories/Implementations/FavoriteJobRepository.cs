using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobRecruitment.API.Data;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Repositories.Interfaces;

namespace JobRecruitment.API.Repositories.Implementations
{
    public class FavoriteJobRepository : IFavoriteJobRepository
    {
        private readonly ApplicationDbContext _context;

        public FavoriteJobRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsFavoriteAsync(Guid candidateId, Guid jobId)
        {
            return await _context.FavoriteJobs
                .AnyAsync(f => f.CandidateId == candidateId && f.JobId == jobId);
        }

        public async Task<(List<FavoriteJob> Items, int Total)> GetByCandidateIdAsync(
            Guid candidateId, int page, int pageSize)
        {
            var query = _context.FavoriteJobs
                .Include(f => f.Job)
                    .ThenInclude(j => j.Company)
                .Include(f => f.Job)
                    .ThenInclude(j => j.JobSkills)
                        .ThenInclude(js => js.Skill)
                .Where(f => f.CandidateId == candidateId);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(f => f.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task AddAsync(FavoriteJob favorite)
        {
            await _context.FavoriteJobs.AddAsync(favorite);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Guid candidateId, Guid jobId)
        {
            var favorite = await _context.FavoriteJobs
                .FirstOrDefaultAsync(f => f.CandidateId == candidateId && f.JobId == jobId);

            if (favorite != null)
            {
                _context.FavoriteJobs.Remove(favorite);
                await _context.SaveChangesAsync();
            }
        }
    }
}
