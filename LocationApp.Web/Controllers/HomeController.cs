using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LocationApp.Web.Models;
using LocationApp.Core.Services;
using LocationApp.Core.Models;

namespace LocationApp.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly VehiculeService _vehiculeService;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
        _vehiculeService = new VehiculeService();
    }

    public IActionResult Index()
    {
        var vehicules = _vehiculeService.ListerVehicules();
        return View(vehicules);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
