using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages
{
    public class SkincareAllModel : PageModel
    {
        private readonly ILogger<SkincareAllModel> logger;
        private readonly ProductManager productManager;
       

        public List<Skincare> SkincareProducts { get; private set; }
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        private const int PageSize = 10;

        public string FilterCategory { get; set; }
        public string SortBy { get; set; }
        public List<SelectListItem> CategoryOptions { get; set; }

        public SkincareAllModel(ILogger<SkincareAllModel> logger, ProductManager productManager)
        {
            this.logger = logger;
            this.productManager = productManager;
          
        }

        public void OnGet(string filterCategory = "", string sortBy = "NameAsc", int pageNumber = 1)
        {
            CurrentPage = pageNumber;
            FilterCategory = filterCategory;
            SortBy = sortBy;

            // Fetch all skincare products
            List<Skincare> allSkincareProducts = productManager.GetAllSkincareProducts();

           

            // Apply sorting
            switch (SortBy)
            {
                case "NameAsc":
                    allSkincareProducts = allSkincareProducts.OrderBy(p => p.Name).ToList();
                    break;
                case "NameDesc":
                    allSkincareProducts = allSkincareProducts.OrderByDescending(p => p.Name).ToList();
                    break;
                case "PriceAsc":
                    allSkincareProducts = allSkincareProducts.OrderBy(p => p.Price).ToList();
                    break;
                case "PriceDesc":
                    allSkincareProducts = allSkincareProducts.OrderByDescending(p => p.Price).ToList();
                    break;
            }

            // Calculate pagination details
            TotalPages = (int)Math.Ceiling(allSkincareProducts.Count / (double)PageSize);
            SkincareProducts = allSkincareProducts
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

        
        }
    }
}
