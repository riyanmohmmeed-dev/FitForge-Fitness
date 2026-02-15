using FitForge.Core.Enums;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitForge.Web.Controllers;

public class WorkoutsController : Controller
{
    private readonly IExerciseRepository _exercises;
    private readonly IUserProfileRepository _profiles;
    private readonly IFitForgeAiService _ai;
    private readonly UserManager<ApplicationUser> _userManager;

    public WorkoutsController(IExerciseRepository exercises, IUserProfileRepository profiles, IFitForgeAiService ai, UserManager<ApplicationUser> userManager)
    {
        _exercises = exercises;
        _profiles = profiles;
        _ai = ai;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(BodyPart? bodyPart, List<string>? equipment, CancellationToken ct)
    {
        var userId = User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;
        var tier = SubscriptionTier.Free;
        if (!string.IsNullOrEmpty(userId))
        {
            var profile = await _profiles.GetByUserIdAsync(userId, ct);
            tier = profile?.SubscriptionTier ?? SubscriptionTier.Free;
        }

        var equipmentList = await _exercises.GetDistinctEquipmentAsync(ct);
        var equipmentFilter = equipment?.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

        ViewBag.Tier = tier;
        ViewBag.BodyPart = bodyPart;
        ViewBag.BodyParts = Enum.GetValues<BodyPart>();
        ViewBag.EquipmentList = equipmentList;
        ViewBag.SelectedEquipment = equipmentFilter ?? new List<string>();

        if (bodyPart.HasValue)
        {
            var profile = userId != null ? await _profiles.GetByUserIdAsync(userId, ct) : null;
            var maxLevel = profile != null ? (DifficultyLevel?)profile.ExperienceLevel : null;
            ViewBag.Exercises = await _exercises.GetByBodyPartAsync(bodyPart.Value, tier, maxLevel, equipmentFilter, ct);
            var levelStr = profile?.ExperienceLevel.ToString().ToLowerInvariant() ?? "intermediate";
            ViewBag.AiRecommendation = await _ai.GetPersonalizedWorkoutAsync(bodyPart.Value, null, levelStr, ct);
        }
        else
            ViewBag.Exercises = new List<FitForge.Core.Entities.Exercise>();

        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetAiPlan(BodyPart bodyPart, string? goal, string? level, CancellationToken ct)
    {
        var rec = await _ai.GetPersonalizedWorkoutAsync(bodyPart, goal, level, ct);
        return Json(rec);
    }
}
