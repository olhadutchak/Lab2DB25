using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Customer
{
    public class EditModel : PageModel
    {
        private readonly ShoppingContext _context;

        public EditModel(ShoppingContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ShoppingSystem.Models.Customer Customer { get; set; }

        public IActionResult OnGet(int id)
        {
            Customer = _context.Customers.FirstOrDefault(p => p.CustomerId == id); 

            if (Customer == null)
            {
                return NotFound();
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            
            _context.Attach(Customer).State = EntityState.Modified;

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Customers.Any(e => e.CustomerId == Customer.CustomerId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("Index");
        }

    }
}
