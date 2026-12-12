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
        public async Task<IActionResult> EditRequest(int id)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var result = await _api.GetAsync<List<FarmerRequestVm>>(
                $"/gateway/farmer/Farmers/requests/{farmerId}");

            if (!result.Ok)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction("ViewRequests");
            }

            var request = result.Data?.FirstOrDefault(r => r.RequestId == id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRequest(FarmerRequestVm vm)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(vm);

            vm.FarmerId = farmerId.Value;

            var result = await _api.PutAsync<object>(
                $"/gateway/farmer/Farmers/requests/{vm.RequestId}", vm);

            if (!result.Ok)
            {
                ModelState.AddModelError("", result.Error ?? "Update failed.");
                return View(vm);
            }

            TempData["Success"] = "Supply request updated successfully!";
            return RedirectToAction("ViewRequests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var result = await _api.DeleteAsync(
                $"/gateway/farmer/Farmers/requests/{id}?farmerId={farmerId}");

            if (!result.Ok)
                TempData["Error"] = result.Error;
            else
                TempData["Success"] = "Supply request deleted successfully!";

            return RedirectToAction("ViewRequests");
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
        public async Task<IActionResult> EditCrop(int id)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var result = await _api.GetAsync<List<CropListingVm>>(
                $"/gateway/farmer/Farmers/crops/{farmerId}");

            if (!result.Ok)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction("ViewCrops");
            }

            var crop = result.Data?.FirstOrDefault(c => c.CropListingId == id);

            if (crop == null)
                return NotFound();

            return View(crop);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCrop(CropListingVm vm)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(vm);

            vm.FarmerId = farmerId.Value;

            var result = await _api.PutAsync<object>(
                $"/gateway/farmer/Farmers/crops/{vm.CropListingId}", vm);

            if (!result.Ok)
            {
                ModelState.AddModelError("", result.Error ?? "Update failed.");
                return View(vm);
            }

            TempData["Success"] = "Crop listing updated successfully!";
            return RedirectToAction("ViewCrops");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCrop(int id)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var result = await _api.DeleteAsync(
                $"/gateway/farmer/Farmers/crops/{id}?farmerId={farmerId}");

            if (!result.Ok)
                TempData["Error"] = result.Error;
            else
                TempData["Success"] = "Crop listing deleted successfully!";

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

        [HttpGet]
        public async Task<IActionResult> ViewCropDetails(int id)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");

            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var result = await _api.GetAsync<List<CropListingVm>>(
                $"/gateway/farmer/Farmers/crops/{farmerId}");

            if (!result.Ok)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction("ViewCrops");
            }

            var crop = result.Data?.FirstOrDefault(c => c.CropListingId == id);

            if (crop == null)
                return NotFound();

            return View(crop);
        }

    }
}