using System;

namespace Domain.Entities
{
    public class VolunteeringImage : BaseEntity
    {
        public int VolunteeringOpportunityId { get; set; }
        public VolunteeringOpportunity VolunteeringOpportunity { get; set; } = null!;
        public string ImageUrl { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }
}
