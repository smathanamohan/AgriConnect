using AgriConnect.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;

namespace SupplierService.Controllers
{
    // Used by the Admin service for Analytics and Monitoring
    [ApiController]
    [Route("api/stats")]
    public class StatsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StatsController(AppDbContext context) => _context = context;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Get()
        {
            var total = await _context.Quotations.CountAsync();
            var pending = await _context.Quotations.CountAsync(q => q.QuotationStatus == "Pending" || q.QuotationStatus == "Not sent");
            return Ok(new ServiceStatsDto("Supplier", total, pending, total - pending));
        }
    }
}
