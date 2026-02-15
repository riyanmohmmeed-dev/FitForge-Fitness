using FitForge.Core.Entities;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Repositories;

public class LoginAttemptRepository : ILoginAttemptRepository
{
    private readonly AppDbContext _db;

    public LoginAttemptRepository(AppDbContext db) => _db = db;

    public async Task LogAsync(LoginAttempt attempt, CancellationToken ct = default)
    {
        attempt.Id = Guid.NewGuid();
        attempt.AttemptedAt = DateTime.UtcNow;
        _db.LoginAttempts.Add(attempt);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<LoginAttempt>> GetRecentFailedAsync(int count = 50, CancellationToken ct = default) =>
        await _db.LoginAttempts
            .Where(x => !x.Success)
            .OrderByDescending(x => x.AttemptedAt)
            .Take(count)
            .AsNoTracking()
            .ToListAsync(ct);
}
