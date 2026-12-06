namespace FarmerService.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public int FarmerId { get; set; }

        public int RequestId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; } = string.Empty;

        public string DeliveryAddress { get; set; } = string.Empty;
    }
}