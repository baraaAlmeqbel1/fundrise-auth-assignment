using FundRise.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using FundRise.Core.DTOs;
using FundRise.Core.Exceptions;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;
using FundRise.Core.Entities;

namespace FundRise.Infra.Services

{
    public class NotificationService: INotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<NotificationDto>> GetUserNotificationsAsync(int userId)
        {
            return await _context.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    Link = n.Link,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();
        }
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task MarkAsReadAsync(int notificationId, int userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId)
                ?? throw new NotFoundException("Notification not found.");

            if (notification.UserId != userId)
                throw new ForbiddenException("You can only update your own notifications.");

            notification.IsRead = true;
            await _context.SaveChangesAsync();
        }

        public async Task NotifyAsync(int userId, string title, string message, string? link = null)
        {
            await NotifyManyAsync(new[] { userId }, title, message, link);
        }

        public async Task NotifyManyAsync(IEnumerable<int> userIds, string title, string message, string? link = null)
        {
            var notifications = userIds
                .Distinct()
                .Select(userId => new Notification
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    Link = link,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                })
                .ToList();

            if (notifications.Count == 0)
                return;

            _context.Notifications.AddRange(notifications);
            await _context.SaveChangesAsync();
        }
    }
}
