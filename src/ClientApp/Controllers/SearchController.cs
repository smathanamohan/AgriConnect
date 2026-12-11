using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ClientApp.Services;
using ClientApp.Models;

namespace ClientApp.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApiClient _api;

        public SearchController(ApiClient api)
        {
            _api = api;
        }

        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Json(new { });
            }

            if (HttpContext.Session.GetString("role") != "Supplier")
            {
                return Unauthorized();
            }

            var productResult = await _api.GetAsync<List<SupplierProductVm>>(
                "/gateway/supplier/products");

            var requestResult = await _api.GetAsync<List<SupplierFarmerRequestVm>>(
                "/gateway/supplier/farmerrequests");

            var quotationResult = await _api.GetAsync<List<QuotationVm>>(
                "/gateway/supplier/quotations");

            var deliveryResult = await _api.GetAsync<List<DeliveryVm>>(
                "/gateway/supplier/deliveries");

            var products = productResult.Data ?? new List<SupplierProductVm>();
            var requests = requestResult.Data ?? new List<SupplierFarmerRequestVm>();
            var quotations = quotationResult.Data ?? new List<QuotationVm>();
            var deliveries = deliveryResult.Data ?? new List<DeliveryVm>();

            var result = new
            {
                Products = products
                    .Where(x => (x.ProductName ?? "").Contains(
                        term, StringComparison.OrdinalIgnoreCase))
                    .Take(5),

                FarmerRequests = requests
                    .Where(x =>
                        (x.FarmerName ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                        (x.ProductName ?? "").Contains(term, StringComparison.OrdinalIgnoreCase))
                    .Take(5),

                Quotations = quotations
                    .Where(x => (x.ProductName ?? "").Contains(
                        term, StringComparison.OrdinalIgnoreCase))
                    .Take(5),

                Deliveries = deliveries
                    .Where(x => (x.DeliveryLocation ?? "").Contains(
                        term, StringComparison.OrdinalIgnoreCase))
                    .Take(5)
            };

            return Json(result);
        }
    }
}
