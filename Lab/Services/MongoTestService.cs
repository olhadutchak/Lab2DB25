using Lab.DAL;
using Lab.DAL.Settings;
using MongoDB.Driver;
using Microsoft.Extensions.Options;

namespace Lab.Services;

public class MongoTestService
{
    private readonly IMongoDatabase _database;

    public MongoTestService(IOptions<MongoDBSettings> settings, IMongoClient client)
    {
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public async Task TestConnectionAsync()
    {
        try
        {
            var collections = await _database.ListCollectionNames().ToListAsync();
            Console.WriteLine("MongoDB підключено! Колекції у базі:");
            foreach (var c in collections)
            {
                Console.WriteLine(c);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка підключення до MongoDB: " + ex.Message);
        }
    }
}
