namespace Shared.DTOs.Gamification
{
    // Returned by GET /api/Gamification/my-badges — one row per badge in the
    // catalogue, with whether the current user has unlocked it yet.
    public class BadgeWithStatusDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        // Icon name (Material Symbols) — frontend renders this directly.
        public string IconUrl { get; set; } = string.Empty;
        // Donation threshold (EGP). Kept as RequiredXP on the entity for back-compat.
        public int RequiredAmount { get; set; }
        public bool IsUnlocked { get; set; }
    }
}
