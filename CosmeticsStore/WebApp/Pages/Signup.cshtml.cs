using Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class SignupModel : PageModel
    {
        [BindProperty]
        public RegistrationDTO Registration { get; set; }
        public void OnGet()
        {
        }

    }
}
