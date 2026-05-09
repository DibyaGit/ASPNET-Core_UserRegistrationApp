using System.ComponentModel.DataAnnotations;

namespace UserRegistrationApp.Models
{
    // The ": ValidationAttribute" part tells the system "This is a custom rule!"
    public class MatchPasswordAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Step A: We grab the whole registration form so we can look at all the answers
            var form = (UserRegistration)validationContext.ObjectInstance;

            // Step B: We check if the Password and ConfirmPassword are NOT the same
            if (form.Password != form.ConfirmPassword)
            {
                // If they don't match, we return an error message
                return new ValidationResult("Passwords do not match. Please try again.");
            }

            // Step C: If we get here, it means they matched perfectly!
            return ValidationResult.Success;
        }
    }
}