namespace Shared.DTOs.Gamification
{
    public class BadgeResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public int RequiredXP { get; set; }
    }
}