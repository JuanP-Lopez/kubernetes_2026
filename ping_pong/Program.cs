var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

long counter = -1;

app.MapGet("/pingpong", () =>
{
    var currentCount = Interlocked.Increment(ref counter);

    return Results.Text($"pong {currentCount}");
});

app.Run("http://0.0.0.0:8080");
