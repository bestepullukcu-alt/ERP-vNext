namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-1 — how a marked command's body ended, as its caller classifies it for
/// <see cref="ICentralAuditCommandRunner.RunAsync{T}"/>: <see cref="Succeeded"/> (with the audited entity's id, when the
/// result names one) or <see cref="NotSucceeded"/>. It never carries WHY a command failed; a failure's class is not the
/// caller's to state here.
/// </summary>
public sealed record CentralAuditEnding
{
    private CentralAuditEnding(bool isSucceeded, Guid? entityId, CentralAuditChangedFields? changedFields = null)
    {
        IsSucceeded = isSucceeded;
        EntityId = entityId;
        ChangedFields = changedFields;
    }

    /// <summary>The command failed: it threw nothing, but its result is a failure (a failed envelope).</summary>
    public static CentralAuditEnding NotSucceeded { get; } = new(false, null);

    public bool IsSucceeded { get; }

    /// <summary>The audited entity's id; null when the result names none (or the command failed).</summary>
    public Guid? EntityId { get; }

    /// <summary>
    /// DL-3 — the changed-field names of a command that wrote OUTSIDE a transaction (its row is written after it ends); null
    /// = none. A command that enlists in its transaction names its fields there
    /// (<c>EnlistAsync(session, entityId, changedFields, ct)</c>), not here.
    /// </summary>
    public CentralAuditChangedFields? ChangedFields { get; }

    /// <summary>The command succeeded.</summary>
    public static CentralAuditEnding Succeeded(Guid? entityId) => new(true, entityId);

    /// <summary>
    /// MOD-0021-FU03 DL-3 — the command succeeded and changed these fields (names only). The entity type's catalog is checked
    /// before the row is written; a name outside it fails the command (<see cref="ArgumentException"/>) and no record is
    /// written — the body has already written, so the guarantee on this path is "no record, no success".
    /// </summary>
    public static CentralAuditEnding Succeeded(Guid? entityId, CentralAuditChangedFields changedFields)
    {
        ArgumentNullException.ThrowIfNull(changedFields);
        return new(true, entityId, changedFields);
    }
}
