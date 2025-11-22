using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Supermarket
{
    public class DetailsModel : PageModel
    {
        private readonly ShoppingContext _context;

        public DetailsModel(ShoppingContext context)
        {
            _context = context;
        }

        public ShoppingSystem.Models.Supermarket Supermarket{ get; set; }

        public IActionResult OnGet(int id)
        {
            Supermarket = _context.Supermarkets.FirstOrDefault(p => p.Id == id);

            if (Supermarket == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
