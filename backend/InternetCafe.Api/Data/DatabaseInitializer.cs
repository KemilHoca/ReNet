namespace InternetCafe.Api.Data;

/// <summary>
/// "dotnet run -- --init-db" komutuyla şema ve örnek veri dosyalarını çalıştırır.
/// İki dosya da tekrar çalıştırılabilir olduğundan var olan veriler silinmez.
/// </summary>
public class DatabaseInitializer
{
    private readonly Database _database;
    private readonly IWebHostEnvironment _environment;

    public DatabaseInitializer(Database database, IWebHostEnvironment environment)
    {
        _database = database;
        _environment = environment;
    }

    public async Task RunAsync()
    {
        string[] files = { "01_schema.sql", "02_seed.sql" };

        foreach (string file in files)
        {
            string path = Path.Combine(_environment.ContentRootPath, "Database", file);
            string sql = await File.ReadAllTextAsync(path);
            await _database.ExecuteAsync(sql);
            Console.WriteLine($"{file} çalıştırıldı.");
        }
    }
}
