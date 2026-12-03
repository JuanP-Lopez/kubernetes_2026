using System.Text;

var filePath = "/usr/src/app/files/output.txt";

var directory = Path.GetDirectoryName(filePath);

if (!string.IsNullOrEmpty(directory))
{
    Directory.CreateDirectory(directory);
}

var randomString = Guid.NewGuid().ToString();

Console.WriteLine($"Generator started. Random string: {randomString}");
Console.WriteLine($"New random string: {randomString}");
Console.WriteLine($"Writing logs to: {filePath}");

using var cancellationTokenSource = new CancellationTokenSource();

Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellationTokenSource.Cancel();
};

try
{
    await using var stream = new FileStream(
        filePath,
        FileMode.Append,
        FileAccess.Write,
        FileShare.ReadWrite
    );

    await using var writer = new StreamWriter(stream, Encoding.UTF8);

    while (!cancellationTokenSource.Token.IsCancellationRequested)
    {
        var timestamp = DateTimeOffset.UtcNow.ToString("O");
        var logEntry = $"{timestamp} : {randomString}";

        await writer.WriteLineAsync(logEntry);
        await writer.FlushAsync();

        Console.WriteLine(logEntry);

        await Task.Delay(
            TimeSpan.FromSeconds(5),
            cancellationTokenSource.Token
        );
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("Generator stopped.");
}