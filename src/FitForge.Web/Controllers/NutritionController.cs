using FitForge.Core.Entities;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitForge.Web.Controllers;

[Authorize]
public class NutritionController : Controller
{
    private readonly IUserProfileRepository _profiles;
    private readonly INutritionRepository _nutrition;
    private readonly IDietTemplateRepository _dietTemplates;
    private readonly IFitForgeAiService _ai;
    private readonly UserManager<ApplicationUser> _userManager;

    public NutritionController(IUserProfileRepository profiles, INutritionRepository nutrition, IDietTemplateRepository dietTemplates, IFitForgeAiService ai, UserManager<ApplicationUser> userManager)
    {
        _profiles = profiles;
        _nutrition = nutrition;
        _dietTemplates = dietTemplates;
        _ai = ai;
        _userManager = userManager;
    }

    private string UserId => _userManager.GetUserId(User) ?? "";

    public async Task<IActionResult> Index(DateTime? date, CancellationToken ct)
    {
        var d = date?.Date ?? DateTime.UtcNow.Date;
        var logs = await _nutrition.GetByUserAndDateAsync(UserId, d, ct);
        var profile = await _profiles.GetByUserIdAsync(UserId, ct);
        var goal = profile?.DailyCalorieGoal ?? 2000;
        ViewBag.Date = d;
        ViewBag.Logs = logs;
        ViewBag.CalorieTotal = logs.Sum(x => x.Calories);
        ViewBag.CalorieGoal = goal;
        return View();
    }

    public async Task<IActionResult> Bmi(CancellationToken ct)
    {
        var profile = await _profiles.GetByUserIdAsync(UserId, ct);
        ViewBag.Profile = profile;
        ViewBag.Bmi = (double?)null;
        if (profile?.HeightCm > 0 && profile.WeightKg > 0)
        {
            var bmi = profile.WeightKg.Value / Math.Pow(profile.HeightCm.Value / 100, 2);
            ViewBag.Bmi = Math.Round(bmi, 1);
            ViewBag.BmiAdvice = await _ai.GetBmiAdviceAsync(bmi, ct);
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(double? heightCm, double? weightKg, double? goalWeightKg, int? dailyCalorieGoal, CancellationToken ct)
    {
        var profile = await _profiles.GetByUserIdAsync(UserId, ct) ?? new UserProfile { UserId = UserId, SubscriptionTier = Core.Enums.SubscriptionTier.Free, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        profile.HeightCm = heightCm;
        profile.WeightKg = weightKg;
        profile.GoalWeightKg = goalWeightKg;
        profile.DailyCalorieGoal = dailyCalorieGoal;
        await _profiles.CreateOrUpdateAsync(profile, ct);
        TempData["Message"] = "Profile updated.";
        return RedirectToAction(nameof(Bmi));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogFood(DateTime date, string mealType, string? foodName, int calories, int? proteinG, int? carbsG, int? fatG, CancellationToken ct)
    {
        await _nutrition.AddAsync(new NutritionLog
        {
            UserId = UserId,
            Date = date,
            MealType = mealType,
            FoodName = foodName,
            Calories = calories,
            ProteinG = proteinG,
            CarbsG = carbsG,
            FatG = fatG
        }, ct);
        TempData["Message"] = "Food logged.";
        return RedirectToAction(nameof(Index), new { date = date.ToString("yyyy-MM-dd") });
    }

    public async Task<IActionResult> Diet(CancellationToken ct)
    {
        var profile = await _profiles.GetByUserIdAsync(UserId, ct);
        ViewBag.Profile = profile;
        ViewBag.Tier = profile?.SubscriptionTier ?? Core.Enums.SubscriptionTier.Free;
        var calorieGoal = profile?.DailyCalorieGoal ?? 2000;
        ViewBag.DietTemplates = await _dietTemplates.GetByCalorieGoalAsync(calorieGoal, ct);
        if (profile != null && (profile.SubscriptionTier >= Core.Enums.SubscriptionTier.Pro))
        {
            var healthInfo = string.Join(". ", new[] { profile.Allergies != null ? "Allergies: " + profile.Allergies : null, profile.HealthConditions != null ? "Conditions: " + profile.HealthConditions : null, profile.DietaryRestrictions != null ? "Restrictions: " + profile.DietaryRestrictions : null }.Where(s => !string.IsNullOrWhiteSpace(s)));
            ViewBag.AiDiet = await _ai.GetPersonalizedDietAsync(profile.HeightCm, profile.WeightKg, profile.DailyCalorieGoal, null, healthInfo.Length > 0 ? healthInfo : null, ct);
        }
        else
            ViewBag.AiDiet = (Core.Interfaces.AiDietRecommendation?)null;
        return View();
    }
}
