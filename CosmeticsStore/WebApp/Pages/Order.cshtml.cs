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

        [BindProperty]
        public Review Review { get; set; }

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

            return Page();
        }

        public IActionResult OnPostSubmitReview(int orderId, int productId, string description, int stars)
        {
            // Fetch the current user
            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int userId))
            {
                var user = _userManager.GetUserById(userId);
                var product = _productManager.GetProductById(productId);

                if (user == null || product == null)
                {
                    ModelState.AddModelError(string.Empty, "User or product not found.");
                    return Page();
                }

                // Create and add the review
                var review = new Review(
                    0,
                    user,
                    _orderManager.GetOrderById(orderId),
                    product,
                    description,
                    stars
                );

                _reviewManager.AddReview(review);

                TempData["SuccessMessage"] = "Review submitted successfully.";
                return RedirectToPage("/Order", new { orderId });
            }

            return BadRequest("Invalid user.");
        }

        public IActionResult OnPostCancelOrder(int orderId)
        {
            try
            {
                _orderManager.CancelOrder(orderId);
                TempData["SuccessMessage"] = "The order was successfully canceled.";
                return RedirectToPage("/MyOrders");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }
    }
}
