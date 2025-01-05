using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Security.Claims;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace WebApp.Pages
{
    public class ProductModel : PageModel
    {
        private readonly ILogger<ProductModel> logger;
        private readonly ProductManager productManager;
        private readonly OrderManager orderManager;
        private readonly ReviewManager reviewManager;
        private readonly UserManager userManager;
        public Product Product { get; private set; }
        public List<Review> Reviews { get; private set; }
        public int Quantity { get; set; }  

        public ProductModel(
            ILogger<ProductModel> logger,
            ProductManager productManager,
            OrderManager orderManager,
            ReviewManager reviewManager, UserManager userManager)
        {
            this.logger = logger;
            this.productManager = productManager;
            this.orderManager = orderManager;
            this.reviewManager = reviewManager;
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

            // Get reviews for the product
            Reviews = reviewManager.GetReviewsByProduct(id);

            return Page();
        }
        public IActionResult OnPostCart(int id, int quantity)
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                try
                {
                    // Use OrderManager to add the item to the user's cart
                    orderManager.AddItemToCart(userId, id, quantity);

                    TempData["SuccessMessage"] = "Item successfully added to your cart.";
                    return RedirectToPage("/Cart");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error while adding product to cart.");
                    TempData["ErrorMessage"] = "An error occurred while adding the item to your cart.";
                    return RedirectToPage();
                }
            }

            return RedirectToPage("/Login");
        }



    }

}

