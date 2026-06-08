using System;
using System.Threading.Tasks;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.AuditLog;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task LogAsync(string action, string? description = null, Guid? userId = null);
        Task<PaginationResponse<AuditLogResponse>> GetPagedAsync(
            int page, int pageSize,
            Guid? userId, string? action,
            DateTime? fromDate, DateTime? toDate);
    }
}
