using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Shared.DTOs.Campaign
{
    public class CampaignUpdateDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string UpdateType { get; set; } = "General";
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCampaignUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public IFormFile? ImageFile { get; set; }
        public string UpdateType { get; set; } = "General";
    }

    public class CampaignCommentDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? UserProfilePicture { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsModerated { get; set; }
    }

    public class CreateCampaignCommentDto
    {
        public string Content { get; set; } = string.Empty;
    }

    public class CampaignInteractionDto
    {
        public string InteractionType { get; set; } = string.Empty;
        public string? Metadata { get; set; }
    }

    public class CampaignAnalyticsDto
    {
        public int TotalDonations { get; set; }
        public decimal TotalRaised { get; set; }
        public int TotalVolunteers { get; set; }
        public int TotalShares { get; set; }
        public int TotalLikes { get; set; }
        public int TotalComments { get; set; }
        public List<DonationTrendDto> DonationTrend { get; set; } = new();
    }

    public class DonationTrendDto
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }

    public class CampaignSummaryDto
    {
        public string AISummary { get; set; } = string.Empty;
        public string ImpactAnalysis { get; set; } = string.Empty;
        public List<string> KeyHighlights { get; set; } = new();
    }
}
