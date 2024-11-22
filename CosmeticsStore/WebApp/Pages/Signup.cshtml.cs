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

            
            if (userManager.IsEmailInUse(Registration.EmailAddress))
            {
                ModelState.AddModelError("Registration.EmailAddress", "The email is already in use by another user.");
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

                
                UserEntity userEntity = userManager.GetUserByEmail(Registration.EmailAddress);

               
                emailStrategy.SendEmail(userEntity, "Thank you for registering!");

                TempData["SuccessMessage"] = "Thank you for registering! Now you can log in.";
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the account. Please try again.");
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}
