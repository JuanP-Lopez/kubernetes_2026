using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var port = int.Parse(
    Environment.GetEnvironmentVariable("PORT")
    ?? throw new InvalidOperationException("PORT is required.")
);

builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

var todoBackendUrl =
    Environment.GetEnvironmentVariable("TODO_BACKEND_URL")
    ?? throw new InvalidOperationException("TODO_BACKEND_URL is required.");

var todoHttpClient = new HttpClient
{
    BaseAddress = new Uri(todoBackendUrl.TrimEnd('/') + "/"),
    Timeout = TimeSpan.FromSeconds(
        int.Parse(Environment.GetEnvironmentVariable("TODO_BACKEND_TIMEOUT_SECONDS")!)
    )
};

var cacheDirectory =
    Environment.GetEnvironmentVariable("IMAGE_CACHE_PATH")
    ?? throw new InvalidOperationException("IMAGE_CACHE_PATH is required.");

var imagePath = Path.Combine(cacheDirectory, "image.jpg");
var metadataPath = Path.Combine(cacheDirectory, "metadata.txt");
var temporaryImagePath = Path.Combine(cacheDirectory, "image.tmp");
var temporaryMetadataPath = Path.Combine(cacheDirectory, "metadata.tmp");

var cacheDuration = TimeSpan.FromMinutes(
    int.Parse(Environment.GetEnvironmentVariable("IMAGE_CACHE_DURATION_MINUTES")!)
);

var imageSourceUrl =
    Environment.GetEnvironmentVariable("IMAGE_SOURCE_URL")
    ?? throw new InvalidOperationException("IMAGE_SOURCE_URL is required.");

var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(
        int.Parse(Environment.GetEnvironmentVariable("IMAGE_DOWNLOAD_TIMEOUT_SECONDS")!)
    )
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

        using var response = await httpClient.GetAsync(imageSourceUrl);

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



app.MapGet("/", async () =>
{
    List<TodoItem> todos;

    try
    {
        todos = await todoHttpClient.GetFromJsonAsync<List<TodoItem>>("todos")
            ?? new List<TodoItem>();
    }
    catch (HttpRequestException exception)
    {
        Console.WriteLine($"Unable to contact Todo Backend: {exception.Message}");

        return Results.Problem(
            detail: "The Todo Backend service is unavailable.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
    catch (TaskCanceledException)
    {
        return Results.Problem(
            detail: "The Todo Backend request timed out.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }

    var todoItemsHtml = todos.Count == 0
        ? "<li>No todos yet. Create your first todo!</li>"
        : string.Join(
            Environment.NewLine,
            todos.Select(todo =>
                $"<li>{System.Net.WebUtility.HtmlEncode(todo.Task)}</li>"
            )
        );

    var html = $$"""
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

                <form class="todo-form" method="post" action="/todos">
                    <input
                        type="text"
                        id="todo-input"
                        name="todo"
                        maxlength="140"
                        placeholder="What needs to be done?"
                        aria-label="New todo"
                        required
                    >
                    <button type="submit">Add +</button>
                </form>
            </section>

            <section class="todo-container">
                <h2>Existing todos</h2>

                <ul>
                    {{todoItemsHtml}}
                </ul>
            </section>
        </body>
        </html>
        """;

    return Results.Content(html, "text/html");
});


app.MapPost("/todos", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    var task = form["todo"].ToString().Trim();

    if (string.IsNullOrWhiteSpace(task))
    {
        return Results.BadRequest("Todo cannot be empty.");
    }

    if (task.Length > 140)
    {
        return Results.BadRequest("Todo cannot exceed 140 characters.");
    }

    try
    {
        var response = await todoHttpClient.PostAsJsonAsync(
            "todos",
            new CreateTodoRequest(task)
        );

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine(
                $"Todo Backend returned status: {(int)response.StatusCode}"
            );

            return Results.Problem(
                detail: "Unable to create the todo.",
                statusCode: StatusCodes.Status502BadGateway
            );
        }

        return Results.Redirect("/");
    }
    catch (HttpRequestException exception)
    {
        Console.WriteLine($"Unable to create todo: {exception.Message}");

        return Results.Problem(
            detail: "The Todo Backend service is unavailable.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
    catch (TaskCanceledException)
    {
        return Results.Problem(
            detail: "The Todo Backend request timed out.",
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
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

record TodoItem(int Id, string Task);
record CreateTodoRequest(string Task);