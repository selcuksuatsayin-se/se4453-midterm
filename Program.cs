using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// appsettings.json içinden connection string'i çek
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var app = builder.Build();

// Basit health-check
app.MapGet("/", () => "API is running");

// Ödevde istenen /hello endpoint'i
app.MapGet("/hello", async () =>
{
    await using var conn = new NpgsqlConnection(connectionString);

    try
    {
        await conn.OpenAsync();

        // Basit bir sorgu: sunucu zamanı
        await using var cmd = new NpgsqlCommand("SELECT NOW()", conn);
        var dbTime = await cmd.ExecuteScalarAsync();

        return Results.Ok(new
        {
            message = "Hello from /hello endpoint 👋",
            databaseConnection = "OK",
            dbTime
        });
    }
    catch (Exception ex)
    {
        // Hoca'ya gösterirken de işine yarar: neden bağlanamadığını görmek için.
        return Results.Problem($"Database connection FAILED: {ex.Message}");
    }
});

app.Run();
