using FundRise.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FundRise.Core.Interfaces
{
    public interface INotificationService
    {
        Task<List<NotificationDto>> GetUserNotificationsAsync(int userId);
        Task MarkAsReadAsync(int notificationId, int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task NotifyAsync(int userId, string title, string message, string? link = null);

        Task NotifyManyAsync(IEnumerable<int> userIds, string title, string message, string? link = null);
    }
}
