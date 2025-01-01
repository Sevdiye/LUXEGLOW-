using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Manager;
using Entity;
using System.Collections.Generic;
using System.Linq;

namespace WebApp.Pages
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    public class MyOrdersModel : PageModel
    {
        private readonly OrderManager _orderManager;

        public List<Order> UserOrders { get; set; }

        public MyOrdersModel(OrderManager orderManager)
        {
            _orderManager = orderManager;
        }

        public void OnGet()
        {
            string userIdClaim = User.FindFirstValue("Id");
            if (int.TryParse(userIdClaim, out int userId))
            {
                // Retrieve orders and filter out those with the Cart status
                UserOrders = _orderManager.GetOrdersByUserId(userId)
                    .Where(order => order.Status != OrderStatus.Cart)
                    .ToList();
            }
        }
    }
}
