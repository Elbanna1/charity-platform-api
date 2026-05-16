namespace Shared.DTOs.Volunteering
{
    public class OpportunityResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int RequiredVolunteers { get; set; }
        public int JoinedVolunteers { get; set; }
        public string Status { get; set; } = string.Empty;
        
        public string? CoverImageUrl { get; set; }
        public List<string> GalleryImageUrls { get; set; } = new List<string>();
    }
}