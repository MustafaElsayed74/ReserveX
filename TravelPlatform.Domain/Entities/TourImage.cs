using TravelPlatform.Domain.Common;

namespace TravelPlatform.Domain.Entities;

public class TourImage : BaseEntity
{
    public int TourId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int SortOrder { get; set; }

    // Navigation
    public Tour Tour { get; set; } = null!;
}
