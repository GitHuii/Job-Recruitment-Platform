using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Job;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Enums;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;
using JobRecruitment.API.Constants;

namespace JobRecruitment.API.Services.Implementations
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepo;
        private readonly ICompanyRepository _companyRepo;
        private readonly ISkillRepository _skillRepo;
        private readonly ICurrentUserService _currentUser;
        private readonly IAuditLogService _auditLog;
        private readonly IMapper _mapper;

        public JobService(
            IJobRepository jobRepo,
            ICompanyRepository companyRepo,
            ISkillRepository skillRepo,
            ICurrentUserService currentUser,
            IAuditLogService auditLog,
            IMapper mapper)
        {
            _jobRepo = jobRepo;
            _companyRepo = companyRepo;
            _skillRepo = skillRepo;
            _currentUser = currentUser;
            _auditLog = auditLog;
            _mapper = mapper;
        }

        public async Task<JobResponse> CreateAsync(CreateJobRequest request)
        {
            var userId = _currentUser.UserId;

            var company = await _companyRepo.GetByIdWithOwnerAsync(request.CompanyId);
            if (company == null)
                throw new NotFoundException("Company not found.");

            if (company.OwnerId != userId)
                throw new ForbiddenException("You can only post jobs for your own companies.");

            if (company.IsDisabled)
                throw new BusinessException("Cannot create a job for a disabled company.");

            var job = new Job
            {
                Id = Guid.NewGuid(),
                CompanyId = request.CompanyId,
                Title = request.Title,
                Description = request.Description,
                Requirement = request.Requirement,
                Benefit = request.Benefit,
                SalaryMin = request.SalaryMin,
                SalaryMax = request.SalaryMax,
                Location = request.Location,
                ExperienceYear = request.ExperienceYear,
                Quantity = request.Quantity,
                ExpiredDate = request.ExpiredDate,
                Status = JobStatus.Draft,
                CreatedAt = DateTime.UtcNow
            };

            if (request.SkillIds != null && request.SkillIds.Any())
            {
                foreach (var skillId in request.SkillIds.Distinct())
                {
                    job.JobSkills.Add(new JobSkill { JobId = job.Id, SkillId = skillId });
                }
            }

            await _jobRepo.AddAsync(job);

            await _auditLog.LogAsync(AuditActions.CREATE_JOB, $"Created job: {job.Title}");

            var createdJob = await _jobRepo.GetByIdWithDetailsAsync(job.Id);
            return _mapper.Map<JobResponse>(createdJob);
        }

        public async Task<JobResponse> UpdateAsync(Guid id, UpdateJobRequest request)
        {
            var userId = _currentUser.UserId;
            var job = await _jobRepo.GetByIdWithDetailsAsync(id);
            if (job == null)
                throw new NotFoundException("Job not found.");

            if (job.Company.OwnerId != userId)
                throw new ForbiddenException("You can only edit your own jobs.");

            job.Title = request.Title;
            job.Description = request.Description;
            job.Requirement = request.Requirement;
            job.Benefit = request.Benefit;
            job.SalaryMin = request.SalaryMin;
            job.SalaryMax = request.SalaryMax;
            job.Location = request.Location;
            job.ExperienceYear = request.ExperienceYear;
            job.Quantity = request.Quantity;
            job.ExpiredDate = request.ExpiredDate;
            job.UpdatedAt = DateTime.UtcNow;

            // Refresh skills
            job.JobSkills.Clear();
            if (request.SkillIds != null && request.SkillIds.Any())
            {
                foreach (var skillId in request.SkillIds.Distinct())
                {
                    job.JobSkills.Add(new JobSkill { JobId = job.Id, SkillId = skillId });
                }
            }

            await _jobRepo.UpdateAsync(job);
            await _auditLog.LogAsync(AuditActions.UPDATE_JOB, $"Updated job: {job.Title}");
            return _mapper.Map<JobResponse>(job);
        }

        public async Task DeleteAsync(Guid id)
        {
            var userId = _currentUser.UserId;
            var job = await _jobRepo.GetByIdWithDetailsAsync(id);
            if (job == null)
                throw new NotFoundException("Job not found.");

            if (job.Company.OwnerId != userId)
                throw new ForbiddenException("You can only delete your own jobs.");

            var hasApps = await _jobRepo.HasApplicationsAsync(id);
            if (hasApps)
                throw new BusinessException("Cannot delete a job that has existing applications.");

            job.IsDeleted = true;
            job.DeletedAt = DateTime.UtcNow;
            await _jobRepo.UpdateAsync(job);
            await _auditLog.LogAsync(AuditActions.DELETE_JOB, $"Deleted job: {job.Title}");
        }

        public async Task<JobDetailResponse> GetByIdAsync(Guid id)
        {
            var job = await _jobRepo.GetByIdWithDetailsAsync(id);
            if (job == null)
                throw new NotFoundException("Job not found.");

            // Increment view count
            job.ViewCount += 1;
            await _jobRepo.UpdateAsync(job);

            return _mapper.Map<JobDetailResponse>(job);
        }

        public async Task PublishAsync(Guid id)
        {
            var userId = _currentUser.UserId;
            var job = await _jobRepo.GetByIdWithDetailsAsync(id);
            if (job == null)
                throw new NotFoundException("Job not found.");

            if (job.Company.OwnerId != userId)
                throw new ForbiddenException("You can only publish your own jobs.");

            if (job.Company.IsDisabled)
                throw new BusinessException("Cannot publish a job for a disabled company.");

            job.Status = JobStatus.Published;
            job.UpdatedAt = DateTime.UtcNow;
            await _jobRepo.UpdateAsync(job);
        }

        public async Task CloseAsync(Guid id)
        {
            var userId = _currentUser.UserId;
            var job = await _jobRepo.GetByIdWithDetailsAsync(id);
            if (job == null)
                throw new NotFoundException("Job not found.");

            if (job.Company.OwnerId != userId)
                throw new ForbiddenException("You can only close your own jobs.");

            job.Status = JobStatus.Closed;
            job.UpdatedAt = DateTime.UtcNow;
            await _jobRepo.UpdateAsync(job);
        }

        public async Task<PaginationResponse<JobResponse>> SearchAsync(JobSearchRequest request)
        {
            request.PageSize = Math.Min(request.PageSize, 50);
            var (items, total) = await _jobRepo.SearchAsync(request);
            return new PaginationResponse<JobResponse>
            {
                Items = _mapper.Map<List<JobResponse>>(items),
                Page = request.Page,
                PageSize = request.PageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / request.PageSize)
            };
        }

        public async Task<List<JobResponse>> GetByCompanyIdAsync(Guid companyId)
        {
            var jobs = await _jobRepo.GetByCompanyIdAsync(companyId);
            return _mapper.Map<List<JobResponse>>(jobs);
        }

        public async Task<List<JobResponse>> GetMyJobsAsync()
        {
            var userId = _currentUser.UserId;
            var companies = await _companyRepo.GetByOwnerIdAsync(userId);
            var allJobs = new List<JobRecruitment.API.Entities.Job>();
            foreach (var company in companies)
            {
                var jobs = await _jobRepo.GetByCompanyIdAsync(company.Id);
                allJobs.AddRange(jobs);
            }
            return _mapper.Map<List<JobResponse>>(allJobs);
        }
    }
}
