using System;

namespace Domain.Entities
{
    public class CampaignImage : BaseEntity
    {
        public int CampaignId { get; set; }

        public Campaign Campaign { get; set; } = null!;

        public string ImageUrl { get; set; } = string.Empty;
    }
}