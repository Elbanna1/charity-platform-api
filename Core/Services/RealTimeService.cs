using Microsoft.AspNetCore.SignalR;
using Service.Abstraction;
using Services.Hubs;
using Shared.DTOs.RealTime;
using System.Threading.Tasks;

namespace Services
{
    public class RealTimeService : IRealTimeService
    {
        private readonly IHubContext<NotificationHub, INotificationHub> _hubContext;

        public RealTimeService(IHubContext<NotificationHub, INotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task BroadcastDonationUpdateAsync(DonationUpdateDto update)
        {
            // Send to everyone (e.g., live feed)
            await _hubContext.Clients.All.ReceiveDonationUpdate(update);
            
            // Also send to Admins
            await _hubContext.Clients.Group("Admins").ReceiveAdminAlert(new { Type = "NewDonation", Data = update });
        }

        public async Task BroadcastCampaignProgressAsync(CampaignProgressDto update)
        {
            // Send to everyone subscribed to this campaign group
            await _hubContext.Clients.Group($"Campaign_{update.CampaignId}").ReceiveCampaignUpdate(update);
            
            // Also send to Admins for their dashboard
            await _hubContext.Clients.Group("Admins").ReceiveAdminAlert(new { Type = "CampaignProgress", Data = update });
        }

        public async Task BroadcastVolunteeringUpdateAsync(VolunteeringUpdateDto update)
        {
            // Send to Admins
            await _hubContext.Clients.Group("Admins").ReceiveVolunteeringUpdate(update);
            
            // Also notify the specific user (volunteer) via a notification
            await SendPersonalUpdateAsync(update.ApplicationId.ToString(), "تحديث طلب التطوع", $"حالة طلبك للحملة '{update.OpportunityTitle}' أصبحت: {update.Status}");
        }

        public async Task BroadcastAdminDashboardUpdateAsync(AdminStatsUpdateDto update)
        {
            await _hubContext.Clients.Group("Admins").ReceiveAdminUpdate(update);
        }

        public async Task SendPersonalUpdateAsync(string userId, string title, string message)
        {
            await _hubContext.Clients.User(userId).ReceiveNotification(new Shared.DTOs.Notification.NotificationDto 
            { 
                Title = title,
                Message = message,
                CreatedAt = System.DateTime.UtcNow,
                IsRead = false
            });
        }
    }
}
