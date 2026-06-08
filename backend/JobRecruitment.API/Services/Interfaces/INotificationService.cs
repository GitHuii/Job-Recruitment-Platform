using System;
using System.Threading.Tasks;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Notification;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface INotificationService
    {
        Task CreateAsync(Guid userId, string title, string content);
        Task<PaginationResponse<NotificationResponse>> GetMyNotificationsAsync(int page, int pageSize, bool? isRead);
        Task MarkAsReadAsync(Guid id);
        Task MarkAllAsReadAsync();
    }
}
