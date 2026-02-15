using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitForge.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IUserProfileRepository _profiles;
    private readonly INutritionRepository _nutrition;
    private readonly IExerciseRepository _exercises;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(IUserProfileRepository profiles, INutritionRepository nutrition, IExerciseRepository exercises, UserManager<ApplicationUser> userManager)
    {
        _profiles = profiles;
        _nutrition = nutrition;
        _exercises = exercises;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User) ?? "";
        var profile = await _profiles.GetByUserIdAsync(userId, ct);
        if (profile?.OnboardingCompletedAt == null)
            return RedirectToAction("Index", "Onboarding");
        var today = DateTime.UtcNow.Date;
        var todayLogs = await _nutrition.GetByUserAndDateAsync(userId, today, ct);
        var calorieTotal = todayLogs.Sum(x => x.Calories);
        var calorieGoal = profile?.DailyCalorieGoal ?? 2000;

        ViewBag.Profile = profile;
        ViewBag.CalorieTotal = calorieTotal;
        ViewBag.CalorieGoal = calorieGoal;
        ViewBag.Bmi = profile?.HeightCm > 0 && profile?.WeightKg > 0
            ? Math.Round(profile.WeightKg.Value / Math.Pow(profile.HeightCm.Value / 100, 2), 1)
            : (double?)null;
        return View();
    }
}
