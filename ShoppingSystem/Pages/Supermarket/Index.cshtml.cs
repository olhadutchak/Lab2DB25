using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingSystem.Models;

namespace ShoppingSystem.Pages.Supermarket
{
    public class SupermarketModel : PageModel
    {
        private readonly ShoppingContext _context;

        public SupermarketModel(ShoppingContext context)
        {
            _context = context;
        }

        // Кількість елементів на одній сторінці
        public int PageSize { get; set; } = 3;

        // Поточний номер сторінки
        public int PageNumber { get; set; } = 1;

        // Загальна кількість сторінок
        public int TotalPages { get; set; }

        // Список супермаркетів для поточної сторінки
        public IList<ShoppingSystem.Models.Supermarket> Supermarkets { get; set; }

        public void OnGet(int pageNumber = 1)
        {
            // Встановлюємо поточний номер сторінки
            PageNumber = pageNumber;

            // Рахуємо загальну кількість супермаркетів
            var totalSupermarkets = _context.Supermarkets.Count();

            // Обчислюємо кількість сторінок на основі розміру сторінки
            TotalPages = (int)Math.Ceiling(totalSupermarkets / (double)PageSize);

            // Отримуємо супермаркети для поточної сторінки
            Supermarkets = _context.Supermarkets
                .Skip((PageNumber - 1) * PageSize) // Пропускаємо записи попередніх сторінок
                .Take(PageSize) // Бере записи для поточної сторінки
                .ToList();
        }
    }

}
