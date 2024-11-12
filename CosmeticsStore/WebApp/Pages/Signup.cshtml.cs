using Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Manager;
using Entity;

namespace WebApp.Pages
{
    public class SignupModel : PageModel
    {
        private readonly UserManager userManager;

        [BindProperty]
        public RegistrationDTO Registration { get; set; }

        public SignupModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Validate the input
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Check if the email is already in use
            if (userManager.IsEmailInUse(Registration.EmailAddress))
            {
                ModelState.AddModelError("Registration.EmailAddress", "The email is already in use by another user.");
                return Page();
            }

            // Attempt to create the user
            try
            {
                userManager.CreateCustomer(
                    Registration.FirstName,
                    Registration.LastName,
                    Registration.PhoneNumber,
                    Registration.EmailAddress,
                    Registration.Password,
                    Registration.Address,
                    UserRole.Customer
                );

                // Set success message in TempData
                TempData["SuccessMessage"] = "Registration successful! You can now log in.";
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the account. Please try again.");
                return Page();
            }

            // Redirect to the home page or login page
            return RedirectToPage("/Index");
        }
    }
}
