using TravelPlatform.Domain.Common;
using TravelPlatform.Domain.Enums;

namespace TravelPlatform.Domain.Entities;

public class Review : BaseEntity
{
    public int UserId { get; set; }
    public BookingCategory Category { get; set; }
    public int ItemId { get; set; }
    public int Rating { get; set; } // 1-5
    public string? Title { get; set; }
    public string? Body { get; set; }
    public string? PhotosJson { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
    public int HelpfulVotes { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}
