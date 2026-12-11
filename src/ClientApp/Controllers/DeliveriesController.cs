using Microsoft.AspNetCore.Mvc;
using ClientApp.Models;
using ClientApp.Services;

namespace ClientApp.Controllers
{
    public class DeliveriesController : Controller
    {
        private readonly ApiClient _api;

        public DeliveriesController(ApiClient api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _api.GetAsync<List<DeliveryVm>>(
                "/gateway/supplier/deliveries");

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(new List<DeliveryVm>());
            }

            return View(result.Data ?? new List<DeliveryVm>());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(DeliveryVm model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PostAsync<DeliveryVm>(
                "/gateway/supplier/deliveries", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Delivery added successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await _api.GetAsync<DeliveryVm>(
                $"/gateway/supplier/deliveries/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var result = await _api.GetAsync<DeliveryVm>(
                $"/gateway/supplier/deliveries/{id}");

            if (!result.Ok || result.Data == null)
                return NotFound();

            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, DeliveryVm model)
        {
            if (id != model.DeliveryId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _api.PutAsync<DeliveryVm>(
                $"/gateway/supplier/deliveries/{id}", model);

            if (!result.Ok)
            {
                ViewBag.Error = result.Error;
                return View(model);
            }

            TempData["Success"] = "Delivery updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _api.DeleteAsync(
                $"/gateway/supplier/deliveries/{id}");

            if (!result.Ok)
                TempData["Error"] = result.Error;
            else
                TempData["Success"] = "Delivery deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}