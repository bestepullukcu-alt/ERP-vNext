namespace Diten.Platform.Domain.Features.RecordCodes;

// MOD-0040-FU02 §3 / §8.6 — none of these is a MongoException or an InvalidOperationException: the transaction executor
// aborts and rethrows them as they are, and the Platform's exception handler does not turn them into a 400 with the
// inner sentence. The first three are caught by the handlers; the fourth is a programming error (500).

/// <summary>The ledger insert met another allocation's (tenant, caller, idempotency key) — the inner exception is the E11000.</summary>
public sealed class RecordCodeIdempotencyConflictException(Exception innerException)
    : Exception("Another allocation holds this idempotency key.", innerException);

/// <summary>The group-prefix lock filter matched nothing: the setting was re-aligned to another prefix after step 11.</summary>
public sealed class RecordCodeGroupPrefixChangedException(string usedPrefix)
    : Exception("The tenant's group prefix changed while the code was being allocated.")
{
    public string UsedPrefix { get; } = usedPrefix;
}

/// <summary>The in-transaction outbox insert answered <c>false</c> — an invariant violation; nothing may commit.</summary>
public sealed class RecordCodeAuditOutboxInvariantException()
    : Exception("The record-code audit outbox row was not inserted.");

/// <summary>A record-code repository was called outside its tenant (empty tenant, platform context, another tenant).</summary>
public sealed class RecordCodeTenantPredicateViolationException(string message) : Exception(message);

/// <summary>
/// DL-3 — an İKİSİ DE claim insert met a unique index (E11000); <see cref="IndexName"/> is the index the server named. Not a
/// MongoException: the transaction executor aborts and rethrows it as it is, and the handler re-reads the winner (409 or a replay).
/// </summary>
public sealed class RecordCodeClaimConflictException(string indexName, Exception innerException)
    : Exception("Another claim holds this code or this record's active code.", innerException)
{
    /// <summary>(tenant, type, code), every status — a retired code is still taken.</summary>
    public const string CodeIndex = "ux_record_code_claims_tenant_type_code";

    /// <summary>(tenant, type, record), active rows only — one active code per record.</summary>
    public const string ActiveRecordIndex = "ux_record_code_claims_tenant_type_record_active";

    public string IndexName { get; } = indexName;
}

/// <summary>
/// DL-4 §4.6 — a tenant-less (Platform) record-code store was called outside the platform context. A programming error
/// (500, no inner sentence is sent): nothing was read or written.
/// </summary>
public sealed class RecordCodePlatformScopeViolationException(string message) : Exception(message);
