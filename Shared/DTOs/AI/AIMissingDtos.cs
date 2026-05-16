using System.Collections.Generic;

namespace Shared.DTOs.AI
{
    public class AIVolunteerRecommendationDto
    {
        public int OpportunityId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public class AIModerationResponseDto
    {
        public bool IsApproved { get; set; }
        public string Reason { get; set; } = string.Empty;
        public List<string> FlaggedKeywords { get; set; } = new();
    }

    public class PlatformInsightsDto
    {
        public string Summary { get; set; } = string.Empty;
        public List<string> Trends { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
    }
}
