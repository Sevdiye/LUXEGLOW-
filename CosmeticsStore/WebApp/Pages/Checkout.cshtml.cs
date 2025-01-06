using Manager.EmailStrategy; // Add this for accessing your Email Strategy
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Entity;
using System.Security.Claims;
using Manager;

namespace WebApp.Pages
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    public class CheckoutModel : PageModel
    {
        private readonly ILogger<CheckoutModel> logger;
        private readonly OrderManager orderManager;
        private readonly UserManager userManager;
        private readonly IEmailStrategy emailStrategy;  // Inject IEmailStrategy

        public string UserAddress { get; private set; }
        public Order Cart { get; private set; }

        public CheckoutModel(ILogger<CheckoutModel> logger, OrderManager orderManager, UserManager userManager, IEmailStrategy emailStrategy)
        {
            this.logger = logger;
            this.orderManager = orderManager;
            this.userManager = userManager;
            this.emailStrategy = emailStrategy;  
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

                // Update product quantities
                foreach (var item in Cart.OrderItems)
                {
                    orderManager.UpdateProductQuantity(item.Product.Id, item.Quantity);
                }

                var currentDate = DateTime.Now;
                orderManager.UpdateOrderAddress(Cart.Id, address);
                orderManager.SetOrderDate(Cart.Id, currentDate);
                orderManager.UpdateOrderStatus(Cart.Id, OrderStatus.Pending);

                var user = userManager.GetUserById(userId);
                var subject = "Order Confirmation";
                var body = $"Dear {user.FirstName},<br><br>Your order has been successfully placed!<br><br>" +
                           $"<strong>Total Amount:</strong> ˆ{Cart.TotalAmount}<br>" +
                           $"<strong>Shipping Address:</strong> {address}<br>" +
                           $"<strong>Order Date:</strong> {currentDate.ToString("yyyy-MM-dd")}<br><br>" + 
                           "Thank you for shopping with us!";

                emailStrategy.SendEmail(user.Email, subject, body);  // Send confirmation email

                TempData["SuccessMessage"] = "Your order has been placed successfully!";
                return RedirectToPage("/Index");
            }

            return RedirectToPage("/Error");
        }
    }
}
