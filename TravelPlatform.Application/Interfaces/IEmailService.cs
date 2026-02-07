namespace TravelPlatform.Application.Interfaces;

public interface IEmailService
{
    Task SendOtpAsync(string email, string otp, string purpose);
    Task SendBookingConfirmationAsync(string email, int bookingId, string details);
    Task SendPasswordChangedNotificationAsync(string email);
    Task SendAccountLinkedNotificationAsync(string email, string provider);
}
