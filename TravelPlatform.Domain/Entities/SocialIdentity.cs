using TravelPlatform.Domain.Common;

namespace TravelPlatform.Domain.Entities;

public class SocialIdentity : BaseEntity
{
    public int UserId { get; set; }
    public string Provider { get; set; } = string.Empty; // e.g., "google"
    public string ProviderUserId { get; set; } = string.Empty; // Google sub
    public string Email { get; set; } = string.Empty;
    public string? ProfileJson { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}
