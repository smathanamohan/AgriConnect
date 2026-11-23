namespace OfficerService.Models;

public record OfficerDashboardDto(
    int Pending, int Approved, int Rejected, int DecidedToday, double ApprovalRate,
    double? OldestPendingHours, int MyDecisions, int RecommendationsSent, List<Verification> Recent);

public record SupplierCompliance(
    int SupplierId, int Total, int Approved, int Rejected, int Pending,
    double RejectionRate, decimal AvgPrice, bool Flagged);

public record PriceAlert(
    int VerificationId, string ItemName, decimal TotalPrice, decimal AveragePrice,
    double DeviationPercent, string Status);

public record ComplianceDto(
    List<SupplierCompliance> Suppliers, List<Verification> Overdue,
    List<PriceAlert> PriceAlerts, int OverdueHours);
