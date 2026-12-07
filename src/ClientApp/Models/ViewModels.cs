using System.ComponentModel.DataAnnotations;

namespace ClientApp.Models;

public class LoginVm
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class RegisterVm
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, MinLength(6, ErrorMessage = "Password must be at least 6 characters."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Please confirm the password."), DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";

    [Required]
    public string Role { get; set; } = "Farmer";
}

public class DecisionVm
{
    public int Id { get; set; }

    [Required]
    public string Status { get; set; } = "Approved";

    [StringLength(500)]
    public string? Remarks { get; set; }
}

public class RecommendationVm
{
    [Required, Range(1, int.MaxValue)]
    public int RequestId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int FarmerId { get; set; }

    [Required, StringLength(1000)]
    public string Message { get; set; } = "";
}

// ---- Shapes returned by the services (read only) ----
public record AuthVm(string Token, int UserId, string Name, string Role, DateTime ExpiresAt);

public record UserVm(int Id, string Name, string Email, string Role, bool IsActive, DateTime CreatedAt);

public record RoleCountVm(string Role, int Total, int Active);

public record ServiceStatsVm(string Service, bool Available, int TotalRecords, int Pending, int Completed, string? Error);

public record AnalyticsVm(
    int TotalUsers, int ActiveUsers, int InactiveUsers,
    List<RoleCountVm> UsersByRole, List<ServiceStatsVm> Services, DateTime GeneratedAt);

public record VerificationVm(
    int Id, int RequestId, int QuotationId, int SupplierId, int FarmerId,
    string ItemName, decimal TotalPrice, string? SupplierNotes,
    string Status, string? Remarks, int? OfficerId, DateTime CreatedAt, DateTime? DecidedAt);
