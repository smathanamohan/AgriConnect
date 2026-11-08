using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AdminService.Models;
using AgriConnect.Shared.Security;
using Microsoft.IdentityModel.Tokens;

namespace AdminService.Services;

public class TokenService
{
    private readonly JwtSettings _jwt;

    public TokenService(IConfiguration config)
    {
        _jwt = config.GetSection("Jwt").Get<JwtSettings>()!;
    }

    public (string Token, DateTime Expires) CreateToken(User user)
    {
        var claims = new[]
        {
            new Claim("userId", user.Id.ToString()),
            new Claim("name", user.Name),
            new Claim("role", user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

        var token = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, expires: expires, signingCredentials: creds);
        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
