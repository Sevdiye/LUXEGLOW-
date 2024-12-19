using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Manager;
using Entity;

namespace WebApp.Pages
{
  
    public class OrderModel : PageModel
    {
        private readonly OrderManager _orderManager;

        public Order Order { get; set; }

        public OrderModel(OrderManager orderManager)
        {
            _orderManager = orderManager;
        }

        public void OnGet(int id)
        {
          
        }
    }
}