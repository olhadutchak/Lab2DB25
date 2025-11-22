using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoppingSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingSystem.Pages.Orders
{
    public class OrdersModel : PageModel
    {
        private readonly ShoppingContext _context;

        public OrdersModel(ShoppingContext context)
        {
            _context = context;
        }

        
        public IList<Order> Orders { get; set; }

        
        public IList<OrderDetail> OrderDetails { get; set; }

        
        public IList<ShoppingSystem.Models.Customer> Customers { get; set; }

        
        public IList<ShoppingSystem.Models.Supermarket> Supermarkets { get; set; }

        
        public IList<ShoppingSystem.Models.Product> Products { get; set; }
        public ShoppingSystem.Models.OrderDetail OrderDetail { get; set; }


        public void OnGet()
        {
            
            Orders = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Supermarket)
                .ToList();

           
            Customers = _context.Customers.ToList();
            Supermarkets = _context.Supermarkets.ToList();
            Products = _context.Products.ToList();

            
            if (Customers == null || !Customers.Any())
            {
                
            }
            if (Supermarkets == null || !Supermarkets.Any())
            {
               
            }
            if (Products == null || !Products.Any())
            {
                
            }
        }
        
        public IActionResult OnPostCreate(int CustomerId, int SupermarketId, DateTime OrderDate)
        {
            
            var newOrder = new Order
            {
                CustomerId = CustomerId,
                SupermarketId = SupermarketId,
                OrderDate = OrderDate
            };

            
            _context.Orders.Add(newOrder);
            _context.SaveChanges();

            
            return RedirectToPage();  
        }

        
        public IActionResult OnPostAddDetail(int orderId, int ProductId, int Quantity)
        {
            var order = _context.Orders.Find(orderId);
            var product = _context.Products.Find(ProductId);

            if (order != null && product != null)
            {
                var orderDetail = new OrderDetail
                {
                    OrderId = orderId,
                    ProductId = ProductId,
                    Quantity = Quantity
                };

               
                _context.OrderDetails.Add(orderDetail);
                _context.SaveChanges();
            }

           
            return RedirectToPage();
        }

        
        public IActionResult OnPostDetails(int orderId)
        {
           
            Orders = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Supermarket)
                .ToList();

            
            OrderDetails = _context.OrderDetails
                .Where(od => od.OrderId == orderId) 
                .Include(od => od.Product)  
                .ToList();  

           
            if (OrderDetails == null || !OrderDetails.Any())
            {
                
                TempData["Message"] = "No order details available.";
            }

            return Page();  
        }
        public IActionResult OnPostDelete(int orderId)
        {
            
            var order = _context.Orders.Find(orderId);

            if (order != null)
            {
                
                var orderDetails = _context.OrderDetails.Where(od => od.OrderId == orderId).ToList();
                if (orderDetails.Any())
                {
                    
                    _context.OrderDetails.RemoveRange(orderDetails);
                }

 
                _context.Orders.Remove(order);

                
                _context.SaveChanges();
            }

            
            return RedirectToPage();
        }
      
       

    }
}
