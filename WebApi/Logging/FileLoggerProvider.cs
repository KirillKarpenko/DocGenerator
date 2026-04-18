using System.Collections.Concurrent;

namespace WebApi.Logging;

public class FileLoggerProvider(string generalLogPath, string errorLogPath, LogLevel minLogLevel) : ILoggerProvider
{
    private readonly string _generalLogPath = generalLogPath;
    private readonly string _errorLogPath = errorLogPath;
    private readonly LogLevel _minLogLevel = minLogLevel;
    private readonly ConcurrentDictionary<string, FileLogger> _loggers = new();
    private bool _disposed;

    ~FileLoggerProvider()
    {
        Dispose(false);
    }

    public ILogger CreateLogger(string categoryName)
    {
        return _loggers.GetOrAdd(categoryName, name => new FileLogger(_generalLogPath, _errorLogPath, name, _minLogLevel));
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _loggers.Clear();
            }

            _disposed = true;
        }
    }
}
