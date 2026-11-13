namespace OfficerService.Models;

public record SubmitVerificationRequest(
    int RequestId, int QuotationId, int SupplierId, int FarmerId,
    string ItemName, decimal TotalPrice, string? SupplierNotes);

public record DecisionRequest(string Status, string? Remarks);

public record CreateRecommendationRequest(int RequestId, int FarmerId, string Message);
