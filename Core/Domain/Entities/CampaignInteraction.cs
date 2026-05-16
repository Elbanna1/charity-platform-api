using System;

namespace Domain.Entities
{
    public class CampaignInteraction : BaseEntity
    {
        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public string InteractionType { get; set; } = string.Empty; // Like, Share, Report, Bookmark
        public string? Metadata { get; set; } // Extra info like platform for sharing, or report reason
    }
}
