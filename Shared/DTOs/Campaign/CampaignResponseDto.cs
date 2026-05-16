using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Campaign
{
    public class CampaignResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal GoalAmount { get; set; }
        public decimal RaisedAmount { get; set; }
        public decimal ProgressPercentage { get; set; }
        public string Status { get; set; } = string.Empty;
        public CampaignType Type { get; set; }
        public string Category { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public string UrgencyLevel { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public bool IsVerified { get; set; }


        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<CampaignImageDto> Gallery { get; set; } = new();
    }

    public class CampaignImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? Caption { get; set; }
    }
}
