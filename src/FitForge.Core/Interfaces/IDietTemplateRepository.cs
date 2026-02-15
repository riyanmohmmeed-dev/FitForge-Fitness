using FitForge.Core.Entities;

namespace FitForge.Core.Interfaces;

public interface IDietTemplateRepository
{
    Task<IReadOnlyList<DietTemplate>> GetByCalorieGoalAsync(int calorieGoal, CancellationToken ct = default);
}
