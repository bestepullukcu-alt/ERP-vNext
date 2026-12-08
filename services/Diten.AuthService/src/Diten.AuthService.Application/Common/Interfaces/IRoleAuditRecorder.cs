namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>
/// WP-ROLES-CLOSE-01 — records one role event in BOTH logs: the local <c>authAuditLogs</c> row (through
/// <see cref="IRbacAuditRecorder"/>, unchanged — same event name, same fields) and Platform's central audit log (through
/// <see cref="IPlatformAuditForwarder"/>, category IdentityAccess, entity "Role", entity id = the role the event is
/// about). Local first, then Platform: the local row does not depend on Platform being up.
/// <para><paramref name="eventName"/> must be one of <c>RoleAuditEvents</c>; <paramref name="metadata"/> carries ids,
/// role names, permission keys and before/after of the role's own fields — no secret, no token, no personal data.
/// NEVER throws.</para>
/// </summary>
public interface IRoleAuditRecorder
{
    Task RecordAsync(
        string eventName,
        Guid tenantId,
        Guid roleId,
        IReadOnlyDictionary<string, object?> metadata,
        CancellationToken ct = default);

    /// <summary>
    /// MOD-0018-FU31 — the deterministic, once-only form of <see cref="RecordAsync"/>: the local row is written under
    /// <paramref name="auditId"/> (<see cref="IRbacAuditRecorder.RecordOnceAsync"/>); a LOCAL failure is NOT swallowed and
    /// reaches the caller. Only when THIS call wrote the local row is the event forwarded to Platform; a forwarding failure is
    /// swallowed and logged as a Warning (best effort, decision 03). A repeated call with the same id writes and forwards
    /// nothing.
    /// </summary>
    /// <returns>True when this call wrote the local row; false when it was already there.</returns>
    Task<bool> RecordOnceAsync(
        Guid auditId,
        string eventName,
        Guid tenantId,
        Guid roleId,
        IReadOnlyDictionary<string, object?> metadata,
        CancellationToken ct = default)
        => throw new NotSupportedException("Idempotent role audit write is unavailable.");
}
