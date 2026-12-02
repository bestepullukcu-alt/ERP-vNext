namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>
/// FEAT-AUDIT-RBAC — records an RBAC-mutation audit event (who changed which role / permission / assignment) to
/// <c>authAuditLogs</c>. The actor is resolved from the current request; <paramref name="metadata"/> is serialized
/// to JSON with an added <c>actorId</c> (IDs + role/permission keys only — no PII). NEVER throws: a failed audit
/// write is logged (error) and the mutation stands — auditing must not break the operation, nor be silently swallowed.
/// </summary>
public interface IRbacAuditRecorder
{
    Task RecordAsync(string eventName, Guid tenantId, object metadata, CancellationToken ct = default);

    /// <summary>
    /// MOD-0018-FU31 — writes the row under a CALLER-SUPPLIED deterministic id, once (<c>IAuthAuditService.WriteOnceAsync</c>).
    /// Unlike <see cref="RecordAsync"/> a failed local write is NOT swallowed: it reaches the caller, so a change whose
    /// record cannot be written is not made (write-ahead) or is completed by a later run.
    /// </summary>
    /// <returns>True when this call wrote the row; false when a row with that id was already there.</returns>
    Task<bool> RecordOnceAsync(Guid auditId, string eventName, Guid tenantId, object metadata, CancellationToken ct = default)
        => throw new NotSupportedException("Idempotent role audit write is unavailable.");
}
