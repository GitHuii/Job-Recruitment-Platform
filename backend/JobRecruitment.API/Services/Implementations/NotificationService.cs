using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Notification;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepo;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public NotificationService(
            INotificationRepository notificationRepo,
            ICurrentUserService currentUser,
            IMapper mapper)
        {
            _notificationRepo = notificationRepo;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task CreateAsync(Guid userId, string title, string content)
        {
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Title = title,
                Content = content,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _notificationRepo.AddAsync(notification);
        }

        public async Task<PaginationResponse<NotificationResponse>> GetMyNotificationsAsync(
            int page, int pageSize, bool? isRead)
        {
            var userId = _currentUser.UserId;
            var (items, total) = await _notificationRepo.GetByUserIdAsync(userId, page, pageSize, isRead);

            return new PaginationResponse<NotificationResponse>
            {
                Items = _mapper.Map<List<NotificationResponse>>(items),
                Page = page,
                PageSize = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }

        public async Task MarkAsReadAsync(Guid id)
        {
            var userId = _currentUser.UserId;
            var notification = await _notificationRepo.GetByIdAsync(id);

            if (notification == null)
                throw new NotFoundException("Notification not found.");

            if (notification.UserId != userId)
                throw new ForbiddenException("You cannot mark other users' notifications as read.");

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await _notificationRepo.UpdateAsync(notification);
            }
        }

        public async Task MarkAllAsReadAsync()
        {
            var userId = _currentUser.UserId;
            await _notificationRepo.MarkAllAsReadAsync(userId);
        }
    }
}
