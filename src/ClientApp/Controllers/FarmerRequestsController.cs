using Microsoft.AspNetCore.Mvc;
using ClientApp.Models;
using ClientApp.Services;

namespace ClientApp.Controllers
{
    public class FarmerRequestsController : Controller
    {
        private readonly ApiClient _api;

        public FarmerRequestsController(ApiClient api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _api.GetAsync<List<SupplierFarmerRequestVm>>(
                "/gateway/supplier/farmerrequests");

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(new List<SupplierFarmerRequestVm>());
            }

            return View(result.Data ?? new List<SupplierFarmerRequestVm>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await _api.GetAsync<SupplierFarmerRequestVm>(
                $"/gateway/supplier/farmerrequests/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var result = await _api.GetAsync<SupplierFarmerRequestVm>(
                $"/gateway/supplier/farmerrequests/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            int id, SupplierFarmerRequestVm model)
        {
            if (id != model.RequestId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PutAsync<SupplierFarmerRequestVm>(
                $"/gateway/supplier/farmerrequests/{id}", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Farmer request updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
