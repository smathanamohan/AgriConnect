using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;

namespace OfficerService.Controllers;

/// <summary>Officer dashboard, decision history and compliance monitoring.</summary>
[ApiController]
[Authorize(Roles = "Officer")]
public class DashboardController : ControllerBase
{
    private const int OverdueHours = 48;      // pending longer than this is "overdue"
    private const decimal PriceTolerance = 1.3m; // 30% above the item's average price

    private readonly OfficerDbContext _db;

    public DashboardController(OfficerDbContext db) => _db = db;

    private int MyId => int.Parse(User.FindFirst("userId")!.Value);

    // GET /api/dashboard
    [HttpGet("api/dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var me = MyId;
        var pending = await _db.Verifications.CountAsync(v => v.Status == "Pending");
        var approved = await _db.Verifications.CountAsync(v => v.Status == "Approved");
        var rejected = await _db.Verifications.CountAsync(v => v.Status == "Rejected");

        var today = DateTime.UtcNow.Date;
        var decidedToday = await _db.Verifications.CountAsync(v => v.DecidedAt != null && v.DecidedAt >= today);

        var decided = approved + rejected;
        var rate = decided == 0 ? 0 : Math.Round(100.0 * approved / decided, 1);

        var oldest = await _db.Verifications
            .Where(v => v.Status == "Pending")
            .OrderBy(v => v.CreatedAt)
            .Select(v => (DateTime?)v.CreatedAt)
            .FirstOrDefaultAsync();
        double? oldestHours = oldest is null ? null : Math.Round((DateTime.UtcNow - oldest.Value).TotalHours, 1);

        var mine = await _db.Verifications.CountAsync(v => v.OfficerId == me);
        var recs = await _db.Recommendations.CountAsync(r => r.OfficerId == me);

        var recent = await _db.Verifications
            .AsNoTracking()
            .Where(v => v.DecidedAt != null)
            .OrderByDescending(v => v.DecidedAt)
            .Take(5)
            .ToListAsync();

        return Ok(new OfficerDashboardDto(pending, approved, rejected, decidedToday, rate, oldestHours, mine, recs, recent));
    }

    // GET /api/history?status=Approved|Rejected
    [HttpGet("api/history")]
    public async Task<IActionResult> History([FromQuery] string? status)
    {
        var q = _db.Verifications.AsNoTracking().Where(v => v.Status != "Pending");
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(v => v.Status == status);

        var list = await q.OrderByDescending(v => v.DecidedAt).Take(200).ToListAsync();
        return Ok(list);
    }

    // GET /api/compliance
    [HttpGet("api/compliance")]
    public async Task<IActionResult> Compliance()
    {
        var all = await _db.Verifications.AsNoTracking().ToListAsync();

        var suppliers = all
            .GroupBy(v => v.SupplierId)
            .Select(g =>
            {
                var a = g.Count(x => x.Status == "Approved");
                var r = g.Count(x => x.Status == "Rejected");
                var p = g.Count(x => x.Status == "Pending");
                var decided = a + r;
                var rate = decided == 0 ? 0 : Math.Round(100.0 * r / decided, 1);
                return new SupplierCompliance(g.Key, g.Count(), a, r, p, rate,
                    Math.Round(g.Average(x => x.TotalPrice), 2), decided >= 2 && rate >= 50);
            })
            .OrderByDescending(s => s.Flagged)
            .ThenByDescending(s => s.RejectionRate)
            .ToList();

        var cutoff = DateTime.UtcNow.AddHours(-OverdueHours);
        var overdue = all
            .Where(v => v.Status == "Pending" && v.CreatedAt < cutoff)
            .OrderBy(v => v.CreatedAt)
            .ToList();

        // Quotations priced well above the average for the same item
        var alerts = all
            .GroupBy(v => v.ItemName.Trim().ToLower())
            .Where(g => g.Count() >= 2)
            .SelectMany(g =>
            {
                var avg = g.Average(x => x.TotalPrice);
                return g.Where(x => avg > 0 && x.TotalPrice > avg * PriceTolerance)
                        .Select(x => new PriceAlert(x.Id, x.ItemName, x.TotalPrice, Math.Round(avg, 2),
                            Math.Round((double)((x.TotalPrice - avg) / avg * 100), 1), x.Status));
            })
            .OrderByDescending(a => a.DeviationPercent)
            .ToList();

        return Ok(new ComplianceDto(suppliers, overdue, alerts, OverdueHours));
    }
}
