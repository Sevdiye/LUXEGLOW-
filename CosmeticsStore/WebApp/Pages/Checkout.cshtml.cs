using Manager.EmailStrategy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Entity;
using System.Security.Claims;
using Manager;

namespace WebApp.Pages
{
    [Authorize(Roles = nameof(UserRole.Customer) + "," + nameof(UserRole.Admin))]
    public class CheckoutModel : PageModel
    {
        private readonly ILogger<CheckoutModel> logger;
        private readonly OrderManager orderManager;
        private readonly UserManager userManager;
        private readonly IEmailStrategy emailStrategy; 

        public string UserAddress { get; private set; }
        public Order Cart { get; private set; }

        public CheckoutModel(ILogger<CheckoutModel> logger, OrderManager orderManager, UserManager userManager)
        {
            this.logger = logger;
            this.orderManager = orderManager;
            this.userManager = userManager;
            this.emailStrategy = new OrderConfirmationStrategy();
        }

        public IActionResult OnGet()
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                Cart = orderManager.GetCartByUserId(userId);

                if (Cart == null)
                {
                    logger.LogWarning("No active cart found for user {UserId}", userId);
                    return RedirectToPage("/Cart");
                }

                UserEntity user = userManager.GetUserById(userId);
                UserAddress = user?.Address;

                return Page();
            }

            return RedirectToPage("/Error");
        }

        public IActionResult OnPost(string address)
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                Cart = orderManager.GetCartByUserId(userId);

                if (Cart == null)
                {
                    logger.LogWarning("No active cart found for user {UserId}", userId);
                    return RedirectToPage("/Cart");
                }

                foreach (var item in Cart.OrderItems)
                {
                    orderManager.UpdateProductQuantity(item.Product.Id, item.Quantity);
                }

                DateTime currentDate = DateTime.Now;
                orderManager.UpdateOrderAddress(Cart.Id, address);
                orderManager.SetOrderDate(Cart.Id, currentDate);
                orderManager.UpdateOrderStatus(Cart.Id, OrderStatus.Pending);

                UserEntity user = userManager.GetUserById(userId);
                emailStrategy.SendEmail(user, Cart);

                TempData["SuccessMessage"] = "Your order has been placed successfully!";
                return RedirectToPage("/Index");
            }

            return RedirectToPage("/Error");
        }
    }
}
