using TravelPlatform.Domain.Enums;

namespace TravelPlatform.Application.DTOs.Tours;

// ──── List / Card ────

public record TourListDto(
    int Id,
    string Title,
    string Slug,
    string Summary,
    string? MainImageUrl,
    string Duration,
    string Location,
    TourDifficulty Difficulty,
    bool IsRecommended,
    decimal? AverageRating,
    int ReviewCount,
    decimal? StartingPrice           // cheapest adult price across tiers
);

// ──── Detail ────

public record TourDetailDto(
    int Id,
    string Title,
    string Slug,
    string Summary,
    string FullDescription,
    string? MainImageUrl,
    string Duration,
    string Location,
    decimal? Latitude,
    decimal? Longitude,
    TourDifficulty Difficulty,
    string? Languages,
    List<string> Highlights,
    List<string> Activities,
    List<string> Inclusions,
    List<string> Exclusions,
    string? CancellationPolicy,
    string? MeetingPoint,
    bool TransportIncluded,
    List<string> Tags,
    bool IsRecommended,
    string? ProviderInfo,
    decimal? AverageRating,
    int ReviewCount,
    DateTime CreatedAt,
    List<TourScheduleDto> Schedules,
    List<TourImageDto> Images,
    List<TourPriceTierDto> PriceTiers
);

public record TourScheduleDto(
    int Id,
    DateTime StartDate,
    DateTime? EndDate,
    int Capacity,
    int AvailableSlots,
    int PriceTierId,
    string PriceTierName
);

public record TourPriceTierDto(
    int Id,
    string Name,
    decimal AdultPrice,
    decimal ChildPrice,
    decimal InfantPrice,
    string Currency
);

public record TourImageDto(
    int Id,
    string Url,
    string? Caption,
    int SortOrder
);

// ──── Filter / Search ────

public class TourFilterRequest
{
    public string? Search { get; set; }
    public string? Location { get; set; }
    public TourDifficulty? Difficulty { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MinRating { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public bool? IsRecommended { get; set; }
    public string? SortBy { get; set; }         // price, rating, newest, title
    public bool SortDescending { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

// ──── Check Availability ────

public record CheckAvailabilityRequest(
    int ScheduleId,
    int Adults,
    int Children,
    int Infants
);

public record AvailabilityResponse(
    bool Available,
    int AvailableSlots,
    TourPriceTierDto PriceTier,
    decimal TotalPrice,
    string Currency
);

// ──── Admin Create / Update ────

public record CreateTourRequest
{
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string FullDescription { get; init; } = string.Empty;
    public string? MainImageUrl { get; init; }
    public string Duration { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public TourDifficulty Difficulty { get; init; }
    public string? Languages { get; init; }
    public List<string>? Highlights { get; init; }
    public List<string>? Activities { get; init; }
    public List<string>? Inclusions { get; init; }
    public List<string>? Exclusions { get; init; }
    public string? CancellationPolicy { get; init; }
    public string? MeetingPoint { get; init; }
    public bool TransportIncluded { get; init; }
    public List<string>? Tags { get; init; }
    public bool IsRecommended { get; init; }
    public bool IsPublished { get; init; } = true;
    public string? ProviderInfo { get; init; }
    public List<CreateTourPriceTierRequest>? PriceTiers { get; init; }
    public List<CreateTourScheduleRequest>? Schedules { get; init; }
    public List<CreateTourImageRequest>? Images { get; init; }
}

public record UpdateTourRequest : CreateTourRequest;

public record CreateTourPriceTierRequest(
    string Name,
    decimal AdultPrice,
    decimal ChildPrice,
    decimal InfantPrice,
    string Currency = "USD"
);

public record CreateTourScheduleRequest(
    DateTime StartDate,
    DateTime? EndDate,
    int Capacity,
    int PriceTierId         // resolved after price tiers created (0-based index for new tours)
);

public record CreateTourImageRequest(
    string Url,
    string? Caption,
    int SortOrder
);
