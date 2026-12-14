using Microsoft.Extensions.Logging;

namespace Adliance.AspNetCore.Buddy.Testing.Shared;

/// <summary>
/// An <see cref="ILogger"/> that keeps all log entries in memory, e.g. to inspect them after a test.
/// All log levels are enabled; scopes are ignored. Not thread-safe.
/// </summary>
public class InMemoryLogger : ILogger
{
    private readonly List<(LogLevel, Exception?, string)> _logLines = new();

    /// <summary>
    /// All entries logged so far, in logging order, with their formatted message. This is a read-only live view, not a copy.
    /// </summary>
    public IEnumerable<(LogLevel Level, Exception? Exception, string Message)> Logs => this._logLines.AsReadOnly();

    /// <inheritdoc />
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        this._logLines.Add((logLevel, exception, formatter(state, exception)));
    }

    /// <summary>
    /// Always returns <c>true</c>.
    /// </summary>
    /// <param name="logLevel">Ignored.</param>
    /// <returns><c>true</c>.</returns>
    public bool IsEnabled(LogLevel logLevel) => true;

    /// <summary>
    /// Scopes are not supported; always returns <c>null</c>.
    /// </summary>
    /// <param name="state">Ignored.</param>
    /// <typeparam name="TState">The type of the scope state.</typeparam>
    /// <returns><c>null</c>.</returns>
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return null;
    }
}
