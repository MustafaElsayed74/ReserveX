namespace TravelPlatform.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(int userId, string email, string role);
    string GenerateRefreshToken();
    int? ValidateAccessToken(string token);
}
