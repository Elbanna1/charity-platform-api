using Microsoft.AspNetCore.Http;
using Shared.DTOs.Campaign;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface ICampaignService
    {
        Task<IEnumerable<CampaignResponseDto>> GetAllAsync();

        Task<CampaignResponseDto?> GetByIdAsync(int id);

        Task<IEnumerable<CampaignResponseDto>> SearchAsync(string query);

        Task<IEnumerable<CampaignCommentDto>> GetCommentsAsync(int id);

        Task<IEnumerable<object>> GetDonationsAsync(int id);

        Task<CampaignResponseDto> CreateAsync(CreateCampaignDto request);

        Task<bool> UpdateAsync(int id, UpdateCampaignDto request);

        Task<bool> DeleteAsync(int id);

        Task<string> UploadCoverAsync(int id, IFormFile file);

        Task<CampaignCommentDto> AddCommentAsync(
            int id,
            string userId,
            CreateCampaignCommentDto request);

        Task<object> DonateAsync(
            int id,
            string userId,
            decimal amount,
            string paymentMethod);

        // دوال الإدارة الأساسية
        Task<bool> ApproveAsync(int id);

        Task<bool> RejectAsync(int id, string reason);
    }
}