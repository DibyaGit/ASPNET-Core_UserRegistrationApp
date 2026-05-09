using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UserRegistrationApp.Models;

namespace UserRegistrationApp.Pages
{
    public class RegisterModel : PageModel
    {
        // This line links our page to the blueprint we made earlier!
        // [BindProperty] tells the system: "When the user types in the form, put their answers right into this blueprint."
        [BindProperty]
        public UserRegistration RegistrationForm { get; set; } = new UserRegistration();

        // This runs when the page first loads. 
        public void OnGet()
        {
        }

        // This runs the moment the user clicks the "Submit" button.
        public IActionResult OnPost()
        {
            // We check: Did they pass all the sticky-note rules we made?
            if (ModelState.IsValid)
            {
                // If they followed all rules, we redirect them to the home page (Index)
                return RedirectToPage("/Index");
            }

            // If they broke a rule (like a short password), we reload this exact page 
            // so they can see the error messages and try again.
            return Page();
        }
    }
}