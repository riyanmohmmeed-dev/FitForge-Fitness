using FitForge.Core.Enums;

namespace FitForge.Core.Interfaces;

public class AiWorkoutRecommendation
{
    public string Summary { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public string Tips { get; set; } = string.Empty;
}

public class AiDietRecommendation
{
    public string Summary { get; set; } = string.Empty;
    public string DailyPlan { get; set; } = string.Empty;
    public string Tips { get; set; } = string.Empty;
}

public interface IFitForgeAiService
{
    Task<AiWorkoutRecommendation> GetPersonalizedWorkoutAsync(BodyPart bodyPart, string? userGoal, string? fitnessLevel, CancellationToken ct = default);
    Task<AiDietRecommendation> GetPersonalizedDietAsync(double? heightCm, double? weightKg, int? calorieGoal, string? dietaryPreference, string? allergiesAndHealth = null, CancellationToken ct = default);
    Task<string> GetBmiAdviceAsync(double bmi, CancellationToken ct = default);
}
