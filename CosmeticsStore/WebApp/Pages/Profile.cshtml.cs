using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Entity;
using System.Security.Claims;
using Manager;
using Microsoft.AspNetCore.Identity;
using ModelsWeb;
namespace WebApp.Pages
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    public class ProfileModel : PageModel
    {
        private readonly UserManager userManager;

        public UserEntity UserProfile { get;  set; } 

        public ProfileModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        public void OnGet()
        {
            
            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int id))
            {
                
                UserProfile = userManager.GetUserById(id);
            }
        }
    }
}
