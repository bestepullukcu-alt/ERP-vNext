namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>
/// MOD-0360-FU01 §21 — one row of the supplier access history (trail <c>auth-tedarikci-erisim-gecmisi</c>, path c).
/// <see cref="Details"/> carries ONLY the fields the pack's Audited Events table names — never a password, a
/// set-password link or token (or its hash), a bearer token, an OTP.
/// </summary>
/// <param name="AuditId">The row's id, chosen by the caller BEFORE anything is written (write-ahead, create-if-absent).</param>
/// <param name="AttemptId">The attempt this row belongs to; for the attempt row itself it equals <paramref name="AuditId"/>.</param>
/// <param name="EventName">One of <c>SupplierAccessAuditEvents</c>.</param>
/// <param name="TenantId">The tenant the record belongs to.</param>
/// <param name="ActorUserId">Who did it (the administrator's user id).</param>
/// <param name="EntityType"><c>SupplierActorBinding</c> or <c>User</c>.</param>
/// <param name="EntityId">The binding (or the account) the row is about.</param>
/// <param name="BindingId">The binding whose history shows this row (an account row is shown under its binding).</param>
/// <param name="Details">Field names and values per pack §21.</param>
public sealed record SupplierAccessAuditEntry(
    Guid AuditId,
    Guid AttemptId,
    string EventName,
    Guid TenantId,
    Guid ActorUserId,
    string EntityType,
    Guid EntityId,
    Guid BindingId,
    IReadOnlyDictionary<string, object?> Details);

/// <summary>The audit store could not take the row. The command that asked stops (K2): nothing else is written.</summary>
public sealed class SupplierAccessAuditUnavailableException : Exception
{
    public SupplierAccessAuditUnavailableException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}

/// <summary>
/// MOD-0360-FU01 §21 — THE WRITER of the supplier access history. K2 (identity / authorization class): a command writes
/// its ATTEMPT row here before it writes anything else, and stops when that fails.
///
/// <list type="bullet">
/// <item><see cref="WriteAttemptOnceAsync"/> — write-ahead, create-if-absent under the caller's id (the
/// <c>IAuthAuditService.WriteOnceAsync</c> rule: any number of calls leave exactly one row; an existing row is never
/// modified).</item>
/// <item>The OUTCOME row of a successful command is NOT written through this interface: the binding repository writes
/// it in the SAME Mongo transaction as the business write, so the two commit or roll back together.</item>
/// <item><see cref="WriteRefusalAsync"/> — the outcome of an attempt that changed nothing (a conflict found inside the
/// write). There is no business write to be atomic with.</item>
/// </list>
/// There is no update and no delete member, here or on the reader.
/// </summary>
public interface ISupplierAccessAuditWriter
{
    /// <returns>True when this call wrote the row; false when the row with that id was already there.</returns>
    /// <exception cref="SupplierAccessAuditUnavailableException">The row could not be written.</exception>
    Task<bool> WriteAttemptOnceAsync(SupplierAccessAuditEntry attempt, CancellationToken ct);

    /// <summary>Records that an attempt was refused and nothing changed. Create-if-absent, like the attempt row.</summary>
    /// <exception cref="SupplierAccessAuditUnavailableException">The row could not be written.</exception>
    Task<bool> WriteRefusalAsync(SupplierAccessAuditEntry refusal, CancellationToken ct);
}
