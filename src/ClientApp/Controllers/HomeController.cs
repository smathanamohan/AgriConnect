using System.Diagnostics;
using ClientApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClientApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("role");
        return role switch
        {
            null => View("Landing"),
            "Admin" => RedirectToAction("Dashboard", "Admin"),
            "Officer" => RedirectToAction("Dashboard", "Officer"),
            _ => View()   // Farmer / Supplier home
        };
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
