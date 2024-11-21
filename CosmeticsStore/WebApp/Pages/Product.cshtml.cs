using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;

namespace WebApp.Pages
{
    public class ProductModel : PageModel
    {
        private readonly ILogger<ProductModel> logger;
        private readonly ProductManager productManager;

        public Product Product { get; private set; }

        public ProductModel(ILogger<ProductModel> logger, ProductManager productManager)
        {
            this.logger = logger;
            this.productManager = productManager;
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
    }
}
