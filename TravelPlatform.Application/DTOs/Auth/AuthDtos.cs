namespace TravelPlatform.Application.DTOs.Auth;

public record RegisterRequest(
    string Name,
    string Email,
    string Password,
    string PasswordConfirmation
);

public record VerifyOtpRequest(
    string Email,
    string Otp
);

public record LoginRequest(
    string Email,
    string Password
);

public record ResendOtpRequest(
    string Email
);

public record ForgotPasswordRequest(
    string Email
);

public record ResetPasswordRequest(
    string Email,
    string Otp,
    string NewPassword,
    string PasswordConfirmation
);

public record RefreshTokenRequest(
    string RefreshToken
);

public record GoogleExchangeRequest(
    string Code,
    string RedirectUri,
    string? CodeVerifier
);

public record AuthResponse(
    string Token,
    string RefreshToken,
    UserDto User
);

public record UserDto(
    int Id,
    string Name,
    string Email,
    string? Phone,
    string? Location,
    string? ProfilePictureUrl,
    bool IsEmailVerified,
    string Role,
    bool IsNewUser = false
);

public record UpdateProfileRequest(
    string? Name,
    string? Phone,
    string? Location
);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string PasswordConfirmation
);

public record LinkedProviderDto(
    string Provider,
    string Email,
    DateTime LinkedAt
);
