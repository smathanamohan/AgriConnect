namespace ClientApp.Models
{
    public class CropListingVm
    {
        public int CropListingId { get; set; }
        public int FarmerId { get; set; }
        public string CropName { get; set; } = "";
        public int Quantity { get; set; }
        public string Unit { get; set; } = "";
        public decimal PricePerUnit { get; set; }
        public string? Description { get; set; }
        public string Location { get; set; } = "";
        public DateTime ListedDate { get; set; }
    }
}