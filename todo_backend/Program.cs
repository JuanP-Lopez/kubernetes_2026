var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var todos = new List<TodoItem>();
var nextId = 1;
var todosLock = new object();

app.MapGet("/todos", () =>
{
    lock (todosLock)
    {
        return Results.Ok(todos.ToList());
    }
});

app.MapPost("/todos", (CreateTodoRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Task))
    {
        return Results.BadRequest("Todo cannot be empty.");
    }

    if (request.Task.Length > 140)
    {
        return Results.BadRequest("Todo cannot exceed 140 characters.");
    }

    lock (todosLock)
    {
        var todo = new TodoItem(
            nextId++,
            request.Task.Trim()
        );

        todos.Add(todo);

        return Results.Created($"/todos/{todo.Id}", todo);
    }
});

var port = int.Parse(
    Environment.GetEnvironmentVariable("PORT")
    ?? throw new InvalidOperationException("PORT is required.")
);
app.Run($"http://0.0.0.0:{port}");

record TodoItem(int Id, string Task);
record CreateTodoRequest(string Task);