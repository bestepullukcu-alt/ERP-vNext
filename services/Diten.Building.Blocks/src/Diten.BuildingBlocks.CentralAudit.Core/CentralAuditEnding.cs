namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-1 — how a marked command's body ended, as its caller classifies it for
/// <see cref="ICentralAuditCommandRunner.RunAsync{T}"/>: <see cref="Succeeded"/> (with the audited entity's id, when the
/// result names one) or <see cref="NotSucceeded"/>. It never carries WHY a command failed; a failure's class is not the
/// caller's to state here.
/// </summary>
public sealed record CentralAuditEnding
{
    private CentralAuditEnding(bool isSucceeded, Guid? entityId)
    {
        IsSucceeded = isSucceeded;
        EntityId = entityId;
    }

    /// <summary>The command failed: it threw nothing, but its result is a failure (a failed envelope).</summary>
    public static CentralAuditEnding NotSucceeded { get; } = new(false, null);

    public bool IsSucceeded { get; }

    /// <summary>The audited entity's id; null when the result names none (or the command failed).</summary>
    public Guid? EntityId { get; }

    /// <summary>The command succeeded.</summary>
    public static CentralAuditEnding Succeeded(Guid? entityId) => new(true, entityId);
}
