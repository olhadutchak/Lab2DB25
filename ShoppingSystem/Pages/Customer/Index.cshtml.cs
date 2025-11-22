using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoppingSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingSystem.Pages.Customer
{
    public class CustomerModel : PageModel
    {
        private readonly ShoppingContext _context;

        public CustomerModel(ShoppingContext context)
        {
            _context = context;
        }

        
        public string CurrentSort { get; set; }
        public string LastNameSort { get; set; }
        public string AddressSort { get; set; }

        public string SearchQuery { get; set; }

        public IList<ShoppingSystem.Models.Customer> Customers { get; set; }

        public void OnGet(string sortOrder, string searchQuery)
        {
            
            sortOrder = sortOrder ?? "lastName_asc";
            CurrentSort = sortOrder;
            LastNameSort = sortOrder == "lastName_asc" ? "lastName_desc" : "lastName_asc";
            AddressSort = sortOrder == "address_asc" ? "address_desc" : "address_asc";

            
            IQueryable<ShoppingSystem.Models.Customer> customersIQ = _context.Customers;

            
            if (!string.IsNullOrEmpty(searchQuery))
            {
                customersIQ = customersIQ.Where(c => c.FirstName.Contains(searchQuery) || c.LastName.Contains(searchQuery));
            }

            
            switch (sortOrder)
            {
                case "lastName_desc":
                    customersIQ = customersIQ.OrderByDescending(c => c.LastName);
                    break;
                case "lastName_asc":
                    customersIQ = customersIQ.OrderBy(c => c.LastName);
                    break;
                case "address_desc":
                    customersIQ = customersIQ.OrderByDescending(c => c.Address);
                    break;
                case "address_asc":
                    customersIQ = customersIQ.OrderBy(c => c.Address);
                    break;
                default:
                    customersIQ = customersIQ.OrderBy(c => c.LastName); 
                    break;
            }

            
            Customers = customersIQ.ToList();
        }
    }

}
