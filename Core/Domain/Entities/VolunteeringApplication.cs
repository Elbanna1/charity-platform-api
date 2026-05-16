namespace Domain.Entities
{
    public class VolunteeringApplication : BaseEntity
    {
        public int? OpportunityId { get; set; }
        public VolunteeringOpportunity? Opportunity { get; set; }

        public int? CampaignId { get; set; }
        public Campaign? Campaign { get; set; }

        public string VolunteerId { get; set; } = string.Empty;
        public ApplicationUser Volunteer { get; set; } = null!;

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected
    }
}