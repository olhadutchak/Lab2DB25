using ShoppingOrderSystem.Models; // Простір імен вашого DbContext
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Додаємо сервіс для контролерів з представленнями (MVC)
builder.Services.AddControllersWithViews();

// Додаємо ваш DbContext і налаштовуємо його підключення
builder.Services.AddDbContext<ShoppingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Перевірка та ініціалізація даних
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        SampleData.Initialize(services);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка ініціалізації даних: {ex.Message}");
    }
}


// Налаштування middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.MapControllerRoute(
    name: "root",
    pattern: "/",
    defaults: new { controller = "Home", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); 
Console.WriteLine("Програма стартує...");


app.Run();
