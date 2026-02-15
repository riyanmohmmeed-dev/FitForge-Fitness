using FitForge.Core.Entities;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Repositories;

public class NutritionRepository : INutritionRepository
{
    private readonly AppDbContext _db;

    public NutritionRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<NutritionLog>> GetByUserAndDateAsync(string userId, DateTime date, CancellationToken ct = default)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        return await _db.NutritionLogs
            .Where(n => n.UserId == userId && n.Date >= start && n.Date < end)
            .OrderBy(n => n.MealType).ThenBy(n => n.LoggedAt)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<NutritionLog> AddAsync(NutritionLog log, CancellationToken ct = default)
    {
        log.Id = Guid.NewGuid();
        log.LoggedAt = DateTime.UtcNow;
        _db.NutritionLogs.Add(log);
        await _db.SaveChangesAsync(ct);
        return log;
    }

    public async Task<IReadOnlyList<NutritionLog>> GetByUserAndDateRangeAsync(string userId, DateTime from, DateTime to, CancellationToken ct = default) =>
        await _db.NutritionLogs
            .Where(n => n.UserId == userId && n.Date >= from && n.Date < to)
            .OrderBy(n => n.Date).ThenBy(n => n.MealType)
            .AsNoTracking()
            .ToListAsync(ct);
}
