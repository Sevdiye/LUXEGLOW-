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
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        private const int PageSize = 15;

        public string FilterCategory { get; set; }
        public string SortBy { get; set; }
        public string SearchQuery { get; set; }
        public string SelectedCategory { get; set; }
        public List<SelectListItem> CategoryOptions { get; set; }

        public SkincareAllModel(ILogger<SkincareAllModel> logger, ProductManager productManager, OrderManager orderManager, CategoryManager categoryManager)
        {
            this.logger = logger;
            this.productManager = productManager;
            this.orderManager = orderManager;
            this.categoryManager = categoryManager; // Inject CategoryManager
        }

        public void OnGet(int pageNumber = 1, string sortBy = "NameAsc", string searchQuery = "", string filterCategory = "")
        {
            CurrentPage = pageNumber;
            SortBy = sortBy;
            SearchQuery = searchQuery;
            FilterCategory = filterCategory;

            // Populate category options
            var categories = categoryManager.GetCategoriesByType("Skincare");  // Assuming 'Skincare' type
            CategoryOptions = categories.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Name
            }).ToList();

            // Default "All Categories" option
            CategoryOptions.Insert(0, new SelectListItem { Text = "All Categories", Value = "" });

            // Apply category filter
            List<Skincare> allSkincareProducts = productManager.GetAllSkincareProducts(pageNumber, PageSize, SortBy);

            if (!string.IsNullOrEmpty(searchQuery))
            {
                allSkincareProducts = allSkincareProducts.Where(p => p.Name.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(filterCategory))
            {
                allSkincareProducts = allSkincareProducts.Where(p => p.Category.Name.Equals(filterCategory, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            TotalPages = (int)Math.Ceiling(productManager.GetTotaSkincareProductsCount() / (double)PageSize);
            SkincareProducts = allSkincareProducts;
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

