using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Collections.Generic;
using System.Linq;

namespace WebApp.Pages
{
    public class MakeupAllModel : PageModel
    {
        private readonly ILogger<MakeupAllModel> logger;
        private readonly ProductManager productManager;

        public List<Makeup> MakeupProducts { get; private set; }
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        private const int PageSize = 10;

        // New property for sorting
        public string SortBy { get; set; }

        public MakeupAllModel(ILogger<MakeupAllModel> logger, ProductManager productManager)
        {
            this.logger = logger;
            this.productManager = productManager;
        }

        public void OnGet(int pageNumber = 1, string sortBy = "NameAsc")
        {
            CurrentPage = pageNumber;
            SortBy = sortBy; // Set the sort option

            var allMakeupProducts = productManager.GetAllMakeupProducts();

            // Sorting logic
            switch (SortBy)
            {
                case "NameAsc":
                    allMakeupProducts = allMakeupProducts.OrderBy(p => p.Name).ToList();
                    break;
                case "NameDesc":
                    allMakeupProducts = allMakeupProducts.OrderByDescending(p => p.Name).ToList();
                    break;
                case "PriceAsc":
                    allMakeupProducts = allMakeupProducts.OrderBy(p => p.Price).ToList();
                    break;
                case "PriceDesc":
                    allMakeupProducts = allMakeupProducts.OrderByDescending(p => p.Price).ToList();
                    break;
                default:
                    allMakeupProducts = allMakeupProducts.OrderBy(p => p.Name).ToList(); // Default sorting by Name
                    break;
            }

            TotalPages = (int)Math.Ceiling(allMakeupProducts.Count / (double)PageSize);
            MakeupProducts = allMakeupProducts
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();
        }
    }
}
