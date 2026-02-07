using TravelPlatform.Application.DTOs.Common;
using TravelPlatform.Application.DTOs.Tours;

namespace TravelPlatform.Application.Interfaces;

public interface ITourService
{
    // Public
    Task<ApiResponse<PagedResponse<TourListDto>>> GetToursAsync(TourFilterRequest filter);
    Task<ApiResponse<TourDetailDto>> GetTourBySlugAsync(string slug);
    Task<ApiResponse<TourDetailDto>> GetTourByIdAsync(int id);
    Task<ApiResponse<List<TourListDto>>> GetRecommendedToursAsync(int count = 6);
    Task<ApiResponse<List<TourListDto>>> GetSimilarToursAsync(int tourId, int count = 4);
    Task<ApiResponse<AvailabilityResponse>> CheckAvailabilityAsync(int tourId, CheckAvailabilityRequest request);

    // Admin
    Task<ApiResponse<TourDetailDto>> CreateTourAsync(CreateTourRequest request, int adminUserId);
    Task<ApiResponse<TourDetailDto>> UpdateTourAsync(int id, UpdateTourRequest request, int adminUserId);
    Task<ApiResponse> DeleteTourAsync(int id);
    Task<ApiResponse> TogglePublishAsync(int id);
}
