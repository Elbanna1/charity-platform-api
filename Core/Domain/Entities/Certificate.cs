using System;

namespace Domain.Entities
{
    public class Certificate : BaseEntity
    {
        public string VolunteerId { get; set; } = string.Empty;
        public ApplicationUser Volunteer { get; set; } = null!;

        // Nullable so admins can grant standalone certificates not tied to a specific opportunity.
        public int? OpportunityId { get; set; }
        public VolunteeringOpportunity? Opportunity { get; set; }

        public string Title { get; set; } = string.Empty;
        public string BadgeUrl { get; set; } = string.Empty;
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    }
}