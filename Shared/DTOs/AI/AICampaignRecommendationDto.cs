using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.AI
{
    public class AICampaignRecommendationDto
    {
        public int CampaignId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
