using System.ComponentModel.DataAnnotations;

namespace SupplierService.Models
{
    public class FarmerRequest
    {
        [Key]
        public int RequestId { get; set; }

        public string FarmerName { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string? DeliveryLocation { get; set; }

        public DateTime? PreferredDate { get; set; }

        public string? RequestStatus { get; set; }
    }
}