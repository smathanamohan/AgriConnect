using System.ComponentModel.DataAnnotations;

namespace SupplierService.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string SupplierName { get; set; } = string.Empty;

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string? Category { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0", "999999999")]
        public decimal UnitPrice { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}