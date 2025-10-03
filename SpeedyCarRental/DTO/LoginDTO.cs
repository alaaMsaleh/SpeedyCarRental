using System.ComponentModel.DataAnnotations;

namespace SpeedyCarRental.DTO
{
    public class LoginDTo
    {
        [EmailAddress]
        [Required]
        public string Email { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
    }
}
