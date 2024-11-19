using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Threading.Tasks;
using Manager;
using Entity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using ModelsWeb;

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
            if(userEntity.Id==null || userEntity.Id==0)
            {
                throw new Exception();
            }
            var claims = new List<Claim>
            {
                new Claim("Id", userEntity.Id.ToString()),
                
                new Claim(ClaimTypes.Email, userEntity.Email),
                new Claim(ClaimTypes.Role, userEntity.UserRole.ToString())
            };

       
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

           
            return RedirectToPage("/Index"); 
        }
    }
}
