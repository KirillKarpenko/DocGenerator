namespace WebApi.Logging;

public class FileLogger(string generalLogPath, string errorLogPath, string categoryName, LogLevel minLogLevel) : ILogger
{
    private readonly string _generalLogPath = generalLogPath;
    private readonly string _errorLogPath = errorLogPath;
    private readonly string _categoryName = categoryName;
    private readonly LogLevel _minLogLevel = minLogLevel;
    private static readonly object _logLock = new();

    IDisposable ILogger.BeginScope<TState>(TState state)
    {
        return null!;
    }

    public bool IsEnabled(LogLevel logLevel) => logLevel >= _minLogLevel;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        var logFilePath = logLevel == LogLevel.Error || exception != null ? _errorLogPath : _generalLogPath;
        var logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{logLevel}] {_categoryName}: {formatter(state, exception)}";

        if (exception != null)
        {
            int exceptionDepth = 0;

            while (exception != null)
            {
                exceptionDepth++;
                WriteLogToFileAsync(_errorLogPath, $"Exception {exceptionDepth}: {exception.GetType().Name}");
                WriteLogToFileAsync(_errorLogPath, $"Message: {exception.Message}");

                if (!string.IsNullOrWhiteSpace(exception.StackTrace))
                {
                    WriteLogToFileAsync(_errorLogPath, exception.StackTrace);
                }

                exception = exception.InnerException;
            }
        }

        WriteLogToFileAsync(logFilePath, logMessage);
    }

    private static void WriteLogToFileAsync(string errorPath, string message)
    {
        var fileWithDate = errorPath.Replace("{Date}", DateTime.UtcNow.ToString("yyyy-MM-dd"));

        Directory.CreateDirectory(Path.GetDirectoryName(fileWithDate)!);

        lock (_logLock)
        {
            File.AppendAllText(fileWithDate, message + Environment.NewLine);
        }
    }
}
