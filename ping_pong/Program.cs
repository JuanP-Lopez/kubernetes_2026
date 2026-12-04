var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string filePath = "/usr/src/app/pingpong/pingpong.txt";
var directory = Path.GetDirectoryName(filePath);

if (!string.IsNullOrEmpty(directory))
{
    Directory.CreateDirectory(directory);
}

long requestCount = File.Exists(filePath) ? long.Parse(File.ReadAllText(filePath)) : 0;

var counterLock = new object();

app.MapGet("/pingpong", () =>
{
    lock (counterLock)
    {
        requestCount++;
        File.WriteAllText(filePath, requestCount.ToString());

        return Results.Text($"pong {requestCount - 1}");
    }
});

app.Run("http://0.0.0.0:8080");