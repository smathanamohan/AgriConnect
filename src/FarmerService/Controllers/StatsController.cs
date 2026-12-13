using AgriConnect.Shared.Dtos;
using FarmerService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Controllers
{
    // Used by the Admin service for Analytics and Monitoring
    [ApiController]
    [Route("api/stats")]
    public class StatsController : ControllerBase
    {
        private readonly FarmerDbContext _context;

        public StatsController(FarmerDbContext context) => _context = context;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Get()
        {
            var total = await _context.FarmerRequests.CountAsync();
            var pending = await _context.FarmerRequests.CountAsync(r => r.Status == "Pending");
            var approved = await _context.FarmerRequests.CountAsync(r => r.Status == "Approved");
            return Ok(new ServiceStatsDto("Farmer", total, pending, approved));
        }
    }
}
