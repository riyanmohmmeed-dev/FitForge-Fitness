using FitForge.Core.Entities;

namespace FitForge.Core.Interfaces;

public interface ISubscriptionPlanRepository
{
    Task<IReadOnlyList<SubscriptionPlan>> GetActivePlansAsync(CancellationToken ct = default);
    Task<SubscriptionPlan?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
