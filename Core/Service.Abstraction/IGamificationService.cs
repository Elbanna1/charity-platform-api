using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IGamificationService
    {
        Task AwardXPAsync(string userId, int xp, string reason);
        Task UpdateDonationStreakAsync(string userId);
        Task UpdateVolunteeringStreakAsync(string userId);
        Task<Shared.DTOs.Gamification.UserStatsDto> GetUserStatsAsync(string userId);
        Task<IEnumerable<Shared.DTOs.Gamification.LeaderboardDto>> GetLeaderboardAsync(int top = 10);
        Task CheckAndAwardAchievementsAsync(string userId);
        // Returns the full badge catalogue + which ones the user has unlocked.
        // As a side effect, persists newly-unlocked rows so future calls stay in sync.
        Task<IEnumerable<Shared.DTOs.Gamification.BadgeWithStatusDto>> GetMyBadgesAsync(string userId);
        Task ProcessDailyChallengesAsync();
    }
}
