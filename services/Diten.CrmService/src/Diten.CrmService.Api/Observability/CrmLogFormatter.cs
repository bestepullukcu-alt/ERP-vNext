using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Serilog.Events;
using Serilog.Formatting;

namespace Diten.CrmService.Api.Observability;

/// <summary>One JSON object per line. Every text - message, exception, property - passes <see cref="Mask"/> first.</summary>
public sealed partial class CrmLogFormatter : ITextFormatter
{
    private const string Masked = "[MASKED]";
    private static readonly JsonWriterOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public void Format(LogEvent logEvent, TextWriter output)
    {
        using var buffer = new MemoryStream();
        using (var json = new Utf8JsonWriter(buffer, Options))
        {
            json.WriteStartObject();
            json.WriteString("time", logEvent.Timestamp);
            json.WriteString("level", logEvent.Level.ToString());

            // rendered from the masked values, so a masked property is not readable in the sentence either
            var properties = logEvent.Properties.ToDictionary(p => p.Key, p => MaskValue(p.Key, p.Value), StringComparer.Ordinal);
            json.WriteString("message", Mask(logEvent.MessageTemplate.Render(properties)));
            if (logEvent.Exception is { } exception)
            {
                json.WriteString("exception", Mask(exception.ToString()));
            }

            foreach (var (name, value) in properties)
            {
                json.WriteString("p." + name, value is ScalarValue scalar ? scalar.Value?.ToString() : Mask(value.ToString()));
            }

            json.WriteEndObject();
        }

        output.WriteLine(Encoding.UTF8.GetString(buffer.ToArray()));
    }

    /// <summary>Secrets and personal data that can appear inside a text we did not write ourselves (driver and library messages).</summary>
    public static string Mask(string text)
    {
        text = DuplicateKey().Replace(text, "dup key: { " + Masked + " }");
        text = ConnectionString().Replace(text, "$1" + Masked);
        text = Jwt().Replace(text, Masked);
        text = Secret().Replace(text, "$1" + Masked);
        text = Email().Replace(text, Masked);
        return Phone().Replace(text, Masked);
    }

    private static LogEventPropertyValue MaskValue(string name, LogEventPropertyValue value) =>
        SensitiveName().IsMatch(name) ? new ScalarValue(Masked)
        : value is ScalarValue { Value: string text } ? new ScalarValue(Mask(text))
        : value;

    // Mongo repeats the stored value: an account name, a phone, a tenant id
    [GeneratedRegex(@"dup key:\s*\{.*\}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex DuplicateKey();

    [GeneratedRegex(@"\b((?:mongodb(?:\+srv)?|amqps?)://)[^\s'""]+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ConnectionString();

    [GeneratedRegex(@"\beyJ[\w-]+\.[\w-]+(?:\.[\w-]*)?", RegexOptions.CultureInvariant)]
    private static partial Regex Jwt();

    [GeneratedRegex(@"\b((?:password|pwd|secret|api[_-]?key|(?:access|refresh)?[_-]?token|authorization)[""']?\s*[:=]\s*[""']?(?:bearer\s+)?)[^\s,;""'}]+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Secret();

    [GeneratedRegex(@"[\w.%+-]+@[\w-]+(?:\.[\w-]+)+", RegexOptions.CultureInvariant)]
    private static partial Regex Email();

    // international (+994…, 00…) or a local number with a leading 0; dates, ids and amounts stay readable
    [GeneratedRegex(@"(?<![\w.-])(?:\+\d|00\d|0(?=\(?[1-9]))[\d\s()-]{7,}\d(?![\w-])", RegexOptions.CultureInvariant)]
    private static partial Regex Phone();

    [GeneratedRegex(@"password|pwd|secret|authorization|jwt|token$|apikey|e?mail|phone|(?:full|first|last|account|contact|doctor|customer)name", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SensitiveName();
}
