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
    public class QuotationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public QuotationsController(AppDbContext context)
        {
            _context = context;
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
            _context.Quotations.Add(quotation);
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