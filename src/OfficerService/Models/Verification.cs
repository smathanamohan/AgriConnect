namespace OfficerService.Models;

public class Verification
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public int QuotationId { get; set; }
    public int SupplierId { get; set; }
    public int FarmerId { get; set; }
    public string ItemName { get; set; } = "";
    public decimal TotalPrice { get; set; }
    public string? SupplierNotes { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Remarks { get; set; }
    public int? OfficerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DecidedAt { get; set; }
}
