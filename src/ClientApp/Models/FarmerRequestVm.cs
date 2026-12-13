using System.ComponentModel.DataAnnotations;

namespace ClientApp.Models
{
    // Farmer's supply request (used by FarmerController and Views/Farmer)
    public class FarmerRequestVm
    {
        public int RequestId { get; set; }

        public int FarmerId { get; set; }

        [Required(ErrorMessage = "Enter the item you need.")]
        [StringLength(150)]
        [Display(Name = "Item name")]
        public string ItemName { get; set; } = "";

        [Required(ErrorMessage = "Enter the quantity.")]
        [Range(1, 1000000, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Choose a unit.")]
        public string Unit { get; set; } = "";

        [Required(ErrorMessage = "Enter the delivery location.")]
        [StringLength(250)]
        [Display(Name = "Delivery location")]
        public string DeliveryLocation { get; set; } = "";

        [Required(ErrorMessage = "Choose a delivery date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Preferred delivery date")]
        public DateTime PreferredDate { get; set; }

        public string Status { get; set; } = "Pending";
    }

    // An officer-approved quotation shown to the farmer for one of their requests
    public class ApprovedQuotationVm
    {
        public int QuotationId { get; set; }
        public int RequestId { get; set; }
        public string SupplierName { get; set; } = "";
        public string ProductName { get; set; } = "";
        public decimal Price { get; set; }
        public int AvailableQuantity { get; set; }
        public string? DeliveryEstimate { get; set; }
        public string? QuotationStatus { get; set; }
    }
}
