using FitForge.Core.Entities;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Repositories;

public class SubscriptionPlanRepository : ISubscriptionPlanRepository
{
    private readonly AppDbContext _db;

    public SubscriptionPlanRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<SubscriptionPlan>> GetActivePlansAsync(CancellationToken ct = default) =>
        await _db.SubscriptionPlans.Where(p => p.IsActive).OrderBy(p => p.SortOrder).AsNoTracking().ToListAsync(ct);

    public async Task<SubscriptionPlan?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.SubscriptionPlans.FindAsync([id], ct);
}
