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

            return Page();
        }

        public IActionResult OnPostSubmitReview(int orderId, string description, int stars)
        {
            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int userId))
            {
                var user = _userManager.GetUserById(userId);
                var product = _productManager.GetProductById(Review.Product.Id);

                var review = new Review(
                    0,
                    user,
                    OrderDetails,
                    product,
                    description,
                    stars
                );

                _reviewManager.AddReview(review);

                return RedirectToPage("/MyOrders");
            }

            return BadRequest("Invalid user.");
        }

        public IActionResult OnPostCancelOrder(int orderId)
        {
            try
            {
                _orderManager.CancelOrder(orderId);
                TempData["SuccessMessage"] = "The order was successfully canceled.";
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToPage("/Index");
            }
        }


    }

}

