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

            if (!ModelState.IsValid)
            {
                return Page();
            }
         


            userManager.CreateCustomer(
                 Registration.FirstName,
                 Registration.LastName,
                 Registration.PhoneNumber,
                 Registration.EmailAddress,
                 Registration.Password,  
                 Registration.Address,
                 UserRole.Customer
             );

          

            return RedirectToPage("/Index");
        }
      
      
    }
}
