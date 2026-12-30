namespace Diten.HcmService.Domain.Entities;

/// <summary>
/// A place where text is stored but something else was found: the value is carried as this marker so that the record still
/// opens, nothing reads it as text, and a write puts the original back.
/// </summary>
public static class UnreadableStoredText
{
    /// <summary>
    /// New at every start and never stored, so that no text a person typed, or that already lies in the database, can be
    /// taken for a marker.
    /// </summary>
    public static readonly string Prefix = $"\u0000hcm-not-text:{Guid.NewGuid():N}:";

    public static bool IsMarker(string? value) => value is not null && value.StartsWith(Prefix, StringComparison.Ordinal);
}
