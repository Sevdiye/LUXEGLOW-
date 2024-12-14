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
               

                TempData["SuccessMessage"] = "Thank you for registering! Now you can log in.";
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
