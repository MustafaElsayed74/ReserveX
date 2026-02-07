using TravelPlatform.Domain.Common;
using TravelPlatform.Domain.Enums;

namespace TravelPlatform.Domain.Entities;

public class AuditLog : BaseEntity
{
    public int? UserId { get; set; }
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public int? EntityId { get; set; }
    public string? OldValues { get; set; } // JSON
    public string? NewValues { get; set; } // JSON
    public string? Reason { get; set; }
    public string? IpAddress { get; set; }

    // Navigation
    public User? User { get; set; }
}
