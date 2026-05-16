using Domain.Entities;
using Shared.DTOs.Admin;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IAdminService
    {
        // Stats & Analytics
        Task<AdminDashboardDto> GetAdminDashboardAsync();
        Task<AdminStatisticsDto> GetAdminStatisticsAsync();
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<AdminAnalyticsDto> GetFullAnalyticsAsync();

        // User Management
        Task<PaginatedListDto<UserManageDto>> GetUsersAsync(UserFilterDto filter);
        Task<IEnumerable<UserManageDto>> GetAllUsersAsync();
        Task<bool> ToggleUserLockStatusAsync(ToggleUserStatusDto request);
        Task<bool> ChangeUserRoleAsync(string userId, UserRole newRole);
        Task<IEnumerable<AuditLogDto>> GetUserActivityLogsAsync(string userId);
        // Provisions a brand-new Organization actor account (no email OTP step).
        Task<UserManageDto> CreateOrganizationAsync(CreateOrganizationDto request);

        // Verification Management (formerly Beneficiary)
        Task<PaginatedListDto<Shared.DTOs.Beneficiary.SupportRequestResponseDto>> GetBeneficiaryRequestsAsync(BeneficiaryRequestFilterDto filter);
        Task<IEnumerable<Shared.DTOs.Beneficiary.SupportRequestResponseDto>> GetAllBeneficiaryRequestsAsync();
        Task<Shared.DTOs.Beneficiary.SupportRequestResponseDto> GetBeneficiaryRequestByIdAsync(int id);
        Task<bool> ApproveBeneficiaryRequestAsync(int id);
        Task<bool> RejectBeneficiaryRequestAsync(int id, string reason);
        Task<bool> RequestMoreDocumentsAsync(int id, string message);
        Task<bool> CreateCampaignFromRequestAsync(int requestId);
        Task<bool> DeleteBeneficiaryRequestAsync(int id);


        // Campaign & Donation Management
        Task<PaginatedListDto<Shared.DTOs.Campaign.CampaignResponseDto>> GetCampaignsAsync(CampaignFilterDto filter);
        Task<bool> ToggleCampaignStatusAsync(int campaignId);
        Task<bool> CancelCampaignAsync(int campaignId);
        Task<bool> ApproveCampaignAsync(int campaignId);
        Task<bool> RejectCampaignAsync(int campaignId, string reason);
        Task<bool> VerifyCampaignAsync(int campaignId);
        Task<bool> ToggleCampaignFeaturedStatusAsync(int campaignId);
        Task<bool> UnfeatureCampaignAsync(int campaignId);
        Task<bool> UpdateCampaignStatusAsync(int campaignId, string status);
        Task<bool> DeleteCampaignAsync(int campaignId);
        Task<IEnumerable<AdminDonationDto>> GetAllDonationsAsync();
        Task<bool> ProcessRefundAsync(int donationId);

        // Volunteering Management
        Task<bool> ApproveVolunteeringOpportunityAsync(int opportunityId);
        Task<bool> ManageGamificationBadgeAsync(BadgeDto badge);

        // System & AI Management
        Task<bool> UpdateSystemSettingsAsync(IEnumerable<SystemSettingDto> settings);
        Task<bool> UpdateThemeAsync(ThemeSettingDto theme);
        Task<IEnumerable<AILogDto>> GetAILogsAsync();
        Task<bool> UpdateAIPromptTemplatesAsync(string model, string template);

        // Real-time & Notifications
        Task BroadcastDashboardUpdatesAsync();
        Task SendEmergencyAlertAsync(string message);
    }
}