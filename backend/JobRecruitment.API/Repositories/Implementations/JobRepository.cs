using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobRecruitment.API.Data;
using JobRecruitment.API.DTOs.Job;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Enums;
using JobRecruitment.API.Repositories.Interfaces;

namespace JobRecruitment.API.Repositories.Implementations
{
    public class JobRepository : IJobRepository
    {
        private readonly ApplicationDbContext _context;

        public JobRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Job?> GetByIdAsync(Guid id)
        {
            return await _context.Jobs.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Job?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _context.Jobs
                .Include(j => j.Company).ThenInclude(c => c.Owner)
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Job>> GetByCompanyIdAsync(Guid companyId)
        {
            return await _context.Jobs
                .IgnoreQueryFilters()
                .Include(j => j.Company)
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Where(j => j.CompanyId == companyId && !j.IsDeleted)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<(List<Job> Items, int Total)> SearchAsync(JobSearchRequest request)
        {
            var query = _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Where(j => j.Status == JobStatus.Published
                         && !j.IsHidden
                         && j.ExpiredDate > DateTime.UtcNow)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var kw = request.Keyword.ToLower();
                query = query.Where(j => j.Title.ToLower().Contains(kw)
                                      || (j.Description != null && j.Description.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(request.Location))
            {
                var loc = request.Location.ToLower();
                query = query.Where(j => j.Location != null && j.Location.ToLower().Contains(loc));
            }

            if (request.SkillId.HasValue)
            {
                query = query.Where(j => j.JobSkills.Any(js => js.SkillId == request.SkillId.Value));
            }

            if (request.SalaryMin.HasValue)
            {
                query = query.Where(j => j.SalaryMax >= request.SalaryMin.Value);
            }

            if (request.SalaryMax.HasValue)
            {
                query = query.Where(j => j.SalaryMin <= request.SalaryMax.Value);
            }

            if (request.ExperienceYear.HasValue)
            {
                query = query.Where(j => j.ExperienceYear <= request.ExperienceYear.Value);
            }

            query = request.Sort switch
            {
                "salary_desc" => query.OrderByDescending(j => j.SalaryMax),
                "salary_asc"  => query.OrderBy(j => j.SalaryMin),
                "most_viewed" => query.OrderByDescending(j => j.ViewCount),
                _             => query.OrderByDescending(j => j.CreatedAt) // newest (default)
            };

            var total = await query.CountAsync();

            var pageSize = Math.Min(request.PageSize, 50);
            var items = await query
                .Skip((request.Page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task AddAsync(Job job)
        {
            await _context.Jobs.AddAsync(job);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Job job)
        {
            _context.Jobs.Update(job);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasApplicationsAsync(Guid jobId)
        {
            return await _context.Set<Application>()
                .AnyAsync(a => a.JobId == jobId);
        }
    }
}
