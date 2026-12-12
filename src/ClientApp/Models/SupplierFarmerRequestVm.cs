// Farmer request as the Supplier service sees it (used by FarmerRequestsController, SearchController, SupplierController)
namespace ClientApp.Models
{
    public class SupplierFarmerRequestVm
    {
        public int RequestId { get; set; }

        public string FarmerName { get; set; } = "";

        public string ProductName { get; set; } = "";

        public int Quantity { get; set; }

        public string? DeliveryLocation { get; set; }

        public DateTime? PreferredDate { get; set; }

        public string? RequestStatus { get; set; }
    }
}