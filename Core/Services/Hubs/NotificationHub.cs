using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Service.Abstraction;
using System.Threading.Tasks;

namespace Services.Hubs
{
    [Authorize]
    public class NotificationHub : Hub<INotificationHub>
    {
        private readonly ILogger<NotificationHub> _logger;
        private readonly IPresenceService _presenceService;

        public NotificationHub(ILogger<NotificationHub> logger, IPresenceService presenceService)
        {
            _logger = logger;
            _presenceService = presenceService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            // Track connection
            if (!string.IsNullOrEmpty(userId))
            {
                await _presenceService.UserConnectedAsync(userId, Context.ConnectionId);
            }

            // If user is Admin, add to Admins group
            if (Context.User?.IsInRole("Admin") == true)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
                _logger.LogInformation("User {UserId} added to Admins group.", userId);
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(System.Exception? exception)
        {
            var userId = Context.UserIdentifier;
            _logger.LogInformation("User disconnected from NotificationHub: {UserId}", userId);

            if (!string.IsNullOrEmpty(userId))
            {
                await _presenceService.UserDisconnectedAsync(userId, Context.ConnectionId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinCampaignGroup(int campaignId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Campaign_{campaignId}");
            _logger.LogInformation("Connection {ConnectionId} joined Campaign group: {CampaignId}", Context.ConnectionId, campaignId);
        }

        public async Task LeaveCampaignGroup(int campaignId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Campaign_{campaignId}");
            _logger.LogInformation("Connection {ConnectionId} left Campaign group: {CampaignId}", Context.ConnectionId, campaignId);
        }

        public async Task JoinVolunteeringGroup(int opportunityId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Volunteering_{opportunityId}");
        }

        public async Task LeaveVolunteeringGroup(int opportunityId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Volunteering_{opportunityId}");
        }
    }
}