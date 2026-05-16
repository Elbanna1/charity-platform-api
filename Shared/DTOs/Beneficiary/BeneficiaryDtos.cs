using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Shared.DTOs.Beneficiary
{
    public class ApplySupportDto
    {
        public string RequestType { get; set; } = string.Empty;
        // Optional — Organization submissions choose Donation or Volunteer
        // here so the admin's create-from-request spawns the right campaign type.
        public Domain.Entities.CampaignType? DesiredCampaignType { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        // Nullable so an empty/missing value isn't rejected by the implicit
        // RequiredAttribute that <Nullable>enable</Nullable> adds to non-nullable strings.
        public string? CaseDetails { get; set; }
        public decimal RequestedAmount { get; set; }
        // Same reasoning — backend defaults to "Medium" when missing.
        public string? UrgencyLevel { get; set; }

        // تم التعديل هنا: ملف واحد ونوع واحد
        public IFormFile? Document { get; set; }
        public string? DocumentType { get; set; }
    }

    public class SupportRequestResponseDto
    {
        public int Id { get; set; }
        public string BeneficiaryId { get; set; } = string.Empty;
        public string BeneficiaryName { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public Domain.Entities.CampaignType? DesiredCampaignType { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CaseDetails { get; set; } = string.Empty;
        public decimal RequestedAmount { get; set; }
        public string UrgencyLevel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? AIAnalysisResult { get; set; }
        public bool IsVerified { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public List<SupportRequestDocumentDto> Documents { get; set; } = new();
    }

    public class SupportRequestDocumentDto
    {
        public int Id { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }

    public class UpdateSupportRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CaseDetails { get; set; } = string.Empty;
        public decimal RequestedAmount { get; set; }
    }

    public class BeneficiaryDashboardDto
    {
        public int TotalRequests { get; set; }
        public int PendingRequestsCount { get; set; }
        public int UnderReviewRequestsCount { get; set; }
        public int ApprovedRequestsCount { get; set; }
        public int RejectedRequestsCount { get; set; }
        public string LatestRequestStatus { get; set; } = string.Empty;
        public decimal TotalReceivedDonations { get; set; }
        public List<SupportRequestResponseDto> RecentRequests { get; set; } = new();
    }

    public class BeneficiaryProfileDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? NationalId { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool IsVerified { get; set; }
    }
}