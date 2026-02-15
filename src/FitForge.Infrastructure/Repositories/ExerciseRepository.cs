using FitForge.Core.Entities;
using FitForge.Core.Enums;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Repositories;

public class ExerciseRepository : IExerciseRepository
{
    private readonly AppDbContext _db;

    public ExerciseRepository(AppDbContext db) => _db = db;

    public async Task<Exercise?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Exercises.FindAsync([id], ct);

    public async Task<IReadOnlyList<Exercise>> GetByBodyPartAsync(BodyPart bodyPart, SubscriptionTier userTier, DifficultyLevel? maxDifficulty = null, IReadOnlyList<string>? equipmentFilter = null, CancellationToken ct = default)
    {
        var q = _db.Exercises.Where(e => e.BodyPart == bodyPart);
        q = userTier switch
        {
            SubscriptionTier.Elite => q,
            SubscriptionTier.Pro => q.Where(e => !e.IsEliteOnly),
            _ => q.Where(e => !e.IsProOnly && !e.IsEliteOnly)
        };
        if (maxDifficulty.HasValue)
            q = q.Where(e => e.Difficulty <= maxDifficulty.Value);
        if (equipmentFilter is { Count: > 0 })
            q = q.Where(e => e.Equipment != null && equipmentFilter.Contains(e.Equipment));
        return await q.OrderBy(e => e.Difficulty).ThenBy(e => e.SortOrder).ThenBy(e => e.Name).AsNoTracking().ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Exercise>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Exercises.OrderBy(e => e.BodyPart).ThenBy(e => e.SortOrder).AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<string>> GetDistinctEquipmentAsync(CancellationToken ct = default) =>
        await _db.Exercises.Where(e => e.Equipment != null).Select(e => e.Equipment!).Distinct().OrderBy(x => x).ToListAsync(ct);
}
