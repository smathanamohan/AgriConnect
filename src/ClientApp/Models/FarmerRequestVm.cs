using System.ComponentModel.DataAnnotations;

namespace ClientApp.Models
{
    // Farmer's supply request (used by FarmerController and Views/Farmer)
    public class FarmerRequestVm
    {
        public int RequestId { get; set; }

        public int FarmerId { get; set; }

        [Required]
        public string ItemName { get; set; } = "";

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public string Unit { get; set; } = "";

        [Required]
        public string DeliveryLocation { get; set; } = "";

        [Required]
        [DataType(DataType.Date)]
        public DateTime PreferredDate { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
