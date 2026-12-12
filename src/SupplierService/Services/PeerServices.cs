using System.Net.Http.Headers;
using System.Net.Http.Json;
using SupplierService.Models;

namespace SupplierService.Services
{
    // Request as the Farmer service returns it from GET /api/Farmers/requests/open
    public class FarmerServiceRequest
    {
        public int RequestId { get; set; }
        public int FarmerId { get; set; }
        public string? FarmerName { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string? Unit { get; set; }
        public string? DeliveryLocation { get; set; }
        public DateTime? PreferredDate { get; set; }
        public string? Status { get; set; }
    }

    // Talks to the Farmer service and the Officer service (service-to-service calls).
    // Every call has a short timeout so a stopped service never freezes the Supplier pages.
    public class PeerServices
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        private readonly ILogger<PeerServices> _log;

        public PeerServices(HttpClient http, IConfiguration config, ILogger<PeerServices> log)
        {
            _http = http;
            _http.Timeout = TimeSpan.FromSeconds(5);
            _config = config;
            _log = log;
        }

        private string FarmerUrl => _config["Services:Farmer"] ?? "http://localhost:5001";
        private string OfficerUrl => _config["Services:Officer"] ?? "http://localhost:5003";

        // All supply requests created by farmers (null when the Farmer service is down)
        private async Task<List<FarmerServiceRequest>?> FetchOpenAsync(string bearer)
        {
            using var msg = new HttpRequestMessage(HttpMethod.Get, $"{FarmerUrl}/api/Farmers/requests/open");
            if (AuthenticationHeaderValue.TryParse(bearer, out var auth))
                msg.Headers.Authorization = auth;
            using var res = await _http.SendAsync(msg);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadFromJsonAsync<List<FarmerServiceRequest>>();
        }

        public async Task<List<FarmerRequest>?> GetFarmerRequestsAsync(string bearer)
        {
            try
            {
                var list = await FetchOpenAsync(bearer);

                return list?.Select(r => new FarmerRequest
                {
                    RequestId = r.RequestId,
                    FarmerName = string.IsNullOrWhiteSpace(r.FarmerName) ? $"Farmer #{r.FarmerId}" : r.FarmerName,
                    ProductName = r.ItemName,
                    Quantity = r.Quantity,
                    DeliveryLocation = r.DeliveryLocation,
                    PreferredDate = r.PreferredDate,
                    RequestStatus = r.Status
                }).ToList();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                _log.LogWarning(ex, "Farmer service not reachable");
                return null;
            }
        }

        public async Task<FarmerServiceRequest?> GetRawFarmerRequestAsync(int requestId, string bearer)
        {
            try
            {
                var list = await FetchOpenAsync(bearer);
                return list?.FirstOrDefault(r => r.RequestId == requestId);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                _log.LogWarning(ex, "Farmer service not reachable");
                return null;
            }
        }

        // Sends a new quotation to the Officer service for price verification.
        // Returns true when the Officer service accepted it (409 = already submitted, also fine).
        public async Task<bool> SubmitToOfficerAsync(Quotation q, int supplierId, int farmerId, string bearer)
        {
            try
            {
                using var msg = new HttpRequestMessage(HttpMethod.Post, $"{OfficerUrl}/api/verifications/submit")
                {
                    Content = JsonContent.Create(new
                    {
                        requestId = q.RequestId,
                        quotationId = q.QuotationId,
                        supplierId,
                        farmerId,
                        itemName = q.ProductName,
                        totalPrice = q.Price,
                        supplierNotes = string.IsNullOrWhiteSpace(q.DeliveryEstimate)
                            ? $"{q.SupplierName}"
                            : $"{q.SupplierName} - delivery {q.DeliveryEstimate}"
                    })
                };
                if (AuthenticationHeaderValue.TryParse(bearer, out var auth))
                    msg.Headers.Authorization = auth;

                using var res = await _http.SendAsync(msg);
                if (!res.IsSuccessStatusCode && res.StatusCode != System.Net.HttpStatusCode.Conflict)
                    _log.LogWarning("Officer service refused quotation {Id}: {Status}", q.QuotationId, (int)res.StatusCode);
                return res.IsSuccessStatusCode || res.StatusCode == System.Net.HttpStatusCode.Conflict;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _log.LogWarning(ex, "Officer service not reachable");
                return false;
            }
        }
    }
}
