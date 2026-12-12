using ClientApp.Models;
using ClientApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientApp.Controllers;

public class AccountController : Controller
{
    private readonly ApiClient _api;
    private readonly IWebHostEnvironment _env;

    public AccountController(ApiClient api, IWebHostEnvironment env)
    {
        _api = api;
        _env = env;
    }

    [HttpGet]
    public IActionResult Login() => View(new LoginVm());

    [HttpPost]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var r = await _api.PostAsync<AuthVm>("/gateway/auth/login", new { email = vm.Email, password = vm.Password });
        if (!r.Ok || r.Data is null)
        {
            ModelState.AddModelError("", r.Error ?? "Login failed.");
            return View(vm);
        }

        SignIn(r.Data);
        if (string.Equals(r.Data.Role, "Farmer", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Index", "Farmer");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterVm());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        // Anyone can sign up as a Farmer or Supplier; Officers and Admins are created by an Admin
        if (vm.Role is not ("Farmer" or "Supplier"))
            ModelState.AddModelError(nameof(vm.Role), "Choose Farmer or Supplier.");

        if (!ModelState.IsValid) return View(vm);

        var r = await _api.PostAsync<AuthVm>("/gateway/auth/register",
            new { name = vm.Name, email = vm.Email, password = vm.Password, role = vm.Role });
        if (!r.Ok || r.Data is null)
        {
            ModelState.AddModelError("", r.Error ?? "Registration failed.");
            return View(vm);
        }

        SignIn(r.Data);
        TempData["Success"] = "Account created. Welcome to AgriConnect!";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    private void SignIn(AuthVm auth)
    {
        HttpContext.Session.SetString("token", auth.Token);
        HttpContext.Session.SetString("role", auth.Role);
        HttpContext.Session.SetString("name", auth.Name);
        HttpContext.Session.SetInt32("userId", auth.UserId);
        HttpContext.Session.SetString("avatar", AvatarStore.Version(_env.ContentRootPath, auth.UserId));
    }
}

public record FarmerApiVm(
    int FarmerId,
    string FullName,
    string Email,
    string? PhoneNumber,
    string? Address
);
