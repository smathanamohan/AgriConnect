using System.ComponentModel.DataAnnotations;
namespace FarmerService.Models
{
    public class FarmerRequest
    {
        [Key]
        public int RequestId { get; set; }
        public int FarmerId { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string DeliveryLocation { get; set; } = string.Empty;
        public DateTime? PreferredDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}