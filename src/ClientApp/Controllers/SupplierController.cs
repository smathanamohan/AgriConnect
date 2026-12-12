using Microsoft.AspNetCore.Mvc;
using ClientApp.Models;
using ClientApp.Services;

namespace ClientApp.Controllers
{
    public class SupplierController : Controller
    {
        private readonly ApiClient _api;

        public SupplierController(ApiClient api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("role");

            if (role == null)
                return RedirectToAction("Login", "Account");

            if (!string.Equals(role, "Supplier",
                StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Home");
            }

            var model = new SupplierDashboardVm();

            var products = await _api.GetAsync<List<SupplierProductVm>>(
                "/gateway/supplier/products");

            var requests = await _api.GetAsync<List<SupplierFarmerRequestVm>>(
                "/gateway/supplier/farmerrequests");

            var quotations = await _api.GetAsync<List<QuotationVm>>(
                "/gateway/supplier/quotations");

            var deliveries = await _api.GetAsync<List<DeliveryVm>>(
                "/gateway/supplier/deliveries");

            if (products.Ok && products.Data != null)
            {
                model.TotalProducts = products.Data.Count;
            }

            if (requests.Ok && requests.Data != null)
            {
                model.TotalFarmerRequests = requests.Data.Count;

                model.PendingRequests = requests.Data.Count(x =>
                    x.RequestStatus?.Equals("Pending",
                    StringComparison.OrdinalIgnoreCase) == true);

                // "Approved" = an officer approved a quotation for this request
                model.AcceptedRequests = requests.Data.Count(x =>
                    x.RequestStatus?.Equals("Accepted", StringComparison.OrdinalIgnoreCase) == true ||
                    x.RequestStatus?.Equals("Approved", StringComparison.OrdinalIgnoreCase) == true);

                model.RejectedRequests = requests.Data.Count(x =>
                    x.RequestStatus?.Equals("Rejected",
                    StringComparison.OrdinalIgnoreCase) == true);

                model.RecentRequests = requests.Data
                    .OrderByDescending(x => x.RequestId)
                    .Take(5)
                    .ToList();
            }

            if (quotations.Ok && quotations.Data != null)
            {
                model.TotalQuotations = quotations.Data.Count;
            }

            if (deliveries.Ok && deliveries.Data != null)
            {
                model.TotalDeliveries = deliveries.Data.Count;
            }

            return View(model);
        }
    }
}
