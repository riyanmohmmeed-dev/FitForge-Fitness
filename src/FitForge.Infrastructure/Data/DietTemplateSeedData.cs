using FitForge.Core.Entities;

namespace FitForge.Infrastructure.Data;

/// <summary>Diet templates by calorie range (1500–2500 kcal) for download/use in app.</summary>
public static class DietTemplateSeedData
{
    public static List<DietTemplate> GetAll()
    {
        var list = new List<DietTemplate>();
        int so = 0;

        // 1500–1800 kcal (weight loss)
        for (int day = 0; day < 7; day++)
        {
            Add(list, ref so, 1500, 1800, day, "Breakfast", "Oats with banana & almonds", "~350 kcal, 12g protein", 350, 12, 50, 10);
            Add(list, ref so, 1500, 1800, day, "Lunch", "Grilled chicken salad with quinoa", "~400 kcal, 35g protein", 400, 35, 35, 12);
            Add(list, ref so, 1500, 1800, day, "Dinner", "Baked fish with veggies & brown rice", "~380 kcal, 30g protein", 380, 30, 40, 8);
            Add(list, ref so, 1500, 1800, day, "Snack", "Greek yogurt & berries", "~150 kcal, 15g protein", 150, 15, 18, 2);
        }

        // 1800–2100 kcal (maintain)
        for (int day = 0; day < 7; day++)
        {
            Add(list, ref so, 1801, 2100, day, "Breakfast", "Eggs, whole-grain toast, avocado", "~450 kcal, 22g protein", 450, 22, 42, 22);
            Add(list, ref so, 1801, 2100, day, "Lunch", "Turkey wrap with hummus & greens", "~500 kcal, 38g protein", 500, 38, 45, 18);
            Add(list, ref so, 1801, 2100, day, "Dinner", "Lean beef stir-fry with rice", "~520 kcal, 40g protein", 520, 40, 55, 14);
            Add(list, ref so, 1801, 2100, day, "Snack", "Protein shake or nuts & fruit", "~200 kcal, 15g protein", 200, 15, 22, 8);
        }

        // 2100–2500 kcal (muscle gain)
        for (int day = 0; day < 7; day++)
        {
            Add(list, ref so, 2101, 2500, day, "Breakfast", "Oats, eggs, peanut butter, milk", "~550 kcal, 32g protein", 550, 32, 55, 22);
            Add(list, ref so, 2101, 2500, day, "Lunch", "Chicken breast, sweet potato, broccoli", "~600 kcal, 50g protein", 600, 50, 60, 15);
            Add(list, ref so, 2101, 2500, day, "Dinner", "Salmon, rice, green beans", "~580 kcal, 45g protein", 580, 45, 55, 18);
            Add(list, ref so, 2101, 2500, day, "Snack 1", "Cottage cheese & banana", "~220 kcal, 25g protein", 220, 25, 28, 2);
            Add(list, ref so, 2101, 2500, day, "Snack 2", "Whole-grain sandwich with tuna", "~280 kcal, 28g protein", 280, 28, 32, 6);
        }

        return list;
    }

    static void Add(List<DietTemplate> list, ref int so, int min, int max, int day, string mealType, string title, string? desc, int cal, int? protein, int? carbs, int? fat)
    {
        list.Add(new DietTemplate
        {
            Id = Guid.NewGuid(),
            CalorieRangeMin = min,
            CalorieRangeMax = max,
            DayOfWeek = day,
            MealType = mealType,
            Title = title,
            Description = desc,
            Calories = cal,
            ProteinG = protein,
            CarbsG = carbs,
            FatG = fat,
            SortOrder = so++
        });
    }
}
