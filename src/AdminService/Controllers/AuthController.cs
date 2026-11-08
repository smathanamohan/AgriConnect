using AdminService.Data;
using AdminService.Models;
using AdminService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private static readonly string[] SelfRegisterRoles = { "Farmer", "Supplier", "Officer" };

    private readonly AdminDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AdminDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (!SelfRegisterRoles.Contains(req.Role))
            return BadRequest(new { message = "Role must be Farmer, Supplier or Officer." });

        if (string.IsNullOrWhiteSpace(req.Email) || req.Password.Length < 6)
            return BadRequest(new { message = "Valid email and password (min 6 chars) required." });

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

        var (token, expires) = _tokens.CreateToken(user);
        return Ok(new AuthResponse(token, user.Id, user.Name, user.Role, expires));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        if (!user.IsActive)
            return Unauthorized(new { message = "Account is deactivated." });

        var (token, expires) = _tokens.CreateToken(user);
        return Ok(new AuthResponse(token, user.Id, user.Name, user.Role, expires));
    }
}
