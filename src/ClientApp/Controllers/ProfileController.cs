using ClientApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ClientApp.Controllers;

/// <summary>My profile: any logged-in user can set or remove their picture.</summary>
public class ProfileController : Controller
{
    private readonly IWebHostEnvironment _env;

    public ProfileController(IWebHostEnvironment env) => _env = env;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (HttpContext.Session.GetInt32("userId") is null)
            context.Result = RedirectToAction("Login", "Account");
        base.OnActionExecuting(context);
    }

    private int UserId => HttpContext.Session.GetInt32("userId")!.Value;

    [HttpGet]
    public IActionResult Index() => View();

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
}
