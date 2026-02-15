using FitForge.Core.Entities;
using FitForge.Core.Enums;

namespace FitForge.Core.Interfaces;

public interface IExerciseRepository
{
    Task<Exercise?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Exercise>> GetByBodyPartAsync(BodyPart bodyPart, SubscriptionTier userTier, DifficultyLevel? maxDifficulty = null, IReadOnlyList<string>? equipmentFilter = null, CancellationToken ct = default);
    Task<IReadOnlyList<Exercise>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetDistinctEquipmentAsync(CancellationToken ct = default);
}
