namespace FitForge.Core.Entities;

/// <summary>Global meal template for diet plans (by calorie range).</summary>
public class DietTemplate
{
    public Guid Id { get; set; }
    public int CalorieRangeMin { get; set; }
    public int CalorieRangeMax { get; set; }
    public int DayOfWeek { get; set; }
    public string MealType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Calories { get; set; }
    public int? ProteinG { get; set; }
    public int? CarbsG { get; set; }
    public int? FatG { get; set; }
    public int SortOrder { get; set; }
}
