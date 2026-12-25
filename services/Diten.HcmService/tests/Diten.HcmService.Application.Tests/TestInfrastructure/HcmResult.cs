using System.Net;
using System.Text.Json;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

public sealed record HcmResult(HttpStatusCode Status, string? MediaType, string Body)
{
    /// <summary>The methods the address takes, as the answer 405 names them.</summary>
    public IReadOnlyList<string> Allow { get; init; } = [];

    public JsonElement Json => JsonDocument.Parse(Body).RootElement.Clone();

    public JsonElement Data => Json.GetProperty("data");

    public IReadOnlyList<string> Errors
        => Json.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array
            ? errors.EnumerateArray().Select(error => error.GetString() ?? string.Empty).ToArray()
            : [];
}
