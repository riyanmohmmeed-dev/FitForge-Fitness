using FitForge.Core.Entities;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Repositories;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly AppDbContext _db;

    public UserProfileRepository(AppDbContext db) => _db = db;

    public async Task<UserProfile?> GetByUserIdAsync(string userId, CancellationToken ct = default) =>
        await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId, ct);

    public async Task<UserProfile> CreateOrUpdateAsync(UserProfile profile, CancellationToken ct = default)
    {
        var existing = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == profile.UserId, ct);
        profile.UpdatedAt = DateTime.UtcNow;
        if (existing == null)
        {
            profile.Id = Guid.NewGuid();
            profile.CreatedAt = DateTime.UtcNow;
            _db.UserProfiles.Add(profile);
        }
        else
        {
            if (profile.Age.HasValue) existing.Age = profile.Age;
            existing.HeightCm = profile.HeightCm;
            existing.WeightKg = profile.WeightKg;
            existing.GoalWeightKg = profile.GoalWeightKg;
            if (profile.FitnessGoal.HasValue) existing.FitnessGoal = profile.FitnessGoal;
            existing.DailyCalorieGoal = profile.DailyCalorieGoal;
            existing.ExperienceLevel = profile.ExperienceLevel;
            existing.SubscriptionTier = profile.SubscriptionTier;
            existing.SubscriptionExpiresAt = profile.SubscriptionExpiresAt;
            if (profile.OnboardingCompletedAt.HasValue) existing.OnboardingCompletedAt = profile.OnboardingCompletedAt;
            existing.Allergies = profile.Allergies;
            existing.HealthConditions = profile.HealthConditions;
            existing.DietaryRestrictions = profile.DietaryRestrictions;
            existing.UpdatedAt = profile.UpdatedAt;
        }
        await _db.SaveChangesAsync(ct);
        return (await GetByUserIdAsync(profile.UserId, ct))!;
    }
}
