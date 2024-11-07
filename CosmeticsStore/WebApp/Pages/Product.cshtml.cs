using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Entity;
using System.Security.Claims;
using Manager;
using Microsoft.AspNetCore.Identity;
using Models;
namespace WebApp.Pages
{
    public class ProductModel : PageModel
    {

        private readonly ProductManager productManager;
        public void OnGet()
        {
        }
    }
}
