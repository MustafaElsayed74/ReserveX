using TravelPlatform.Domain.Common;

namespace TravelPlatform.Domain.Entities;

public class TourSchedule : BaseEntity
{
    public int TourId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Capacity { get; set; }
    public int AvailableSlots { get; set; }
    public int PriceTierId { get; set; }

    // Navigation
    public Tour Tour { get; set; } = null!;
    public TourPriceTier PriceTier { get; set; } = null!;
}
