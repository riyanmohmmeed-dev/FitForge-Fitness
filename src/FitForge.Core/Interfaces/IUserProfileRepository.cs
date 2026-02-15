using FitForge.Core.Entities;

namespace FitForge.Core.Interfaces;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<UserProfile> CreateOrUpdateAsync(UserProfile profile, CancellationToken ct = default);
}
