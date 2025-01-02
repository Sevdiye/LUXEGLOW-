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

        public OrderModel(OrderManager orderManager)
        {
            _orderManager = orderManager;
        }

        public IActionResult OnGet(int orderId)
        {
            //OrderDetails = _orderManager.GetOrderById(orderId);
            //if (OrderDetails == null)
            //{
            //    return RedirectToPage("/Error");
            //}

            return Page();
        }
    }
}