using TravelPlatform.Application.DTOs.Auth;
using TravelPlatform.Application.DTOs.Common;

namespace TravelPlatform.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);
    Task<ApiResponse> VerifyOtpAsync(VerifyOtpRequest request);
    Task<ApiResponse> ResendOtpAsync(ResendOtpRequest request);
    Task<ApiResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<ApiResponse> ResetPasswordAsync(ResetPasswordRequest request);
    Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);
    Task<ApiResponse<AuthResponse>> GoogleExchangeAsync(GoogleExchangeRequest request);
    Task<ApiResponse> GoogleLinkAsync(int userId, GoogleExchangeRequest request);
    Task<ApiResponse> GoogleUnlinkAsync(int userId);
    Task<ApiResponse<IEnumerable<LinkedProviderDto>>> GetLinkedProvidersAsync(int userId);
}
