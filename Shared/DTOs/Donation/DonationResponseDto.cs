using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Donation
{
    public class DonationResponseDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonationDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CampaignId { get; set; }
        public string CampaignTitle { get; set; } = string.Empty;
        public string DonorName { get; set; } = string.Empty;
    }
}
