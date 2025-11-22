using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Supermarket
{
    public class DeleteModel : PageModel
    {
        private readonly ShoppingContext _context;

        public DeleteModel(ShoppingContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ShoppingSystem.Models.Supermarket Supermarket { get; set; }

        public IActionResult OnGet(int id)
        {
            Supermarket = _context.Supermarkets.FirstOrDefault(p => p.Id == id);

            if (Supermarket == null)
            {
                return NotFound();
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            var supermarket = _context.Supermarkets.FirstOrDefault(p => p.Id == Supermarket.Id);

            if (supermarket == null)
            {
                return NotFound();
            }

            _context.Supermarkets.Remove(supermarket);
            _context.SaveChanges();

            return RedirectToPage("/Supermarket/Index");
        }
    }

}
