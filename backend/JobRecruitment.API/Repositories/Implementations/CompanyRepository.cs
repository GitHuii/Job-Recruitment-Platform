using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobRecruitment.API.Data;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Enums;
using JobRecruitment.API.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobRecruitment.API.Data;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Repositories.Interfaces;

namespace JobRecruitment.API.Repositories.Implementations
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Company?> GetByIdAsync(Guid id)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Company?> GetByIdWithOwnerAsync(Guid id)
        {
            return await _context.Companies
                .Include(x => x.Owner)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Company>> GetByOwnerIdAsync(Guid ownerId)
        {
            return await _context.Companies
                .Include(x => x.Owner)
                .Where(x => x.OwnerId == ownerId)
                .ToListAsync();
        }

        public async Task<(List<Company> Items, int Total)> GetPagedAsync(int page, int pageSize, string? keyword)
        {
            var query = _context.Companies
                .Include(x => x.Owner)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var lowerKeyword = keyword.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(lowerKeyword) 
                                      || (x.Description != null && x.Description.ToLower().Contains(lowerKeyword)));
            }

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task AddAsync(Company company)
        {
            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Company company)
        {
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasPublishedJobsAsync(Guid companyId)
        {
            return await _context.Set<Job>()
                .IgnoreQueryFilters()
                .AnyAsync(x => x.CompanyId == companyId && x.Status == JobStatus.Published && !x.IsDeleted);
        }

        public async Task<int> GetPublishedJobsCountAsync(Guid companyId)
        {
            return await _context.Set<Job>()
                .IgnoreQueryFilters()
                .CountAsync(x => x.CompanyId == companyId && x.Status == JobStatus.Published && !x.IsDeleted);
        }
    }
}
