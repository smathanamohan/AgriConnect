namespace SupplierService.Models
{
    public class Delivery
    {
        public int DeliveryId { get; set; }

        public int QuotationId { get; set; }

        public string? DeliveryLocation { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public string? DeliveryStatus { get; set; }
    }
}