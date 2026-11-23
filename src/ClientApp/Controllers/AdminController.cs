using ClientApp.Models;
using ClientApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientApp.Controllers;

public class AdminController : RoleController
{
    private readonly ApiClient _api;

    public AdminController(ApiClient api) => _api = api;

    protected override string RequiredRole => "Admin";

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var analytics = await _api.GetAsync<AnalyticsVm>("/gateway/analytics");
        if (analytics.Status == 401) return ExpiredSession();
        var monitoring = await _api.GetAsync<MonitoringVm>("/gateway/monitoring");
        var users = await _api.GetAsync<List<UserVm>>("/gateway/users");

        if (!analytics.Ok) TempData["Error"] = analytics.Error;

        return View(new AdminDashboardVm
        {
            Analytics = analytics.Data,
            Monitoring = monitoring.Data,
            Recent = (users.Data ?? new List<UserVm>()).OrderByDescending(u => u.CreatedAt).Take(6).ToList()
        });
    }

    [HttpGet]
    public async Task<IActionResult> Monitoring()
    {
        var r = await _api.GetAsync<MonitoringVm>("/gateway/monitoring");
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok) TempData["Error"] = r.Error;
        return View(r.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? role, string? search, string? status)
    {
        var qs = new List<string>();
        if (!string.IsNullOrWhiteSpace(role)) qs.Add("role=" + Uri.EscapeDataString(role));
        if (!string.IsNullOrWhiteSpace(search)) qs.Add("search=" + Uri.EscapeDataString(search));
        if (status == "active") qs.Add("isActive=true");
        else if (status == "inactive") qs.Add("isActive=false");

        var url = "/gateway/users" + (qs.Count > 0 ? "?" + string.Join("&", qs) : "");
        var r = await _api.GetAsync<List<UserVm>>(url);
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok) TempData["Error"] = r.Error;

        ViewBag.Role = role;
        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.MyId = HttpContext.Session.GetInt32("userId");
        return View(r.Data ?? new List<UserVm>());
    }

    [HttpGet]
    public IActionResult CreateUser() => View(new RegisterVm());

    [HttpPost]
    public async Task<IActionResult> CreateUser(RegisterVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var r = await _api.PostAsync<UserVm>("/gateway/users",
            new { name = vm.Name, email = vm.Email, password = vm.Password, role = vm.Role });
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok)
        {
            ModelState.AddModelError("", r.Error ?? "Could not create the user.");
            return View(vm);
        }

        TempData["Success"] = $"User {vm.Email} created.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public async Task<IActionResult> SetStatus(int id, bool isActive)
    {
        var r = await _api.PutAsync<object>($"/gateway/users/{id}/status", new { isActive });
        if (r.Status == 401) return ExpiredSession();
        if (r.Ok) TempData["Success"] = isActive ? "User activated." : "User deactivated.";
        else TempData["Error"] = r.Error;
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _api.DeleteAsync($"/gateway/users/{id}");
        if (r.Status == 401) return ExpiredSession();
        if (r.Ok) TempData["Success"] = "User deleted.";
        else TempData["Error"] = r.Error;
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> Analytics()
    {
        var r = await _api.GetAsync<AnalyticsVm>("/gateway/analytics");
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok) TempData["Error"] = r.Error;
        return View(r.Data);
    }
}
