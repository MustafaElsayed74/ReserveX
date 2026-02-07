using TravelPlatform.Domain.Common;

namespace TravelPlatform.Domain.Entities;

public class TourPriceTier : BaseEntity
{
    public int TourId { get; set; }
    public string Name { get; set; } = string.Empty;       // e.g. "Standard", "Premium"
    public decimal AdultPrice { get; set; }
    public decimal ChildPrice { get; set; }
    public decimal InfantPrice { get; set; }
    public string Currency { get; set; } = "USD";

    // Navigation
    public Tour Tour { get; set; } = null!;
    public ICollection<TourSchedule> Schedules { get; set; } = new List<TourSchedule>();
}
