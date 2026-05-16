using System;

namespace Domain.Entities
{
    public class AppreciationMessage : BaseEntity
    {
        public string BeneficiaryId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsDelivered { get; set; } = false;
    }
}