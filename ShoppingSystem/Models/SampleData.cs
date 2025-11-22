
namespace ShoppingSystem.Models
{
    public static class SampleData
    {
        public static void Initialize(ShoppingContext context)
        {
            // Додавання продуктів, якщо їх немає
            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product { Name = "Milk", Price = 1.20M },
                    new Product { Name = "Bread", Price = 0.80M },
                    new Product { Name = "Apple", Price = 0.50M }
                );
                context.SaveChanges();
            }

            // Додавання клієнтів, якщо їх немає
            if (!context.Customers.Any())
            {
                context.Customers.AddRange(
                    new Customer { FirstName = "Zosya", LastName = "Sinitsina", Address = "Chernomorsk", Discount = 8 },
                    new Customer { FirstName = "Semuiel M.", LastName = "Panikovskyi", Address = "Chernomorsk", Discount = 5 },
                    new Customer { FirstName = "Adam", LastName = "Kozlevych", Address = "Chernomorsk", Discount = 10 },
                    new Customer { FirstName = "Madam", LastName = "Gritsatsuieva", Address = "Ensk", Discount = 6 },
                    new Customer { FirstName = "Ostap", LastName = "Bender", Address = "Rio de Zhmerinka", Discount = 15 },
                    new Customer { FirstName = "Shura", LastName = "Balaganov", Address = "Odessa", Discount = 20 }
                );
                context.SaveChanges();
            }
        }
    }
}
