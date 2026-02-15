using FitForge.Core.Interfaces;
using FitForge.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitForge.Web.Controllers;

public class HomeController : Controller
{
    private readonly ISubscriptionPlanRepository _plans;

    public HomeController(ISubscriptionPlanRepository plans) => _plans = plans;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewBag.Plans = await _plans.GetActivePlansAsync(ct);
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
