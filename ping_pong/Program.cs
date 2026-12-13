using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = new NpgsqlConnectionStringBuilder
{
    Host = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "postgres-svc",
    Port = int.Parse(Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5432"),
    Database = Environment.GetEnvironmentVariable("POSTGRES_DB"),
    Username = Environment.GetEnvironmentVariable("POSTGRES_USER"),
    Password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")
}.ConnectionString;

var dataSource = NpgsqlDataSource.Create(connectionString);

var app = builder.Build();

// Inicializar la tabla y el contador.
await using (var connection = await dataSource.OpenConnectionAsync())
{
    await using var command = new NpgsqlCommand("""
        CREATE TABLE IF NOT EXISTS ping_pong_counter (
            id INTEGER PRIMARY KEY,
            count BIGINT NOT NULL
        );

        INSERT INTO ping_pong_counter (id, count)
        VALUES (1, 0)
        ON CONFLICT (id) DO NOTHING;
        """, connection);

    await command.ExecuteNonQueryAsync();
}

app.MapGet("/pingpong", async () =>
{
    await using var connection = await dataSource.OpenConnectionAsync();

    await using var command = new NpgsqlCommand("""
        UPDATE ping_pong_counter
        SET count = count + 1
        WHERE id = 1
        RETURNING count;
        """, connection);

    var count = (long)(await command.ExecuteScalarAsync())!;

    return Results.Text($"pong {count - 1}");
});

app.MapGet("/pongs", async () =>
{
    await using var connection = await dataSource.OpenConnectionAsync();

    await using var command = new NpgsqlCommand(
        "SELECT count FROM ping_pong_counter WHERE id = 1;",
        connection);

    var count = (long)(await command.ExecuteScalarAsync())!;

    return Results.Text(count.ToString());
});

app.Run("http://0.0.0.0:8080");