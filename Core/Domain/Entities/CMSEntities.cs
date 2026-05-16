using System;

namespace Domain.Entities
{
    public class CMSPage : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty; // e.g., "about-us", "faq"
        public string Content { get; set; } = string.Empty; // Rich text / HTML
        public bool IsActive { get; set; } = true;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    public class Slider : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? CallToActionUrl { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? ExpiryDate { get; set; }
    }

    public class Banner : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Type { get; set; } = "Promotional"; // Promotional, Announcement, Emergency
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public string Position { get; set; } = "Top"; // Top, Bottom, Sidebar
    }

    public class Advertisement : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "Popup"; // Popup, Sidebar, Inline
        public string? ImageUrl { get; set; }
        public string? TargetUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class SystemSetting : BaseEntity
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Group { get; set; } = "General"; // Payment, AI, Security, General
        public string Description { get; set; } = string.Empty;
    }

    public class ThemeSetting : BaseEntity
    {
        public string PrimaryColor { get; set; } = "#007bff";
        public string SecondaryColor { get; set; } = "#6c757d";
        public string LogoUrl { get; set; } = string.Empty;
        public string FaviconUrl { get; set; } = string.Empty;
        public bool IsRamadanMode { get; set; } = false;
        public string? CustomCss { get; set; }
    }

    public class AuditLog : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // e.g., "Deleted Campaign", "Updated Settings"
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string IpAddress { get; set; } = string.Empty;
    }
}
