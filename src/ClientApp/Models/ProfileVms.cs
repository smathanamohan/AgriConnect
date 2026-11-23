using System.ComponentModel.DataAnnotations;

namespace ClientApp.Models;

public record ProfileVm(int Id, string Name, string Email, string Role, bool IsActive, DateTime CreatedAt);

public class ChangePasswordVm
{
    [Required(ErrorMessage = "Enter your current password.")]
    [DataType(DataType.Password), Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "Enter a new password.")]
    [MinLength(6, ErrorMessage = "The new password must be at least 6 characters.")]
    [DataType(DataType.Password), Display(Name = "New password")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Repeat the new password.")]
    [Compare(nameof(NewPassword), ErrorMessage = "The two passwords do not match.")]
    [DataType(DataType.Password), Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = "";
}
