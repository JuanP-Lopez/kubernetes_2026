var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var filePath = "/usr/src/app/files/output.txt";

var httpClient = new HttpClient
{
    BaseAddress = new Uri("http://ping-pong-svc/"),
    Timeout = TimeSpan.FromSeconds(5)
};

app.MapGet("/", async () =>
{
    if (!File.Exists(filePath))
    {
        return Results.Problem(
            detail: "The log file is not available yet.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }

    try
    {
        await using var stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite
        );

        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();

        var pingpongCount = await httpClient.GetStringAsync("pongs");

        content += $"Ping / Pongs: {pingpongCount.Trim()}";

        return Results.Text(
            content,
            contentType: "text/plain"
        );
    }
    catch (IOException)
    {
        return Results.Problem(
            detail: "Unable to read the log file.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
    catch (HttpRequestException exception)
    {
        Console.WriteLine($"Unable to contact Ping Pong: {exception.Message}");

        return Results.Problem(
            detail: "Unable to retrieve the Ping Pong counter.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
    catch (TaskCanceledException)
    {
        return Results.Problem(
            detail: "The Ping Pong request timed out.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
});

app.Run("http://0.0.0.0:8080");