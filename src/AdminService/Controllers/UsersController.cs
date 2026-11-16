using AdminService.Data;
using AdminService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private static readonly string[] AllRoles = { "Farmer", "Supplier", "Officer", "Admin" };

    private readonly AdminDbContext _db;

    public UsersController(AdminDbContext db) => _db = db;

    // GET /api/users?role=Farmer&isActive=true&search=mathan
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? role, [FromQuery] bool? isActive, [FromQuery] string? search)
    {
        var query = _db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.Role == role);

        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u => u.Name.Contains(search) || u.Email.Contains(search));

        var users = await query
            .OrderBy(u => u.Id)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role, u.IsActive, u.CreatedAt))
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        return user is null ? NotFound() : Ok(UserDto.From(user));
    }

    // Admin creates any account (including Officer / Admin)
    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest req)
    {
        if (!AllRoles.Contains(req.Role))
            return BadRequest(new { message = "Role must be Farmer, Supplier, Officer or Admin." });

        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Name) || req.Password.Length < 6)
            return BadRequest(new { message = "Name, valid email and password (min 6 chars) required." });

        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            return Conflict(new { message = "Email already registered." });

        var user = new User
        {
            Name = req.Name,
            Email = req.Email,
            Role = req.Role,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, UserDto.From(user));
    }

    // PUT /api/users/{id}/status   body: { "isActive": false }
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, SetStatusRequest req)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();

        var currentUserId = int.Parse(User.FindFirst("userId")!.Value);
        if (user.Id == currentUserId && !req.IsActive)
            return BadRequest(new { message = "You cannot deactivate your own account." });

        user.IsActive = req.IsActive;
        await _db.SaveChangesAsync();

        return Ok(UserDto.From(user));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();

        var currentUserId = int.Parse(User.FindFirst("userId")!.Value);
        if (user.Id == currentUserId)
            return BadRequest(new { message = "You cannot delete your own account." });

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
