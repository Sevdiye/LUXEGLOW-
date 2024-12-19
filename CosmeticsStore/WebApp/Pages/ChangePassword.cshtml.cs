using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Manager;
using ModelsWeb;
using Entity;
using Microsoft.AspNetCore.Authorization;

namespace WebApp.Pages
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    public class ChangePasswordModel : PageModel
    {
        private readonly UserManager userManager;

        [BindProperty]
        public ChangePasswordDTO PasswordModel { get; set; }

        public ChangePasswordModel(UserManager userManager)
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

            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int id))
            {
                var user = userManager.GetUserById(id);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "User not found.");
                    return Page();
                }

           
                if (!user.IsPassCorrect(PasswordModel.CurrentPassword))
                {
                    ModelState.AddModelError("PasswordModel.CurrentPassword", "Current password is incorrect.");
                    return Page();
                }

             
                user.ChangePassword(PasswordModel.CurrentPassword, PasswordModel.NewPassword);
                try
                {
                    userManager.UpdateUser(user);
                    TempData["SuccessMessage"] = "Password updated successfully.";
                    return RedirectToPage("/Profile");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid user ID.");
            }

            return Page();
        }
    }
}
