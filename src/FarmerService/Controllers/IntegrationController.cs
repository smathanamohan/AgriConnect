using FarmerService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    // Endpoints other services call (Supplier and Officer).
    // Kept in its own file so FarmersController stays unchanged.
    [ApiController]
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
