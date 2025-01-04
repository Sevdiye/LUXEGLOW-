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
        private const int PageSize = 15;

        public string SortBy { get; set; }

        public MakeupAllModel(ILogger<MakeupAllModel> logger, ProductManager productManager)
        {
            this.logger = logger;
            this.productManager = productManager;
        }

        public void OnGet(int pageNumber = 1, string sortBy = "NameAsc")
        {
            CurrentPage = pageNumber;
            SortBy = sortBy;

            List<Makeup> allMakeupProducts = productManager.GetAllMakeupProducts(pageNumber, PageSize, SortBy);

            TotalPages = (int)Math.Ceiling(productManager.GetTotalMakeupProductsCount() / (double)PageSize); 
            MakeupProducts = allMakeupProducts;
        }

    }
}
