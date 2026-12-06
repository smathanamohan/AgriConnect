namespace FarmerService.Models
{
    public class CropListing
    {
        public int CropListingId { get; set; }

        public int FarmerId { get; set; }

        public string CropName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public decimal PricePerUnit { get; set; }

        public string? Description { get; set; }

        public DateTime ListedDate { get; set; }
    }
}