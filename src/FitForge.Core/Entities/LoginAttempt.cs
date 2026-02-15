namespace FitForge.Core.Entities;

public class LoginAttempt
{
    public Guid Id { get; set; }
    public string? UserId { get; set; }
    public string EmailAttempted { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? FailureReason { get; set; }
    public DateTime AttemptedAt { get; set; }
}
