using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SupplierService.Data;
using SupplierService.Models;

namespace SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FarmerRequestsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FarmerRequestsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetFarmerRequests()
        {
            var requests = await _context.FarmerRequests.ToListAsync();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFarmerRequest(int id)
        {
            var request = await _context.FarmerRequests.FindAsync(id);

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