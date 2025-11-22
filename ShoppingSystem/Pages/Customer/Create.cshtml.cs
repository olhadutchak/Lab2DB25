using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Customer
{
    public class CreateModel : PageModel
    {
        private readonly ShoppingContext _context;

        public CreateModel(ShoppingContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ShoppingSystem.Models.Customer Customer { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Customers.Add(Customer);
            _context.SaveChanges();
            return RedirectToPage("Index");
        }
    }
}
