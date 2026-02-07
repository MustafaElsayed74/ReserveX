using TravelPlatform.Domain.Common;
using TravelPlatform.Domain.Enums;

namespace TravelPlatform.Domain.Entities;

public class Favorite : BaseEntity
{
    public int UserId { get; set; }
    public BookingCategory Category { get; set; }
    public int ItemId { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}
