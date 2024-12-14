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

        [BindProperty]
        public int Quantity { get; set; }
        public ProductModel(ILogger<ProductModel> logger, ProductManager productManager, OrderManager orderManager, UserManager userManager)
        {
            this.logger = logger;
            this.productManager = productManager;
            this.orderManager = orderManager;
            this.userManager = userManager;
        }
        public IActionResult OnGet(int id)
        {
            Product = productManager.GetProductById(id); // Ensure Product is set here

            if (Product == null)
            {
                logger.LogWarning($"Product with ID {id} not found.");
                return RedirectToPage("/Error");
            }

            return Page();
        }

        public IActionResult OnPostCart(int id, int quantity)
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                // Fetch the product by its ID passed from the form
                Product = productManager.GetProductById(id);

                if (Product != null && userId > 0)
                {
                    // Retrieve the user's existing cart or create a new one
                    OrderDetails = orderManager.GetCartByUserId(userId) ?? new Order(0, userManager.GetUserById(userId), DateTime.Now, 0, OrderStatus.Cart);

                    // Add the product to the cart
                    orderManager.AddOrderItem(OrderDetails.Id, Product.Id, quantity);

                    // Redirect to the product page or cart
                    return RedirectToPage("Product", new { id = Product.Id });
                }
            }

            return RedirectToPage("/Error");
        }

    }
}
