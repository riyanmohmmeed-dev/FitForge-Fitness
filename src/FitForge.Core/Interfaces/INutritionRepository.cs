using FitForge.Core.Entities;

namespace FitForge.Core.Interfaces;

public interface INutritionRepository
{
    Task<IReadOnlyList<NutritionLog>> GetByUserAndDateAsync(string userId, DateTime date, CancellationToken ct = default);
    Task<NutritionLog> AddAsync(NutritionLog log, CancellationToken ct = default);
    Task<IReadOnlyList<NutritionLog>> GetByUserAndDateRangeAsync(string userId, DateTime from, DateTime to, CancellationToken ct = default);
}
