namespace ClientApp.Models
{
    public class DeliveryVm
    {
        public int DeliveryId { get; set; }
        public int QuotationId { get; set; }
        public string? DeliveryLocation { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? DeliveryStatus { get; set; }
    }
}