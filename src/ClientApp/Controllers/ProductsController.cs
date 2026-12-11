using Microsoft.AspNetCore.Mvc;
using ClientApp.Models;
using ClientApp.Services;

namespace ClientApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApiClient _api;

        public ProductsController(ApiClient api)
        {
            _api = api;
        }

        private IActionResult? CheckSupplier()
        {
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            if (!role.Equals("Supplier", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "Home");

            return null;
        }

        public async Task<IActionResult> Index()
        {
            var check = CheckSupplier();
            if (check != null) return check;

            var result = await _api.GetAsync<List<SupplierProductVm>>(
                "/gateway/supplier/products");

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(new List<SupplierProductVm>());
            }

            return View(result.Data ?? new List<SupplierProductVm>());
        }

        public IActionResult Create()
        {
            var check = CheckSupplier();
            if (check != null) return check;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupplierProductVm model)
        {
            var check = CheckSupplier();
            if (check != null) return check;

            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PostAsync<SupplierProductVm>(
                "/gateway/supplier/products", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Product added successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var check = CheckSupplier();
            if (check != null) return check;

            var result = await _api.GetAsync<SupplierProductVm>(
                $"/gateway/supplier/products/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var check = CheckSupplier();
            if (check != null) return check;

            var result = await _api.GetAsync<SupplierProductVm>(
                $"/gateway/supplier/products/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, SupplierProductVm model)
        {
            var check = CheckSupplier();
            if (check != null) return check;

            if (id != model.ProductId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PutAsync<SupplierProductVm>(
                $"/gateway/supplier/products/{id}", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var check = CheckSupplier();
            if (check != null) return check;

            var result = await _api.GetAsync<SupplierProductVm>(
                $"/gateway/supplier/products/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var check = CheckSupplier();
            if (check != null) return check;

            var result = await _api.DeleteAsync(
                $"/gateway/supplier/products/{id}");

            if (!result.Ok)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Product deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
