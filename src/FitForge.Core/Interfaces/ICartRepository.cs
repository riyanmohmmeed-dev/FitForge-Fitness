using FitForge.Core.Entities;

namespace FitForge.Core.Interfaces;

public interface ICartRepository
{
    Task<IReadOnlyList<CartItem>> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<CartItem?> GetByUserAndProductAsync(string userId, Guid productId, CancellationToken ct = default);
    Task<CartItem> AddOrUpdateAsync(CartItem item, CancellationToken ct = default);
    Task RemoveAsync(Guid cartItemId, CancellationToken ct = default);
    Task ClearForUserAsync(string userId, CancellationToken ct = default);
}
