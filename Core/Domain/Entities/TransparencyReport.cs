using System;

namespace Domain.Entities
{
    public class TransparencyReport : BaseEntity
    {

        public string Title { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public decimal TotalSpent { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}