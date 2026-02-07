using Microsoft.EntityFrameworkCore;
using TravelPlatform.Application.DTOs.Auth;
using TravelPlatform.Application.DTOs.Common;
using TravelPlatform.Application.Interfaces;
using TravelPlatform.Domain.Enums;
using TravelPlatform.Infrastructure.Data;

namespace TravelPlatform.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IEmailService _emailService;

    public UserService(AppDbContext db, IEmailService emailService)
    {
        _db = db;
        _emailService = emailService;
    }

    public async Task<ApiResponse<UserDto>> GetProfileAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null)
            return ApiResponses.Fail<UserDto>("USER_NOT_FOUND", "User not found.");

        return ApiResponses.Ok(MapToDto(user));
    }

    public async Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null)
            return ApiResponses.Fail<UserDto>("USER_NOT_FOUND", "User not found.");

        if (request.Name is not null) user.Name = request.Name;
        if (request.Phone is not null) user.Phone = request.Phone;
        if (request.Location is not null) user.Location = request.Location;

        await _db.SaveChangesAsync();
        return ApiResponses.Ok(MapToDto(user));
    }

    public async Task<ApiResponse> ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null)
            return ApiResponses.Fail("USER_NOT_FOUND", "User not found.");

        if (user.PasswordHash is null || !BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            return ApiResponses.Fail("WRONG_PASSWORD", "Current password is incorrect.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.RefreshToken = null; // Invalidate sessions
        user.RefreshTokenExpiryTime = null;
        await _db.SaveChangesAsync();

        await _emailService.SendPasswordChangedNotificationAsync(user.Email);
        return ApiResponses.Ok();
    }

    public async Task<ApiResponse> DeactivateAccountAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null)
            return ApiResponses.Fail("USER_NOT_FOUND", "User not found.");

        user.Status = UserStatus.Deactivated;
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _db.SaveChangesAsync();

        return ApiResponses.Ok();
    }

    public async Task<ApiResponse> DeleteAccountAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null)
            return ApiResponses.Fail("USER_NOT_FOUND", "User not found.");

        // Soft delete per GDPR
        user.Status = UserStatus.Deleted;
        user.Email = $"deleted_{user.Id}@deleted.local";
        user.Name = "Deleted User";
        user.Phone = null;
        user.Location = null;
        user.ProfilePictureUrl = null;
        user.PasswordHash = null;
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _db.SaveChangesAsync();

        return ApiResponses.Ok();
    }

    private static UserDto MapToDto(Domain.Entities.User user) => new(
        user.Id,
        user.Name,
        user.Email,
        user.Phone,
        user.Location,
        user.ProfilePictureUrl,
        user.IsEmailVerified,
        user.Role.ToString()
    );
}
