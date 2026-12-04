namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>One stored row of the supplier access history, as it was written.</summary>
/// <param name="Phase"><c>attempt</c>, <c>outcome</c> or <c>refusal</c>.</param>
public sealed record SupplierAccessAuditRecord(
    Guid AuditId,
    Guid AttemptId,
    string EventName,
    string Phase,
    Guid TenantId,
    Guid ActorUserId,
    string EntityType,
    Guid EntityId,
    Guid BindingId,
    DateTimeOffset OccurredAt,
    IReadOnlyDictionary<string, object?> Details);

/// <summary>
/// MOD-0360-FU01 §21 — READ-ONLY access to the supplier access history (rule AUD-001 §5.c-2: no update, no delete).
/// Every read is tenant-filtered: another tenant's rows are never returned.
/// </summary>
public interface ISupplierAccessAuditReader
{
    /// <summary>The binding's rows, oldest first.</summary>
    Task<IReadOnlyList<SupplierAccessAuditRecord>> GetHistoryAsync(Guid tenantId, Guid bindingId, CancellationToken ct);

    /// <summary>
    /// Whether the outcome row with this id is stored. The ONE question a command asks after a commit whose result it
    /// does not know: it never writes again, it reads its own audit id.
    /// </summary>
    Task<bool> OutcomeRecordedAsync(Guid tenantId, Guid outcomeAuditId, CancellationToken ct);
}
