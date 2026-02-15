using FitForge.Core.Entities;

namespace FitForge.Core.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetActiveAsync(CancellationToken ct = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
