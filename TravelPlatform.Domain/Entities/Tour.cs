using TravelPlatform.Domain.Common;
using TravelPlatform.Domain.Enums;

namespace TravelPlatform.Domain.Entities;

public class Tour : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string FullDescription { get; set; } = string.Empty;
    public string? MainImageUrl { get; set; }
    public string Duration { get; set; } = string.Empty;       // e.g. "3 days / 2 nights"
    public string Location { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public TourDifficulty Difficulty { get; set; } = TourDifficulty.Easy;
    public string? Languages { get; set; }                      // comma-separated
    public string? HighlightsJson { get; set; }                 // JSON array
    public string? ActivitiesJson { get; set; }                 // JSON array
    public string? InclusionsJson { get; set; }                 // JSON array
    public string? ExclusionsJson { get; set; }                 // JSON array
    public string? CancellationPolicy { get; set; }
    public string? MeetingPoint { get; set; }
    public bool TransportIncluded { get; set; }
    public string? TagsJson { get; set; }                       // JSON array for search/recommendations
    public bool IsRecommended { get; set; }
    public bool IsPublished { get; set; }
    public string? ProviderInfo { get; set; }
    public decimal? AverageRating { get; set; }                 // denormalized
    public int ReviewCount { get; set; }                        // denormalized

    // Foreign keys
    public int CreatedById { get; set; }
    public int? UpdatedById { get; set; }

    // Navigation
    public User CreatedBy { get; set; } = null!;
    public User? UpdatedBy { get; set; }
    public ICollection<TourSchedule> Schedules { get; set; } = new List<TourSchedule>();
    public ICollection<TourImage> Images { get; set; } = new List<TourImage>();
    public ICollection<TourPriceTier> PriceTiers { get; set; } = new List<TourPriceTier>();
}
