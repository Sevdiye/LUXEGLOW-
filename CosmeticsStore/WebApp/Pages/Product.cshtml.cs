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
        public IActionResult OnPostAddToCart(int id, int quantity)
        {
            var userId = User.FindFirstValue("Id"); // Get the current user's ID from the claim
            var user = userManager.GetUserById(int.Parse(userId)); // Retrieve the logged-in user

            if (user == null)
            {
                return BadRequest("User not found");
            }

            var product = productManager.GetProductById(id); // Get the product by ID
            if (product == null)
            {
                return BadRequest("Product not found");
            }

            // Get the user's cart (order)
            var order = orderManager.GetCartByUserId(user.Id);  // Use GetCartByUserId to fetch the cart

            if (order == null)
            {
                // If no cart exists, create a new order object with all required parameters
                order = new Order(
                    0, // Assuming 0 for the ID since it's a new order
                    user, // Pass the user
                    DateTime.Now, // Set the current date
                    0.0m, // Set the initial total price
                    OrderStatus.Cart, // Set the status as "Cart"
                    user.Address, // Pass the user's address
                    new List<OrderItem>() // Initialize with an empty list of items
                );
            }

            orderManager.AddOrderItem(order, product, quantity); // Add the item to the cart

            return RedirectToPage("/Cart"); // Redirect to the cart page
        }



    }

}

