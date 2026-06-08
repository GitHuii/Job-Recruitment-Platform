using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using AutoMapper;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.AuditLog;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Services.Implementations
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepo;
        private readonly ICurrentUserService _currentUser;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;

        public AuditLogService(
            IAuditLogRepository auditLogRepo,
            ICurrentUserService currentUser,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper)
        {
            _auditLogRepo        = auditLogRepo;
            _currentUser         = currentUser;
            _httpContextAccessor = httpContextAccessor;
            _mapper              = mapper;
        }

        public async Task LogAsync(string action, string? description = null, Guid? userId = null)
        {
            var ipAddress = _httpContextAccessor.HttpContext?
                .Connection.RemoteIpAddress?.ToString();

            var actualUserId = userId ?? _currentUser.UserId;

            var log = new AuditLog
            {
                Id          = Guid.NewGuid(),
                UserId      = actualUserId,
                Action      = action,
                Description = description,
                IpAddress   = ipAddress,
                CreatedAt   = DateTime.UtcNow
            };

            await _auditLogRepo.AddAsync(log);
        }

        public async Task<PaginationResponse<AuditLogResponse>> GetPagedAsync(
            int page, int pageSize,
            Guid? userId, string? action,
            DateTime? fromDate, DateTime? toDate)
        {
            var (items, total) = await _auditLogRepo.GetPagedAsync(
                page, pageSize, userId, action, fromDate, toDate);

            return new PaginationResponse<AuditLogResponse>
            {
                Items      = _mapper.Map<System.Collections.Generic.List<AuditLogResponse>>(items),
                Page       = page,
                PageSize   = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }
    }
}
