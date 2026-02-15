namespace FitForge.Core.Entities;

public class NutritionLog
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string MealType { get; set; } = "Meal";
    public string? FoodName { get; set; }
    public int Calories { get; set; }
    public int? ProteinG { get; set; }
    public int? CarbsG { get; set; }
    public int? FatG { get; set; }
    public string? Notes { get; set; }
    public DateTime LoggedAt { get; set; }
}
