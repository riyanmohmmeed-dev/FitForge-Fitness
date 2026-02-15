using FitForge.Core.Entities;
using FitForge.Core.Enums;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using FitForge.Web.Models.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitForge.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _db;
    private readonly ILoginAttemptRepository _loginAttempts;

    public AdminController(UserManager<ApplicationUser> userManager, AppDbContext db, ILoginAttemptRepository loginAttempts)
    {
        _userManager = userManager;
        _db = db;
        _loginAttempts = loginAttempts;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var users = await _userManager.Users.ToListAsync(ct);
        var profiles = await _db.UserProfiles.ToListAsync(ct);
        var orders = await _db.Orders.Include(o => o.Items).ToListAsync(ct);

        var proCount = profiles.Count(p => p.SubscriptionTier == SubscriptionTier.Pro);
        var eliteCount = profiles.Count(p => p.SubscriptionTier == SubscriptionTier.Elite);
        var paidOrders = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();
        var revenue = paidOrders.Sum(o => o.TotalAmount);

        ViewBag.TotalUsers = users.Count;
        ViewBag.ProSubscribers = proCount;
        ViewBag.EliteSubscribers = eliteCount;
        ViewBag.TotalOrders = orders.Count;
        ViewBag.Revenue = revenue;
        return View();
    }

    public async Task<IActionResult> Users(SubscriptionTier? tier, CancellationToken ct)
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync(ct);
        var profiles = await _db.UserProfiles.ToListAsync(ct);
        var profileByUserId = profiles.ToDictionary(p => p.UserId);

        var list = users.Select(u => new UserRowViewModel
        {
            Id = u.Id,
            Email = u.Email ?? "",
            DisplayName = u.DisplayName,
            CreatedAt = u.CreatedAt,
            Profile = profileByUserId.GetValueOrDefault(u.Id)
        }).ToList();

        if (tier.HasValue)
            list = list.Where(u => u.Tier == tier.Value).ToList();

        ViewBag.Users = list;
        ViewBag.SelectedTier = tier;
        return View();
    }

    public async Task<IActionResult> Orders(CancellationToken ct)
    {
        var orders = await _db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

        var userIds = orders.Select(o => o.UserId).Distinct().ToList();
        var users = await _userManager.Users.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, ct);

        ViewBag.Orders = orders;
        ViewBag.Users = users;
        return View();
    }

    public async Task<IActionResult> Inventory(CancellationToken ct)
    {
        var products = await _db.Products.OrderBy(p => p.Name).ToListAsync(ct);
        ViewBag.Products = products;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStock(Guid productId, int stockQuantity, CancellationToken ct)
    {
        var product = await _db.Products.FindAsync([productId], ct);
        if (product != null)
        {
            product.StockQuantity = Math.Max(0, stockQuantity);
            await _db.SaveChangesAsync(ct);
            TempData["Message"] = $"Stock updated for {product.Name}.";
        }
        return RedirectToAction(nameof(Inventory));
    }

    public async Task<IActionResult> LoginIssues(CancellationToken ct)
    {
        var failed = await _loginAttempts.GetRecentFailedAsync(100, ct);
        ViewBag.FailedAttempts = failed;
        return View();
    }
}
