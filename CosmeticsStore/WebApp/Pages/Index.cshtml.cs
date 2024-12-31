using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Manager;  // Assuming AlgorithmManager is in the Manager namespace
using Entity;   // Assuming Product is in the Entity namespace
using System.Collections.Generic;

namespace WebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly AlgorithmManager _algorithmManager;
        private readonly ProductManager _productManager;  // Add ProductManager

        // Property to hold the most popular (top-selling) products
        public List<Product> PopularProducts { get; set; }

        // Inject AlgorithmManager and ProductManager into the constructor
        public IndexModel(ILogger<IndexModel> logger, AlgorithmManager algorithmManager, ProductManager productManager)
        {
            _logger = logger;
            _algorithmManager = algorithmManager;
            _productManager = productManager;  // Initialize ProductManager
        }

        public void OnGet()
        {
            // Fetch the top-selling products for all users (most popular)
            PopularProducts = _algorithmManager.GetMostPurchasedProducts();
        }
    }
}
