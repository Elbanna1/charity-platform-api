namespace Shared.DTOs.Volunteering
{
    // Returned by GET /api/Volunteering/top-volunteers — leaderboard of the
    // most active volunteers, ranked by accepted application count.
    public class TopVolunteerDto
    {
        public string VolunteerId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public int AcceptedApplicationsCount { get; set; }
        public int TotalHours { get; set; }
    }

    // Body for POST /api/Volunteering/grant-certificate.
    public class GrantCertificateDto
    {
        public string VolunteerId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        // Optional — link to a specific opportunity. Null = standalone admin certificate.
        public int? OpportunityId { get; set; }
    }
}
