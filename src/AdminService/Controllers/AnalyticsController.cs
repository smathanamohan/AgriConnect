using System.Net.Http.Headers;
using AdminService.Data;
using AdminService.Models;
using AgriConnect.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Controllers;

[ApiController]
[Route("api/analytics")]
[Authorize(Roles = "Admin")]
public class AnalyticsController : ControllerBase
{
    private readonly AdminDbContext _db;
    private readonly IHttpClientFactory _httpFactory;
    private readonly IConfiguration _config;

    public AnalyticsController(AdminDbContext db, IHttpClientFactory httpFactory, IConfiguration config)
    {
        _db = db;
        _httpFactory = httpFactory;
        _config = config;
    }

    // Combines Admin's own user data with /api/stats from the other services
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var byRole = await _db.Users.AsNoTracking()
            .GroupBy(u => u.Role)
            .Select(g => new RoleCount(g.Key, g.Count(), g.Count(x => x.IsActive)))
            .ToListAsync(ct);

        var total = byRole.Sum(r => r.Total);
        var active = byRole.Sum(r => r.Active);

        // Forward the caller's own Admin token to the other services
        var authHeader = Request.Headers.Authorization.ToString();

        var services = new Dictionary<string, string?>
        {
            ["Farmer"] = _config["Services:Farmer"],
            ["Supplier"] = _config["Services:Supplier"],
            ["Officer"] = _config["Services:Officer"]
        };

        var tasks = services.Select(s => FetchStatsAsync(s.Key, s.Value, authHeader, ct));
        var results = (await Task.WhenAll(tasks)).ToList();

        return Ok(new AnalyticsResponse(total, active, total - active, byRole, results, DateTime.UtcNow));
    }

    private async Task<ServiceStatsResult> FetchStatsAsync(string name, string? baseUrl, string authHeader, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            return new ServiceStatsResult(name, false, 0, 0, 0, "Service URL not configured.");

        try
        {
            var client = _httpFactory.CreateClient("services");
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl.TrimEnd('/')}/api/stats");
            if (AuthenticationHeaderValue.TryParse(authHeader, out var parsed))
                request.Headers.Authorization = parsed;

            using var response = await client.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
                return new ServiceStatsResult(name, false, 0, 0, 0, $"Service returned {(int)response.StatusCode}.");

            var stats = await response.Content.ReadFromJsonAsync<ServiceStatsDto>(cancellationToken: ct);
            return stats is null
                ? new ServiceStatsResult(name, false, 0, 0, 0, "Empty response.")
                : new ServiceStatsResult(name, true, stats.TotalRecords, stats.Pending, stats.Completed, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new ServiceStatsResult(name, false, 0, 0, 0, "Service is not reachable.");
        }
    }
}
