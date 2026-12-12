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
    public class FarmerRequestsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PeerServices _peers;

        public FarmerRequestsController(AppDbContext context, PeerServices peers)
        {
            _context = context;
            _peers = peers;
        }

        // Farmer requests now come live from the Farmer service (its database owns them).
        // If the Farmer service is stopped, the locally stored requests are shown instead.
        [HttpGet]
        public async Task<IActionResult> GetFarmerRequests()
        {
            var live = await _peers.GetFarmerRequestsAsync(Request.Headers.Authorization.ToString());
            if (live != null)
                return Ok(live.OrderByDescending(r => r.RequestId));

            var requests = await _context.FarmerRequests.ToListAsync();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFarmerRequest(int id)
        {
            var live = await _peers.GetFarmerRequestsAsync(Request.Headers.Authorization.ToString());
            var request = live != null
                ? live.FirstOrDefault(r => r.RequestId == id)
                : await _context.FarmerRequests.FindAsync(id);

            if (request == null)
                return NotFound();

            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFarmerRequest(FarmerRequest request)
        {
            _context.FarmerRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(request);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFarmerRequest(int id, FarmerRequest request)
        {
            if (id != request.RequestId)
                return BadRequest();

            if (!await _context.FarmerRequests.AnyAsync(r => r.RequestId == id))
                return BadRequest("This request belongs to the Farmer service. Send a quotation for it instead.");

            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(request);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFarmerRequest(int id)
        {
            var request = await _context.FarmerRequests.FindAsync(id);

            if (request == null)
                return NotFound();

            _context.FarmerRequests.Remove(request);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
