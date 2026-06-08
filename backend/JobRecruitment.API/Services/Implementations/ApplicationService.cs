using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Application;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Enums;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;
using JobRecruitment.API.Constants;

namespace JobRecruitment.API.Services.Implementations
{
    public class ApplicationService : IApplicationService
    {
        private readonly IApplicationRepository _applicationRepo;
        private readonly IJobRepository _jobRepo;
        private readonly IProfileRepository _profileRepo;
        private readonly ICvRepository _cvRepo;
        private readonly INotificationService _notificationService;
        private readonly IAuditLogService _auditLog;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public ApplicationService(
            IApplicationRepository applicationRepo,
            IJobRepository jobRepo,
            IProfileRepository profileRepo,
            ICvRepository cvRepo,
            INotificationService notificationService,
            IAuditLogService auditLog,
            ICurrentUserService currentUser,
            IMapper mapper)
        {
            _applicationRepo = applicationRepo;
            _jobRepo = jobRepo;
            _profileRepo = profileRepo;
            _cvRepo = cvRepo;
            _notificationService = notificationService;
            _auditLog = auditLog;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<ApplicationResponse> ApplyAsync(ApplyJobRequest request)
        {
            // Verify role
            if (_currentUser.Role != "Candidate")
            {
                throw new ForbiddenException("Only candidates are allowed to apply.");
            }

            var candidateId = _currentUser.UserId;

            // Get Job
            var job = await _jobRepo.GetByIdWithDetailsAsync(request.JobId);
            if (job == null)
            {
                throw new NotFoundException("Job not found.");
            }

            // Check Job Status
            if (job.Status != JobStatus.Published)
            {
                throw new BusinessException("Tin tuyển dụng không còn nhận hồ sơ");
            }

            // Check Job Hidden
            if (job.IsHidden)
            {
                throw new BusinessException("Tin tuyển dụng không tồn tại hoặc đã bị ẩn");
            }

            // Check Job Expiry
            if (job.ExpiredDate <= DateTime.UtcNow)
            {
                throw new BusinessException("Tin tuyển dụng đã hết hạn");
            }

            // Check if already applied
            var hasApplied = await _applicationRepo.HasAppliedAsync(request.JobId, candidateId);
            if (hasApplied)
            {
                throw new ConflictException("Bạn đã ứng tuyển vị trí này rồi");
            }

            // Verify CV ownership
            var candidateProfile = await _profileRepo.GetByUserIdAsync(candidateId);
            if (candidateProfile == null)
            {
                throw new ForbiddenException("Candidate profile not found.");
            }

            var cv = await _cvRepo.GetByIdAsync(request.CVId);
            if (cv == null)
            {
                throw new NotFoundException("CV not found.");
            }

            if (cv.CandidateProfileId != candidateProfile.Id)
            {
                throw new ForbiddenException("You can only use your own CV to apply.");
            }

            // Create Application
            var application = new Application
            {
                Id = Guid.NewGuid(),
                JobId = request.JobId,
                CandidateId = candidateId,
                CVId = request.CVId,
                CoverLetter = request.CoverLetter,
                Status = ApplicationStatus.Pending,
                AppliedAt = DateTime.UtcNow
            };

            await _applicationRepo.AddAsync(application);

            // Fetch with details for mapping
            var createdApplication = await _applicationRepo.GetByIdWithDetailsAsync(application.Id);

            // Create Notification for Employer
            await _notificationService.CreateAsync(
                job.Company.OwnerId,
                "Ứng tuyển mới",
                $"Có ứng viên mới ứng tuyển vào {job.Title}");

            // Audit log
            await _auditLog.LogAsync(AuditActions.APPLY_JOB, $"Applied to job: {job.Title}");

            return _mapper.Map<ApplicationResponse>(createdApplication);
        }

        public async Task<PaginationResponse<ApplicationResponse>> GetMyApplicationsAsync(int page, int pageSize, string? status)
        {
            var candidateId = _currentUser.UserId;
            ApplicationStatus? appStatus = null;
            if (!string.IsNullOrEmpty(status))
            {
                if (Enum.TryParse<ApplicationStatus>(status, true, out var parsedStatus))
                {
                    appStatus = parsedStatus;
                }
            }

            var (items, total) = await _applicationRepo.GetByCandidateIdAsync(candidateId, page, pageSize, appStatus);

            return new PaginationResponse<ApplicationResponse>
            {
                Items = _mapper.Map<List<ApplicationResponse>>(items),
                Page = page,
                PageSize = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }

        public async Task<PaginationResponse<ApplicantResponse>> GetApplicantsByJobAsync(Guid jobId, int page, int pageSize, string? status)
        {
            var userId = _currentUser.UserId;
            var job = await _jobRepo.GetByIdWithDetailsAsync(jobId);
            if (job == null)
            {
                throw new NotFoundException("Job not found.");
            }

            if (job.Company.OwnerId != userId)
            {
                throw new ForbiddenException("You do not have permission to view applicants for this job.");
            }

            ApplicationStatus? appStatus = null;
            if (!string.IsNullOrEmpty(status))
            {
                if (Enum.TryParse<ApplicationStatus>(status, true, out var parsedStatus))
                {
                    appStatus = parsedStatus;
                }
            }

            var (items, total) = await _applicationRepo.GetByJobIdAsync(jobId, page, pageSize, appStatus);

            return new PaginationResponse<ApplicantResponse>
            {
                Items = _mapper.Map<List<ApplicantResponse>>(items),
                Page = page,
                PageSize = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }

        public async Task<ApplicationResponse> UpdateStatusAsync(Guid id, UpdateApplicationStatusRequest request)
        {
            var userId = _currentUser.UserId;
            var application = await _applicationRepo.GetByIdWithDetailsAsync(id);
            if (application == null)
            {
                throw new NotFoundException("Application not found.");
            }

            // Verify Employer is company owner
            if (application.Job.Company.OwnerId != userId)
            {
                throw new ForbiddenException("You do not have permission to update this application's status.");
            }

            var currentStatus = application.Status;

            // Validate transition
            if (!Enum.TryParse<ApplicationStatus>(request.Status, true, out var newStatus))
            {
                throw new BusinessException("Chuyển trạng thái không hợp lệ");
            }

            if (currentStatus == ApplicationStatus.Accepted || currentStatus == ApplicationStatus.Rejected)
            {
                throw new BusinessException("Hồ sơ đã ở trạng thái cuối, không thể cập nhật tiếp.");
            }

            bool isValidTransition = false;
            if (currentStatus == ApplicationStatus.Pending && newStatus == ApplicationStatus.Reviewing)
                isValidTransition = true;
            else if (currentStatus == ApplicationStatus.Reviewing && (newStatus == ApplicationStatus.Interview || newStatus == ApplicationStatus.Rejected))
                isValidTransition = true;
            else if (currentStatus == ApplicationStatus.Interview && (newStatus == ApplicationStatus.Accepted || newStatus == ApplicationStatus.Rejected))
                isValidTransition = true;

            if (!isValidTransition)
            {
                throw new BusinessException("Chuyển trạng thái không hợp lệ");
            }

            application.Status = newStatus;
            application.UpdatedAt = DateTime.UtcNow;

            await _applicationRepo.UpdateAsync(application);

            // Create Notification for Candidate
            await _notificationService.CreateAsync(
                application.CandidateId,
                "Cập nhật trạng thái hồ sơ",
                $"Hồ sơ của bạn tại {application.Job.Company.Name} đã được cập nhật: {newStatus}");

            return _mapper.Map<ApplicationResponse>(application);
        }
    }
}
