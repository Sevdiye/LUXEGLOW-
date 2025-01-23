using ModelsWeb;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Manager;
using Entity;
using Manager.EmailStrategy;

namespace WebApp.Pages
{
    public class SignupModel : PageModel
    {
        private readonly UserManager userManager;
        private readonly IEmailStrategy emailStrategy;

        [BindProperty]
        public RegistrationDTO Registration { get; set; }

        public SignupModel(UserManager userManager)
        {
            this.userManager = userManager;
            this.emailStrategy = new RegistrationEmailStrategy();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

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

                var createdUser = userManager.GetUserByEmail(Registration.EmailAddress);

                if (createdUser != null)
                {
                    emailStrategy.SendEmail(createdUser, null);  
                }

                TempData["SuccessMessage"] = "Thank you for registering! A confirmation email has been sent to your email address. Now you can login";
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Registration.EmailAddress", ex.Message);
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}

