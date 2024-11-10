using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Entity;
using Manager;
using System.Collections.Generic;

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

        public MakeupAllModel(ILogger<MakeupAllModel> logger, ProductManager productManager)
        {
            this.logger = logger;
            this.productManager = productManager;
        }

        public void OnGet(int pageNumber = 1)
        {
            CurrentPage = pageNumber;

            // Fetch all makeup products
            var allMakeupProducts = productManager.GetAllMakeupProducts();

            // Calculate pagination details
            TotalPages = (int)Math.Ceiling(allMakeupProducts.Count / (double)PageSize);
            MakeupProducts = allMakeupProducts
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();
        }
    }
}
