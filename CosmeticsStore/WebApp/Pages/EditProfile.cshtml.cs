using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Entity;
using System.Security.Claims;
using Manager;
using Microsoft.AspNetCore.Identity;
using ModelsWeb;
using System.Net;
namespace WebApp.Pages
{
    public class EditProfileModel : PageModel
    {
        private readonly UserManager userManager;

      //  [BindProperty]
        public UserEntity UserProfile { get; set; }

        public EditProfileModel(UserManager userManager)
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

        public IActionResult OnPost()
        {
            //if (!ModelState.IsValid)
            //{
            //    return Page();
            //}

            //var userIdClaim = User.FindFirstValue("Id");
            //if (int.TryParse(userIdClaim, out int id))
            //{
            //    var existingUser = userManager.GetUserById(id);
            //    if (existingUser != null)
            //    {
                   
            //        userManager.UpdateUser(existingUser);
            //    }
            //}

            return RedirectToPage("/Profile");
        }
    }
}
