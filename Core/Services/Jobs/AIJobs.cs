using Service.Abstraction;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace Services.Jobs
{
    public class AIJobs
    {
        private readonly IAIService _aiService;
        private readonly ILogger<AIJobs> _logger;

        public AIJobs(IAIService aiService, ILogger<AIJobs> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        [Queue("heavy")]
        public async Task ProcessRecommendationsAsync(string userId)
        {
            _logger.LogInformation("Starting background AI recommendation processing for user: {UserId}", userId);
            // Assuming AIService has a method for this, or we implement the logic here
            // For now, it's a placeholder for the integration
            await Task.Delay(5000); // Simulate heavy work
            _logger.LogInformation("Finished background AI recommendation processing for user: {UserId}", userId);
        }
    }
}
