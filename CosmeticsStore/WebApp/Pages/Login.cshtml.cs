using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Threading.Tasks;
using Manager;
using Entity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Models;

namespace WebApp.Pages
{
    public class LoginModel : PageModel
    {
        private readonly UserManager userManager;

        [BindProperty]
        public LoginDTO Login { get; set; }

        public LoginModel(UserManager userManager)
        {
            this.userManager = userManager; 
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userEntity = userManager.FindUser(Login.EmailAddress, Login.Password);

            if (userEntity == null)
            {
                ModelState.AddModelError("Password", "Wrong credentials.");
                return Page();
            }

            
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userEntity.Email),
                new Claim(ClaimTypes.GivenName, userEntity.FirstName),
                new Claim(ClaimTypes.Surname, userEntity.LastName),
                new Claim(ClaimTypes.Role, userEntity.UserRole.ToString())
            };

       
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

           
            return RedirectToPage("/Index"); 
        }
    }
}
