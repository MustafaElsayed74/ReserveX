using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TravelPlatform.Application.DTOs.Common;
using TravelPlatform.Application.DTOs.Tours;
using TravelPlatform.Application.Interfaces;
using TravelPlatform.Domain.Entities;
using TravelPlatform.Infrastructure.Data;

namespace TravelPlatform.Infrastructure.Services;

public class TourService : ITourService
{
    private readonly AppDbContext _db;

    public TourService(AppDbContext db)
    {
        _db = db;
    }

    // ──────────── Public ────────────

    public async Task<ApiResponse<PagedResponse<TourListDto>>> GetToursAsync(TourFilterRequest filter)
    {
        var query = _db.Tours
            .AsNoTracking()
            .Where(t => t.IsPublished)
            .AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(search) ||
                t.Summary.ToLower().Contains(search) ||
                t.Location.ToLower().Contains(search));
        }

        // Filters
        if (!string.IsNullOrWhiteSpace(filter.Location))
            query = query.Where(t => t.Location.ToLower().Contains(filter.Location.ToLower()));

        if (filter.Difficulty.HasValue)
            query = query.Where(t => t.Difficulty == filter.Difficulty.Value);

        if (filter.MinRating.HasValue)
            query = query.Where(t => t.AverageRating >= filter.MinRating.Value);

        if (filter.IsRecommended.HasValue)
            query = query.Where(t => t.IsRecommended == filter.IsRecommended.Value);

        // Price filter — needs join to PriceTiers
        if (filter.MinPrice.HasValue)
            query = query.Where(t => t.PriceTiers.Any(p => p.AdultPrice >= filter.MinPrice.Value));

        if (filter.MaxPrice.HasValue)
            query = query.Where(t => t.PriceTiers.Any(p => p.AdultPrice <= filter.MaxPrice.Value));

        // Date filter — needs join to Schedules
        if (filter.DateFrom.HasValue)
            query = query.Where(t => t.Schedules.Any(s => s.StartDate >= filter.DateFrom.Value));

        if (filter.DateTo.HasValue)
            query = query.Where(t => t.Schedules.Any(s => s.StartDate <= filter.DateTo.Value));

        // Sorting
        query = filter.SortBy?.ToLower() switch
        {
            "price" => filter.SortDescending
                ? query.OrderByDescending(t => t.PriceTiers.Min(p => p.AdultPrice))
                : query.OrderBy(t => t.PriceTiers.Min(p => p.AdultPrice)),
            "rating" => filter.SortDescending
                ? query.OrderByDescending(t => t.AverageRating ?? 0)
                : query.OrderBy(t => t.AverageRating ?? 0),
            "title" => filter.SortDescending
                ? query.OrderByDescending(t => t.Title)
                : query.OrderBy(t => t.Title),
            _ => query.OrderByDescending(t => t.CreatedAt) // newest first
        };

        var total = await query.CountAsync();

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(t => new TourListDto(
                t.Id,
                t.Title,
                t.Slug,
                t.Summary,
                t.MainImageUrl,
                t.Duration,
                t.Location,
                t.Difficulty,
                t.IsRecommended,
                t.AverageRating,
                t.ReviewCount,
                t.PriceTiers.Any() ? t.PriceTiers.Min(p => p.AdultPrice) : null
            ))
            .ToListAsync();

        var paged = new PagedResponse<TourListDto>(items, total, filter.PageSize, filter.Page);
        return ApiResponses.Ok(paged);
    }

    public async Task<ApiResponse<TourDetailDto>> GetTourBySlugAsync(string slug)
    {
        var tour = await GetTourDetailQuery()
            .FirstOrDefaultAsync(t => t.Slug == slug && t.IsPublished);

        if (tour == null)
            return ApiResponses.Fail<TourDetailDto>("TOUR_NOT_FOUND", "Tour not found.");

        return ApiResponses.Ok(MapToDetailDto(tour));
    }

    public async Task<ApiResponse<TourDetailDto>> GetTourByIdAsync(int id)
    {
        var tour = await GetTourDetailQuery()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tour == null)
            return ApiResponses.Fail<TourDetailDto>("TOUR_NOT_FOUND", "Tour not found.");

        return ApiResponses.Ok(MapToDetailDto(tour));
    }

    public async Task<ApiResponse<List<TourListDto>>> GetRecommendedToursAsync(int count = 6)
    {
        var tours = await _db.Tours
            .AsNoTracking()
            .Where(t => t.IsPublished && t.IsRecommended)
            .OrderByDescending(t => t.AverageRating ?? 0)
            .ThenByDescending(t => t.ReviewCount)
            .Take(count)
            .Select(t => new TourListDto(
                t.Id, t.Title, t.Slug, t.Summary, t.MainImageUrl,
                t.Duration, t.Location, t.Difficulty, t.IsRecommended,
                t.AverageRating, t.ReviewCount,
                t.PriceTiers.Any() ? t.PriceTiers.Min(p => p.AdultPrice) : null
            ))
            .ToListAsync();

        return ApiResponses.Ok(tours);
    }

    public async Task<ApiResponse<List<TourListDto>>> GetSimilarToursAsync(int tourId, int count = 4)
    {
        var tour = await _db.Tours.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tourId);

        if (tour == null)
            return ApiResponses.Fail<List<TourListDto>>("TOUR_NOT_FOUND", "Tour not found.");

        // Similar: same location or similar tags
        var tours = await _db.Tours
            .AsNoTracking()
            .Where(t => t.IsPublished && t.Id != tourId &&
                        (t.Location == tour.Location ||
                         (t.TagsJson != null && tour.TagsJson != null)))
            .OrderByDescending(t => t.AverageRating ?? 0)
            .Take(count)
            .Select(t => new TourListDto(
                t.Id, t.Title, t.Slug, t.Summary, t.MainImageUrl,
                t.Duration, t.Location, t.Difficulty, t.IsRecommended,
                t.AverageRating, t.ReviewCount,
                t.PriceTiers.Any() ? t.PriceTiers.Min(p => p.AdultPrice) : null
            ))
            .ToListAsync();

        return ApiResponses.Ok(tours);
    }

    public async Task<ApiResponse<AvailabilityResponse>> CheckAvailabilityAsync(int tourId, CheckAvailabilityRequest request)
    {
        var schedule = await _db.TourSchedules
            .Include(s => s.PriceTier)
            .FirstOrDefaultAsync(s => s.Id == request.ScheduleId && s.TourId == tourId);

        if (schedule == null)
            return ApiResponses.Fail<AvailabilityResponse>("SCHEDULE_NOT_FOUND", "Schedule not found.");

        var totalPax = request.Adults + request.Children + request.Infants;
        var available = schedule.AvailableSlots >= totalPax;

        var totalPrice =
            (request.Adults * schedule.PriceTier.AdultPrice) +
            (request.Children * schedule.PriceTier.ChildPrice) +
            (request.Infants * schedule.PriceTier.InfantPrice);

        var tierDto = new TourPriceTierDto(
            schedule.PriceTier.Id,
            schedule.PriceTier.Name,
            schedule.PriceTier.AdultPrice,
            schedule.PriceTier.ChildPrice,
            schedule.PriceTier.InfantPrice,
            schedule.PriceTier.Currency);

        var response = new AvailabilityResponse(available, schedule.AvailableSlots, tierDto, totalPrice, schedule.PriceTier.Currency);
        return ApiResponses.Ok(response);
    }

    // ──────────── Admin ────────────

    public async Task<ApiResponse<TourDetailDto>> CreateTourAsync(CreateTourRequest request, int adminUserId)
    {
        var tour = new Tour
        {
            Title = request.Title,
            Slug = GenerateSlug(request.Title),
            Summary = request.Summary,
            FullDescription = request.FullDescription,
            MainImageUrl = request.MainImageUrl,
            Duration = request.Duration,
            Location = request.Location,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Difficulty = request.Difficulty,
            Languages = request.Languages,
            HighlightsJson = SerializeList(request.Highlights),
            ActivitiesJson = SerializeList(request.Activities),
            InclusionsJson = SerializeList(request.Inclusions),
            ExclusionsJson = SerializeList(request.Exclusions),
            CancellationPolicy = request.CancellationPolicy,
            MeetingPoint = request.MeetingPoint,
            TransportIncluded = request.TransportIncluded,
            TagsJson = SerializeList(request.Tags),
            IsRecommended = request.IsRecommended,
            IsPublished = request.IsPublished,
            ProviderInfo = request.ProviderInfo,
            CreatedById = adminUserId
        };

        // Ensure slug uniqueness
        var slugBase = tour.Slug;
        var counter = 1;
        while (await _db.Tours.AnyAsync(t => t.Slug == tour.Slug))
        {
            tour.Slug = $"{slugBase}-{counter++}";
        }

        _db.Tours.Add(tour);
        await _db.SaveChangesAsync();

        // Add price tiers
        if (request.PriceTiers?.Any() == true)
        {
            foreach (var pt in request.PriceTiers)
            {
                tour.PriceTiers.Add(new TourPriceTier
                {
                    TourId = tour.Id,
                    Name = pt.Name,
                    AdultPrice = pt.AdultPrice,
                    ChildPrice = pt.ChildPrice,
                    InfantPrice = pt.InfantPrice,
                    Currency = pt.Currency
                });
            }
            await _db.SaveChangesAsync();
        }

        // Add schedules (PriceTierId references the newly-created price tiers by index)
        if (request.Schedules?.Any() == true)
        {
            var priceTierIds = tour.PriceTiers.Select(p => p.Id).ToList();
            foreach (var s in request.Schedules)
            {
                var priceTierId = s.PriceTierId >= 0 && s.PriceTierId < priceTierIds.Count
                    ? priceTierIds[s.PriceTierId]
                    : priceTierIds.FirstOrDefault();

                tour.Schedules.Add(new TourSchedule
                {
                    TourId = tour.Id,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    Capacity = s.Capacity,
                    AvailableSlots = s.Capacity,
                    PriceTierId = priceTierId
                });
            }
            await _db.SaveChangesAsync();
        }

        // Add images
        if (request.Images?.Any() == true)
        {
            foreach (var img in request.Images)
            {
                tour.Images.Add(new TourImage
                {
                    TourId = tour.Id,
                    Url = img.Url,
                    Caption = img.Caption,
                    SortOrder = img.SortOrder
                });
            }
            await _db.SaveChangesAsync();
        }

        // Reload full tour
        var created = await GetTourDetailQuery().FirstAsync(t => t.Id == tour.Id);
        return ApiResponses.Ok(MapToDetailDto(created));
    }

    public async Task<ApiResponse<TourDetailDto>> UpdateTourAsync(int id, UpdateTourRequest request, int adminUserId)
    {
        var tour = await _db.Tours
            .Include(t => t.PriceTiers)
            .Include(t => t.Schedules)
            .Include(t => t.Images)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tour == null)
            return ApiResponses.Fail<TourDetailDto>("TOUR_NOT_FOUND", "Tour not found.");

        tour.Title = request.Title;
        tour.Summary = request.Summary;
        tour.FullDescription = request.FullDescription;
        tour.MainImageUrl = request.MainImageUrl;
        tour.Duration = request.Duration;
        tour.Location = request.Location;
        tour.Latitude = request.Latitude;
        tour.Longitude = request.Longitude;
        tour.Difficulty = request.Difficulty;
        tour.Languages = request.Languages;
        tour.HighlightsJson = SerializeList(request.Highlights);
        tour.ActivitiesJson = SerializeList(request.Activities);
        tour.InclusionsJson = SerializeList(request.Inclusions);
        tour.ExclusionsJson = SerializeList(request.Exclusions);
        tour.CancellationPolicy = request.CancellationPolicy;
        tour.MeetingPoint = request.MeetingPoint;
        tour.TransportIncluded = request.TransportIncluded;
        tour.TagsJson = SerializeList(request.Tags);
        tour.IsRecommended = request.IsRecommended;
        tour.IsPublished = request.IsPublished;
        tour.ProviderInfo = request.ProviderInfo;
        tour.UpdatedById = adminUserId;

        // Replace price tiers
        if (request.PriceTiers != null)
        {
            _db.TourPriceTiers.RemoveRange(tour.PriceTiers);
            _db.TourSchedules.RemoveRange(tour.Schedules); // schedules depend on tiers
            await _db.SaveChangesAsync();

            foreach (var pt in request.PriceTiers)
            {
                tour.PriceTiers.Add(new TourPriceTier
                {
                    TourId = tour.Id,
                    Name = pt.Name,
                    AdultPrice = pt.AdultPrice,
                    ChildPrice = pt.ChildPrice,
                    InfantPrice = pt.InfantPrice,
                    Currency = pt.Currency
                });
            }
            await _db.SaveChangesAsync();

            // Re-add schedules
            if (request.Schedules?.Any() == true)
            {
                var priceTierIds = tour.PriceTiers.Select(p => p.Id).ToList();
                foreach (var s in request.Schedules)
                {
                    var priceTierId = s.PriceTierId >= 0 && s.PriceTierId < priceTierIds.Count
                        ? priceTierIds[s.PriceTierId]
                        : priceTierIds.FirstOrDefault();

                    tour.Schedules.Add(new TourSchedule
                    {
                        TourId = tour.Id,
                        StartDate = s.StartDate,
                        EndDate = s.EndDate,
                        Capacity = s.Capacity,
                        AvailableSlots = s.Capacity,
                        PriceTierId = priceTierId
                    });
                }
            }
        }

        // Replace images
        if (request.Images != null)
        {
            _db.TourImages.RemoveRange(tour.Images);
            foreach (var img in request.Images)
            {
                tour.Images.Add(new TourImage
                {
                    TourId = tour.Id,
                    Url = img.Url,
                    Caption = img.Caption,
                    SortOrder = img.SortOrder
                });
            }
        }

        await _db.SaveChangesAsync();

        var updated = await GetTourDetailQuery().FirstAsync(t => t.Id == id);
        return ApiResponses.Ok(MapToDetailDto(updated));
    }

    public async Task<ApiResponse> DeleteTourAsync(int id)
    {
        var tour = await _db.Tours.FindAsync(id);
        if (tour == null)
            return ApiResponses.Fail("TOUR_NOT_FOUND", "Tour not found.");

        _db.Tours.Remove(tour);
        await _db.SaveChangesAsync();
        return ApiResponses.Ok();
    }

    public async Task<ApiResponse> TogglePublishAsync(int id)
    {
        var tour = await _db.Tours.FindAsync(id);
        if (tour == null)
            return ApiResponses.Fail("TOUR_NOT_FOUND", "Tour not found.");

        tour.IsPublished = !tour.IsPublished;
        await _db.SaveChangesAsync();
        return ApiResponses.Ok();
    }

    // ──────────── Helpers ────────────

    private IQueryable<Tour> GetTourDetailQuery()
    {
        return _db.Tours
            .AsNoTracking()
            .Include(t => t.PriceTiers)
            .Include(t => t.Schedules).ThenInclude(s => s.PriceTier)
            .Include(t => t.Images.OrderBy(i => i.SortOrder));
    }

    private static TourDetailDto MapToDetailDto(Tour t) => new(
        t.Id, t.Title, t.Slug, t.Summary, t.FullDescription,
        t.MainImageUrl, t.Duration, t.Location, t.Latitude, t.Longitude,
        t.Difficulty, t.Languages,
        DeserializeList(t.HighlightsJson),
        DeserializeList(t.ActivitiesJson),
        DeserializeList(t.InclusionsJson),
        DeserializeList(t.ExclusionsJson),
        t.CancellationPolicy, t.MeetingPoint, t.TransportIncluded,
        DeserializeList(t.TagsJson),
        t.IsRecommended, t.ProviderInfo,
        t.AverageRating, t.ReviewCount, t.CreatedAt,
        t.Schedules.Select(s => new TourScheduleDto(
            s.Id, s.StartDate, s.EndDate, s.Capacity, s.AvailableSlots,
            s.PriceTierId, s.PriceTier.Name)).ToList(),
        t.Images.Select(i => new TourImageDto(i.Id, i.Url, i.Caption, i.SortOrder)).ToList(),
        t.PriceTiers.Select(p => new TourPriceTierDto(
            p.Id, p.Name, p.AdultPrice, p.ChildPrice, p.InfantPrice, p.Currency)).ToList()
    );

    private static string GenerateSlug(string title)
    {
        var slug = title.ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", "-");
        slug = Regex.Replace(slug, @"-+", "-");
        return slug.Trim('-');
    }

    private static string? SerializeList(List<string>? list)
        => list == null || list.Count == 0 ? null : JsonSerializer.Serialize(list);

    private static List<string> DeserializeList(string? json)
        => string.IsNullOrWhiteSpace(json) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
}
