namespace AdminService.Models;

public record UserDto(int Id, string Name, string Email, string Role, bool IsActive, DateTime CreatedAt)
{
    public static UserDto From(User u) => new(u.Id, u.Name, u.Email, u.Role, u.IsActive, u.CreatedAt);
}

public record SetStatusRequest(bool IsActive);

public record CreateUserRequest(string Name, string Email, string Password, string Role);

public record RoleCount(string Role, int Total, int Active);

public record ServiceStatsResult(string Service, bool Available, int TotalRecords, int Pending, int Completed, string? Error);

public record AnalyticsResponse(
    int TotalUsers,
    int ActiveUsers,
    int InactiveUsers,
    List<RoleCount> UsersByRole,
    List<ServiceStatsResult> Services,
    DateTime GeneratedAt);
