using FitForge.Core.Entities;
using FitForge.Core.Enums;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitForge.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IUserProfileRepository _profiles;
    private readonly ILoginAttemptRepository _loginAttempts;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IUserProfileRepository profiles,
        ILoginAttemptRepository loginAttempts)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _profiles = profiles;
        _loginAttempts = loginAttempts;
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string email, string password, string? displayName, string? returnUrl, CancellationToken ct)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError("", "Email and password are required.");
            return View();
        }
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = displayName,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };
        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors)
                ModelState.AddModelError("", e.Description);
            return View();
        }
        await _profiles.CreateOrUpdateAsync(new UserProfile
        {
            UserId = user.Id,
            SubscriptionTier = SubscriptionTier.Free,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
            /* OnboardingCompletedAt = null so user is sent to onboarding */
        }, ct);
        await _signInManager.SignInAsync(user, isPersistent: true);
        return RedirectToAction("Index", "Onboarding");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe, string? returnUrl, CancellationToken ct)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError("", "Email and password are required.");
            return View();
        }
        var user = await _userManager.FindByEmailAsync(email);
        var result = await _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            await _loginAttempts.LogAsync(new LoginAttempt
            {
                UserId = user?.Id,
                EmailAttempted = email,
                Success = false,
                FailureReason = "Invalid email or password."
            }, ct);
            ModelState.AddModelError("", "Invalid email or password.");
            return View();
        }
        await _loginAttempts.LogAsync(new LoginAttempt
        {
            UserId = user!.Id,
            EmailAttempted = email,
            Success = true
        }, ct);
        var profile = await _profiles.GetByUserIdAsync(user.Id, ct);
        if (profile?.OnboardingCompletedAt == null)
            return RedirectToAction("Index", "Onboarding");
        return Redirect(returnUrl ?? Url.Action("Index", "Dashboard")!);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User);
        ViewBag.Profile = userId != null ? await _profiles.GetByUserIdAsync(userId, ct) : null;
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateHealth(string? allergies, string? healthConditions, string? dietaryRestrictions, CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login");
        var profile = await _profiles.GetByUserIdAsync(userId, ct);
        if (profile == null) return RedirectToAction("Index");
        profile.Allergies = string.IsNullOrWhiteSpace(allergies) ? null : allergies;
        profile.HealthConditions = string.IsNullOrWhiteSpace(healthConditions) ? null : healthConditions;
        profile.DietaryRestrictions = string.IsNullOrWhiteSpace(dietaryRestrictions) ? null : dietaryRestrictions;
        profile.UpdatedAt = DateTime.UtcNow;
        await _profiles.CreateOrUpdateAsync(profile, ct);
        TempData["Message"] = "Health preferences saved. Your diet plan will use these.";
        return RedirectToAction("Index");
    }
}
