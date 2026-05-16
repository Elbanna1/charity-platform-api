using System.Collections.Generic;

namespace Shared.DTOs.Gamification
{
    public class UserStatsDto
    {
        public int TotalXP { get; set; }
        public int CurrentXP { get; set; }
        public int Level { get; set; }
        public int GlobalRank { get; set; }
        public int DonationStreak { get; set; }
        public int VolunteeringStreak { get; set; }
        public decimal TotalDonated { get; set; }
        public int TotalVolunteeringHours { get; set; }
        public int BadgeCount { get; set; }
        public List<string> BadgeIcons { get; set; } = new();
        public List<string> BadgeNames { get; set; } = new();
    }
}