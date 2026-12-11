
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
        if (!ModelState.IsValid)
            return View(vm);

        var result = await _api.PostAsync<FarmerApiVm>(
            "/gateway/farmer/Farmers/login",
            new
            {
                email = vm.Email,
                password = vm.Password
            });

        if (!result.Ok || result.Data == null)
        {
            ModelState.AddModelError("", result.Error ?? "Login failed.");
            return View(vm);
        }

        SignInFarmer(result.Data);

        return RedirectToAction("Index", "Farmer");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterVm());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        if (!string.Equals(vm.Role, "Farmer",
            StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("", "Please select Farmer role.");
            return View(vm);
        }

        var result = await _api.PostAsync<FarmerApiVm>(
            "/gateway/farmer/Farmers",
            new
            {
                fullName = vm.Name,
                email = vm.Email,
                phoneNumber = "",
                passwordHash = vm.Password,
                address = (string?)null
            });

        if (!result.Ok || result.Data == null)
        {
            ModelState.AddModelError("", result.Error ?? "Registration failed.");
            return View(vm);
        }

        SignInFarmer(result.Data);

        TempData["Success"] = "Farmer account created successfully!";

        return RedirectToAction("Index", "Farmer");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    private void SignInFarmer(FarmerApiVm farmer)
    {
        HttpContext.Session.Clear();

        HttpContext.Session.SetInt32("userId", farmer.FarmerId);
        HttpContext.Session.SetString("name", farmer.FullName);
        HttpContext.Session.SetString("role", "Farmer");

        HttpContext.Session.SetString(
            "avatar",
            AvatarStore.Version(_env.ContentRootPath, farmer.FarmerId)
        );
    }
}

public record FarmerApiVm(
    int FarmerId,
    string FullName,
    string Email,
    string? PhoneNumber,
    string? Address
);
