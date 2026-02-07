using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TravelPlatform.Application.DTOs.Auth;
using TravelPlatform.Application.DTOs.Common;
using TravelPlatform.Application.Interfaces;
using TravelPlatform.Application.Settings;
using TravelPlatform.Domain.Entities;
using TravelPlatform.Domain.Enums;
using TravelPlatform.Infrastructure.Data;

namespace TravelPlatform.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly OtpSettings _otpSettings;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        AppDbContext db,
        ITokenService tokenService,
        IEmailService emailService,
        IOptions<OtpSettings> otpSettings,
        IOptions<JwtSettings> jwtSettings)
    {
        _db = db;
        _tokenService = tokenService;
        _emailService = emailService;
        _otpSettings = otpSettings.Value;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Email == request.Email))
            return ApiResponses.Fail<AuthResponse>("EMAIL_EXISTS", "An account with this email already exists.");

        var user = new User
        {
            Name = request.Name,
            Email = request.Email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Status = UserStatus.Unverified
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Generate and send OTP
        var otp = GenerateOtp();
        _db.OtpCodes.Add(new OtpCode
        {
            UserId = user.Id,
            Code = otp,
            Purpose = OtpPurpose.EmailVerification,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_otpSettings.ExpirationMinutes)
        });
        await _db.SaveChangesAsync();
        await _emailService.SendOtpAsync(user.Email, otp, "Email Verification");

        // Generate tokens
        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, user.Role.ToString());
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _db.SaveChangesAsync();

        return ApiResponses.Ok(new AuthResponse(accessToken, refreshToken, MapToDto(user)));
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant());

        if (user is null || user.PasswordHash is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return ApiResponses.Fail<AuthResponse>("INVALID_CREDENTIALS", "Invalid email or password.");

        if (user.Status == UserStatus.Deactivated)
            return ApiResponses.Fail<AuthResponse>("ACCOUNT_DEACTIVATED", "This account has been deactivated.");

        if (user.Status == UserStatus.Deleted)
            return ApiResponses.Fail<AuthResponse>("ACCOUNT_DELETED", "This account has been deleted.");

        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, user.Role.ToString());
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _db.SaveChangesAsync();

        return ApiResponses.Ok(new AuthResponse(accessToken, refreshToken, MapToDto(user)));
    }

    public async Task<ApiResponse> VerifyOtpAsync(VerifyOtpRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant());
        if (user is null)
            return ApiResponses.Fail("USER_NOT_FOUND", "No account found with this email.");

        var otpRecord = await _db.OtpCodes
            .Where(o => o.UserId == user.Id
                     && o.Code == request.Otp
                     && o.Purpose == OtpPurpose.EmailVerification
                     && !o.IsUsed
                     && o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otpRecord is null)
            return ApiResponses.Fail("INVALID_OTP", "Invalid or expired OTP.");

        otpRecord.IsUsed = true;
        user.IsEmailVerified = true;
        user.Status = UserStatus.Active;
        await _db.SaveChangesAsync();

        return ApiResponses.Ok();
    }

    public async Task<ApiResponse> ResendOtpAsync(ResendOtpRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant());
        if (user is null)
            return ApiResponses.Fail("USER_NOT_FOUND", "No account found with this email.");

        // Rate limiting: max N OTPs per hour
        var recentCount = await _db.OtpCodes
            .CountAsync(o => o.UserId == user.Id
                          && o.Purpose == OtpPurpose.EmailVerification
                          && o.CreatedAt > DateTime.UtcNow.AddHours(-1));

        if (recentCount >= _otpSettings.MaxResendPerHour)
            return ApiResponses.Fail("RATE_LIMIT", "Too many OTP requests. Please try again later.");

        var otp = GenerateOtp();
        _db.OtpCodes.Add(new OtpCode
        {
            UserId = user.Id,
            Code = otp,
            Purpose = OtpPurpose.EmailVerification,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_otpSettings.ExpirationMinutes)
        });
        await _db.SaveChangesAsync();
        await _emailService.SendOtpAsync(user.Email, otp, "Email Verification");

        return ApiResponses.Ok();
    }

    public async Task<ApiResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant());
        if (user is null)
            return ApiResponses.Ok(); // Don't reveal whether email exists

        var otp = GenerateOtp();
        _db.OtpCodes.Add(new OtpCode
        {
            UserId = user.Id,
            Code = otp,
            Purpose = OtpPurpose.PasswordReset,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_otpSettings.ExpirationMinutes)
        });
        await _db.SaveChangesAsync();
        await _emailService.SendOtpAsync(user.Email, otp, "Password Reset");

        return ApiResponses.Ok();
    }

    public async Task<ApiResponse> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant());
        if (user is null)
            return ApiResponses.Fail("USER_NOT_FOUND", "No account found with this email.");

        var otpRecord = await _db.OtpCodes
            .Where(o => o.UserId == user.Id
                     && o.Code == request.Otp
                     && o.Purpose == OtpPurpose.PasswordReset
                     && !o.IsUsed
                     && o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otpRecord is null)
            return ApiResponses.Fail("INVALID_OTP", "Invalid or expired OTP.");

        otpRecord.IsUsed = true;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        // Invalidate all refresh tokens on password reset
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _db.SaveChangesAsync();

        await _emailService.SendPasswordChangedNotificationAsync(user.Email);

        return ApiResponses.Ok();
    }

    public async Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.RefreshToken == request.RefreshToken &&
            u.RefreshTokenExpiryTime > DateTime.UtcNow);

        if (user is null)
            return ApiResponses.Fail<AuthResponse>("INVALID_TOKEN", "Invalid or expired refresh token.");

        var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, user.Role.ToString());
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _db.SaveChangesAsync();

        return ApiResponses.Ok(new AuthResponse(accessToken, refreshToken, MapToDto(user)));
    }

    public async Task<ApiResponse<AuthResponse>> GoogleExchangeAsync(GoogleExchangeRequest request)
    {
        // TODO: Exchange code with Google OAuth and get user profile
        // For now, this is a placeholder. In production, use Google.Apis.Auth to verify the token.
        // Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync(idToken)

        return ApiResponses.Fail<AuthResponse>("NOT_IMPLEMENTED", "Google OAuth exchange not yet implemented. Add Google.Apis.Auth package and configure.");
    }

    public async Task<ApiResponse> GoogleLinkAsync(int userId, GoogleExchangeRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null)
            return ApiResponses.Fail("USER_NOT_FOUND", "User not found.");

        var existingLink = await _db.SocialIdentities.AnyAsync(s => s.UserId == userId && s.Provider == "google");
        if (existingLink)
            return ApiResponses.Fail("ALREADY_LINKED", "Google account is already linked.");

        // TODO: Verify Google code and get profile, then link
        return ApiResponses.Fail("NOT_IMPLEMENTED", "Google OAuth linking not yet implemented.");
    }

    public async Task<ApiResponse> GoogleUnlinkAsync(int userId)
    {
        var user = await _db.Users
            .Include(u => u.SocialIdentities)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null)
            return ApiResponses.Fail("USER_NOT_FOUND", "User not found.");

        var googleLink = user.SocialIdentities.FirstOrDefault(s => s.Provider == "google");
        if (googleLink is null)
            return ApiResponses.Fail("NOT_LINKED", "No Google account linked.");

        // Check if this is the only login method
        if (user.PasswordHash is null && user.SocialIdentities.Count <= 1)
            return ApiResponses.Fail("LAST_LOGIN_METHOD", "Cannot unlink the only login method. Please set a password first.");

        _db.SocialIdentities.Remove(googleLink);
        await _db.SaveChangesAsync();

        return ApiResponses.Ok();
    }

    public async Task<ApiResponse<IEnumerable<LinkedProviderDto>>> GetLinkedProvidersAsync(int userId)
    {
        var providers = await _db.SocialIdentities
            .Where(s => s.UserId == userId)
            .Select(s => new LinkedProviderDto(s.Provider, s.Email, s.CreatedAt))
            .ToListAsync();

        return ApiResponses.Ok<IEnumerable<LinkedProviderDto>>(providers);
    }

    // --- Helpers ---

    private string GenerateOtp()
    {
        var bytes = new byte[4];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        var number = Math.Abs(BitConverter.ToInt32(bytes, 0)) % 1_000_000;
        return number.ToString($"D{_otpSettings.Length}");
    }

    private static UserDto MapToDto(User user, bool isNewUser = false) => new(
        user.Id,
        user.Name,
        user.Email,
        user.Phone,
        user.Location,
        user.ProfilePictureUrl,
        user.IsEmailVerified,
        user.Role.ToString(),
        isNewUser
    );
}
