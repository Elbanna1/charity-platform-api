using Domain.Entities;
using System;
using System.Collections.Generic;

namespace Shared.DTOs.Admin
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalBeneficiaries { get; set; }
        public int TotalOrganizations { get; set; }
        public int TotalVolunteers { get; set; }
        public decimal TotalDonationsAmount { get; set; }
        public int TotalCampaigns { get; set; }
        public int ActiveCampaignsCount { get; set; }
        public int CompletedCampaignsCount { get; set; }
        public int PendingBeneficiaryRequests { get; set; }
        public int ApprovedBeneficiaryRequests { get; set; }
        public int RejectedBeneficiaryRequests { get; set; }
        public int TotalVolunteeringOpportunities { get; set; }
        public int TotalVolunteerApplications { get; set; }
    }

    public class BeneficiaryRequestFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Status { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; }
        public bool IsDescending { get; set; }
        // Optional — filter by submitter role: "Beneficiary" or "Organization".
        public string? Role { get; set; }
    }

    public class RejectRequestDto
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class ChangeUserRoleDto
    {
        public string UserId { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }

    public class CreateOrganizationDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Microsoft.AspNetCore.Http.IFormFile? Logo { get; set; }
    }

    public class AdminStatisticsDto
    {
        public IEnumerable<DonationByMonthDto> DonationsByMonth { get; set; } = new List<DonationByMonthDto>();
        public IEnumerable<TopCampaignDto> TopCampaigns { get; set; } = new List<TopCampaignDto>();
        public int ActiveVolunteers { get; set; }
        public IEnumerable<RecentTransactionDto> RecentTransactions { get; set; } = new List<RecentTransactionDto>();
    }

    public class DonationByMonthDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class TopCampaignDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal RaisedAmount { get; set; }
    }

    public class RecentTransactionDto
    {
        public int Id { get; set; }
        public string DonorName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string CampaignTitle { get; set; } = string.Empty;
    }

    public class UserFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Role { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; }
        public bool IsDescending { get; set; }
    }

    public class CampaignFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
    }

    public class PaginatedListDto<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
