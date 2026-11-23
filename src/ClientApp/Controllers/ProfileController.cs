using ClientApp.Models;
using ClientApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ClientApp.Controllers;

/// <summary>My profile: details, picture and password for any logged-in user.</summary>
public class ProfileController : Controller
{
    private readonly IWebHostEnvironment _env;
    private readonly ApiClient _api;

    public ProfileController(IWebHostEnvironment env, ApiClient api)
    {
        _env = env;
        _api = api;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (HttpContext.Session.GetInt32("userId") is null)
            context.Result = RedirectToAction("Login", "Account");
        base.OnActionExecuting(context);
    }

    private int UserId => HttpContext.Session.GetInt32("userId")!.Value;

    private async Task<IActionResult> ShowAsync(ChangePasswordVm form)
    {
        var r = await _api.GetAsync<ProfileVm>("/gateway/auth/me");
        if (r.Status == 401)
        {
            HttpContext.Session.Clear();
            TempData["Error"] = "Your session has expired. Please log in again.";
            return RedirectToAction("Login", "Account");
        }
        ViewBag.Profile = r.Data;
        return View("Index", form);
    }

    [HttpGet]
    public Task<IActionResult> Index() => ShowAsync(new ChangePasswordVm());

    /// <summary>Serves the logged-in user's own picture.</summary>
    [HttpGet]
    public IActionResult Avatar()
    {
        var path = AvatarStore.Find(_env.ContentRootPath, UserId);
        var type = path is null ? null : AvatarStore.ContentType(path);
        if (path is null || type is null) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers.CacheControl = "private, max-age=3600";
        return PhysicalFile(path, type);
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile? photo)
    {
        if (photo is null || photo.Length == 0)
        {
            TempData["Error"] = "Please choose a picture first.";
            return RedirectToAction(nameof(Index));
        }
        if (photo.Length > AvatarStore.MaxBytes)
        {
            TempData["Error"] = "The picture is too big. Maximum size is 2 MB.";
            return RedirectToAction(nameof(Index));
        }

        await using var s = photo.OpenReadStream();
        var head = new byte[12];
        var read = await s.ReadAsync(head);
        var ext = AvatarStore.Sniff(head.AsSpan(0, read).ToArray());
        if (ext is null)
        {
            TempData["Error"] = "Only JPG, PNG or WEBP pictures are allowed.";
            return RedirectToAction(nameof(Index));
        }

        s.Position = 0;
        await AvatarStore.SaveAsync(_env.ContentRootPath, UserId, ext, s);
        HttpContext.Session.SetString("avatar", AvatarStore.Version(_env.ContentRootPath, UserId));
        TempData["Success"] = "Profile picture updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove()
    {
        AvatarStore.Delete(_env.ContentRootPath, UserId);
        HttpContext.Session.SetString("avatar", "");
        TempData["Success"] = "Profile picture removed.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordVm vm)
    {
        if (!ModelState.IsValid) return await ShowAsync(new ChangePasswordVm());

        var r = await _api.PutAsync<object>("/gateway/auth/password",
            new { currentPassword = vm.CurrentPassword, newPassword = vm.NewPassword });
        if (!r.Ok)
        {
            ModelState.AddModelError("", r.Error ?? "Could not change the password.");
            return await ShowAsync(new ChangePasswordVm());
        }

        TempData["Success"] = "Password changed. Use the new password next time you log in.";
        return RedirectToAction(nameof(Index));
    }
}
