using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobRecruitment.API.Entities;

namespace JobRecruitment.API.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task<(List<Notification> Items, int Total)> GetByUserIdAsync(Guid userId, int page, int pageSize, bool? isRead);
        Task<Notification?> GetByIdAsync(Guid id);
        Task AddAsync(Notification notification);
        Task UpdateAsync(Notification notification);
        Task MarkAllAsReadAsync(Guid userId);
    }
}
