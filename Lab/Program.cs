using Lab.DAL;
using Lab.DAL.Settings;
using Lab.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<LabDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddTransient<SeedService>();

builder.Services.Configure<MongoDBSettings>(
    builder.Configuration.GetSection("MongoDBSettings"));

builder.Services.AddSingleton<IMongoClient>(s =>
{
    var settings = s.GetRequiredService<IOptions<MongoDBSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton<StudentService>();

builder.Services.AddSingleton<MongoTestService>();
builder.Services.AddHostedService<UpdateService>();

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seedService = scope.ServiceProvider.GetRequiredService<SeedService>();
    await seedService.SeedAsync(); 
}

using (var scope = app.Services.CreateScope())
{
    var mongoTest = scope.ServiceProvider.GetRequiredService<MongoTestService>();
    await mongoTest.TestConnectionAsync();
}

app.MapControllers();
app.Run();
