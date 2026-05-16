using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DTOs.Admin;
using System.Threading.Tasks;

namespace API.Controllers
{
    // Routes here are intentionally aligned 1:1 with the frontend's admin.service.js.
    // ASP.NET route matching is case-insensitive, so "users" and "Users" hit the same action.
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ICampaignService _campaignService;

        public AdminController(IAdminService adminService, ICampaignService campaignService)
        {
            _adminService = adminService;
            _campaignService = campaignService;
        }

        private IActionResult ApiResponse(bool success, string message, object? data = null)
            => Ok(new { success, message, data });

        // ───────────────────────── Stats & Analytics ─────────────────────────

        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var data = await _adminService.GetDashboardStatsAsync();
            return ApiResponse(true, "Dashboard stats retrieved successfully.", data);
        }

        [HttpGet("analytics")]
        public async Task<IActionResult> GetAnalytics()
        {
            var data = await _adminService.GetFullAnalyticsAsync();
            return ApiResponse(true, "Analytics data retrieved successfully.", data);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var data = await _adminService.GetAdminDashboardAsync();
            return ApiResponse(true, "Dashboard data retrieved successfully.", data);
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var data = await _adminService.GetAdminStatisticsAsync();
            return ApiResponse(true, "Statistics retrieved successfully.", data);
        }

        // ───────────────────────── User Management ─────────────────────────

        // Serves both adminService.getUsers() and adminService.users.list().
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers([FromQuery] UserFilterDto filter)
        {
            var data = await _adminService.GetUsersAsync(filter);
            return ApiResponse(true, "Users retrieved successfully.", data);
        }

        [HttpPost("users/change-role")]
        public async Task<IActionResult> ChangeUserRole([FromBody] ChangeUserRoleDto request)
        {
            await _adminService.ChangeUserRoleAsync(request.UserId, request.Role);
            return ApiResponse(true, "User role updated successfully.");
        }

        [HttpPost("users/toggle-status")]
        public async Task<IActionResult> ToggleUserStatus([FromBody] ToggleUserStatusDto request)
        {
            await _adminService.ToggleUserLockStatusAsync(request);
            return ApiResponse(true, "User status updated successfully.");
        }

        [HttpGet("users/logs/{userId}")]
        public async Task<IActionResult> GetUserLogs(string userId)
        {
            var data = await _adminService.GetUserActivityLogsAsync(userId);
            return ApiResponse(true, "User activity logs retrieved successfully.", data);
        }

        // Provision a new Organization actor account. Multipart because of the optional logo.
        [HttpPost("organizations")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateOrganization([FromForm] CreateOrganizationDto request)
        {
            var data = await _adminService.CreateOrganizationAsync(request);
            return ApiResponse(true, "Organization created successfully.", data);
        }

        // ───────────────────────── Beneficiary Requests ─────────────────────────

        [HttpGet("beneficiary-requests")]
        public async Task<IActionResult> GetBeneficiaryRequests([FromQuery] BeneficiaryRequestFilterDto filter)
        {
            var data = await _adminService.GetBeneficiaryRequestsAsync(filter);
            return ApiResponse(true, "Beneficiary requests retrieved successfully.", data);
        }

        [HttpPut("requests/{id}/approve")]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            await _adminService.ApproveBeneficiaryRequestAsync(id);
            return ApiResponse(true, "Request approved successfully.");
        }

        [HttpPut("requests/{id}/reject")]
        public async Task<IActionResult> RejectRequest(int id, [FromBody] RejectRequestDto request)
        {
            await _adminService.RejectBeneficiaryRequestAsync(id, request?.Reason ?? "Rejected by admin");
            return ApiResponse(true, "Request rejected successfully.");
        }

        [HttpGet("beneficiaries")]
        public async Task<IActionResult> GetBeneficiaries([FromQuery] BeneficiaryRequestFilterDto filter)
        {
            var data = await _adminService.GetBeneficiaryRequestsAsync(filter);
            return ApiResponse(true, "Beneficiaries retrieved successfully.", data);
        }

        [HttpGet("beneficiaries/{id}")]
        public async Task<IActionResult> GetBeneficiary(int id)
        {
            var data = await _adminService.GetBeneficiaryRequestByIdAsync(id);
            return ApiResponse(true, "Beneficiary request retrieved successfully.", data);
        }

        [HttpDelete("beneficiaries/{id}")]
        public async Task<IActionResult> DeleteBeneficiary(int id)
        {
            await _adminService.DeleteBeneficiaryRequestAsync(id);
            return ApiResponse(true, "Beneficiary request deleted successfully.");
        }

        [HttpPost("beneficiaries/{id}/approve")]
        public async Task<IActionResult> ApproveBeneficiary(int id)
        {
            await _adminService.ApproveBeneficiaryRequestAsync(id);
            return ApiResponse(true, "Beneficiary request approved successfully.");
        }

        [HttpPost("beneficiaries/{id}/reject")]
        public async Task<IActionResult> RejectBeneficiary(int id, [FromBody] RejectRequestDto request)
        {
            await _adminService.RejectBeneficiaryRequestAsync(id, request?.Reason ?? "Rejected by admin");
            return ApiResponse(true, "Beneficiary request rejected successfully.");
        }

        [HttpPost("beneficiaries/{id}/request-documents")]
        public async Task<IActionResult> RequestDocuments(int id, [FromBody] RejectRequestDto request)
        {
            await _adminService.RequestMoreDocumentsAsync(id, request?.Reason ?? "More information required");
            return ApiResponse(true, "More documents requested successfully.");
        }

        [HttpPost("beneficiaries/{id}/create-campaign")]
        public async Task<IActionResult> CreateCampaignForBeneficiary(int id)
        {
            await _adminService.CreateCampaignFromRequestAsync(id);
            return ApiResponse(true, "Campaign created from request successfully.");
        }

        // ───────────────────────── Campaign Management ─────────────────────────

        [HttpGet("campaigns")]
        public async Task<IActionResult> GetCampaigns([FromQuery] CampaignFilterDto filter)
        {
            var data = await _adminService.GetCampaignsAsync(filter);
            return ApiResponse(true, "Campaigns retrieved successfully.", data);
        }

        [HttpGet("campaigns/{id}")]
        public async Task<IActionResult> GetCampaign(int id)
        {
            var data = await _campaignService.GetByIdAsync(id);
            return ApiResponse(true, "Campaign retrieved successfully.", data);
        }

        [HttpDelete("campaigns/{id}")]
        public async Task<IActionResult> DeleteCampaign(int id)
        {
            await _adminService.DeleteCampaignAsync(id);
            return ApiResponse(true, "Campaign deleted successfully.");
        }

        [HttpPut("campaigns/{id}/toggle-status")]
        public async Task<IActionResult> ToggleCampaignStatus(int id)
        {
            await _adminService.ToggleCampaignStatusAsync(id);
            return ApiResponse(true, "Campaign status toggled successfully.");
        }

        [HttpPost("campaigns/{id}/approve")]
        public async Task<IActionResult> ApproveCampaign(int id)
        {
            await _adminService.ApproveCampaignAsync(id);
            return ApiResponse(true, "Campaign approved successfully.");
        }

        [HttpPost("campaigns/{id}/reject")]
        public async Task<IActionResult> RejectCampaign(int id, [FromBody] RejectRequestDto request)
        {
            await _adminService.RejectCampaignAsync(id, request?.Reason ?? "Rejected by admin");
            return ApiResponse(true, "Campaign rejected successfully.");
        }

        [HttpPost("campaigns/{id}/verify")]
        public async Task<IActionResult> VerifyCampaign(int id)
        {
            await _adminService.VerifyCampaignAsync(id);
            return ApiResponse(true, "Campaign verified successfully.");
        }

        [HttpPost("campaigns/{id}/feature")]
        public async Task<IActionResult> FeatureCampaign(int id)
        {
            await _adminService.ToggleCampaignFeaturedStatusAsync(id);
            return ApiResponse(true, "Campaign featured status toggled successfully.");
        }

        [HttpPut("campaigns/{id}/status")]
        public async Task<IActionResult> UpdateCampaignStatus(int id, [FromBody] AdminPatchDto patch)
        {
            await _adminService.UpdateCampaignStatusAsync(id, patch?.Status ?? string.Empty);
            return ApiResponse(true, "Campaign status updated successfully.");
        }

        // ───────────────────────── Financials ─────────────────────────

        [HttpPost("financials/refund/{id}")]
        public async Task<IActionResult> Refund(int id)
        {
            await _adminService.ProcessRefundAsync(id);
            return ApiResponse(true, "Refund processed successfully.");
        }
    }

    public class AdminPatchDto
    {
        public string? Status { get; set; }
        public string? Reason { get; set; }
    }
}
