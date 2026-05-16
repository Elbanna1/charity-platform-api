using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Campaign
{
    public class CreateCampaignDto
    {
        public string Title { get; set; } = string.Empty;
        // Optional fields are nullable so the implicit "required for non-nullable
        // reference type" model-validation rule doesn't reject empty strings.
        public string? Description { get; set; }
        public decimal GoalAmount { get; set; }
        // Donation campaign vs Volunteer campaign.
        public CampaignType Type { get; set; } = CampaignType.Donation;
        public string? Category { get; set; }
        public string? UrgencyLevel { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? SupportRequestId { get; set; }
        public IFormFile? CoverImage { get; set; }
    }
}
