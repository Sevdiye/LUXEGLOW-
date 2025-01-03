using Entity;
using Manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApp.Pages
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    public class CartModel : PageModel
    {
        private readonly ILogger<CartModel> logger;
        private readonly OrderManager orderManager;
        private readonly ProductManager productManager;

        public Order Cart { get; private set; }
        public List<OrderItem> CartItems => Cart?.OrderItems;

        public CartModel(ILogger<CartModel> logger, OrderManager orderManager, ProductManager productManager)
        {
            this.logger = logger;
            this.orderManager = orderManager;
            this.productManager = productManager;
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
                }

                return Page();
            }

            return RedirectToPage("/Error");
        }

        public IActionResult OnPostRemove(int orderItemId)
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                Cart = orderManager.GetCartByUserId(userId);

                if (Cart == null)
                {
                    logger.LogWarning("No active cart found for user {UserId}", userId);
                    return RedirectToPage("/Error");
                }

                orderManager.RemoveOrderItem(Cart.Id, orderItemId);

                Cart = orderManager.GetCartByUserId(userId); // Refresh the cart after removal
                return RedirectToPage();
            }

            return RedirectToPage("/Error");
        }

        public IActionResult OnPostUpdate(int orderItemId, int quantity)
        {
            if (quantity < 1)
            {
                ModelState.AddModelError("", "Quantity must be at least 1.");
                return Page();
            }

            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                Cart = orderManager.GetCartByUserId(userId);

                if (Cart == null)
                {
                    logger.LogWarning("No active cart found for user {UserId}", userId);
                    return RedirectToPage("/Error");
                }

                orderManager.UpdateOrderItemQuantity(Cart.Id, orderItemId, quantity);

                Cart = orderManager.GetCartByUserId(userId); 
                return RedirectToPage();
            }

            return RedirectToPage("/Error");
        }
        public IActionResult OnPostCheckout()
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                // Check if the user has an active cart
                Cart = orderManager.GetCartByUserId(userId);

                if (Cart == null || Cart.OrderItems.Count == 0)
                {
                    // If the cart is empty, display an error or redirect to an appropriate page
                    TempData["ErrorMessage"] = "Your cart is empty, cannot proceed to checkout.";
                    return RedirectToPage();
                }

                // Redirect to the checkout page (assuming Checkout page is accessible and ready to handle the user data)
                return RedirectToPage("/Checkout");
            }

            return RedirectToPage("/Error");
        }

    }
}
