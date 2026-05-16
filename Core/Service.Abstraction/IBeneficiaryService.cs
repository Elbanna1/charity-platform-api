using Shared.DTOs.Beneficiary;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IBeneficiaryService
    {
        Task<SupportRequestResponseDto> ApplyForSupportAsync(string beneficiaryId, ApplySupportDto request);
        Task<IEnumerable<SupportRequestResponseDto>> GetMyRequestsAsync(string beneficiaryId);
        Task<SupportRequestResponseDto> GetRequestByIdAsync(string beneficiaryId, int requestId);
        Task<bool> UpdateRequestAsync(string beneficiaryId, int requestId, UpdateSupportRequestDto request);
        // Beneficiary acknowledges an admin's "more info required" — moves the
        // request back to Pending so the admin sees it's been handled.
        Task<bool> AcknowledgeMoreInfoAsync(string beneficiaryId, int requestId);
        Task<BeneficiaryDashboardDto> GetDashboardAsync(string beneficiaryId);
        Task<BeneficiaryProfileDto> GetProfileAsync(string beneficiaryId);
        Task<bool> UpdateProfileAsync(string beneficiaryId, BeneficiaryProfileDto request);
        Task<string> AnalyzeCaseAsync(int requestId);
    }
}