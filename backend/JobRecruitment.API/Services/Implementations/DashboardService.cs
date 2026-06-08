using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobRecruitment.API.Data;
using JobRecruitment.API.DTOs.Dashboard;
using JobRecruitment.API.Enums;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public DashboardService(ApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<CandidateDashboardResponse> GetCandidateDashboardAsync()
        {
            var candidateId = _currentUser.UserId;

            var apps = await _context.Applications
                .Where(a => a.CandidateId == candidateId)
                .ToListAsync();

            return new CandidateDashboardResponse
            {
                TotalApplications     = apps.Count,
                PendingApplications   = apps.Count(a => a.Status == ApplicationStatus.Pending),
                ReviewingApplications = apps.Count(a => a.Status == ApplicationStatus.Reviewing),
                InterviewApplications = apps.Count(a => a.Status == ApplicationStatus.Interview),
                AcceptedApplications  = apps.Count(a => a.Status == ApplicationStatus.Accepted),
                RejectedApplications  = apps.Count(a => a.Status == ApplicationStatus.Rejected)
            };
        }

        public async Task<EmployerDashboardResponse> GetEmployerDashboardAsync()
        {
            var employerId = _currentUser.UserId;

            // Companies owned by this employer (not deleted)
            var companyIds = await _context.Companies
                .Where(c => c.OwnerId == employerId && !c.IsDeleted)
                .Select(c => c.Id)
                .ToListAsync();

            var totalCompanies = companyIds.Count;

            // Jobs belonging to employer's companies (not deleted)
            var jobIds = await _context.Jobs
                .IgnoreQueryFilters()
                .Where(j => companyIds.Contains(j.CompanyId) && !j.IsDeleted)
                .Select(j => j.Id)
                .ToListAsync();

            var totalJobs = jobIds.Count;

            // Applications on those jobs
            var applications = await _context.Applications
                .Where(a => jobIds.Contains(a.JobId))
                .Select(a => a.CandidateId)
                .ToListAsync();

            var totalApplications = applications.Count;
            var totalCandidates   = applications.Distinct().Count();

            return new EmployerDashboardResponse
            {
                TotalCompanies    = totalCompanies,
                TotalJobs         = totalJobs,
                TotalApplications = totalApplications,
                TotalCandidates   = totalCandidates
            };
        }

        public async Task<AdminDashboardResponse> GetAdminDashboardAsync()
        {
            var totalUsers        = await _context.Users.CountAsync();
            var totalCompanies    = await _context.Companies.IgnoreQueryFilters().CountAsync(c => !c.IsDeleted);
            var totalJobs         = await _context.Jobs.IgnoreQueryFilters().CountAsync(j => !j.IsDeleted);
            var totalApplications = await _context.Applications.CountAsync();

            return new AdminDashboardResponse
            {
                TotalUsers        = totalUsers,
                TotalCompanies    = totalCompanies,
                TotalJobs         = totalJobs,
                TotalApplications = totalApplications
            };
        }
    }
}
