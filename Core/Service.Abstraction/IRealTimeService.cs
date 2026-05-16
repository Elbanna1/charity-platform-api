using Shared.DTOs.RealTime;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IRealTimeService
    {
        Task BroadcastDonationUpdateAsync(DonationUpdateDto update);
        Task BroadcastCampaignProgressAsync(CampaignProgressDto update);
        Task BroadcastVolunteeringUpdateAsync(VolunteeringUpdateDto update);
        Task BroadcastAdminDashboardUpdateAsync(AdminStatsUpdateDto update);
        Task SendPersonalUpdateAsync(string userId, string title, string message);
    }
}
