namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>One stored row of the session access history, as it was written.</summary>
/// <param name="Phase"><c>attempt</c> or <c>outcome</c>.</param>
public sealed record SessionAccessAuditRecord(
    Guid AuditId,
    Guid AttemptId,
    string EventName,
    string Phase,
    Guid TenantId,
    Guid? ActorUserId,
    string EntityType,
    Guid EntityId,
    DateTimeOffset OccurredAt,
    IReadOnlyDictionary<string, object?> Details);

/// <summary>
/// MOD-0360-FU02 §21 — READ-ONLY access to the session access history (AUD-001 §5.c-2: no update, no delete). Every read
/// starts with the tenant: another tenant's rows are never returned.
/// </summary>
public interface ISessionAccessAuditReader
{
    /// <summary>The rows that show in <paramref name="userId"/>'s access history, oldest first.</summary>
    Task<IReadOnlyList<SessionAccessAuditRecord>> GetUserHistoryAsync(Guid tenantId, Guid userId, CancellationToken ct);
}
