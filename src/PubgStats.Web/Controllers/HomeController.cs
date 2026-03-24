using Microsoft.AspNetCore.Mvc;
using PubgStats.Web.Models;
using PubgStats.Web.Services;

namespace PubgStats.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly PubgStatsApiClient _apiClient;

    public HomeController(PubgStatsApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new DashboardPageViewModel
        {
            Search = new PlayerSearchInputModel
            {
                Platform = "steam",
                MatchCount = 5
            }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(PlayerSearchInputModel search, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(new DashboardPageViewModel { Search = search });
        }

        var result = await _apiClient.GetDashboardAsync(search, cancellationToken);

        if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
        }

        return View(result);
    }

    [HttpGet]
    public IActionResult Error()
    {
        return View();
    }
}
