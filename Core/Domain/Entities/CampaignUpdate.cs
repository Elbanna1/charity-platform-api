using System;

namespace Domain.Entities
{
    public class CampaignUpdate : BaseEntity
    {
        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string UpdateType { get; set; } = "General"; // General, SuccessStory, Milestone, Emergency
    }
}
