namespace Diten.Platform.Application.Features.Leave;

/// <summary>
/// MOD-0280-FU02 — the dictionaries a leave command hands to the audit pipeline by reference. The pipeline reads the
/// command's metadata BEFORE the handler and writes its record AFTER it, so a handler that calls <see cref="Record"/> only
/// once the write is confirmed names the event only for a change that happened. Values are string, bool, int, decimal or
/// Guid; an empty field is left out.
/// </summary>
public sealed class LeaveAuditState
{
    public Dictionary<string, object?> Before { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, object?> After { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, object?> Metadata { get; } = new(StringComparer.Ordinal);

    public void Record(
        string eventName, IReadOnlyDictionary<string, object?>? before, IReadOnlyDictionary<string, object?> after)
    {
        Metadata[LeaveModule.EventKey] = eventName;
        foreach (var (field, value) in before ?? new Dictionary<string, object?>())
        {
            Before[field] = value;
        }

        foreach (var (field, value) in after)
        {
            After[field] = value;
        }
    }
}
