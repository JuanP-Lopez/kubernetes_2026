using System.Threading;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

long requestCount = 0;

app.MapGet("/pingpong", () =>
{
    var currentCount = Interlocked.Increment(ref requestCount);

    return Results.Text($"pong {currentCount - 1}");
});

app.MapGet("/pongs", () =>
{
    var currentCount = Interlocked.Read(ref requestCount);

    return Results.Text(currentCount.ToString());
});

app.Run("http://0.0.0.0:8080");