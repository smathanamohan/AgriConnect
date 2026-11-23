namespace AdminService.Models;

public record RegisterRequest(string Name, string Email, string Password, string Role);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, int UserId, string Name, string Role, DateTime ExpiresAt);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
