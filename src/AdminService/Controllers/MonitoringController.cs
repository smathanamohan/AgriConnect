using System.Diagnostics;
using System.Net.Http.Headers;
using AdminService.Data;
using AdminService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Controllers;

/// <summary>Platform monitoring: is each service reachable, and how fast does it answer?</summary>
[ApiController]
[Route("api/monitoring")]
[Authorize(Roles = "Admin")]
public class MonitoringController : ControllerBase
{
    private readonly AdminDbContext _db;
    private readonly IHttpClientFactory _httpFactory;
    private readonly IConfiguration _config;

    public MonitoringController(AdminDbContext db, IHttpClientFactory httpFactory, IConfiguration config)
    {
        _db = db;
        _httpFactory = httpFactory;
        _config = config;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        // Admin's own database
        var sw = Stopwatch.StartNew();
        bool dbOnline;
        try { dbOnline = await _db.Database.CanConnectAsync(ct); }
        catch { dbOnline = false; }
        sw.Stop();

        var auth = Request.Headers.Authorization.ToString();
        var targets = new (string Name, string Url)[]
        {
            ("Farmer", _config["Services:Farmer"] ?? "http://localhost:5001"),
            ("Supplier", _config["Services:Supplier"] ?? "http://localhost:5002"),
            ("Officer", _config["Services:Officer"] ?? "http://localhost:5003")
        };

        var services = (await Task.WhenAll(targets.Select(t => ProbeAsync(t.Name, t.Url, auth, ct)))).ToList();
        return Ok(new MonitoringResponse(dbOnline, sw.ElapsedMilliseconds, services, DateTime.UtcNow));
    }

    // Any answer below 500 means the service process is up and responding.
    private async Task<ServiceHealth> ProbeAsync(string name, string baseUrl, string auth, CancellationToken ct)
    {
        var url = baseUrl.TrimEnd('/');
        var sw = Stopwatch.StartNew();
        try
        {
            var client = _httpFactory.CreateClient("services");
            using var req = new HttpRequestMessage(HttpMethod.Get, $"{url}/api/stats");
            if (AuthenticationHeaderValue.TryParse(auth, out var parsed))
                req.Headers.Authorization = parsed;

            using var res = await client.SendAsync(req, ct);
            sw.Stop();
            var code = (int)res.StatusCode;
            var online = code < 500;
            return new ServiceHealth(name, url, online, code, sw.ElapsedMilliseconds,
                online ? null : $"Service returned {code}.", DateTime.UtcNow);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            sw.Stop();
            return new ServiceHealth(name, url, false, null, sw.ElapsedMilliseconds,
                "Service is not reachable.", DateTime.UtcNow);
        }
    }
}
