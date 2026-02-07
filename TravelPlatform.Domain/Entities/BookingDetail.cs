using TravelPlatform.Domain.Common;

namespace TravelPlatform.Domain.Entities;

public class BookingDetail : BaseEntity
{
    public int BookingId { get; set; }
    public string MetaJson { get; set; } = "{}"; // pax, seat, room, extras

    // Navigation
    public Booking Booking { get; set; } = null!;
}
