var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var filePath = "/usr/src/app/files/output.txt";
var pingpongFilePath = "/usr/src/app/pingpong/pingpong.txt";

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
        var pingpongCount = File.Exists(pingpongFilePath) ? await File.ReadAllTextAsync(pingpongFilePath) : "0";

        content += $"Ping Pongs: {pingpongCount.Trim()}";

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
});

app.Run("http://0.0.0.0:8080");