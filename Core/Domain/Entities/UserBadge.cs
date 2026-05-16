using Domain.Entities;

public class UserBadge : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int BadgeId { get; set; }
    public Badge Badge { get; set; } = null!;

    public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
}