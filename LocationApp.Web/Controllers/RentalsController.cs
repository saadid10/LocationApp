using Microsoft.AspNetCore.Mvc;
using LocationApp.Core.Services;
using LocationApp.Core.Models;

namespace LocationApp.Web.Controllers;

public class RentalsController : Controller
{
    private LocationService _locationService = new LocationService();
    private VehiculeService _vehiculeService = new VehiculeService();

    [HttpGet]
    public IActionResult Book(int id)
    {
        var clientId = HttpContext.Session.GetInt32("ClientId");
        if (clientId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var vehicule = _vehiculeService.ListerVehicules().FirstOrDefault(v => v.Id == id);
        if (vehicule == null || !vehicule.Disponible)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(vehicule);
    }

    [HttpPost]
    public IActionResult Confirm(int vehiculeId, DateTime dateDebut, int nombreJours)
    {
        var clientId = HttpContext.Session.GetInt32("ClientId");
        if (clientId == null) return RedirectToAction("Login", "Account");

        _locationService.AjouterLocation(new Location
        {
            ClientId = clientId.Value,
            VehiculeId = vehiculeId,
            DateLocation = dateDebut,
            NombreJours = nombreJours
        });

        // Generer PDF (Optionnel, non implementé dans Web pour l'instant sauf si download)
        
        return RedirectToAction("Success");
    }

    public IActionResult Success()
    {
        return View();
    }
}
