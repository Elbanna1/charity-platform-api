using Domain.Entities;
using Shared.DTOs.Gamification;
using System;
using System.Collections.Generic;

namespace Shared.DTOs.Admin
{
    public class AdminAnalyticsDto
    {
        public decimal TotalRevenue { get; set; }
        public int GrowthPercentage { get; set; }
        public IEnumerable<DailyDonationDto> DailyDonations { get; set; } = new List<DailyDonationDto>();
        public IEnumerable<CategoryStatDto> CampaignCategories { get; set; } = new List<CategoryStatDto>();
    }

    public class DailyDonationDto
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }

    public class CategoryStatDto
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class AdminDonationDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string DonorName { get; set; } = string.Empty;
        public string CampaignTitle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }

    public class AuditLogDto
    {
        public string Action { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string IpAddress { get; set; } = string.Empty;
    }

    public class SystemSettingDto
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
    }

    public class ThemeSettingDto
    {
        public string PrimaryColor { get; set; } = string.Empty;
        public string SecondaryColor { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public bool IsRamadanMode { get; set; }
    }

    public class AILogDto
    {
        public string Prompt { get; set; } = string.Empty;
        public string Response { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Model { get; set; } = string.Empty;
    }

    public class BadgeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public int RequiredXP { get; set; }
    }
}
