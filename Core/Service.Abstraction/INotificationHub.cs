using Shared.DTOs.Notification;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface INotificationHub
    {
        Task ReceiveNotification(NotificationDto notification);
        Task ReceiveDonationUpdate(Shared.DTOs.RealTime.DonationUpdateDto update);
        Task ReceiveCampaignUpdate(Shared.DTOs.RealTime.CampaignProgressDto update);
        Task ReceiveVolunteeringUpdate(Shared.DTOs.RealTime.VolunteeringUpdateDto update);
        Task ReceiveAdminUpdate(Shared.DTOs.RealTime.AdminStatsUpdateDto update);
        Task ReceiveAdminAlert(object alert);
    }
}
