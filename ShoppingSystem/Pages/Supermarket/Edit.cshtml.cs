using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ShoppingSystem.Pages.Supermarket
{
        public class EditModel : PageModel
        {
            private readonly ShoppingContext _context;

            public EditModel(ShoppingContext context)
            {
                _context = context;
            }

            [BindProperty]
            public ShoppingSystem.Models.Supermarket Supermarket{ get; set; }

            public IActionResult OnGet(int id)
            {
               Supermarket = _context.Supermarkets.FirstOrDefault(p => p.Id == id);  // Make sure you are querying by ProductId

                if (Supermarket == null)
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

                // Ensure the product's id is valid (it should be set on the Product model from the form)
                _context.Attach(Supermarket).State = EntityState.Modified;

                try
                {
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Supermarkets.Any(e => e.Id == Supermarket.Id))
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
