using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Supermarket;

public class CreateModel : PageModel
{
    private readonly ShoppingContext _context;

    public CreateModel(ShoppingContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ShoppingSystem.Models.Supermarket Supermarket { get; set; }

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
        Console.WriteLine("Product Name: " + Supermarket.Name); // Вивести ім'я
        Console.WriteLine("Product adress: " + Supermarket.Address); // Вивести ціну

        _context.Supermarkets.Add(Supermarket);
        _context.SaveChanges();

        return RedirectToPage("./Index");
    }
}
