using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Campaign : BaseEntity
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal GoalAmount { get; set; }

        public decimal RaisedAmount { get; set; }

        public string Status { get; set; } = "Pending";

        // Donation campaign vs Volunteer campaign — drives which users it's shown to.
        public CampaignType Type { get; set; } = CampaignType.Donation;

        public string Category { get; set; } = string.Empty;

        public string UrgencyLevel { get; set; } = "Normal";

        public string? CoverImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsVerified { get; set; }

        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        public DateTime? EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // When a campaign is created from an approved beneficiary/organization
        // support request, this links back to it (and thus to the beneficiary).
        public int? SupportRequestId { get; set; }

        public SupportRequest? SupportRequest { get; set; }

        public ICollection<CampaignImage> GalleryImages { get; set; }
            = new List<CampaignImage>();

        public ICollection<CampaignComment> Comments { get; set; }
            = new List<CampaignComment>();

        public ICollection<Donation> Donations { get; set; }
            = new List<Donation>();

        public decimal ProgressPercentage =>
            GoalAmount > 0
                ? Math.Round((RaisedAmount / GoalAmount) * 100, 2)
                : 0;
    }
}