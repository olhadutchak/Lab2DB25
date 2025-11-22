using ShoppingOrderSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class OrdersController : Controller
{
    private readonly ShoppingContext _context;

    public OrdersController(ShoppingContext context)
    {
        _context = context;
    }

    // GET: Orders/Create
    public IActionResult Create()
    {
        // Створення списків для клієнтів і супермаркетів
        ViewData["Customers"] = new SelectList(_context.Customers, "Id", "FullName");
        ViewData["Supermarkets"] = new SelectList(_context.Supermarkets, "Id", "Name");

        return View();
    }

    // POST: Orders/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Order order)
    {
        if (ModelState.IsValid)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // Якщо форма не валідаційна, передаємо список клієнтів і супермаркетів
        ViewData["Customers"] = new SelectList(_context.Customers, "Id", "FullName");
        ViewData["Supermarkets"] = new SelectList(_context.Supermarkets, "Id", "Name");

        return View(order);
    }
    public IActionResult Edit(int id)
    {
        var order = _context.Orders.Include(o => o.Customer).Include(o => o.Supermarket).FirstOrDefault(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        // Заповнення списку клієнтів та супермаркетів
        var customersList = _context.Customers.Select(c => new { c.Id, c.FirstName, c.LastName, c.Address, c.Discount}).ToList();
        var supermarketsList = _context.Supermarkets.Select(s => new { s.Id, s.Name, s.Address }).ToList();

        ViewData["Customers"] = new SelectList(customersList, "Id", "FullName", order.CustomerId);
        ViewData["Supermarkets"] = new SelectList(supermarketsList, "Id", "Name", order.SupermarketId);

        return View(order);
    }

}
