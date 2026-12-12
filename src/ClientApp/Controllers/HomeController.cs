using System.Diagnostics;
using ClientApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClientApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("role")?.ToLowerInvariant();
        return role switch
        {
            null => View("Landing"),
            "admin" => RedirectToAction("Dashboard", "Admin"),
            "officer" => RedirectToAction("Dashboard", "Officer"),
            "supplier" => RedirectToAction("Index", "Supplier"),   // Thinesh's supplier dashboard
            "farmer" => RedirectToAction("Index", "Farmer"),       // Shanthosh's farmer dashboard
            _ => View()
        };
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
