using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string? NationalId { get; set; }
        public string Status { get; set; } = "Active"; // Active, Pending, Blocked
        public string? ProfilePictureUrl { get; set; }
        // OTP & Token properties for Auth
        public string? OtpCode { get; set; }
        public DateTime? OtpExpiryTime { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CurrentXP { get; set; } = 0;
        public int TotalXP { get; set; } = 0;
        public int Level { get; set; } = 1;
        
        // Donation Streaks
        public int DonationStreakCount { get; set; } = 0;
        public DateTime? LastDonationDate { get; set; }
        
        // Volunteering Streaks
        public int VolunteeringStreakCount { get; set; } = 0;
        public DateTime? LastVolunteeringDate { get; set; }

        public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
        public ICollection<CommunityPost> Posts { get; set; } = new List<CommunityPost>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();

        // Google Auth
        public string? GoogleId { get; set; }
        public string? GoogleEmail { get; set; }
        public string? GooglePicture { get; set; }
        public string? AuthProvider { get; set; } // "Local", "Google"
    }
}

