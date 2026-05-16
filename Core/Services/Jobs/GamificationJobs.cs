using Service.Abstraction;
using System;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace Services.Jobs
{
    public class GamificationJobs
    {
        private readonly IGamificationService _gamificationService;
        private readonly ILogger<GamificationJobs> _logger;

        public GamificationJobs(IGamificationService gamificationService, ILogger<GamificationJobs> logger)
        {
            _gamificationService = gamificationService;
            _logger = logger;
        }

        [Queue("default")]
        public async Task ProcessDailyChallengesResetAsync()
        {
            _logger.LogInformation("Processing daily gamification challenges reset at {Time}", DateTime.UtcNow);
            await _gamificationService.ProcessDailyChallengesAsync();
        }

        [Queue("heavy")]
        public async Task ProcessMonthlyTopContributorRewardsAsync()
        {
            _logger.LogInformation("Processing monthly top contributor rewards...");
            // Logic to fetch top users of the month and award special badges/XP
            var topUsers = await _gamificationService.GetLeaderboardAsync(3);
            
            foreach (var user in topUsers)
            {
                _logger.LogInformation("Awarding monthly reward to top contributor: {Name}", user.FullName);
                // Implementation for monthly rewards
            }
        }
    }
}
