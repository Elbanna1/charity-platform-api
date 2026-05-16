using Service.Abstraction;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public class PresenceService : IPresenceService
    {
        private readonly ICacheService _cacheService;
        private const string OnlineUsersKey = "OnlineUsers";

        public PresenceService(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public async Task UserConnectedAsync(string userId, string connectionId)
        {
            var userConnections = await _cacheService.GetAsync<HashSet<string>>($"UserConnections_{userId}") ?? new HashSet<string>();
            userConnections.Add(connectionId);
            await _cacheService.SetAsync($"UserConnections_{userId}", userConnections);
            
            var onlineUsers = await _cacheService.GetAsync<HashSet<string>>(OnlineUsersKey) ?? new HashSet<string>();
            onlineUsers.Add(userId);
            await _cacheService.SetAsync(OnlineUsersKey, onlineUsers);
        }

        public async Task UserDisconnectedAsync(string userId, string connectionId)
        {
            var userConnections = await _cacheService.GetAsync<HashSet<string>>($"UserConnections_{userId}");
            if (userConnections != null)
            {
                userConnections.Remove(connectionId);
                if (userConnections.Count == 0)
                {
                    await _cacheService.RemoveAsync($"UserConnections_{userId}");
                    var onlineUsers = await _cacheService.GetAsync<HashSet<string>>(OnlineUsersKey);
                    if (onlineUsers != null)
                    {
                        onlineUsers.Remove(userId);
                        await _cacheService.SetAsync(OnlineUsersKey, onlineUsers);
                    }
                }
                else
                {
                    await _cacheService.SetAsync($"UserConnections_{userId}", userConnections);
                }
            }
        }

        public async Task<IEnumerable<string>> GetOnlineUsersAsync()
        {
            return await _cacheService.GetAsync<HashSet<string>>(OnlineUsersKey) ?? new HashSet<string>();
        }

        public async Task<bool> IsUserOnlineAsync(string userId)
        {
            var onlineUsers = await _cacheService.GetAsync<HashSet<string>>(OnlineUsersKey);
            return onlineUsers?.Contains(userId) ?? false;
        }
    }
}
