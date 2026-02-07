using TravelPlatform.Domain.Common;

namespace TravelPlatform.Domain.Entities;

public class Category : BaseEntity
{
    public string Key { get; set; } = string.Empty; // tours, flights, cars, hotels
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}
