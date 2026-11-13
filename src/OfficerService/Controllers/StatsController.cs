using AgriConnect.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;

namespace OfficerService.Controllers;

[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly OfficerDbContext _db;

    public StatsController(OfficerDbContext db) => _db = db;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Get()
    {
        var total = await _db.Verifications.CountAsync();
        var pending = await _db.Verifications.CountAsync(v => v.Status == "Pending");
        return Ok(new ServiceStatsDto("Officer", total, pending, total - pending));
    }
}
