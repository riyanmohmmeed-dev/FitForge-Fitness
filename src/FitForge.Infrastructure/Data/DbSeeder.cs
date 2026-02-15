using FitForge.Core.Entities;
using FitForge.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (!await db.SubscriptionPlans.AnyAsync(ct))
        {
        var free = new SubscriptionPlan
        {
            Id = Guid.NewGuid(),
            Name = "Free",
            Tier = SubscriptionTier.Free,
            MonthlyPrice = 0,
            YearlyPrice = 0,
            Description = "Get started with basic features.",
            FeaturesJson = "[\"BMI calculator\",\"Basic workouts (3/day)\",\"7-day calorie log\",\"Community support\"]",
            SortOrder = 0
        };
        var pro = new SubscriptionPlan
        {
            Id = Guid.NewGuid(),
            Name = "Pro",
            Tier = SubscriptionTier.Pro,
            MonthlyPrice = 499m,
            YearlyPrice = 4990m,
            Description = "Unlock full workouts and nutrition.",
            FeaturesJson = "[\"Unlimited workouts\",\"Full calorie history\",\"7-day meal plan\",\"No ads\",\"Export data\"]",
            SortOrder = 1
        };
        var elite = new SubscriptionPlan
        {
            Id = Guid.NewGuid(),
            Name = "Elite",
            Tier = SubscriptionTier.Elite,
            MonthlyPrice = 999m,
            YearlyPrice = 9990m,
            Description = "Everything + AI coach and priority support.",
            FeaturesJson = "[\"Everything in Pro\",\"AI workout & diet plans\",\"Custom meal plans\",\"Priority support\",\"Exclusive merch\"]",
            SortOrder = 2
        };
        db.SubscriptionPlans.AddRange(free, pro, elite);
        }

        if (!await db.Exercises.AnyAsync(ct))
        {
            var exercises = ExerciseSeedData.GetAll();
            db.Exercises.AddRange(exercises);
        }

        if (!await db.Products.AnyAsync(ct))
        {
        var products = new[]
        {
            new Product { Id = Guid.NewGuid(), Name = "FitForge Logo Tee", Description = "Premium cotton tee", Price = 999m, Category = "Apparel", StockQuantity = 100, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Training Hoodie", Description = "Warm hoodie for recovery", Price = 1999m, Category = "Apparel", StockQuantity = 50, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Protein Powder", Description = "24g protein per scoop", Price = 1499m, Category = "Supplements", StockQuantity = 80, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Resistance Bands Set", Description = "5 bands, multiple levels", Price = 899m, Category = "Equipment", StockQuantity = 60, CreatedAt = DateTime.UtcNow }
        };
        db.Products.AddRange(products);
        }

        if (!await db.DietTemplates.AnyAsync(ct))
        {
            var dietTemplates = DietTemplateSeedData.GetAll();
            db.DietTemplates.AddRange(dietTemplates);
        }

        await db.SaveChangesAsync(ct);
    }
}
