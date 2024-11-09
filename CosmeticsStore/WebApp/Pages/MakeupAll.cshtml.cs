using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Entity;
using System.Security.Claims;
using Manager;
using Microsoft.AspNetCore.Identity;
using Models;
using static System.Reflection.Metadata.BlobBuilder;

namespace WebApp.Pages
{
    public class MakeupAllModel : PageModel
    {
        private readonly ILogger<MakeupAllModel> logger;
        private readonly ProductManager productManager;
        public List<Makeup> MakeupProducts { get; private set; }
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }

        //public MakeupAllModel(ILogger<MakeupAllModel> logger)
        //{
        //    this.logger = logger;
        //    this.productManager = new ProductManager(());
        //}

        //public IActionResult OnGet(int? pageNumber)
        //{
        //    //int currentPageNumber = pageNumber ?? 1;
        //    //int pageSize = 12;

        //    //if (currentPageNumber < 1)
        //    //{
        //    //    return RedirectToPage("/Index", new { pageNumber = 1 });
        //    //}
        //    //List<Product> allProducts = productManager.GetAllProducts();

        //    //Product = allProducts.Skip((currentPageNumber - 1) * pageSize)
        //    //                       .Take(pageSize)
        //    //                       .ToList();

        //    //TotalPages = (int)Math.Ceiling((double)allProducts.Count / pageSize);

        //    //CurrentPage = currentPageNumber;

        //    //return Page();
        //}

    }
}
