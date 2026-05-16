using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class VolunteeringOpportunity : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty; 
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int RequiredVolunteers { get; set; }
        public int JoinedVolunteers { get; set; } = 0;
        public string Status { get; set; } = "Open"; // Open, Closed, Completed
        public string? CoverImageUrl { get; set; }

        public ICollection<VolunteeringImage> GalleryImages { get; set; } = new List<VolunteeringImage>();
        public ICollection<VolunteeringApplication> Applications { get; set; } = new List<VolunteeringApplication>();
    }
}