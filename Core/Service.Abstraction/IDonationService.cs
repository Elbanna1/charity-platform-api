using Shared.DTOs.Donation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IDonationService
    {
        Task<DonationResponseDto> CreateDonationAsync(string donorId, CreateDonationDto request);
        Task<IEnumerable<DonationResponseDto>> GetDonorHistoryAsync(string donorId);
        Task<IEnumerable<DonationResponseDto>> GetCampaignDonationsAsync(int campaignId);
    }
}
