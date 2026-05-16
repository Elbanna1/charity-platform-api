using System.Collections.Generic;

namespace Domain.Entities
{
    public class Challenge : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int RequiredHours { get; set; }
        public int RewardPoints { get; set; }

        public ICollection<VolunteerChallenge> VolunteerChallenges { get; set; } = new List<VolunteerChallenge>();
    }
}