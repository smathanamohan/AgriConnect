using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SupplierService.Data;
using SupplierService.Models;
using SupplierService.Services;

namespace SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QuotationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PeerServices _peers;

        public QuotationsController(AppDbContext context, PeerServices peers)
        {
            _context = context;
            _peers = peers;
        }

        [HttpGet]
        public async Task<IActionResult> GetQuotations()
        {
            var quotations = await _context.Quotations.ToListAsync();
            return Ok(quotations);
        }

        // Farmer pages: quotations an officer has approved (the farmer only ever sees verified prices)
        [HttpGet("approved")]
        public async Task<IActionResult> GetApproved()
        {
            var approved = await _context.Quotations
                .Where(q => q.QuotationStatus == "Approved")
                .ToListAsync();
            return Ok(approved);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuotation(int id)
        {
            var quotation = await _context.Quotations.FindAsync(id);

            if (quotation == null)
                return NotFound();

            return Ok(quotation);
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuotation(Quotation quotation)
        {
            quotation.QuotationStatus = "Pending";
            quotation.CreatedAt ??= DateTime.Now;

            _context.Quotations.Add(quotation);
            await _context.SaveChangesAsync();

            // Send the new quotation to the Agriculture Officer for price verification
            var farmerRequest = await _peers.GetRawFarmerRequestAsync(quotation.RequestId, Request.Headers.Authorization.ToString());
            int.TryParse(User.FindFirst("userId")?.Value, out var supplierId);

            var sent = await _peers.SubmitToOfficerAsync(
                quotation,
                supplierId,
                farmerRequest?.FarmerId ?? 0,
                Request.Headers.Authorization.ToString());

            if (!sent)
            {
                quotation.QuotationStatus = "Not sent";
                await _context.SaveChangesAsync();
            }

            return Ok(quotation);
        }

        // Supplier: send (again) a quotation the Officer service has not received
        [HttpPost("{id}/resubmit")]
        public async Task<IActionResult> Resubmit(int id)
        {
            var quotation = await _context.Quotations.FindAsync(id);

            if (quotation == null)
                return NotFound();

            if (quotation.QuotationStatus is "Approved" or "Rejected")
                return BadRequest("An officer has already decided on this quotation.");

            var bearer = Request.Headers.Authorization.ToString();
            var farmerRequest = await _peers.GetRawFarmerRequestAsync(quotation.RequestId, bearer);
            int.TryParse(User.FindFirst("userId")?.Value, out var supplierId);

            var sent = await _peers.SubmitToOfficerAsync(quotation, supplierId, farmerRequest?.FarmerId ?? 0, bearer);
            quotation.QuotationStatus = sent ? "Pending" : "Not sent";
            await _context.SaveChangesAsync();

            return Ok(quotation);
        }

        // Called by the Officer service after an officer approves or rejects the quotation
        [HttpPut("{id}/verification")]
        [Authorize(Roles = "Officer,Admin")]
        public async Task<IActionResult> SetVerification(int id, VerificationResult result)
        {
            var quotation = await _context.Quotations.FindAsync(id);

            if (quotation == null)
                return NotFound();

            quotation.QuotationStatus = result.Status;
            await _context.SaveChangesAsync();

            return Ok(quotation);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuotation(int id, Quotation quotation)
        {
            if (id != quotation.QuotationId)
                return BadRequest();

            var existing = await _context.Quotations.FindAsync(id);
            if (existing == null)
                return NotFound();

            // Once an officer has decided, the quotation is part of the audit trail
            if (existing.QuotationStatus is "Approved" or "Rejected")
                return BadRequest($"This quotation was {existing.QuotationStatus.ToLower()} by an officer and can no longer be changed.");

            // The status is set only by the Officer service, never by the supplier
            existing.SupplierName = quotation.SupplierName;
            existing.ProductName = quotation.ProductName;
            existing.Price = quotation.Price;
            existing.AvailableQuantity = quotation.AvailableQuantity;
            existing.DeliveryEstimate = quotation.DeliveryEstimate;
            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuotation(int id)
        {
            var quotation = await _context.Quotations.FindAsync(id);

            if (quotation == null)
                return NotFound();

            if (quotation.QuotationStatus == "Approved")
                return BadRequest("An approved quotation cannot be deleted.");

            _context.Quotations.Remove(quotation);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}

namespace SupplierService.Controllers
{
    public record VerificationResult(string Status, string? Remarks);
}
