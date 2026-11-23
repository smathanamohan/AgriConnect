namespace ClientApp.Models;

// ---- Officer ----
public record OfficerDashboardVm(
    int Pending, int Approved, int Rejected, int DecidedToday, double ApprovalRate,
    double? OldestPendingHours, int MyDecisions, int RecommendationsSent, List<VerificationVm> Recent);

public record SupplierComplianceVm(
    int SupplierId, int Total, int Approved, int Rejected, int Pending,
    double RejectionRate, decimal AvgPrice, bool Flagged);

public record PriceAlertVm(
    int VerificationId, string ItemName, decimal TotalPrice, decimal AveragePrice,
    double DeviationPercent, string Status);

public record ComplianceVm(
    List<SupplierComplianceVm> Suppliers, List<VerificationVm> Overdue,
    List<PriceAlertVm> PriceAlerts, int OverdueHours);

public record RecommendationItemVm(int Id, int RequestId, int FarmerId, int OfficerId, string Message, DateTime CreatedAt);

// ---- Admin ----
public record ServiceHealthVm(
    string Service, string Url, bool Online, int? StatusCode, long ResponseMs, string? Error, DateTime CheckedAt);

public record MonitoringVm(bool DatabaseOnline, long DatabaseMs, List<ServiceHealthVm> Services, DateTime CheckedAt);

public class AdminDashboardVm
{
    public AnalyticsVm? Analytics { get; set; }
    public MonitoringVm? Monitoring { get; set; }
    public List<UserVm> Recent { get; set; } = new();
}
