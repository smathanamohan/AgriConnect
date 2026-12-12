using System.ComponentModel.DataAnnotations;

namespace ClientApp.Models
{
    public class CropListingVm
    {
        public int CropListingId { get; set; }
        public int FarmerId { get; set; }

        [Required(ErrorMessage = "Enter the crop name.")]
        [StringLength(150)]
        [Display(Name = "Crop name")]
        public string CropName { get; set; } = "";

        [Range(1, 1000000, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Choose a unit.")]
        public string Unit { get; set; } = "";

        [Range(typeof(decimal), "0.01", "100000000", ErrorMessage = "Enter a price above 0.")]
        [Display(Name = "Price per unit (LKR)")]
        public decimal PricePerUnit { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Enter the location.")]
        [StringLength(250)]
        public string Location { get; set; } = "";

        public DateTime ListedDate { get; set; }
    }
}
