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

        [HttpGet]
        public async Task<IActionResult> ViewRequests()
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var result = await _api.GetAsync<List<FarmerRequestVm>>(
                $"/gateway/farmer/Farmers/requests/{farmerId}");

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(new List<FarmerRequestVm>());
            }

            return View(result.Data ?? new List<FarmerRequestVm>());
        }

        [HttpGet]
        public async Task<IActionResult> ViewCrops()
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var result = await _api.GetAsync<List<CropListingVm>>($"/gateway/farmer/Farmers/crops/{farmerId}");

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(new List<CropListingVm>());
            }

            return View(result.Data ?? new List<CropListingVm>());
        }

        [HttpGet]
        public IActionResult CreateCrop()
        {
            return View(new CropListingVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCrop(CropListingVm vm)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(vm);

            vm.FarmerId = farmerId.Value;

            var result = await _api.PostAsync<object>(
                "/gateway/farmer/Farmers/crops", vm);

            if (!result.Ok)
            {
                ModelState.AddModelError("", result.Error ?? "Crop listing failed.");
                return View(vm);
            }

            TempData["Success"] = "Crop listed successfully!";
            return RedirectToAction("ViewCrops");
        }


        [HttpGet]
        public async Task<IActionResult> ViewOrders()
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var result = await _api.GetAsync<List<OrderVm>>(
                $"/gateway/farmer/Farmers/orders/{farmerId}");

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(new List<OrderVm>());
            }

            return View(result.Data ?? new List<OrderVm>());
        }

    }
}