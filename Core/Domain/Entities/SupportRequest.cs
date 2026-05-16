using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class SupportRequest : BaseEntity
    {
        public string BeneficiaryId { get; set; } = string.Empty;
        public ApplicationUser Beneficiary { get; set; } = null!;

        public string RequestType { get; set; } = string.Empty; // Medical, Poverty, Emergency, Student, etc.
        // What kind of Campaign the requester (typically an Organization) wants
        // the admin to spin up once approved. Null on legacy/individual rows
        // and treated as Donation by the admin's create-from-request flow.
        public CampaignType? DesiredCampaignType { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CaseDetails { get; set; } = string.Empty;
        public decimal RequestedAmount { get; set; }
        public string UrgencyLevel { get; set; } = "Medium"; // Low, Medium, High, Emergency
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, MoreInfoRequired
        
        public string? AIAnalysisResult { get; set; }
        public bool IsVerified { get; set; } = false;
        public string? RejectionReason { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }

        public ICollection<SupportRequestDocument> Documents { get; set; } = new List<SupportRequestDocument>();
    }

    public class SupportRequestDocument : BaseEntity
    {
        public int SupportRequestId { get; set; }
        public SupportRequest SupportRequest { get; set; } = null!;

        public string FileUrl { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty; // Image, PDF, etc.
        public string DocumentType { get; set; } = string.Empty; // NationalId, MedicalReport, HouseImage, etc.
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}