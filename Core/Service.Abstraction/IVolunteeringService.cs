using Shared.DTOs.Volunteering;

namespace Service.Abstraction
{
    public interface IVolunteeringService
    {
        Task<OpportunityResponseDto> CreateOpportunityAsync(CreateOpportunityDto request);
        Task<bool> UpdateOpportunityAsync(int id, UpdateOpportunityDto request);

        Task<IEnumerable<OpportunityResponseDto>> GetAllOpportunitiesAsync();

        Task<OpportunityResponseDto?> GetOpportunityByIdAsync(int id);

        Task<bool> ApplyForOpportunityAsync(string volunteerId, int opportunityId);

        Task<bool> CancelApplicationAsync(string volunteerId, int opportunityId);
        Task<IEnumerable<CertificateDto>> GetMyCertificatesAsync(string volunteerId);
        Task<HoursTrackerDto> GetMyHoursTrackerAsync(string volunteerId);
        // List of the user's volunteering applications, with opportunity details.
        Task<IEnumerable<MyApplicationDto>> GetMyApplicationsAsync(string volunteerId);
        Task<bool> UpdateApplicationStatusAsync(int applicationId, string status);
        // Admin-side: top N most active volunteers by accepted-application count.
        Task<IEnumerable<TopVolunteerDto>> GetTopVolunteersAsync(int top = 10);
        // Admin-side: grant a custom certificate to a volunteer (standalone or opp-tied).
        Task<CertificateDto> GrantCertificateAsync(GrantCertificateDto request);
    }
}