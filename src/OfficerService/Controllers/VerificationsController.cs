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
    private readonly OfficerDbContext _db;

    public VerificationsController(OfficerDbContext db) => _db = db;

    // Supplier Service sends a quotation here for verification (service-to-service)
    [HttpPost("submit")]
    [Authorize(Roles = "Supplier,Admin")]
    public async Task<IActionResult> Submit(SubmitVerificationRequest req)
    {
        if (await _db.Verifications.AnyAsync(v => v.QuotationId == req.QuotationId))
            return Conflict(new { message = "This quotation is already submitted for verification." });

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

        // TODO (integration): notify Farmer Service of the decision via HttpClient
        return Ok(v);
    }
}
