using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Models;

namespace WebApp.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginDTO Login { get; set; }

        public void OnGet()
        {
        }
        public void OnPost()
        {
         
        }
    }
}
