using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Security.Claims;

namespace WebApp.Pages
{
    public class ProductModel : PageModel
    {
        private readonly ILogger<ProductModel> logger;
        private readonly ProductManager productManager;
        private readonly OrderManager orderManager;
        private readonly UserManager userManager;

        public Product Product { get; private set; }
        public Order OrderDetails { get; private set; }

        public ProductModel(ILogger<ProductModel> logger, ProductManager productManager, OrderManager orderManager, UserManager userManager)
        {
            this.logger = logger;
            this.productManager = productManager;
            this.orderManager = orderManager;
            this.userManager = userManager;
        }

        public IActionResult OnGet(int id)
        {
            Product = productManager.GetProductById(id);

            if (Product == null)
            {
                logger.LogWarning($"Product with ID {id} not found.");
                return RedirectToPage("/Error");
            }

            return Page();
        }

        public IActionResult OnPostCart(int id, int quantity)
        {
            try
            {
                // Retrieve the logged-in user's ID
                var userIdClaim = User.FindFirstValue("Id");
                if (!int.TryParse(userIdClaim, out int userId))
                {
                    logger.LogError("Unable to retrieve user ID from claims.");
                    return RedirectToPage("/Login");
                }

                // Fetch the product by ID
                Product = productManager.GetProductById(id);
                if (Product == null)
                {
                    logger.LogWarning($"Product with ID {id} not found.");
                    return RedirectToPage("/Error");
                }

                // Retrieve the user's existing cart or create a new one
                OrderDetails = orderManager.GetCartByUserId(userId) ?? orderManager.CreateCart(userId);

                // Add the product to the cart with the selected quantity
                orderManager.AddItemToCart(OrderDetails, Product, quantity);

                // Redirect to the cart page
                return RedirectToPage("/Cart");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while adding product to cart.");
                return RedirectToPage("/Error");
            }
        }
    }
}
