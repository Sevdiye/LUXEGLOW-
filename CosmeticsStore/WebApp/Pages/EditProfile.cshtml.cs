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
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;

namespace WebApp.Pages
{
    public class EditProfileModel : PageModel
    {
        private readonly UserManager userManager;

        [BindProperty]
        public UpdateAccountDTO UserProfile { get; set; }

        public EditProfileModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        public void OnGet()
        {
            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int id))
            {
                UserEntity user = userManager.GetUserById(id);

                UserProfile = new UpdateAccountDTO
                {
                    EmailAddress = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Address,
                };
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int id))
            {
                UserEntity user = userManager.GetUserById(id);

                if (user != null)
                {
                    // Check if the email has changed
                    if (UserProfile.EmailAddress != null && UserProfile.EmailAddress != user.Email)
                    {
                        // Check if the new email is already in use
                        if (userManager.IsEmailInUse(UserProfile.EmailAddress))
                        {
                            ModelState.AddModelError("UserProfile.EmailAddress", "This email address is already in use.");
                            return Page();
                        }

                        // Log out the user if the email has changed
                        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        ModelState.AddModelError("UserProfile.EmailAddress", "Your email address has been changed. Please log in again.");
                        return RedirectToPage("/Login");
                    }

                    // Update user info with the new profile data
                    UserEntity updatedUserInfo = new UserEntity(
                        id: user.Id,
                        firstName: user.FirstName,
                        lastName: user.LastName,
                        password: user.Password,
                        passwordSalt: user.PasswordSalt,
                        email: UserProfile.EmailAddress ?? user.Email,
                        phoneNumber: !string.IsNullOrEmpty(UserProfile.PhoneNumber) ? UserProfile.PhoneNumber : user.PhoneNumber,
                        address: UserProfile.Address ?? user.Address,
                        userRole: UserRole.Customer);

                    try
                    {
                        userManager.UpdateUser(updatedUserInfo);
                        return RedirectToPage("/Profile");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User not found.");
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
