using Microsoft.AspNetCore.Mvc;
using ClientApp.Models;
using ClientApp.Services;

namespace ClientApp.Controllers
{
    public class SupplierProfilesController : Controller
    {
        private readonly ApiClient _api;

        public SupplierProfilesController(ApiClient api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _api.GetAsync<List<SupplierProfileVm>>(
                "/gateway/supplier/supplierprofiles");

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(new List<SupplierProfileVm>());
            }

            return View(result.Data ?? new List<SupplierProfileVm>());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(SupplierProfileVm model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PostAsync<SupplierProfileVm>(
                "/gateway/supplier/supplierprofiles", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Supplier profile added successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await _api.GetAsync<SupplierProfileVm>(
                $"/gateway/supplier/supplierprofiles/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var result = await _api.GetAsync<SupplierProfileVm>(
                $"/gateway/supplier/supplierprofiles/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, SupplierProfileVm model)
        {
            if (id != model.SupplierProfileId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PutAsync<SupplierProfileVm>(
                $"/gateway/supplier/supplierprofiles/{id}", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Supplier profile updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}