using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Diten.CrmService.Domain.Entities.Commercial;

namespace Diten.CrmService.Application.Features.Commercial.PreOrders;

/// <summary>MOD-0168-FU01 §4.3 — the retry key's format and the request fingerprint; one copy.</summary>
public static partial class PreOrderIdempotencyKeys
{
    /// <summary>The fingerprint's version: raise it when <see cref="PreOrderInput"/> changes shape, so a retry that spans a
    /// deployment is not refused (<see cref="SameRequest"/>).</summary>
    private const string Version = "v1:";

    private static readonly JsonSerializerOptions Canonical = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, WriteIndented = false
    };

    public static bool IsValid(string key) => KeyFormat().IsMatch(key);

    public static string FingerprintOf(PreOrderInput input) => Hash(JsonSerializer.Serialize(input, Canonical));

    /// <summary>A copy's request is its source order.</summary>
    public static string FingerprintOf(Guid sourceId) => Hash(sourceId.ToString("D"));

    /// <summary>A fingerprint of another version cannot be compared: it counts as the same request (F-13).</summary>
    public static bool SameRequest(string stored, string current)
        => !stored.StartsWith(Version, StringComparison.Ordinal) || string.Equals(stored, current, StringComparison.Ordinal);

    private static string Hash(string request) => Version + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request))).ToLowerInvariant();

    [GeneratedRegex(@"\A[A-Za-z0-9._:-]{1,128}\z", RegexOptions.CultureInvariant)]
    private static partial Regex KeyFormat();
}

/// <summary>What the order is stored with when the request carried a key.</summary>
public sealed record PreOrderIdempotencyStamp(string Key, string Endpoint, string Fingerprint)
{
    public static PreOrderIdempotencyStamp ForCreate(string key, PreOrderInput input)
        => new(key, PreOrderIdempotencyEndpoints.Create, PreOrderIdempotencyKeys.FingerprintOf(input));

    public static PreOrderIdempotencyStamp ForCopy(string key, Guid sourceId)
        => new(key, PreOrderIdempotencyEndpoints.Copy, PreOrderIdempotencyKeys.FingerprintOf(sourceId));
}
