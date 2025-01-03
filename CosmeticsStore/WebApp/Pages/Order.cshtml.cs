using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Manager;
using Entity;
using System.Security.Claims;

namespace WebApp.Pages
{
    public class OrderModel : PageModel
    {
        private readonly OrderManager _orderManager;
        private readonly ReviewManager _reviewManager;
        private readonly UserManager _userManager;
        private readonly ProductManager _productManager;

        public Order OrderDetails { get; set; }
        public bool IsPending { get; set; }

        [BindProperty]
        public Review Review { get; set; } // Bind Review directly

        public OrderModel(OrderManager orderManager, ReviewManager reviewManager, UserManager userManager, ProductManager productManager)
        {
            _orderManager = orderManager;
            _reviewManager = reviewManager;
            _userManager = userManager;
            _productManager = productManager;
        }

        public IActionResult OnGet(int orderId)
        {
            OrderDetails = _orderManager.GetOrderById(orderId);

            if (OrderDetails == null)
            {
                return NotFound();
            }

            IsPending = OrderDetails.Status == OrderStatus.Pending;

            return Page();
        }

        public IActionResult OnPostSubmitReview(int orderId, string description, int stars)
        {
            // Get the logged-in user's ID
            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int userId))
            {
                var user = _userManager.GetUserById(userId);  // Get the logged-in user
                var product = _productManager.GetProductById(Review.Product.Id);  // Get the product being reviewed

                // Construct the review object using the constructor with all required parameters
                var review = new Review(
                    0,                // Assuming new review, so id is 0 or leave it empty
                    user,             // The user who is submitting the review
                    OrderDetails,     // The order object
                    product,          // The product being reviewed
                    description,      // Review description
                    stars             // Rating (stars)
                );

                // Now, add the review to the database
                _reviewManager.AddReview(review);

                // Redirect back to the order page
                return RedirectToPage("/Order", new { orderId = orderId });
            }

            return BadRequest("Invalid user.");
        }

        public IActionResult OnPostCancelOrder(int orderId)
        {
            bool isCancelled = _orderManager.CancelOrder(orderId);
            if (isCancelled)
            {
                return RedirectToPage("/MyOrders");
            }
            else
            {
                return RedirectToPage("/Index");
            }
        }
    }

}
