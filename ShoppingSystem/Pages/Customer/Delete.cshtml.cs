using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Customer
{
    public class DeleteModel : PageModel
    {
        private readonly ShoppingContext _context;

        public DeleteModel(ShoppingContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ShoppingSystem.Models.Customer Customer { get; set; }

        public IActionResult OnGet(int id)
        {
            
            Customer = _context.Customers.FirstOrDefault(c => c.CustomerId == id);

            if (Customer == null)
            {
                return NotFound();
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            
            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == Customer.CustomerId);

            if (customer == null)
            {
                return NotFound();
            }

            
            _context.Customers.Remove(customer);
            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}
