namespace AgriConnect.Shared.Dtos;

public record SupplyRequestDto(
    int RequestId, int FarmerId, string ItemName, decimal Quantity,
    string Unit, string DeliveryLocation, DateTime PreferredDate, string Status);

public record QuotationDto(
    int QuotationId, int RequestId, int SupplierId,
    decimal UnitPrice, decimal TotalPrice, int DeliveryDays, string? Notes, string Status);

public record VerificationResultDto(
    int RequestId, int QuotationId, int OfficerId, string Status, string? Remarks);

public record ServiceStatsDto(string Service, int TotalRecords, int Pending, int Completed);

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
}
