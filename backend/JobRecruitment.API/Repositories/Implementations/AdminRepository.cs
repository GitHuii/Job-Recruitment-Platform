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
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // ─── Users ───────────────────────────────────────────────────────────

        public async Task<(List<User> Items, int Total)> GetUsersPagedAsync(
            int page, int pageSize, string? keyword, string? role, bool? isActive)
        {
            var query = _context.Users
                .Include(u => u.Role)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(u =>
                    u.FullName.Contains(keyword) || u.Email.Contains(keyword));

            if (!string.IsNullOrEmpty(role))
                query = query.Where(u => u.Role.Name == role);

            if (isActive.HasValue)
                query = query.Where(u => u.IsActive == isActive.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        // ─── Companies ───────────────────────────────────────────────────────

        public async Task<(List<Company> Items, int Total)> GetCompaniesPagedAsync(
            int page, int pageSize, string? keyword, bool? isVerified, bool? isDisabled)
        {
            // Use IgnoreQueryFilters to bypass global IsDeleted filter for admin
            var query = _context.Companies
                .IgnoreQueryFilters()
                .Include(c => c.Owner)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(c => c.Name.Contains(keyword));

            if (isVerified.HasValue)
                query = query.Where(c => c.IsVerified == isVerified.Value);

            if (isDisabled.HasValue)
                query = query.Where(c => c.IsDisabled == isDisabled.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Company?> GetCompanyByIdAsync(Guid id)
        {
            return await _context.Companies
                .IgnoreQueryFilters()
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // ─── Jobs ─────────────────────────────────────────────────────────────

        public async Task<(List<Job> Items, int Total)> GetJobsPagedAsync(
            int page, int pageSize, string? keyword, bool? isHidden)
        {
            // Use IgnoreQueryFilters to bypass global IsDeleted filter for admin
            var query = _context.Jobs
                .IgnoreQueryFilters()
                .Include(j => j.Company)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(j => j.Title.Contains(keyword));

            if (isHidden.HasValue)
                query = query.Where(j => j.IsHidden == isHidden.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(j => j.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Job?> GetJobByIdAsync(Guid id)
        {
            return await _context.Jobs
                .IgnoreQueryFilters()
                .Include(j => j.Company)
                .Include(j => j.JobSkills)
                    .ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(j => j.Id == id);
        }
    }
}
