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

        public IActionResult OnPostUpdate(int orderItemId, int quantity)
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId) && quantity > 0)
            {
                Cart = orderManager.GetCartByUserId(userId);

                if (Cart != null)
                {
                    var orderItem = Cart.OrderItems.Find(item => item.Product.Id == orderItemId);
                    if (orderItem != null)
                    {
                        orderItem.UpdateQuantity(quantity);
                        orderManager.UpdateTotalAmount(Cart);
                        // Optional: Update the cart in the database if needed
                    }
                }

                return RedirectToPage();
            }

            return RedirectToPage("/Error");
        }

        public IActionResult OnPostRemove(int orderItemId)
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                Cart = orderManager.GetCartByUserId(userId);

                if (Cart != null)
                {
                    var orderItem = Cart.OrderItems.Find(item => item.Product.Id == orderItemId);
                    if (orderItem != null)
                    {
                        Cart.OrderItems.Remove(orderItem);
                        orderManager.UpdateTotalAmount(Cart);
                        // Optional: Remove from the database if needed
                    }
                }

                return RedirectToPage();
            }

            return RedirectToPage("/Error");
        }


        public IActionResult OnPostCheckout()
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                Cart = orderManager.GetCartByUserId(userId);

                if (Cart != null)
                {
                    orderManager.Checkout(Cart);
                    return RedirectToPage("/Orders");
                }
            }

            return RedirectToPage("/Error");
        }
    }
}
