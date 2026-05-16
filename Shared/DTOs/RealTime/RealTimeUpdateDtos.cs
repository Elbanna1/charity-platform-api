using System;

namespace Shared.DTOs.RealTime
{
    public class VolunteeringUpdateDto
    {
        public int ApplicationId { get; set; }
        public int OpportunityId { get; set; }
        public string OpportunityTitle { get; set; } = string.Empty;
        public string VolunteerName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class AdminStatsUpdateDto
    {
        public decimal TotalDonations { get; set; }
        public int ActiveVolunteers { get; set; }
        public int ActiveCampaigns { get; set; }
        public int PendingBeneficiaryCases { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    public class DonationUpdateDto
    {
        public int DonationId { get; set; }
        public decimal Amount { get; set; }
        public string CampaignTitle { get; set; } = string.Empty;
        public string DonorName { get; set; } = string.Empty;
    }

    public class CampaignProgressDto
    {
        public int CampaignId { get; set; }
        public decimal CurrentAmount { get; set; }
        public decimal GoalAmount { get; set; }
        public double Percentage { get; set; }
    }
}
