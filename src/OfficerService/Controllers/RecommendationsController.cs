using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;

namespace OfficerService.Controllers;

[ApiController]
[Route("api/recommendations")]
public class RecommendationsController : ControllerBase
{
    private readonly OfficerDbContext _db;

    public RecommendationsController(OfficerDbContext db) => _db = db;

    [HttpPost]
    [Authorize(Roles = "Officer")]
    public async Task<IActionResult> Create(CreateRecommendationRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Message))
            return BadRequest(new { message = "Message is required." });

        var rec = new Recommendation
        {
            RequestId = req.RequestId,
            FarmerId = req.FarmerId,
            Message = req.Message,
            OfficerId = int.Parse(User.FindFirst("userId")!.Value)
        };
        _db.Recommendations.Add(rec);
        await _db.SaveChangesAsync();
        return Ok(rec);
    }

    // GET /api/recommendations/mine : recommendations written by the logged-in officer
    [HttpGet("mine")]
    [Authorize(Roles = "Officer")]
    public async Task<IActionResult> Mine()
    {
        var me = int.Parse(User.FindFirst("userId")!.Value);
        var list = await _db.Recommendations
            .AsNoTracking()
            .Where(r => r.OfficerId == me)
            .OrderByDescending(r => r.CreatedAt)
            .Take(100)
            .ToListAsync();
        return Ok(list);
    }

    [HttpGet("request/{requestId:int}")]
    [Authorize]
    public async Task<IActionResult> GetForRequest(int requestId)
    {
        var list = await _db.Recommendations
            .Where(r => r.RequestId == requestId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return Ok(list);
    }
}
