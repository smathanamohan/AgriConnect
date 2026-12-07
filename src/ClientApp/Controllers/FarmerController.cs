using ClientApp.Models;
using ClientApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientApp.Controllers
{
    public class FarmerController : Controller
    {
        private readonly ApiClient _api;

        public FarmerController(ApiClient api)
        {
            _api = api;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateRequest()
        {
            return View(new FarmerRequestVm
            {
                PreferredDate = DateTime.Today.AddDays(1)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequest(FarmerRequestVm vm)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(vm);

            vm.FarmerId = farmerId.Value;

            var result = await _api.PostAsync<object>(
                "/gateway/farmer/Farmers/requests", vm);

            if (!result.Ok)
            {
                ModelState.AddModelError("", result.Error ?? "Request failed.");
                return View(vm);
            }

            TempData["Success"] = "Supply request submitted successfully!";
            return RedirectToAction("Index");
        }
    }
}