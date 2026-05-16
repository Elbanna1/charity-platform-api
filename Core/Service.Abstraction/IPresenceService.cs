using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IPresenceService
    {
        Task UserConnectedAsync(string userId, string connectionId);
        Task UserDisconnectedAsync(string userId, string connectionId);
        Task<IEnumerable<string>> GetOnlineUsersAsync();
        Task<bool> IsUserOnlineAsync(string userId);
    }
}
