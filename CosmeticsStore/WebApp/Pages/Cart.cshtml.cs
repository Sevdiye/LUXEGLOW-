using Entity;
using Manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    public class CartModel : PageModel
    {
        private readonly OrderManager orderManager;
        private readonly ProductManager productManager;

        public List<OrderItem> CartItems { get; private set; }
        public decimal TotalAmount { get; private set; }

        public CartModel(OrderManager orderManager, ProductManager productManager)
        {
            this.orderManager = orderManager;
            this.productManager = productManager;
            CartItems = new List<OrderItem>();
        }
        public void OnGet()
        {
        }
    }
}
