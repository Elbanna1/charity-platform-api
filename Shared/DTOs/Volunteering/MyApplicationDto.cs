using System;

namespace Shared.DTOs.Volunteering
{
    // Returned by GET /api/Volunteering/my-applications — one row per application.
    public class MyApplicationDto
    {
        public int Id { get; set; }
        public int? OpportunityId { get; set; }
        public string OpportunityTitle { get; set; } = string.Empty;
        public string OpportunityLocation { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public string Status { get; set; } = string.Empty; // Pending, Accepted, Rejected
        public DateTime AppliedAt { get; set; }
    }
}
