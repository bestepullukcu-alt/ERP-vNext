namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>
/// MOD-0360-FU02 §21 — one row of the session access history (trail <c>auth-oturum-erisim-gecmisi</c>, path c).
/// <see cref="Details"/> carries only ids, the reason, the command and counts — never a password, a token, a link or a
/// hash of one.
/// </summary>
/// <param name="AuditId">The row's id, chosen by the caller BEFORE anything is written (write-ahead, create-if-absent).</param>
/// <param name="AttemptId">The attempt this row belongs to; for the attempt row itself it equals <paramref name="AuditId"/>.</param>
/// <param name="EventName">One of <c>SessionRevocationAuditEvents</c>.</param>
/// <param name="TenantId">The tenant the row belongs to.</param>
/// <param name="ActorUserId">Who did it (the administrator); null only when the request carried no user.</param>
/// <param name="EntityType"><c>User</c> or <c>RolePermission</c>.</param>
/// <param name="EntityId">The account (or the role whose permission was revoked) the row is about.</param>
/// <param name="SubjectUserIds">The accounts whose access history shows this row.</param>
/// <param name="Details">Field names and values per pack §21.</param>
public sealed record SessionAccessAuditEntry(
    Guid AuditId,
    Guid AttemptId,
    string EventName,
    Guid TenantId,
    Guid? ActorUserId,
    string EntityType,
    Guid EntityId,
    IReadOnlyList<Guid> SubjectUserIds,
    IReadOnlyDictionary<string, object?> Details);

/// <summary>The audit store could not take the row. The command that asked stops (K2): nothing else is written.</summary>
public sealed class SessionAccessAuditUnavailableException : Exception
{
    public SessionAccessAuditUnavailableException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}

/// <summary>
/// MOD-0360-FU02 §21 — THE WRITER of the session access history (<c>authAuditLogs</c>, its own row type with
/// <c>EntityType</c> + <c>EntityId</c>). K2 (identity class): every changed command writes its ATTEMPT row here, through its
/// own field of this type, before it writes anything else, and stops with 503 when that fails.
/// <list type="bullet">
/// <item><see cref="WriteAttemptOnceAsync"/> — write-ahead, create-if-absent under the caller's id (the rule of
/// <c>IAuthAuditService.WriteOnceAsync</c>, whose signature cannot carry the entity fields).</item>
/// <item><see cref="WriteOutcomeOnceAsync"/> — the OUTCOME row (<c>auth.user.sessions-revoked</c>: reason, ended keys),
/// written by <c>SessionRevocationWriter</c> as the last step of the sequential flow. There is no transaction (SQ-22): an
/// attempt whose outcome row is missing reads as "Unresolved".</item>
/// </list>
/// There is no update and no delete member, here or on the reader (AUD-001 §5.c-2).
/// </summary>
public interface ISessionAccessAuditWriter
{
    /// <returns>True when this call wrote the row; false when the row with that id was already there.</returns>
    /// <exception cref="SessionAccessAuditUnavailableException">The row could not be written.</exception>
    Task<bool> WriteAttemptOnceAsync(SessionAccessAuditEntry attempt, CancellationToken ct);

    /// <summary>The outcome of an attempt. Create-if-absent, like the attempt row.</summary>
    /// <exception cref="SessionAccessAuditUnavailableException">The row could not be written.</exception>
    Task<bool> WriteOutcomeOnceAsync(SessionAccessAuditEntry outcome, CancellationToken ct);
}
