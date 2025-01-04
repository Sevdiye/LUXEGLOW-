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
        private const int PageSize = 15;

        public string FilterCategory { get; set; }
        public string SortBy { get; set; }
        public List<SelectListItem> CategoryOptions { get; set; }

        public SkincareAllModel(ILogger<SkincareAllModel> logger, ProductManager productManager)
        {
            this.logger = logger;
            this.productManager = productManager;
        }

        public void OnGet(int pageNumber = 1, string sortBy = "NameAsc")
        {
            CurrentPage = pageNumber;
            SortBy = sortBy;

            List<Skincare> allSkincareProducts = productManager.GetAllSkincareProducts(pageNumber, PageSize, SortBy);

            TotalPages = (int)Math.Ceiling(productManager.GetTotalMakeupProductsCount() / (double)PageSize);
            SkincareProducts = allSkincareProducts;
        }
    }
}
