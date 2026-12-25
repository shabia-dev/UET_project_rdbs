namespace RestaurantOperations.Models;

public class OtpChallenge
{
    public int Id { get; set; }
    public int UserAccountId { get; set; }
    public string CodeHash { get; set; } = "";
    public DateTime ExpiresAtUtc { get; set; }
    public int SendCount { get; set; } = 1;
    public int FailedAttempts { get; set; }
    public bool IsUsed { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
