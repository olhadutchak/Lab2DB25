using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Product
{
    public class DetailsModel : PageModel
    {
        private readonly ShoppingContext _context;

        public DetailsModel(ShoppingContext context)
        {
            _context = context;
        }

        public ShoppingSystem.Models.Product Product { get; set; }

        public IActionResult OnGet(int id)
        {
            Product = _context.Products.FirstOrDefault(p => p.ProductId == id);

            if (Product == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
