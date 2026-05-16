namespace Shared.DTOs.Gamification
{
    public class LeaderboardDto
    {
        public string FullName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public int Points { get; set; }
        public int Level { get; set; }
        public int Rank { get; set; }
    }
}