using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JobRecruitment.API.Constants;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Auth;
using JobRecruitment.API.DTOs.Company;
using JobRecruitment.API.DTOs.Job;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository     _adminRepo;
        private readonly IUserRepository      _userRepo;
        private readonly ICompanyRepository   _companyRepo;
        private readonly IJobRepository       _jobRepo;
        private readonly IAuditLogService     _auditLog;
        private readonly ICurrentUserService  _currentUser;
        private readonly IMapper              _mapper;

        public AdminService(
            IAdminRepository    adminRepo,
            IUserRepository     userRepo,
            ICompanyRepository  companyRepo,
            IJobRepository      jobRepo,
            IAuditLogService    auditLog,
            ICurrentUserService currentUser,
            IMapper             mapper)
        {
            _adminRepo   = adminRepo;
            _userRepo    = userRepo;
            _companyRepo = companyRepo;
            _jobRepo     = jobRepo;
            _auditLog    = auditLog;
            _currentUser = currentUser;
            _mapper      = mapper;
        }

        // ─── Users ───────────────────────────────────────────────────────────

        public async Task<PaginationResponse<UserResponse>> GetUsersAsync(
            int page, int pageSize, string? keyword, string? role, bool? isActive)
        {
            var (items, total) = await _adminRepo.GetUsersPagedAsync(page, pageSize, keyword, role, isActive);
            return new PaginationResponse<UserResponse>
            {
                Items      = _mapper.Map<List<UserResponse>>(items),
                Page       = page,
                PageSize   = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }

        public async Task<UserResponse> GetUserByIdAsync(Guid id)
        {
            var user = await _adminRepo.GetUserByIdAsync(id);
            if (user == null) throw new NotFoundException("User not found.");
            return _mapper.Map<UserResponse>(user);
        }

        public async Task LockUserAsync(Guid id)
        {
            var adminId = _currentUser.UserId;
            if (id == adminId) throw new BusinessException("Admin cannot lock their own account.");

            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) throw new NotFoundException("User not found.");

            user.IsActive = false;
            await _userRepo.UpdateAsync(user);
            await _userRepo.RevokeAllRefreshTokensAsync(id);

            await _auditLog.LogAsync(AuditActions.LOCK_USER, $"Locked user: {user.Email}");
        }

        public async Task UnlockUserAsync(Guid id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) throw new NotFoundException("User not found.");

            user.IsActive = true;
            await _userRepo.UpdateAsync(user);

            await _auditLog.LogAsync(AuditActions.UNLOCK_USER, $"Unlocked user: {user.Email}");
        }

        // ─── Companies ───────────────────────────────────────────────────────

        public async Task<PaginationResponse<CompanyResponse>> GetCompaniesAsync(
            int page, int pageSize, string? keyword, bool? isVerified, bool? isDisabled)
        {
            var (items, total) = await _adminRepo.GetCompaniesPagedAsync(page, pageSize, keyword, isVerified, isDisabled);
            return new PaginationResponse<CompanyResponse>
            {
                Items      = _mapper.Map<List<CompanyResponse>>(items),
                Page       = page,
                PageSize   = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }

        public async Task VerifyCompanyAsync(Guid id)
        {
            var company = await _adminRepo.GetCompanyByIdAsync(id);
            if (company == null) throw new NotFoundException("Company not found.");

            company.IsVerified = true;
            await _companyRepo.UpdateAsync(company);
            await _auditLog.LogAsync(AuditActions.VERIFY_COMPANY, $"Verified company: {company.Name}");
        }

        public async Task DisableCompanyAsync(Guid id)
        {
            var company = await _adminRepo.GetCompanyByIdAsync(id);
            if (company == null) throw new NotFoundException("Company not found.");

            company.IsDisabled = true;
            await _companyRepo.UpdateAsync(company);
            await _auditLog.LogAsync(AuditActions.DISABLE_COMPANY, $"Disabled company: {company.Name}");
        }

        public async Task EnableCompanyAsync(Guid id)
        {
            var company = await _adminRepo.GetCompanyByIdAsync(id);
            if (company == null) throw new NotFoundException("Company not found.");

            company.IsDisabled = false;
            await _companyRepo.UpdateAsync(company);
        }

        // ─── Jobs ─────────────────────────────────────────────────────────────

        public async Task<PaginationResponse<JobResponse>> GetJobsAsync(
            int page, int pageSize, string? keyword, bool? isHidden)
        {
            var (items, total) = await _adminRepo.GetJobsPagedAsync(page, pageSize, keyword, isHidden);
            return new PaginationResponse<JobResponse>
            {
                Items      = _mapper.Map<List<JobResponse>>(items),
                Page       = page,
                PageSize   = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }

        public async Task HideJobAsync(Guid id)
        {
            var job = await _adminRepo.GetJobByIdAsync(id);
            if (job == null) throw new NotFoundException("Job not found.");

            job.IsHidden = true;
            await _jobRepo.UpdateAsync(job);
            await _auditLog.LogAsync(AuditActions.HIDE_JOB, $"Hidden job: {job.Title}");
        }

        public async Task UnhideJobAsync(Guid id)
        {
            var job = await _adminRepo.GetJobByIdAsync(id);
            if (job == null) throw new NotFoundException("Job not found.");

            job.IsHidden = false;
            await _jobRepo.UpdateAsync(job);
            await _auditLog.LogAsync(AuditActions.UNHIDE_JOB, $"Unhidden job: {job.Title}");
        }
    }
}
