using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Diten.Platform.Application.Features.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 §3 / §8.2 — the only carrier of a plain secret value: bytes, never a member that prints. <see cref="ToString"/>
/// is <c>[REDACTED]</c>; writing it to JSON throws (an accidental serialisation breaks instead of leaking); the bytes are
/// zeroed on <see cref="Dispose"/> (best effort — a value that was a .NET string before it got here is not covered).
/// </summary>
[JsonConverter(typeof(SensitiveSecretValueJsonConverter))]
public sealed class SensitiveSecretValue : IDisposable
{
    public const string Redacted = "[REDACTED]";

    private readonly byte[] _bytes;
    private bool _disposed;

    public SensitiveSecretValue(ReadOnlySpan<byte> bytes)
    {
        _bytes = bytes.ToArray();
    }

    public static SensitiveSecretValue FromUtf8(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var bytes = Encoding.UTF8.GetBytes(value);
        try
        {
            return new SensitiveSecretValue(bytes);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(bytes);
        }
    }

    public int Length => _bytes.Length;

    public ReadOnlySpan<byte> Span
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _bytes;
        }
    }

    public void Dispose()
    {
        CryptographicOperations.ZeroMemory(_bytes);
        _disposed = true;
    }

    public override string ToString() => Redacted;
}

public sealed class SensitiveSecretValueJsonConverter : JsonConverter<SensitiveSecretValue>
{
    public override SensitiveSecretValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        throw new NotSupportedException("A secret value is never read through a serialiser.");

    public override void Write(Utf8JsonWriter writer, SensitiveSecretValue value, JsonSerializerOptions options) =>
        throw new NotSupportedException("A secret value is never written to JSON.");
}
