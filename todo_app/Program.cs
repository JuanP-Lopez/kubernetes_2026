using System.Net.Http;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var portVal = Environment.GetEnvironmentVariable("PORT");
var port = int.TryParse(portVal, out var definedPort) && definedPort is > 0 and <= 65535 ? definedPort : 8080;

builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
var app = builder.Build();

var cacheDirectory = Environment.GetEnvironmentVariable("IMAGE_CACHE_PATH") ?? "/app/cache";
var imagePath = Path.Combine(cacheDirectory, "image.jpg");
var metadataPath = Path.Combine(cacheDirectory, "metadata.txt");
var temporaryImagePath = Path.Combine(cacheDirectory, "image.tmp");
var temporaryMetadataPath = Path.Combine(cacheDirectory, "metadata.tmp");

var cacheDuration = TimeSpan.FromMinutes(10);

var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(30)
};

var refreshLock = new SemaphoreSlim(1, 1);

Directory.CreateDirectory(cacheDirectory);

bool IsCacheExpired()
{
    if (!File.Exists(imagePath) || !File.Exists(metadataPath))
        return true;

    if (!DateTimeOffset.TryParse(
        File.ReadAllText(metadataPath),
        out var downloadedAt))
        return true;

    return DateTimeOffset.UtcNow - downloadedAt >= cacheDuration;
}

async Task RefreshImageAsync()
{
    await refreshLock.WaitAsync();

    try
    {
        if (!IsCacheExpired())
            return;

        Console.WriteLine("Downloading a new image from Lorem Picsum...");

        using var response = await httpClient.GetAsync(
            "https://picsum.photos/1200"
        );

        response.EnsureSuccessStatusCode();

        var contentType = response.Content.Headers.ContentType?.MediaType;

        if (contentType is null || !contentType.StartsWith("image/"))
            throw new InvalidOperationException(
                "Lorem Picsum did not return an image."
            );

        var imageBytes = await response.Content.ReadAsByteArrayAsync();

        if (imageBytes.Length == 0)
            throw new InvalidOperationException("Downloaded image is empty.");

        var downloadedAt = DateTimeOffset.UtcNow;

        await File.WriteAllBytesAsync(temporaryImagePath, imageBytes);
        await File.WriteAllTextAsync(
            temporaryMetadataPath,
            downloadedAt.ToString("O"),
            Encoding.UTF8
        );

        File.Move(temporaryImagePath, imagePath, true);
        File.Move(temporaryMetadataPath, metadataPath, true);

        Console.WriteLine(
            $"Image cache updated at {downloadedAt:O}. " +
            $"Size: {imageBytes.Length} bytes."
        );
    }
    finally
    {
        refreshLock.Release();

        if (File.Exists(temporaryImagePath))
            File.Delete(temporaryImagePath);

        if (File.Exists(temporaryMetadataPath))
            File.Delete(temporaryMetadataPath);
    }
}

async Task RefreshImageInBackgroundAsync()
{
    try
    {
        await RefreshImageAsync();
    }
    catch (Exception exception)
    {
        Console.WriteLine(
            $"Background image refresh failed: {exception.Message}"
        );
    }
}


app.MapGet("/", () =>
{
    var html = """
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>Kubernetes Todo App</title>
            <style>
                body {
                    font-family: Arial, sans-serif;
                    max-width: 900px;
                    margin: 40px auto;
                    padding: 20px;
                    color: #222;
                    background: #f5f5f5;
                }

                h1, h2 {
                    color: #333;
                }

                .todo-container {
                    background: white;
                    padding: 24px;
                    border-radius: 12px;
                    margin-bottom: 30px;
                    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
                }

                .todo-form {
                    display: flex;
                    gap: 10px;
                }

                input {
                    flex: 1;
                    min-width: 0;
                    padding: 12px;
                    border: 1px solid #ccc;
                    border-radius: 6px;
                    font-size: 16px;
                }

                button {
                    padding: 12px 22px;
                    border: none;
                    border-radius: 6px;
                    background: #2563eb;
                    color: white;
                    font-size: 16px;
                    cursor: pointer;
                }

                button:hover {
                    background: #1d4ed8;
                }

                ul {
                    padding-left: 20px;
                }

                li {
                    padding: 10px;
                    margin-bottom: 8px;
                    background: #f1f5f9;
                    border-radius: 6px;
                }

                img {
                    width: 100%;
                    height: auto;
                    border-radius: 12px;
                }

                @media (max-width: 500px) {
                    .todo-form {
                        flex-direction: column;
                    }
                }
            </style>
        </head>
        <body>
            <h1>Todo App</h1>

            <section>
                <h2>Random image from Lorem Picsum</h2>
                <img src="/image" alt="Random image">
            </section>

            <section class="todo-container">
                <h2>Create a new todo</h2>

                <form class="todo-form">
                    <input
                        type="text"
                        id="todo-input"
                        name="todo"
                        maxlength="140"
                        placeholder="What needs to be done?"
                        aria-label="New todo"
                    >
                    <button type="button">Add +</button>
                </form>
            </section>

            <section class="todo-container">
                <h2>Existing todos</h2>

                <ul>
                    <li>Learn Kubernetes</li>
                    <li>Build a Todo application</li>
                    <li>Explore persistent volumes</li>
                    <li>Practice Docker and containers</li>
                </ul>
            </section>
        </body>
        </html>
        """;

    return Results.Content(html, "text/html");
});


app.MapGet("/image", async () =>
{
    if (!File.Exists(imagePath))
    {
        await RefreshImageAsync();
    }
    else if (IsCacheExpired())
    {
        _ = RefreshImageInBackgroundAsync();
    }

    var imageBytes = await File.ReadAllBytesAsync(imagePath);

    return Results.File(imageBytes, "image/jpeg");
});

if (builder.Configuration.GetValue<bool>("ENABLE_SHUTDOWN_ENDPOINT"))
{
    app.MapPost("/shutdown", () =>
    {
        _ = Task.Run(async () =>
        {
            await Task.Delay(500);
            app.Lifetime.StopApplication();
        });

        return Results.Ok("Application shutting down.");
    });
}

app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine($"Server started on port {port}");
    Console.WriteLine($"Image cache directory: {cacheDirectory}");
});

app.Run();