using System.Net.Http.Headers;
using AgriConnect.Shared.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;

namespace OfficerService.Controllers;

[ApiController]
[Route("api/verifications")]
public class VerificationsController : ControllerBase
{
    private static readonly HttpClient Peer = new() { Timeout = TimeSpan.FromSeconds(5) };

    private readonly OfficerDbContext _db;
    private readonly IConfiguration _config;

    public VerificationsController(OfficerDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // Supplier Service sends a quotation here for verification (service-to-service)
    [HttpPost("submit")]
    [Authorize(Roles = "Supplier,Admin")]
    public async Task<IActionResult> Submit(SubmitVerificationRequest req)
    {
        var existing = await _db.Verifications.FirstOrDefaultAsync(v => v.QuotationId == req.QuotationId);
        if (existing != null)
        {
            // Same quotation sent twice (e.g. a retry): nothing to do
            if (existing.RequestId == req.RequestId && existing.SupplierId == req.SupplierId
                && existing.TotalPrice == req.TotalPrice)
                return Conflict(new { message = "This quotation is already submitted for verification." });

            // Same id but different details: an old record from before the Supplier database was reset
            return UnprocessableEntity(new
            {
                message = $"Quotation id {req.QuotationId} already exists in the Officer database with different details."
            });
        }

        var verification = new Verification
        {
            RequestId = req.RequestId,
            QuotationId = req.QuotationId,
            SupplierId = req.SupplierId,
            FarmerId = req.FarmerId,
            ItemName = req.ItemName,
            TotalPrice = req.TotalPrice,
            SupplierNotes = req.SupplierNotes,
            Status = VerificationStatus.Pending.ToString()
        };
        _db.Verifications.Add(verification);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = verification.Id }, verification);
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Officer")]
    public async Task<IActionResult> GetPending()
    {
        var pending = await _db.Verifications
            .Where(v => v.Status == VerificationStatus.Pending.ToString())
            .OrderBy(v => v.CreatedAt)
            .ToListAsync();
        return Ok(pending);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Officer,Admin")]
    public async Task<IActionResult> GetById(int id)
    {
        var v = await _db.Verifications.FindAsync(id);
        return v is null ? NotFound() : Ok(v);
    }

    [HttpPut("{id:int}/decision")]
    [Authorize(Roles = "Officer")]
    public async Task<IActionResult> Decide(int id, DecisionRequest req)
    {
        if (!Enum.TryParse<VerificationStatus>(req.Status, true, out var status)
            || status == VerificationStatus.Pending)
            return BadRequest(new { message = "Status must be 'Approved' or 'Rejected'." });

        var v = await _db.Verifications.FindAsync(id);
        if (v is null) return NotFound();

        if (v.Status != VerificationStatus.Pending.ToString())
            return Conflict(new { message = "This verification already has a decision." });

        v.Status = status.ToString();
        v.Remarks = req.Remarks;
        v.OfficerId = int.Parse(User.FindFirst("userId")!.Value);
        v.DecidedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        
        await NotifyAsync(v);
        return Ok(v);
    }

    private async Task NotifyAsync(Verification v)
    {
        var auth = Request.Headers.Authorization.ToString();
        var supplierUrl = _config["Services:Supplier"] ?? "http://localhost:5002";
        var farmerUrl = _config["Services:Farmer"] ?? "http://localhost:5001";

        await SendAsync(HttpMethod.Put, $"{supplierUrl}/api/quotations/{v.QuotationId}/verification",
            new { status = v.Status, remarks = v.Remarks }, auth);
        await SendAsync(HttpMethod.Put, $"{farmerUrl}/api/requests/{v.RequestId}/status",
            new { status = v.Status }, auth);
    }

    private static async Task SendAsync(HttpMethod method, string url, object body, string auth)
    {
        try
        {
            using var msg = new HttpRequestMessage(method, url) { Content = JsonContent.Create(body) };
            msg.Headers.Authorization = AuthenticationHeaderValue.Parse(auth);
            using var res = await Peer.SendAsync(msg);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { }
    }
}
