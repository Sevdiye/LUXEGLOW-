using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Manager;
using Entity;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using ModelsWeb;
using DataAcceessLayer;

namespace WebApp.Pages
{
    public class EditProfileModel : PageModel
    {
        private readonly UserManager userManager;
        private readonly IUserDAO userDAO;

        [BindProperty]
        public UpdateAccountDTO UserProfile { get; set; }

        public EditProfileModel(UserManager userManager, IUserDAO userDAO)
        {
            this.userManager = userManager;
            this.userDAO = userDAO;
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
                    if (UserProfile.EmailAddress != null && UserProfile.EmailAddress != user.Email)
                    {

                        if (userDAO.IsEmailInUse(UserProfile.EmailAddress) && UserProfile.EmailAddress != user.Email)
                        {
                            ModelState.AddModelError("UserProfile.EmailAddress", "The email is already in use by another user");
                            return Page();
                        }

                        try
                        {
                            UserEntity updatedUserInfo = new UserEntity(
                                id: user.Id,
                                firstName: user.FirstName,
                                lastName: user.LastName,
                                phoneNumber: user.PhoneNumber,
                                email: UserProfile.EmailAddress,
                                password: user.Password,
                                passwordSalt: user.PasswordSalt,
                                address: user.Address,
                                userRole: user.UserRole
                            );

                            userManager.UpdateUser(updatedUserInfo);

                            if (UserProfile.EmailAddress != user.Email)
                            {
                                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                                ModelState.AddModelError("UserProfile.EmailAddress", "Your email address has been changed. Please log in again.");
                                return RedirectToPage("/Login");
                            }

                            return RedirectToPage("/Profile");
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("Registration.EmailAddress", ex.Message);
                            return Page();
                        }
                    }

                    UserEntity updatedUserInfoWithoutEmail = new UserEntity(
                        id: user.Id,
                        firstName: user.FirstName,
                        lastName: user.LastName,
                        phoneNumber: user.PhoneNumber,
                        email: user.Email,
                        password: user.Password,
                        passwordSalt: user.PasswordSalt,
                        address: user.Address,
                        userRole: user.UserRole
                    );

                    try
                    {
                        userManager.UpdateUser(updatedUserInfoWithoutEmail);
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
