using System.Text.Json.Serialization;

namespace Diten.HcmService.Application.Common.Serialization;

/// <summary>
/// One field of a partial change. It tells a field that was not sent (keep the value) from one that was sent as
/// <c>null</c> (empty the value), which a nullable type alone cannot.
/// </summary>
[JsonConverter(typeof(PatchFieldJsonConverterFactory))]
public readonly record struct PatchField<T>(bool IsSet, T? Value)
{
    public static PatchField<T> Of(T? value) => new(true, value);

    /// <summary>A record prints its members by default; a sent value must not reach a log or a message.</summary>
    public override string ToString() => IsSet ? "set" : "not set";
}
