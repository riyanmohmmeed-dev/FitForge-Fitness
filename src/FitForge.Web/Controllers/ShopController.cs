using FitForge.Core.Entities;
using FitForge.Core.Interfaces;
using FitForge.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitForge.Web.Controllers;

public class ShopController : Controller
{
    private readonly IProductRepository _products;
    private readonly ICartRepository _cart;
    private readonly UserManager<ApplicationUser> _userManager;

    public ShopController(IProductRepository products, ICartRepository cart, UserManager<ApplicationUser> userManager)
    {
        _products = products;
        _cart = cart;
        _userManager = userManager;
    }

    private string? UserId => User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewBag.Products = await _products.GetActiveAsync(ct);
        if (UserId != null)
            ViewBag.CartCount = (await _cart.GetByUserIdAsync(UserId, ct)).Sum(c => c.Quantity);
        else
            ViewBag.CartCount = 0;
        return View();
    }

    [Authorize]
    public async Task<IActionResult> Cart(CancellationToken ct)
    {
        var items = await _cart.GetByUserIdAsync(UserId!, ct);
        ViewBag.Items = items;
        ViewBag.Total = items.Sum(i => i.Product.Price * i.Quantity);
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(Guid productId, int quantity, CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(productId, ct);
        if (product == null) return NotFound();
        await _cart.AddOrUpdateAsync(new CartItem { UserId = UserId!, ProductId = productId, Quantity = quantity }, ct);
        TempData["Message"] = "Added to cart.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromCart(Guid id, CancellationToken ct)
    {
        await _cart.RemoveAsync(id, ct);
        TempData["Message"] = "Removed from cart.";
        return RedirectToAction(nameof(Cart));
    }
}
