using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Donation:BaseEntity
    {
        public decimal Amount { get; set; }
        public DateTime DonationDate { get; set; } = DateTime.UtcNow;
        public string TransactionId { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public string PaymobOrderId { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "Online";

        public string? DonorName { get; set; }
        public string? DonorEmail { get; set; }
        public string? DonorPhone { get; set; }
        public string? Message { get; set; }
        public bool IsAnonymous { get; set; }

        public int CampaignId { get; set; }
        public string DonorId { get; set; } = string.Empty;

        public Campaign Campaign { get; set; } = null!;
        public ApplicationUser Donor { get; set; } = null!;
    }
}
