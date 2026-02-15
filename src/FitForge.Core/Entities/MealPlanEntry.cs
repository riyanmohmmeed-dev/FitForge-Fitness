using FitForge.Core.Enums;

namespace FitForge.Core.Entities;

public class MealPlanEntry
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int DayOfWeek { get; set; }
    public string MealType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Calories { get; set; }
    public int? ProteinG { get; set; }
    public int? CarbsG { get; set; }
    public int? FatG { get; set; }
    public SubscriptionTier RequiredTier { get; set; }
    public DateTime CreatedAt { get; set; }
}
