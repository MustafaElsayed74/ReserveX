using TravelPlatform.Domain.Common;
using TravelPlatform.Domain.Enums;

namespace TravelPlatform.Domain.Entities;

public class Booking : BaseEntity
{
    public int UserId { get; set; }
    public BookingCategory Category { get; set; }
    public int ItemId { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "USD";
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public string? CustomerNotes { get; set; }
    public string? CancellationReason { get; set; }
    public string? CouponCode { get; set; }
    public decimal DiscountAmount { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public BookingDetail? BookingDetail { get; set; }
    public ICollection<Payment> Payments { get; set; } = [];
}
