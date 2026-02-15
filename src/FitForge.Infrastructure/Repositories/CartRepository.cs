using FitForge.Core.Entities;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;

    public CartRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CartItem>> GetByUserIdAsync(string userId, CancellationToken ct = default) =>
        await _db.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.AddedAt)
            .AsNoTracking()
            .ToListAsync(ct);

    public async Task<CartItem?> GetByUserAndProductAsync(string userId, Guid productId, CancellationToken ct = default) =>
        await _db.CartItems.Include(c => c.Product).FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId, ct);

    public async Task<CartItem> AddOrUpdateAsync(CartItem item, CancellationToken ct = default)
    {
        var existing = await _db.CartItems.FirstOrDefaultAsync(c => c.UserId == item.UserId && c.ProductId == item.ProductId, ct);
        if (existing != null)
        {
            existing.Quantity += item.Quantity;
            await _db.SaveChangesAsync(ct);
            return existing;
        }
        item.Id = Guid.NewGuid();
        item.AddedAt = DateTime.UtcNow;
        _db.CartItems.Add(item);
        await _db.SaveChangesAsync(ct);
        return item;
    }

    public async Task RemoveAsync(Guid cartItemId, CancellationToken ct = default)
    {
        var item = await _db.CartItems.FindAsync([cartItemId], ct);
        if (item != null) { _db.CartItems.Remove(item); await _db.SaveChangesAsync(ct); }
    }

    public async Task ClearForUserAsync(string userId, CancellationToken ct = default)
    {
        var items = await _db.CartItems.Where(c => c.UserId == userId).ToListAsync(ct);
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync(ct);
    }
}
