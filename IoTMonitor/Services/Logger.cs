namespace IoTMonitor;

// Singleton pattern: one shared logger
public sealed class Logger
{
    public static Logger Instance { get; } = new Logger();
    private Logger() { }

    public void Log(string message)
    {
        try
        {
            File.AppendAllText("log.txt", $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not write to the log: {ex.Message}");
        }
    }
}

