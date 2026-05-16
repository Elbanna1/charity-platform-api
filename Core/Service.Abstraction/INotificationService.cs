using Shared.DTOs.Notification;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface INotificationService
    {
        Task SendNotificationAsync(string userId, string title, string message);

        Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(string userId);
        Task<bool> MarkAsReadAsync(int notificationId, string userId);
    }
}