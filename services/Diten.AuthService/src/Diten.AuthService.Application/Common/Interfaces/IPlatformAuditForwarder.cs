namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>
/// BL-456 — one AuthService audit event as Platform's central audit store receives it (<c>POST /api/internal/audit/append</c>).
/// <see cref="Operation"/> and <see cref="Outcome"/> carry the integer values of Platform's <c>AuditOperation</c> /
/// <c>AuditOutcome</c> enums (mirrored in <c>UserAuditEvents</c>) — AuthService does not reference the Platform domain.
/// The actor is NOT part of the event: the forwarder reads it from the current request, like MDM's forwarder.
/// </summary>
public sealed record PlatformAuditEvent(
    string RequestType,
    Guid TenantId,
    string EntityType,
    Guid? EntityId,
    int Operation,
    int Outcome,
    IReadOnlyDictionary<string, object?> Metadata,
    // WP-ROLES-CLOSE-01 — Platform's AuditAppendRequest.BeforeState / AfterState: what the entity's own fields were and
    // are. Only an update that knows both sends them (role_updated); the user events send neither (they list the names
    // of the changed fields in Metadata and never the values, which are personal data).
    IReadOnlyDictionary<string, object?>? BeforeState = null,
    IReadOnlyDictionary<string, object?>? AfterState = null,
    // MOD-0360-FU01 — Platform's AuditAppendRequest.IsMetaAudit: the row records that an audit trail was READ
    // (rule AUD-001 §7). False for every event that existed before this member.
    bool IsMetaAudit = false);

/// <summary>
/// BL-456 — forwards an AuthService audit event to Platform's central audit store, S2S, with the internal key.
/// BEST-EFFORT by contract (the MDM <c>PlatformAuditForwarder</c> pattern): NEVER throws, never blocks the caller's
/// operation — Platform down, slow or refusing is logged and swallowed. The local <c>authAuditLogs</c> row is written
/// before this is called, so the event is never lost only because Platform is away.
/// </summary>
public interface IPlatformAuditForwarder
{
    Task ForwardAsync(PlatformAuditEvent auditEvent, CancellationToken ct = default);

    /// <summary>
    /// MOD-0360-FU01 — the same forwarding, for a caller that must KNOW whether Platform took the row (a meta-audit
    /// read row: the history is not shown unless its read is recorded). Additive. Never throws.
    /// </summary>
    /// <returns>True only when Platform answered 2xx. False for everything else: no internal key configured, no
    /// tenant, a non-success answer, a connection failure, a timeout, a cancelled call — and for an implementation
    /// that does not provide this member (it has delivered nothing it can vouch for).</returns>
    Task<bool> TryForwardAsync(PlatformAuditEvent auditEvent, CancellationToken ct = default) => Task.FromResult(false);
}
