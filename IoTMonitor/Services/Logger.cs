namespace IoTMonitor;

// Singleton pattern: one shared logger
public sealed class Logger
{
    // The single instance, used everywhere as Logger.Instance
    public static Logger Instance { get; } = new Logger();

    // Private constructor stops other classes creating more loggers
    private Logger() { }

    public void Log(string message)
    {
        try
        {
            // Adds a timestamped line and keeps the older entries
            File.AppendAllText("log.txt", $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}");
        }
        // A logging problem should not crash the program
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not write to the log: {ex.Message}");
        }
    }
}