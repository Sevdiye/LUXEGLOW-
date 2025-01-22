using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System;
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
        private readonly CategoryManager categoryManager;

        public List<Makeup> MakeupProducts { get; private set; }
        public List<Category> MakeupCategories { get; private set; }

        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        private const int PageSize = 9;

        public string SortBy { get; set; }
        public string SearchQuery { get; set; }
        public string SelectedCategory { get; set; }

        public MakeupAllModel(ILogger<MakeupAllModel> logger, ProductManager productManager, OrderManager orderManager, CategoryManager categoryManager)
        {
            this.logger = logger;
            this.productManager = productManager;
            this.orderManager = orderManager;
            this.categoryManager = categoryManager;
        }

        public void OnGet(int pageNumber = 1, string sortBy = "NameAsc", string searchQuery = "", string selectedCategory = "")
        {
            CurrentPage = pageNumber;
            SortBy = sortBy;
            SearchQuery = searchQuery;
            SelectedCategory = selectedCategory;

            ViewData["SearchTarget"] = "/MakeupAll";
            ViewData["SearchQuery"] = searchQuery;

            MakeupCategories = categoryManager.GetCategoriesByType("Makeup");

            List<Makeup> allMakeupProducts = productManager.GetAllMakeupProducts(1, int.MaxValue, SortBy); 

            if (!string.IsNullOrEmpty(searchQuery))
            {
                allMakeupProducts = allMakeupProducts
                    .Where(p => p.Name.Contains(searchQuery, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(selectedCategory))
            {
                allMakeupProducts = allMakeupProducts
                    .Where(p => p.Category.Name == selectedCategory)
                    .ToList();
            }
            TotalPages = (int)Math.Ceiling(allMakeupProducts.Count / (double)PageSize);

            MakeupProducts = allMakeupProducts
                .Skip((pageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToList();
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
