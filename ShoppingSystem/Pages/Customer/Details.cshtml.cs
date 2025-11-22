using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Customer
{
    public class DetailsModel : PageModel
    {
        private readonly ShoppingContext _context;

        public DetailsModel(ShoppingContext context)
        {
            _context = context;
        }

        public ShoppingSystem.Models.Customer Customer { get; private set; }

        public IActionResult OnGet(int id)
        {
            Customer = _context.Customers.FirstOrDefault(c => c.CustomerId == id);

            if (Customer == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
