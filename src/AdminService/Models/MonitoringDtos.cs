namespace AdminService.Models;

public record ServiceHealth(
    string Service, string Url, bool Online, int? StatusCode, long ResponseMs, string? Error, DateTime CheckedAt);

public record MonitoringResponse(
    bool DatabaseOnline, long DatabaseMs, List<ServiceHealth> Services, DateTime CheckedAt);
