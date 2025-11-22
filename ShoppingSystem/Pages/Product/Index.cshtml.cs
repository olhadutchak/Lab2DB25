using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Product
{
    public class ProductModel : PageModel
    {
        private readonly ShoppingContext _context;

        public ProductModel(ShoppingContext context)
        {
            _context = context;
        }
        public IList<ShoppingSystem.Models.Product> Product { get; set; }
        public void OnGet()
        {
            Product = _context.Products.ToList();
        }
    }
}
