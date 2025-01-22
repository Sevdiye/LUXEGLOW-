using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace WebApp.Pages
{
    public class SkincareAllModel : PageModel
    {
        private readonly ILogger<SkincareAllModel> logger;
        private readonly ProductManager productManager;
        private readonly OrderManager orderManager;
        private readonly CategoryManager categoryManager; 

        public List<Skincare> SkincareProducts { get; private set; }
        public List<Category> SkincareCategories { get; private set; }

        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        private const int PageSize = 9;

        public string SortBy { get; set; }
        public string SearchQuery { get; set; }
        public string SelectedCategory { get; set; }
        public List<SelectListItem> CategoryOptions { get; set; }

        public SkincareAllModel(ILogger<SkincareAllModel> logger, ProductManager productManager, OrderManager orderManager, CategoryManager categoryManager)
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

            ViewData["SearchTarget"] = "/SkincareAll";
            ViewData["SearchQuery"] = searchQuery;


            SkincareCategories = categoryManager.GetCategoriesByType("Skincare");

            List<Skincare> allSkincareProducts = productManager.GetAllSkincareProducts(1, int.MaxValue, SortBy); 

            if (!string.IsNullOrEmpty(searchQuery))
            {
                allSkincareProducts = allSkincareProducts
                    .Where(p => p.Name.Contains(searchQuery, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(selectedCategory))
            {
                allSkincareProducts = allSkincareProducts
                    .Where(p => p.Category.Name == selectedCategory)
                    .ToList();
            }

            TotalPages = (int)Math.Ceiling(allSkincareProducts.Count / (double)PageSize);

            SkincareProducts = allSkincareProducts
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

