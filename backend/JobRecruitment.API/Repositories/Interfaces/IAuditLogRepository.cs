using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log);
        Task<(List<AuditLog> Items, int Total)> GetPagedAsync(
            int page, int pageSize,
            Guid? userId, string? action,
            DateTime? fromDate, DateTime? toDate);
    }
}
