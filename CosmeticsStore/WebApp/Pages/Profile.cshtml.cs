using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Entity;
using System.Security.Claims;
using Manager;
using Microsoft.AspNetCore.Identity;
using Models;
namespace WebApp.Pages
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    public class ProfileModel : PageModel
    {
        private readonly UserManager userManager;

        public ProfileModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        public void OnGet()
        {

            
        }
    }
}
