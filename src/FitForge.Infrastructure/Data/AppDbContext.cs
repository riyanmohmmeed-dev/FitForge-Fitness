using FitForge.Core.Entities;
using FitForge.Core.Enums;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<NutritionLog> NutritionLogs => Set<NutritionLog>();
    public DbSet<MealPlanEntry> MealPlanEntries => Set<MealPlanEntry>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<LoginAttempt> LoginAttempts => Set<LoginAttempt>();
    public DbSet<DietTemplate> DietTemplates => Set<DietTemplate>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<SubscriptionPlan>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100);
            e.Property(x => x.Description).HasMaxLength(500);
        });

        b.Entity<Exercise>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.Equipment).HasMaxLength(100);
            e.Property(x => x.SetsRepsTemplate).HasMaxLength(100);
        });

        b.Entity<Product>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.Category).HasMaxLength(50);
        });

        b.Entity<Order>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasMany(x => x.Items).WithOne(x => x.Order).HasForeignKey(x => x.OrderId);
        });

        b.Entity<OrderItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
        });

        b.Entity<UserProfile>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserId).HasMaxLength(450);
            e.Property(x => x.Allergies).HasMaxLength(500);
            e.Property(x => x.HealthConditions).HasMaxLength(500);
            e.Property(x => x.DietaryRestrictions).HasMaxLength(500);
        });

        b.Entity<NutritionLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserId).HasMaxLength(450);
            e.Property(x => x.MealType).HasMaxLength(50);
            e.Property(x => x.FoodName).HasMaxLength(200);
        });

        b.Entity<MealPlanEntry>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserId).HasMaxLength(450);
            e.Property(x => x.MealType).HasMaxLength(50);
            e.Property(x => x.Title).HasMaxLength(200);
        });

        b.Entity<CartItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserId).HasMaxLength(450);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
        });

        b.Entity<LoginAttempt>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.EmailAttempted).HasMaxLength(256);
            e.Property(x => x.FailureReason).HasMaxLength(500);
        });

        b.Entity<DietTemplate>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.MealType).HasMaxLength(50);
            e.Property(x => x.Title).HasMaxLength(200);
        });
    }
}
