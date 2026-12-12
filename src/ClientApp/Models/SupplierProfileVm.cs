namespace ClientApp.Models
{
    public class SupplierProfileVm
    {
        public int SupplierProfileId { get; set; }
        public string SupplierName { get; set; } = "";
        public string SupplierCode { get; set; } = "";
        public string BusinessName { get; set; } = "";
        public string BusinessType { get; set; } = "";
        public string? BusinessAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? ContactAddress { get; set; }
    }
}