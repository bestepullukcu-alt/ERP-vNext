using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>Everything the service writes to its log, after its own filters: this provider adds none and changes none.</summary>
internal sealed class CapturedLogs : ILoggerProvider
{
    private readonly ConcurrentQueue<Entry> _entries = new();

    public IReadOnlyList<Entry> Entries => _entries.ToArray();

    /// <summary>All lines as one text, to search for what must not be there.</summary>
    public string Text => string.Join('\n', Entries.Select(entry => $"{entry.Level} {entry.Category} {entry.Message}"));

    /// <summary>The same without the lines of the shared audit library, whose errors carry the exception's own text.</summary>
    public string OwnText => string.Join('\n', Entries
        .Where(entry => !entry.Category.StartsWith("Diten.BuildingBlocks.CentralAudit", StringComparison.Ordinal))
        .Select(entry => $"{entry.Level} {entry.Category} {entry.Message}"));

    public ILogger CreateLogger(string categoryName) => new Logger(categoryName, _entries);

    public void Dispose()
    {
    }

    internal sealed record Entry(LogLevel Level, string Category, string Message);

    private sealed class Logger(string category, ConcurrentQueue<Entry> entries) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
            => entries.Enqueue(new Entry(logLevel, category, $"{formatter(state, exception)} {exception}"));
    }
}
