using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CoinCalculator.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CoinCalculator.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
    public IActionResult Index()
    {
        if (User.Identity!.IsAuthenticated)
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);
            ViewData["UserName"] = userName ?? "Kullanýcý";  // Varsayýlan deðer atanabilir
        }
        var token = Request.Cookies["AccessToken"];
        ViewData["TokenExists"] = !string.IsNullOrEmpty(token);
        return View();
    }

    public IActionResult Privacy()
    {
        if (User.Identity!.IsAuthenticated)
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);
            ViewData["UserName"] = userName ?? "Kullanýcý";  // Varsayýlan deðer atanabilir
        }
        var token = Request.Cookies["AccessToken"];
        ViewData["TokenExists"] = !string.IsNullOrEmpty(token);
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        if (User.Identity!.IsAuthenticated)
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);
            ViewData["UserName"] = userName ?? "Kullanýcý";  // Varsayýlan deðer atanabilir
        }
        var token = Request.Cookies["AccessToken"];
        ViewData["TokenExists"] = !string.IsNullOrEmpty(token);
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}