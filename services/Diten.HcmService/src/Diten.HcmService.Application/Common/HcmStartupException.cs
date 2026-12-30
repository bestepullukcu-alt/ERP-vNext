namespace Diten.HcmService.Application.Common;

/// <summary>
/// The service must not start. The message is a fixed reason that may name a setting or a collection, never a value, an
/// address or the text of another exception; the cause is reduced to its type name for the same reason.
/// </summary>
public sealed class HcmStartupException : Exception
{
    public HcmStartupException(string reason, Exception? cause = null)
        : base(reason)
    {
        CauseType = cause?.GetType().Name;
    }

    /// <summary>The type name of the error behind the refusal; empty when a check of our own refused.</summary>
    public string? CauseType { get; }
}
