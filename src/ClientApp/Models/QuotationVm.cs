namespace ClientApp.Models
{
    public class QuotationVm
    {
        public int QuotationId { get; set; }
        public int RequestId { get; set; }
        public string SupplierName { get; set; } = "";
        public string ProductName { get; set; } = "";
        public decimal Price { get; set; }
        public int AvailableQuantity { get; set; }
        public string? DeliveryEstimate { get; set; }
        public string? QuotationStatus { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}