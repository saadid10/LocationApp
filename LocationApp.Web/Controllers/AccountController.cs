using Microsoft.AspNetCore.Mvc;
using LocationApp.Core.Services;
using LocationApp.Core.Models;

namespace LocationApp.Web.Controllers;

public class AccountController : Controller
{
    private ClientService _service = new ClientService();

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email)
    {
        var clients = _service.ListerClients();
        var client = clients.FirstOrDefault(c => c.Email.ToLower() == email.ToLower());

        if (client != null)
        {
            HttpContext.Session.SetInt32("ClientId", client.Id);
            HttpContext.Session.SetString("ClientName", client.Nom);
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "Email non trouvé.";
        return View();
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(string nom, string email)
    {
         if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(email))
         {
             ViewBag.Error = "Champs requis.";
             return View();
         }

         var existing = _service.ListerClients().Any(c => c.Email == email);
         if (existing)
         {
             ViewBag.Error = "Cet email existe déjà.";
             return View();
         }

         _service.AjouterClient(new Client { Nom = nom, Email = email });
         return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
