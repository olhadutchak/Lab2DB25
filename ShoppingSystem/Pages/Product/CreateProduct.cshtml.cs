using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using ShoppingSystem.Models;
namespace ShoppingSystem.Pages.Product
{
    public class CreateProductModel : PageModel
    {
        private readonly ShoppingContext _context;

        public CreateProductModel(ShoppingContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ShoppingSystem.Models.Product Product { get; set; } // Модель продукту

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Перевірка даних перед збереженням
            Console.WriteLine("Product Name: " + Product.Name); // Вивести ім'я
            Console.WriteLine("Product Price: " + Product.Price); // Вивести ціну

            _context.Products.Add(Product);  // Додаємо новий продукт до контексту
            _context.SaveChanges(); // Зберігаємо зміни в базу даних

            return RedirectToPage("Index"); // Перенаправлення після збереження
        }
    }
}
