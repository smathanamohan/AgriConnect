
namespace ClientApp.Models
{
    public class OrderVm
    {
        public int OrderId { get; set; }

        public int RequestId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string DeliveryAddress { get; set; } = "";

        public string OrderStatus { get; set; } = "";
    }
}
