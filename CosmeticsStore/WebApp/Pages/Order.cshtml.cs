using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Manager;
using Entity;

namespace WebApp.Pages
{
    public class OrderModel : PageModel
    {
        private readonly OrderManager _orderManager;

        public Order OrderDetails { get; set; }

        public bool IsPending { get; set; } // To check if the order is pending

        public OrderModel(OrderManager orderManager)
        {
            _orderManager = orderManager;
        }

        // Action to retrieve order details by its ID
        public IActionResult OnGet(int orderId)
        {
            // Retrieve the order details using the orderId
            OrderDetails = _orderManager.GetOrderById(orderId);

            if (OrderDetails == null)
            {
                return NotFound(); // Return a 404 page if the order doesn't exist
            }

            // Check if the order status is "Pending"
            IsPending = OrderDetails.Status == OrderStatus.Pending;

            return Page();
        }

        // Method to handle order cancellation
        public IActionResult OnPostCancelOrder(int orderId)
        {
            bool isCancelled = _orderManager.CancelOrder(orderId);
            if (isCancelled)
            {
                return RedirectToPage("/MyOrders"); // Redirect to the order list after cancellation
            }
            else
            {
                return RedirectToPage("/Index"); // Show an error page if cancellation failed
            }
        }
    }
}
