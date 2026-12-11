namespace SupplierService.Models
{
    public class SupplierProfile
    {
        public int SupplierProfileId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public string SupplierCode { get; set; } = string.Empty;

        public string BusinessName { get; set; } = string.Empty;

        public string BusinessType { get; set; } = string.Empty;

        public string? BusinessAddress { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public string? ContactAddress { get; set; }
    }
}