using System;

namespace Domain.Entities
{
    public class CampaignComment : BaseEntity
    {
        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public string Content { get; set; } = string.Empty;
        public bool IsModerated { get; set; } = false;
        public bool IsHidden { get; set; } = false;
    }
}
