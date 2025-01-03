using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Security.Claims;
using System.Collections.Generic;

namespace WebApp.Pages
{
    public class ProductModel : PageModel
    {
        private readonly ILogger<ProductModel> logger;
        private readonly ProductManager productManager;
        private readonly OrderManager orderManager;
        private readonly UserManager userManager;
        private readonly ReviewManager reviewManager; // Add ReviewManager to fetch reviews

        public Product Product { get; private set; }
        public Order OrderDetails { get; private set; }
        public List<Review> Reviews { get; private set; } // List to hold the reviews

        public ProductModel(
            ILogger<ProductModel> logger,
            ProductManager productManager,
            OrderManager orderManager,
            UserManager userManager,
            ReviewManager reviewManager) // Inject ReviewManager
        {
            this.logger = logger;
            this.productManager = productManager;
            this.orderManager = orderManager;
            this.userManager = userManager;
            this.reviewManager = reviewManager; // Initialize ReviewManager
        }

        public IActionResult OnGet(int id)
        {
            Product = productManager.GetProductById(id);

            if (Product == null)
            {
                logger.LogWarning($"Product with ID {id} not found.");
                return RedirectToPage("/Error");
            }

            // Get reviews for the product
            Reviews = reviewManager.GetReviewsByProduct(id);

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

                OrderDetails = orderManager.GetCartByUserId(userId) ?? orderManager.CreateCart(userId);

                orderManager.AddItemToCart(OrderDetails, Product, quantity);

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
