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
        public int Quantity { get; set; }  // Property to capture the quantity input by the user
        public UserEntity UserProfile { get; private set; }  // Property to hold user profile data

        public ProductModel(
            ILogger<ProductModel> logger,
            ProductManager productManager,
            OrderManager orderManager,
            ReviewManager reviewManager,
            UserManager userManager)
        {
            this.logger = logger;
            this.productManager = productManager;
            this.orderManager = orderManager;
            this.reviewManager = reviewManager;
            this.userManager = userManager;
        }

        public IActionResult OnGet(int id)
        {
            // Get the logged-in user's ID from the claims
            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int userId))
            {
                // Get the user's profile
                UserProfile = userManager.GetUserById(userId);
            }
            else
            {
                // Handle the case where the user ID is not found in the claims
                return RedirectToPage("/Error");  // Or show an error message
            }

            // Get the product by ID
            Product = productManager.GetProductById(id);
            if (Product == null)
            {
                logger.LogWarning($"Product with ID {id} not found.");
                return RedirectToPage("/Error");  // Redirect to an error page if the product is not found
            }

            // Get reviews for the product
            Reviews = reviewManager.GetReviewsByProduct(id);

            return Page();  // Return the page with the product and reviews
        }

        public IActionResult OnPostAddToCart(int id, int quantity)
        {
            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int userId))
            {
                // Retrieve the logged-in user
                var user = userManager.GetUserById(userId);
                if (user == null)
                {
                    return BadRequest("User not found.");
                }

                // Retrieve the product
                var product = productManager.GetProductById(id);
                if (product == null)
                {
                    return BadRequest("Product not found.");
                }

                // Get the user's cart (order)
                var order = orderManager.GetCartByUserId(user.Id);
                if (order == null)
                {
                    // If no cart exists, create a new order with the user
                    order = new Order(
                        0,  // Set ID to 0 for a new order
                        user,  // Set the user
                        DateTime.Now,  // Set the order date to now
                        0.0m,  // Initial total price
                        OrderStatus.Cart,  // Set the order status to 'Cart'
                        user.Address,  // User's address
                        new List<OrderItem>()  // Initialize with an empty list of items
                    );
                }

                // Add the product to the user's cart
                orderManager.AddOrderItem(order, product, quantity);

                return RedirectToPage("/Cart");  // Redirect to the cart page after adding the product
            }

            // Handle the case where user ID is invalid
            return BadRequest("Invalid user ID.");
        }


    }

}

