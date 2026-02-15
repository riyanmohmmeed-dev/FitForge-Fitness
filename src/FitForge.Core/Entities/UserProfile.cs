using FitForge.Core.Enums;

namespace FitForge.Core.Entities;

public class UserProfile
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int? Age { get; set; }
    public double? HeightCm { get; set; }
    public double? WeightKg { get; set; }
    public double? GoalWeightKg { get; set; }
    public FitnessGoal? FitnessGoal { get; set; }
    public int? DailyCalorieGoal { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; } = ExperienceLevel.Beginner;
    public SubscriptionTier SubscriptionTier { get; set; }
    public DateTime? SubscriptionExpiresAt { get; set; }
    public DateTime? OnboardingCompletedAt { get; set; }
    /// <summary>Food allergies, e.g. "Nuts, Shellfish"</summary>
    public string? Allergies { get; set; }
    /// <summary>Health conditions affecting diet, e.g. "Diabetes, Hypertension"</summary>
    public string? HealthConditions { get; set; }
    /// <summary>Other dietary restrictions, e.g. "Vegetarian, Low sodium"</summary>
    public string? DietaryRestrictions { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
