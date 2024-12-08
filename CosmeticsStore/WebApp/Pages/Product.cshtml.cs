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
       //private readonly OrderManager orderManager;

        public Product Product { get; private set; }
        public Order OrderDetails { get; private set; }

        public ProductModel(ILogger<ProductModel> logger, ProductManager productManager/*, OrderManager orderManager*/)
        {
            this.logger = logger;
            this.productManager = productManager;
          //  this.orderManager = orderManager;
        }

        public IActionResult OnGet(int id)
        {
            Product = productManager.GetProductById(id);

            if (Product == null)
            {
                logger.LogWarning($"Product with ID {id} not found.");
               
            } 

            return Page();
        }
        public IActionResult OnPostCart(int quantity)
        {
            //var userIdClaim = User.FindFirstValue("Id");

            //if (int.TryParse(userIdClaim, out int userId))
            //{
            //    Product = productManager.GetProductById(Product.Id);

            //    if (Product != null && userId > 0)
            //    {
            //        if (OrderDetails == null)
            //        {
            //            OrderDetails = orderManager.GetUserCart(userId);
            //        }

            //        //OrderItem orderItem = new OrderItem(OrderDetails.OrderId, Product, quantity);
            //        //OrderDetails.AddProductToOrder(OrderDetails.OrderId, orderItem);

            //        //return RedirectToPage("Product", new { id = Product.Id });
            //    }
           // }
           return RedirectToPage("/Error");
        }
    }
}
