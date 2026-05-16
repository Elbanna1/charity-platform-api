using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Campaign
{
    public class UpdateCampaignDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal GoalAmount { get; set; }
        public string Category { get; set; } = string.Empty;
        public string UrgencyLevel { get; set; } = string.Empty;
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public IFormFile? CoverImage { get; set; }
    }
}
