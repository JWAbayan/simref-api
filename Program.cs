using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
await using var dataSource = NpgsqlDataSource.Create(connectionString);


app.MapGet("/health", async (IConfiguration config) =>
{
    var connectionString = config.GetConnectionString("PostgresConnection");

    try
    {
        using var connection = NpgsqlDataSource.Create(connectionString);
        await connection.OpenConnectionAsync();

        return Results.Ok("Connection Healthy!");
    }catch(Exception e)
    {
        return Results.Problem("Failed to Connect");
    }
});

app.Run();

