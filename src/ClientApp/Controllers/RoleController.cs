using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ClientApp.Controllers;

/// <summary>Base class: only a logged-in user with the required role may use the page.</summary>
public abstract class RoleController : Controller
{
    protected abstract string RequiredRole { get; }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var role = HttpContext.Session.GetString("role");
        if (role is null)
            context.Result = RedirectToAction("Login", "Account");
        else if (role != RequiredRole)
            context.Result = RedirectToAction("Index", "Home");

        base.OnActionExecuting(context);
    }

    /// <summary>Call when the gateway answers 401: the token has expired.</summary>
    protected IActionResult ExpiredSession()
    {
        HttpContext.Session.Clear();
        TempData["Error"] = "Your session has expired. Please log in again.";
        return RedirectToAction("Login", "Account");
    }
}
