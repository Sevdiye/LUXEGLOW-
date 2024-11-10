using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Collections.Generic;
using System.Linq;

namespace WebApp.Pages
{
    public class SkincareAllModel : PageModel
    {
        private readonly ILogger<SkincareAllModel> logger;
        private readonly ProductManager productManager;

        public List<Skincare> SkincareProducts { get; private set; }
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        private const int PageSize = 10; // Number of products per page

        public SkincareAllModel(ILogger<SkincareAllModel> logger, ProductManager productManager)
        {
            this.logger = logger;
            this.productManager = productManager;
        }

        public void OnGet(int pageNumber = 1)
        {
            CurrentPage = pageNumber;

            // Fetch all skincare products
            var allSkincareProducts = productManager.GetAllSkincareProducts();

            // Calculate pagination details
            TotalPages = (int)Math.Ceiling(allSkincareProducts.Count / (double)PageSize);
            SkincareProducts = allSkincareProducts
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();
        }
    }
}
