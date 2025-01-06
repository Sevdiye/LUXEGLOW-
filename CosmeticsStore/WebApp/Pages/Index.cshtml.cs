using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Manager;  
using Entity;  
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
           PopularProducts = _algorithmManager.GetMostPurchasedProducts();
            if (User.Identity.IsAuthenticated && User.IsInRole(nameof(UserRole.Customer)))
            {
                var userIdClaim = User.FindFirstValue("Id");
                if (int.TryParse(userIdClaim, out int userId))
                {
                    RecommendedProducts = _algorithmManager.GetRecommendedProducts(userId);
                }
            }
        }
    }
}
