using Microsoft.EntityFrameworkCore;
using ShoppingOrderSystem.Models;

public static class SampleData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        // ќтримуЇмо контекст через DI зам≥сть створенн€ нового екземпл€ра
        var context = serviceProvider.GetRequiredService<ShoppingContext>();

        if (!context.Customers.Any())
        {
            context.Customers.AddRange(
                new Customer { FirstName = "John", LastName = "Doe", Address = "Street 1", Discount = 10 },
                new Customer { FirstName = "Jane", LastName = "Smith", Address = "Street 2", Discount = 15 }
            );

            context.Supermarkets.AddRange(
                new Supermarket { Name = "SuperMart", Address = "Market St" },
                new Supermarket { Name = "MegaStore", Address = "Mega St" }
            );

            context.Products.AddRange(
                new Product { Name = "Apple", Price = 0.5f },
                new Product { Name = "Banana", Price = 0.3f }
            );

            context.SaveChanges();
        }
    }
}
