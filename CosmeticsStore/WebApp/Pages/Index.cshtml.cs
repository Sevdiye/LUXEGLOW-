using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Manager;  // Assuming AlgorithmManager is in the Manager namespace
using Entity;   // Assuming Product is in the Entity namespace
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace WebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly AlgorithmManager _algorithmManager;
        private readonly ProductManager _productManager;  
        private readonly UserManager _userManager;

        // Property to hold the most popular (top-selling) products
        public List<Product> PopularProducts { get; set; }
        public List<Product> RecommendedProducts { get; set; }
        public UserEntity UserProfile { get; set; }

        // Inject AlgorithmManager and ProductManager into the constructor
        public IndexModel(ILogger<IndexModel> logger, AlgorithmManager algorithmManager, ProductManager productManager, UserManager userManager)
        {
            _logger = logger;
            _algorithmManager = algorithmManager;
            _productManager = productManager;  // Initialize ProductManager
            _userManager = userManager;
        }

        public void OnGet()
        {
           // Fetch the top - selling products for all users (most popular)

           PopularProducts = _algorithmManager.GetMostPurchasedProducts();
            //if (User.Identity.IsAuthenticated && User.IsInRole(nameof(UserRole.Customer)))
            //    {
            //        var userIdClaim = User.FindFirstValue("Id");
            //        if (int.TryParse(userIdClaim, out int userId))
            //        {
            //            // Fetch personalized recommendations for the logged-in customer
            //            RecommendedProducts = _algorithmManager.GetUserRecommendations(userId);
            //        }
            //    }
        }
    }
}
