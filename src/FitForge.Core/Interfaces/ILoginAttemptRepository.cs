using FitForge.Core.Entities;

namespace FitForge.Core.Interfaces;

public interface ILoginAttemptRepository
{
    Task LogAsync(LoginAttempt attempt, CancellationToken ct = default);
    Task<IReadOnlyList<LoginAttempt>> GetRecentFailedAsync(int count = 50, CancellationToken ct = default);
}
