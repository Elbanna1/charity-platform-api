using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Donation
{
    public class CreateDonationDto
    {
        public decimal Amount { get; set; }
        public int CampaignId { get; set; }
        public string? DonorName { get; set; }
        public string? DonorEmail { get; set; }
        public string? DonorPhone { get; set; }
        public string? Message { get; set; }
        public bool IsAnonymous { get; set; }
    }
}
