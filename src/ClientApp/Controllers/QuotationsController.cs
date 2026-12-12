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

        public IActionResult Create()
        {
            var access = CheckSupplier();
            if (access != null) return access;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(QuotationVm model)
        {
            var access = CheckSupplier();
            if (access != null) return access;

            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PostAsync<QuotationVm>(
                "/gateway/supplier/quotations", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Quotation created successfully.";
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

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, QuotationVm model)
        {
            var access = CheckSupplier();
            if (access != null) return access;

            if (id != model.QuotationId)
                return BadRequest();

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

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var access = CheckSupplier();
            if (access != null) return access;

            var result = await _api.DeleteAsync(
                $"/gateway/supplier/quotations/{id}");

            if (!result.Ok)
                TempData["Error"] = result.Error;
            else
                TempData["Success"] = "Quotation deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
