using TravelPlatform.Application.DTOs.Auth;
using TravelPlatform.Application.DTOs.Common;

namespace TravelPlatform.Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<UserDto>> GetProfileAsync(int userId);
    Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileRequest request);
    Task<ApiResponse> ChangePasswordAsync(int userId, ChangePasswordRequest request);
    Task<ApiResponse> DeactivateAccountAsync(int userId);
    Task<ApiResponse> DeleteAccountAsync(int userId);
}
