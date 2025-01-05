using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace WebApp.Pages
{
    public class MakeupAllModel : PageModel
    {
        private readonly ILogger<MakeupAllModel> logger;
        private readonly ProductManager productManager;
        private readonly OrderManager orderManager;

        public List<Makeup> MakeupProducts { get; private set; }
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        private const int PageSize = 15;

        public string SortBy { get; set; }
        public string SearchQuery { get; set; } 

        public MakeupAllModel(ILogger<MakeupAllModel> logger, ProductManager productManager, OrderManager orderManager)
        {
            this.logger = logger;
            this.productManager = productManager;
            this.orderManager = orderManager;
        }

        public void OnGet(int pageNumber = 1, string sortBy = "NameAsc", string searchQuery = "")
        {
            CurrentPage = pageNumber;
            SortBy = sortBy;
            SearchQuery = searchQuery;

            ViewData["SearchTarget"] = "/MakeupAll";  
            ViewData["SearchQuery"] = searchQuery;    

            List<Makeup> allMakeupProducts = productManager.GetAllMakeupProducts(pageNumber, PageSize, SortBy);

            if (!string.IsNullOrEmpty(searchQuery))
            {
                allMakeupProducts = allMakeupProducts.Where(p => p.Name.Contains(searchQuery, System.StringComparison.OrdinalIgnoreCase)).ToList();
            }

            TotalPages = (int)Math.Ceiling(productManager.GetTotalMakeupProductsCount() / (double)PageSize);
            MakeupProducts = allMakeupProducts;
        }


        public IActionResult OnPostCart(int id, int quantity)
        {
            var userIdClaim = User.FindFirstValue("Id");

            if (int.TryParse(userIdClaim, out int userId))
            {
                try
                {
                    orderManager.AddItemToCart(userId, id, quantity);

                    TempData["SuccessMessage"] = "Item successfully added to your cart.";
                    return RedirectToPage();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error while adding product to cart.");
                    TempData["ErrorMessage"] = "An error occurred while adding the item to your cart.";
                    return RedirectToPage();
                }
            }

            return RedirectToPage("/Login");
        }
    }
}
