using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobRecruitment.API.Data;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Enums;
using JobRecruitment.API.Repositories.Interfaces;

namespace JobRecruitment.API.Repositories.Implementations
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly ApplicationDbContext _context;

        public ApplicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Application?> GetByIdAsync(Guid id)
        {
            return await _context.Applications.FindAsync(id);
        }

        public async Task<Application?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _context.Applications
                .Include(a => a.Job)
                    .ThenInclude(j => j.Company)
                .Include(a => a.Candidate)
                .Include(a => a.CV)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> HasAppliedAsync(Guid jobId, Guid candidateId)
        {
            return await _context.Applications
                .AnyAsync(a => a.JobId == jobId && a.CandidateId == candidateId);
        }

        public async Task<(List<Application> Items, int Total)> GetByCandidateIdAsync(
            Guid candidateId, int page, int pageSize, ApplicationStatus? status)
        {
            var query = _context.Applications
                .Include(a => a.Job)
                    .ThenInclude(j => j.Company)
                .Include(a => a.CV)
                .Where(a => a.CandidateId == candidateId);

            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.AppliedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<(List<Application> Items, int Total)> GetByJobIdAsync(
            Guid jobId, int page, int pageSize, ApplicationStatus? status)
        {
            var query = _context.Applications
                .Include(a => a.Candidate)
                .Include(a => a.CV)
                .Where(a => a.JobId == jobId);

            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.AppliedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task AddAsync(Application application)
        {
            await _context.Applications.AddAsync(application);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Application application)
        {
            _context.Applications.Update(application);
            await _context.SaveChangesAsync();
        }
    }
}
