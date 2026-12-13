
using Microsoft.AspNetCore.Mvc;
using ClientApp.Models;
using ClientApp.Services;

namespace ClientApp.Controllers
{
    public class QuotationsController : Controller
    {
        private readonly ApiClient _api;

        public QuotationsController(ApiClient api)
        {
            _api = api;
        }

        private bool IsSupplier()
        {
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(role))
            {
                return false;
            }

            return string.Equals(
                role, "Supplier",
                StringComparison.OrdinalIgnoreCase);
        }

        private IActionResult CheckSupplier()
        {
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            if (!IsSupplier())
                return RedirectToAction("Index", "Home");

            return null!;
        }

        private bool IsFinalized(string? status)
        {
            return string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<IActionResult> Index()
        {
            var access = CheckSupplier();
            if (access != null) return access;

            var result = await _api.GetAsync<List<QuotationVm>>(
                "/gateway/supplier/quotations");

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(new List<QuotationVm>());
            }

            return View(result.Data ?? new List<QuotationVm>());
        }

        // Open farmer requests for the "Farmer request" dropdown
        private async Task LoadRequestsAsync()
        {
            var r = await _api.GetAsync<List<SupplierFarmerRequestVm>>(
                "/gateway/supplier/farmerrequests");

            ViewBag.Requests = (r.Data ?? new List<SupplierFarmerRequestVm>())
                .Where(x => !string.Equals(
                    x.RequestStatus,
                    "Approved",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!r.Ok)
                ViewBag.RequestsError = r.Error;
        }

        public async Task<IActionResult> Create(int? requestId)
        {
            var access = CheckSupplier();
            if (access != null) return access;

            await LoadRequestsAsync();

            var model = new QuotationVm
            {
                RequestId = requestId ?? 0,
                SupplierName = HttpContext.Session.GetString("name") ?? ""
            };

            var req = (ViewBag.Requests as List<SupplierFarmerRequestVm>)?
                .FirstOrDefault(x => x.RequestId == requestId);

            if (req != null)
            {
                model.ProductName = req.ProductName;
                model.AvailableQuantity = req.Quantity;
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QuotationVm model)
        {
            var access = CheckSupplier();
            if (access != null) return access;

            if (!ModelState.IsValid)
            {
                await LoadRequestsAsync();
                return View(model);
            }

            model.QuotationStatus = "Pending";

            var result = await _api.PostAsync<QuotationVm>(
                "/gateway/supplier/quotations", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                await LoadRequestsAsync();
                return View(model);
            }

            TempData["Success"] = result.Data?.QuotationStatus == "Not sent"
                ? "Quotation saved, but the Officer service could not be reached. It is marked \"Not sent\"."
                : "Quotation sent. An agriculture officer will check the price before the farmer sees it.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var access = CheckSupplier();
            if (access != null) return access;

            var result = await _api.GetAsync<QuotationVm>(
                $"/gateway/supplier/quotations/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var access = CheckSupplier();
            if (access != null) return access;

            var result = await _api.GetAsync<QuotationVm>(
                $"/gateway/supplier/quotations/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            if (IsFinalized(result.Data.QuotationStatus))
            {
                TempData["Error"] = "Approved or Rejected quotations cannot be edited.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, QuotationVm model)
        {
            var access = CheckSupplier();
            if (access != null) return access;

            if (id != model.QuotationId)
                return BadRequest();

            // Get the original quotation from the API
            var existing = await _api.GetAsync<QuotationVm>(
                $"/gateway/supplier/quotations/{id}");

            if (!existing.Ok || existing.Data == null)
                return NotFound();

            // Do not allow editing finalized quotations
            if (IsFinalized(existing.Data.QuotationStatus))
            {
                TempData["Error"] = "Approved or Rejected quotations cannot be edited.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Keep the original status
            model.QuotationStatus = existing.Data.QuotationStatus;

            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PutAsync<QuotationVm>(
                $"/gateway/supplier/quotations/{id}", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Quotation updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
