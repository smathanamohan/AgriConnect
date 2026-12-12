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
    public class SupplierProfilesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SupplierProfilesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfiles()
        {
            var profiles = await _context.SupplierProfiles.ToListAsync();

            return Ok(profiles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var profile = await _context.SupplierProfiles.FindAsync(id);

            if (profile == null)
                return NotFound();

            return Ok(profile);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProfile(SupplierProfile profile)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.SupplierProfiles.Add(profile);

            await _context.SaveChangesAsync();

            return Ok(profile);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProfile(int id, SupplierProfile profile)
        {
            if (id != profile.SupplierProfileId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingProfile = await _context.SupplierProfiles.FindAsync(id);

            if (existingProfile == null)
                return NotFound();

            existingProfile.SupplierName = profile.SupplierName;
            existingProfile.SupplierCode = profile.SupplierCode;
            existingProfile.BusinessName = profile.BusinessName;
            existingProfile.BusinessType = profile.BusinessType;
            existingProfile.BusinessAddress = profile.BusinessAddress;
            existingProfile.PhoneNumber = profile.PhoneNumber;
            existingProfile.Email = profile.Email;
            existingProfile.ContactAddress = profile.ContactAddress;

            await _context.SaveChangesAsync();

            return Ok(existingProfile);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProfile(int id)
        {
            var profile = await _context.SupplierProfiles.FindAsync(id);

            if (profile == null)
                return NotFound();

            _context.SupplierProfiles.Remove(profile);

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
