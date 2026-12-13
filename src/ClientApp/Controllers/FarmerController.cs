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

        // Only farmers may use these pages; other roles go back to their own home page
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != null && !string.Equals(role, "Farmer", StringComparison.OrdinalIgnoreCase))
                context.Result = RedirectToAction("Index", "Home");
            base.OnActionExecuting(context);
        }

        // Makes sure this farmer (Admin service user id) exists in the Farmer service database
        private async Task EnsureFarmerAsync(int farmerId)
        {
            var me = await _api.GetAsync<ProfileVm>("/gateway/auth/me");
            var name = me.Data?.Name ?? HttpContext.Session.GetString("name") ?? "Farmer";
            var email = me.Data?.Email ?? $"farmer{farmerId}@agriconnect.local";
            await _api.PostAsync<object>("/gateway/farmer/Farmers/ensure",
                new { farmerId, fullName = name, email });
        }

        // Officer-approved quotations for this farmer's requests, keyed by request id
        private async Task<Dictionary<int, List<ApprovedQuotationVm>>> ApprovedQuotationsAsync(IEnumerable<int> requestIds)
        {
            var ids = requestIds.ToHashSet();
            var r = await _api.GetAsync<List<ApprovedQuotationVm>>("/gateway/supplier/quotations/approved");
            if (!r.Ok || r.Data == null) return new();
            return r.Data.Where(q => ids.Contains(q.RequestId))
                         .GroupBy(q => q.RequestId)
                         .ToDictionary(g => g.Key, g => g.OrderBy(q => q.Price).ToList());
        }

        public async Task<IActionResult> Index()
        {
            var farmerId = HttpContext.Session.GetInt32("userId");
            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            var requests = await _api.GetAsync<List<FarmerRequestVm>>($"/gateway/farmer/Farmers/requests/{farmerId}");
            var crops = await _api.GetAsync<List<CropListingVm>>($"/gateway/farmer/Farmers/crops/{farmerId}");
            var orders = await _api.GetAsync<List<OrderVm>>($"/gateway/farmer/Farmers/orders/{farmerId}");

            var list = requests.Data ?? new List<FarmerRequestVm>();
            ViewBag.RequestCount = list.Count;
            ViewBag.PendingCount = list.Count(x => x.Status == "Pending");
            ViewBag.ApprovedCount = list.Count(x => x.Status == "Approved");
            ViewBag.CropCount = crops.Data?.Count ?? 0;
            ViewBag.OrderCount = orders.Data?.Count ?? 0;
            ViewBag.ServiceDown = !requests.Ok;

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
            await EnsureFarmerAsync(farmerId.Value);

            var result = await _api.PostAsync<object>(
                "/gateway/farmer/Farmers/requests", vm);

            if (!result.Ok)
            {
                ModelState.AddModelError("", result.Error ?? "Request failed.");
                return View(vm);
            }

            TempData["Success"] = "Supply request submitted. Suppliers can now send quotations for it.";
            return RedirectToAction("ViewRequests");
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

            var data = (result.Data ?? new List<FarmerRequestVm>())
                .OrderByDescending(r => r.RequestId).ToList();
            ViewBag.Quotes = await ApprovedQuotationsAsync(data.Select(r => r.RequestId));

            // Requests that already have an order (so the button changes to "Ordered")
            var orders = await _api.GetAsync<List<OrderVm>>($"/gateway/farmer/Farmers/orders/{farmerId}");
            ViewBag.OrderedIds = (orders.Data ?? new List<OrderVm>()).Select(o => o.RequestId).ToHashSet();
            return View(data);
        }

        // Farmer accepts an officer-approved quotation and places the order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(int requestId, int quotationId)
        {
            var farmerId = HttpContext.Session.GetInt32("userId");
            if (farmerId == null)
                return RedirectToAction("Login", "Account");

            // Price and address come from the services, never from the browser
            var quotes = await ApprovedQuotationsAsync(new[] { requestId });
            var quote = quotes.TryGetValue(requestId, out var list)
                ? list.FirstOrDefault(q => q.QuotationId == quotationId)
                : null;
            if (quote == null)
            {
                TempData["Error"] = "This quotation is not approved by an officer, so it cannot be ordered.";
                return RedirectToAction("ViewRequests");
            }

            var requests = await _api.GetAsync<List<FarmerRequestVm>>($"/gateway/farmer/Farmers/requests/{farmerId}");
            var request = requests.Data?.FirstOrDefault(r => r.RequestId == requestId);
            if (request == null)
            {
                TempData["Error"] = "Supply request not found.";
                return RedirectToAction("ViewRequests");
            }

            var result = await _api.PostAsync<object>("/gateway/farmer/Farmers/orders", new
            {
                farmerId = farmerId.Value,
                requestId,
                totalAmount = quote.Price,
                deliveryAddress = request.DeliveryLocation,
                orderStatus = "Confirmed"
            });

            if (!result.Ok)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction("ViewRequests");
            }

            TempData["Success"] = $"Order placed with {quote.SupplierName} for LKR {quote.Price:N2}.";
            return RedirectToAction("ViewOrders");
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
            await EnsureFarmerAsync(farmerId.Value);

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