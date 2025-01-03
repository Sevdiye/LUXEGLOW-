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

        public IActionResult OnPostSubmitReview(int productId, int stars, string description, int orderId)
        {
            if (stars < 1 || stars > 5)
            {
                ModelState.AddModelError("", "Invalid rating value.");
                return Page();
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                ModelState.AddModelError("", "Review description cannot be empty.");
                return Page();
            }

            string userIdClaim = User.FindFirstValue("Id");
            if (!int.TryParse(userIdClaim, out int userId))
            {
                ModelState.AddModelError("", "User is not logged in.");
                return Page();
            }

            var user = _userManager.GetUserById(userId);
            var product = _productManager.GetProductById(productId);
            var order = _orderManager.GetOrderById(orderId);

            if (user == null || product == null || order == null)
            {
                ModelState.AddModelError("", "Invalid data provided.");
                return Page();
            }

            var review = new Review(
                id: 0, 
                user: user,
                order: order,
                product: product,
                description: description,
                stars: stars
            );

            try
            {
                _reviewManager.AddReview(review); 
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Failed to submit the review.");
                return Page();
            }

            TempData["SuccessMessage"] = "Review submitted successfully!";
            return RedirectToPage("/MyOrders");
        }

    }
}
