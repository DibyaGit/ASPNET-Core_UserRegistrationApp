using System.ComponentModel.DataAnnotations;

namespace UserRegistrationApp.Models
{
    public class UserRegistration
    {
        [Required(ErrorMessage = "Please enter a username.")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Please enter a password.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Please confirm your password.")]
        [MatchPassword]
        public string? ConfirmPassword { get; set; }
    }
}