using FarmerService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    // Endpoints other services call (Supplier and Officer).
    // Kept in its own file so FarmersController stays unchanged.
    [ApiController]
    [Authorize]
    public class IntegrationController : ControllerBase
    {
        private readonly FarmerDbContext _context;

        public IntegrationController(FarmerDbContext context)
        {
            _context = context;
        }

        // Supplier service: every farmer supply request, newest first, with the farmer's name
        [HttpGet("api/Farmers/requests/open")]
        public async Task<IActionResult> GetOpenRequests()
        {
            var requests = await (
                from r in _context.FarmerRequests
                join f in _context.Farmers on r.FarmerId equals f.FarmerId into fj
                from f in fj.DefaultIfEmpty()
                orderby r.RequestId descending
                select new
                {
                    r.RequestId,
                    r.FarmerId,
                    FarmerName = f != null ? f.FullName : null,
                    r.ItemName,
                    r.Quantity,
                    r.Unit,
                    r.DeliveryLocation,
                    r.PreferredDate,
                    r.Status
                }).ToListAsync();

            return Ok(requests);
        }

        public record EnsureFarmer(int FarmerId, string FullName, string Email);

        // ClientApp: make sure the logged-in farmer (Admin service user id) has a row in Farmers,
        // so requests and crop listings can be saved for a newly registered farmer.
        [HttpPost("api/Farmers/ensure")]
        public async Task<IActionResult> Ensure(EnsureFarmer farmer)
        {
            if (farmer.FarmerId <= 0)
                return BadRequest("Invalid farmer id.");

            if (await _context.Farmers.AnyAsync(f => f.FarmerId == farmer.FarmerId))
                return Ok(new { farmer.FarmerId, created = false });

            if (await _context.Farmers.AnyAsync(f => f.Email == farmer.Email))
                return Conflict("This email already belongs to another farmer record.");

            await _context.Database.ExecuteSqlInterpolatedAsync($@"
SET IDENTITY_INSERT dbo.Farmers ON;
INSERT INTO dbo.Farmers (FarmerId, FullName, Email, PhoneNumber, PasswordHash, Address, CreatedAt)
VALUES ({farmer.FarmerId}, {farmer.FullName}, {farmer.Email}, '', '', NULL, SYSDATETIME());
SET IDENTITY_INSERT dbo.Farmers OFF;");

            return Ok(new { farmer.FarmerId, created = true });
        }

        public record StatusUpdate(string Status);

        // Officer service: after a quotation for this request is approved, mark the request Approved.
        // A rejected quotation leaves the request Pending so other suppliers can still quote.
        [HttpPut("api/requests/{requestId:int}/status")]
        public async Task<IActionResult> UpdateStatus(int requestId, StatusUpdate update)
        {
            var request = await _context.FarmerRequests.FindAsync(requestId);

            if (request == null)
                return NotFound("Farmer request not found.");

            if (string.Equals(update.Status, "Approved", StringComparison.OrdinalIgnoreCase))
            {
                request.Status = "Approved";
                await _context.SaveChangesAsync();
            }

            return Ok(new { request.RequestId, request.Status });
        }
    }
}
