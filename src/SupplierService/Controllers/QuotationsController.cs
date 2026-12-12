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
            var farmerRequest = await _peers.GetRawFarmerRequestAsync(quotation.RequestId);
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

            _context.Entry(quotation).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(quotation);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuotation(int id)
        {
            var quotation = await _context.Quotations.FindAsync(id);

            if (quotation == null)
                return NotFound();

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
