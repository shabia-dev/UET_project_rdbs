using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RestaurantOperations.Data;
using RestaurantOperations.Models;

namespace RestaurantOperations.Services;

public class OtpService(
    AppDbContext db,
    IEmailService email,
    IConfiguration configuration) : IOtpService
{
    private const int MaximumSends = 3;
    private const int MaximumFailedAttempts = 3;

    public async Task<OtpChallenge> CreateOrResendAsync(UserAccount user)
    {
        var challenge = await db.OtpChallenges
            .Where(x => x.UserAccountId == user.Id && !x.IsUsed && x.ExpiresAtUtc > DateTime.UtcNow)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (challenge == null)
        {
            challenge = new OtpChallenge
            {
                UserAccountId = user.Id,
                SendCount = 0,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(5)
            };
            db.OtpChallenges.Add(challenge);
        }

        if (challenge.SendCount >= MaximumSends)
            throw new InvalidOperationException("You have reached the maximum of three OTP sends. Please wait for the code to expire or contact an administrator.");

        var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        challenge.CodeHash = Hash(code);
        challenge.SendCount++;
        challenge.FailedAttempts = 0;
        challenge.ExpiresAtUtc = DateTime.UtcNow.AddMinutes(5);
        challenge.CreatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        await email.SendAsync(
        configuration["EmailSettings:OtpRecipient"] ?? user.Email, "Your restaurant system verification code",
            $"Your one-time verification code is {code}. It expires in five minutes. Do not share this code.");
        return challenge;
    }

    public async Task<(bool Success, string Message)> VerifyAsync(int userId, string code)
    {
        var challenge = await db.OtpChallenges
            .Where(x => x.UserAccountId == userId && !x.IsUsed)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (challenge == null || challenge.ExpiresAtUtc < DateTime.UtcNow)
            return (false, "Your code has expired. Please sign in again.");

        if (challenge.FailedAttempts >= MaximumFailedAttempts)
            return (false, "You have used all three verification attempts. Please sign in again.");

        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(challenge.CodeHash),
                Encoding.UTF8.GetBytes(Hash(code.Trim()))))
        {
            challenge.FailedAttempts++;
            await db.SaveChangesAsync();
            var remaining = MaximumFailedAttempts - challenge.FailedAttempts;
            return (false, remaining > 0
                ? $"Incorrect code. You have {remaining} attempt(s) remaining."
                : "Incorrect code. You have used all three verification attempts. Please sign in again.");
        }

        challenge.IsUsed = true;
        await db.SaveChangesAsync();
        return (true, "Verified.");
    }

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
