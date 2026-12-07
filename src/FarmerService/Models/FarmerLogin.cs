
using System.ComponentModel.DataAnnotations;

namespace FarmerService.Models
{
    public class FarmerLogin
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
