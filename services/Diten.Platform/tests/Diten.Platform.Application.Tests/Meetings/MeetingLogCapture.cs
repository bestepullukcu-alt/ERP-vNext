using System.Collections;
using System.Text;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28 P5 — the test host's log sink. One entry per log call (and per opened scope): category, level, the formatted
/// message, every structured field and the exception text. A row takes <see cref="Position"/> just before its request and reads
/// only what was written after it.
/// </summary>
internal sealed class MeetingLogCapture : ILoggerProvider
{
    private readonly List<string> _entries = [];

    public int Position
    {
        get { lock (_entries) { return _entries.Count; } }
    }

    public string Since(int position)
    {
        lock (_entries) { return string.Join('\n', _entries.Skip(position)); }
    }

    public ILogger CreateLogger(string categoryName) => new Sink(this, categoryName);

    public void Dispose()
    {
    }

    private void Add(string entry)
    {
        lock (_entries) { _entries.Add(entry); }
    }

    private static string Fields(object? state)
    {
        if (state is not IEnumerable<KeyValuePair<string, object?>> pairs)
        {
            return state?.ToString() ?? string.Empty;
        }

        var text = new StringBuilder();
        foreach (var pair in pairs)
        {
            text.Append(' ').Append(pair.Key).Append('=');
            if (pair.Value is IEnumerable many and not string)
            {
                foreach (var item in many)
                {
                    text.Append(item).Append(',');
                }
            }
            else
            {
                text.Append(pair.Value);
            }
        }

        return text.ToString();
    }

    private sealed class Sink(MeetingLogCapture capture, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            capture.Add($"scope {category}:{Fields(state)}");
            return null;
        }

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => capture.Add($"{logLevel} {category}: {formatter(state, exception)} |{Fields(state)} | {exception}");
    }
}

/// <summary>
/// MOD-0357 S28 P5 — the made-up personal values the no-leak rows seed, and the one assertion over them. No value here names a
/// real person or a real address. A value proves something only where it was really seeded: title, description and place on a
/// meeting or in the request, the person name in the host's AuthService double, the address in the caller's token.
/// </summary>
internal static class S28Pii
{
    public const string Title = "S28-GIZLI-BASLIK";
    public const string Description = "S28-GIZLI-ACIKLAMA";
    public const string Place = "S28-GIZLI-YER";
    public const string Person = "S28-GIZLI-KISI";
    public const string Email = "s28-gizli@example.test";

    public static readonly string[] All = [Title, Description, Place, Person, Email];

    /// <summary>Neither the log written since <paramref name="position"/> nor the answer's body carries any of the values.</summary>
    public static void AssertAbsent(MeetingLogCapture logs, int position, string body)
    {
        AssertAbsentFromLog(logs, position);
        foreach (var value in All)
        {
            Assert.DoesNotContain(value, body, StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>The log written since <paramref name="position"/> carries none of the values.</summary>
    public static void AssertAbsentFromLog(MeetingLogCapture logs, int position)
    {
        var written = logs.Since(position);
        Assert.NotEmpty(written);   // the request did log: an empty capture would prove nothing
        foreach (var value in All)
        {
            Assert.DoesNotContain(value, written, StringComparison.OrdinalIgnoreCase);
        }
    }
}
