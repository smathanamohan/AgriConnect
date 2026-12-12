using System.ComponentModel.DataAnnotations;

namespace ClientApp.Models
{
    public class QuotationVm
    {
        public int QuotationId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choose the farmer request you are quoting for.")]
        [Display(Name = "Farmer request")]
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Enter the supplier name.")]
        [StringLength(150)]
        [Display(Name = "Supplier name")]
        public string SupplierName { get; set; } = "";

        [Required(ErrorMessage = "Enter the product name.")]
        [StringLength(150)]
        [Display(Name = "Product name")]
        public string ProductName { get; set; } = "";

        [Range(typeof(decimal), "0.01", "100000000", ErrorMessage = "Enter a total price above 0.")]
        [Display(Name = "Total price (LKR)")]
        public decimal Price { get; set; }

        [Range(1, 1000000, ErrorMessage = "Available quantity must be at least 1.")]
        [Display(Name = "Available quantity")]
        public int AvailableQuantity { get; set; }

        [StringLength(100)]
        [Display(Name = "Delivery estimate")]
        public string? DeliveryEstimate { get; set; }

        [Display(Name = "Status")]
        public string? QuotationStatus { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
