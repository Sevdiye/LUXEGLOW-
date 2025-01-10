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

        public SignupModel(UserManager userManager, IEmailStrategy emailStrategy)
        {
            this.userManager = userManager;
            this.emailStrategy = emailStrategy;
        }

        public void OnGet()
        {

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

            //    // Send confirmation email
            //    var subject = "Welcome to LuxeGlow!";
            //    var body = $@"
            //<p>Dear {Registration.FirstName},</p>
            //<p>Thank you for registering at LuxeGlow.</p>
            //<p>You can now log in and enjoy our services.</p>
            //<p>Best regards, <br/> LuxeGlow Team</p>";

            //    emailStrategy.SendEmail(Registration.EmailAddress, subject, body);

            //    TempData["SuccessMessage"] = "Thank you for registering! A confirmation email has been sent to your email address. Now you can login";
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
