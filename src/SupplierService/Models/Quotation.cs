namespace SupplierService.Models
{
    public class Quotation
    {
        public int QuotationId { get; set; }

        public int RequestId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int AvailableQuantity { get; set; }

        public string? DeliveryEstimate { get; set; }

        public string? QuotationStatus { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}


// git