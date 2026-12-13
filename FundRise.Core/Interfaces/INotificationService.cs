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
    }
}
