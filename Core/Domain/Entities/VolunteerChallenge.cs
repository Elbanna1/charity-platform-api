using System;

namespace Domain.Entities
{
    public class VolunteerChallenge : BaseEntity
    {
        public string VolunteerId { get; set; } = string.Empty;
        public ApplicationUser Volunteer { get; set; } = null!;

        public int ChallengeId { get; set; }
        public Challenge Challenge { get; set; } = null!;

        public int ProgressHours { get; set; } = 0;
        public bool IsCompleted { get; set; } = false;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}