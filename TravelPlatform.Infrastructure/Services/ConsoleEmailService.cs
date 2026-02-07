using Microsoft.Extensions.Logging;
using TravelPlatform.Application.Interfaces;

namespace TravelPlatform.Infrastructure.Services;

/// <summary>
/// Console-based email service for development. Replace with SendGrid/SMTP in production.
/// </summary>
public class ConsoleEmailService : IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;

    public ConsoleEmailService(ILogger<ConsoleEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendOtpAsync(string email, string otp, string purpose)
    {
        _logger.LogInformation("📧 [EMAIL] To: {Email} | OTP: {Otp} | Purpose: {Purpose}", email, otp, purpose);
        return Task.CompletedTask;
    }

    public Task SendBookingConfirmationAsync(string email, int bookingId, string details)
    {
        _logger.LogInformation("📧 [EMAIL] Booking confirmation to: {Email} | BookingId: {BookingId}", email, bookingId);
        return Task.CompletedTask;
    }

    public Task SendPasswordChangedNotificationAsync(string email)
    {
        _logger.LogInformation("📧 [EMAIL] Password changed notification to: {Email}", email);
        return Task.CompletedTask;
    }

    public Task SendAccountLinkedNotificationAsync(string email, string provider)
    {
        _logger.LogInformation("📧 [EMAIL] Account linked ({Provider}) notification to: {Email}", provider, email);
        return Task.CompletedTask;
    }
}
