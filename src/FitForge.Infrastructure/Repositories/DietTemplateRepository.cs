using FitForge.Core.Entities;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Repositories;

public class DietTemplateRepository : IDietTemplateRepository
{
    private readonly AppDbContext _db;

    public DietTemplateRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<DietTemplate>> GetByCalorieGoalAsync(int calorieGoal, CancellationToken ct = default) =>
        await _db.DietTemplates
            .Where(t => calorieGoal >= t.CalorieRangeMin && calorieGoal <= t.CalorieRangeMax)
            .OrderBy(t => t.DayOfWeek)
            .ThenBy(t => t.MealType)
            .ThenBy(t => t.SortOrder)
            .AsNoTracking()
            .ToListAsync(ct);
}
