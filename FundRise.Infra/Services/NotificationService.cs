
﻿using FundRise.Core.DTOs;
using FundRise.Core.Entities;
﻿using FundRise.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using FundRise.Core.DTOs;
using FundRise.Core.Exceptions;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public NotificationService(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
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
            var distinctUserIds = userIds.Distinct().ToList();
            if (distinctUserIds.Count == 0)
                return;

            var notifications = distinctUserIds.Select(userId => new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Link = link,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            _context.Notifications.AddRange(notifications);
            await _context.SaveChangesAsync();

            var users = await _context.Users
                .AsNoTracking()
                .Where(u => distinctUserIds.Contains(u.Id) && !string.IsNullOrWhiteSpace(u.Email))
                .Select(u => new { u.Id, u.Email, u.FullName })
                .ToListAsync();

            var linkHtml = string.IsNullOrWhiteSpace(link)
                ? string.Empty
                : $"<p><a href=\"{link}\">Open in FundRise</a></p>";

            foreach (var user in users)
            {
                var htmlBody = $@"
                    <div style=""font-family: Arial, sans-serif; line-height: 1.6;"">
                        <h3>{title}</h3>
                        <p>{message}</p>
                        {linkHtml}
                    </div>";

                await _emailService.SendEmailAsync(user.Email, user.FullName, title, htmlBody);
            }
        }
    }
}