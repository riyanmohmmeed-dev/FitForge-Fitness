using FitForge.Core.Entities;
using FitForge.Core.Enums;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitForge.Web.Controllers;

[Authorize]
public class OnboardingController : Controller
{
    private readonly IUserProfileRepository _profiles;
    private readonly UserManager<ApplicationUser> _userManager;

    public OnboardingController(IUserProfileRepository profiles, UserManager<ApplicationUser> userManager)
    {
        _profiles = profiles;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");
        var profile = await _profiles.GetByUserIdAsync(userId, ct);
        if (profile?.OnboardingCompletedAt != null)
            return RedirectToAction("Index", "Dashboard");
        ViewBag.Profile = profile;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        int? age,
        double? heightCm,
        double? weightKg,
        double? goalWeightKg,
        FitnessGoal? fitnessGoal,
        ExperienceLevel experienceLevel,
        int? dailyCalorieGoal,
        string? allergies,
        string? healthConditions,
        string? dietaryRestrictions,
        CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");
        var profile = await _profiles.GetByUserIdAsync(userId, ct) ?? new UserProfile { UserId = userId, CreatedAt = DateTime.UtcNow };
        profile.Age = age;
        profile.HeightCm = heightCm;
        profile.WeightKg = weightKg;
        profile.GoalWeightKg = goalWeightKg;
        profile.FitnessGoal = fitnessGoal;
        profile.ExperienceLevel = experienceLevel;
        profile.DailyCalorieGoal = dailyCalorieGoal ?? 2000;
        profile.Allergies = string.IsNullOrWhiteSpace(allergies) ? null : allergies;
        profile.HealthConditions = string.IsNullOrWhiteSpace(healthConditions) ? null : healthConditions;
        profile.DietaryRestrictions = string.IsNullOrWhiteSpace(dietaryRestrictions) ? null : dietaryRestrictions;
        profile.OnboardingCompletedAt = DateTime.UtcNow;
        profile.UpdatedAt = DateTime.UtcNow;
        await _profiles.CreateOrUpdateAsync(profile, ct);
        return RedirectToAction("Index", "Dashboard");
    }
}
