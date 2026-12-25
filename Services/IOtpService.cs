using RestaurantOperations.Models;

namespace RestaurantOperations.Services;

public interface IOtpService
{
    Task<OtpChallenge> CreateOrResendAsync(UserAccount user);
    Task<(bool Success, string Message)> VerifyAsync(int userId, string code);
}
