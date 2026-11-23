using Diten.Platform.Domain.Entities.RecordCodes;

namespace Diten.Platform.Domain.Repositories;

// MOD-0040-FU02 §4 — the three record-code stores. Every read and write takes the tenant as an explicit parameter and
// filters on TenantId == tenantId EXACTLY; a call with Guid.Empty, from the platform context, or for a tenant other than
// the context's throws RecordCodeTenantPredicateViolationException and touches nothing. No update, replace or delete of
// an issued code exists anywhere.

public interface IRecordCodeCounterRepository
{
    /// <summary>Atomic <c>$inc</c> by one (upsert), outside any transaction; returns the number now taken.</summary>
    Task<long> NextAsync(Guid tenantId, string prefix, string recordType, CancellationToken cancellationToken = default);
}

public interface IRecordCodeAllocationRepository
{
    /// <summary>
    /// Inside the allocation's transaction. An E11000 on the idempotency index becomes
    /// <c>RecordCodeIdempotencyConflictException</c> (the E11000 as inner exception); any other error is left as it is.
    /// </summary>
    Task InsertAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        RecordCodeAllocation allocation,
        CancellationToken cancellationToken = default);

    Task<RecordCodeAllocation?> FindByIdempotencyKeyAsync(
        Guid tenantId,
        string callerService,
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    Task<RecordCodeAllocation?> FindByIdempotencyKeyAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        string callerService,
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    /// <summary>The prefix of this company's latest LegalEntity allocation, or null when it has none.</summary>
    Task<string?> FindLatestPrefixForLegalEntityAsync(
        Guid tenantId,
        Guid legalEntityId,
        CancellationToken cancellationToken = default);

    /// <summary>Whether another company's LegalEntity allocation in this tenant already carries <paramref name="prefix"/>.</summary>
    Task<bool> ExistsPrefixForOtherLegalEntityAsync(
        Guid tenantId,
        string prefix,
        Guid legalEntityId,
        CancellationToken cancellationToken = default);
}

public interface IRecordCodeGroupPrefixRepository
{
    Task<RecordCodeGroupPrefix?> GetAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task<RecordCodeGroupPrefix?> GetAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Inside the alignment's transaction: writes <paramref name="groupPrefix"/> only while the setting is unlocked (or
    /// absent). Returns what happened; a locked row is never changed.
    /// </summary>
    Task<RecordCodeGroupPrefixAlignment> AlignIfUnlockedAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        string groupPrefix,
        string alignedBy,
        DateTime alignedAtUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Inside the allocation's transaction: <c>UpdateOne</c> filtered on (TenantId, GroupPrefix == <paramref name="prefix"/>)
    /// that writes <c>LockedAtUtc</c> only when it is empty (<c>$ifNull</c>). <see cref="RecordCodeGroupPrefixLockResult.Matched"/>
    /// = MatchedCount == 1; <see cref="RecordCodeGroupPrefixLockResult.LockedNow"/> = ModifiedCount == 1.
    /// </summary>
    Task<RecordCodeGroupPrefixLockResult> LockAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        string prefix,
        DateTime lockedAtUtc,
        CancellationToken cancellationToken = default);
}

public sealed record RecordCodeGroupPrefixLockResult(bool Matched, bool LockedNow);

/// <summary>
/// DL-3 §4.5 — the İKİSİ DE ownership ledger. Add, retire once, lock once; no delete, replace, unlock or re-activation. Every
/// call takes the tenant explicitly (the same predicate as the three stores above).
/// </summary>
public interface IRecordCodeClaimRepository
{
    /// <summary>Inside the business transaction. An E11000 becomes <c>RecordCodeClaimConflictException</c> naming the index.</summary>
    Task InsertAsync(IPlatformTransactionSession session, Guid tenantId, RecordCodeClaim claim, CancellationToken cancellationToken = default);

    /// <summary>
    /// Inside the change's transaction: retires the record's active row only while it still holds <paramref name="expectedCode"/>
    /// and is unlocked. <c>true</c> = MatchedCount == 1.
    /// </summary>
    Task<bool> RetireIfActiveAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        string recordType,
        Guid recordId,
        string expectedCode,
        Guid retiredBy,
        string replacedByCode,
        DateTime retiredAtUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Inside the lock's transaction: on the record's active row that still holds <paramref name="expectedCode"/> (CT decision
    /// on review F-1), writes the lock only when it is empty (<c>$ifNull</c>). Matched = MatchedCount == 1; LockedNow = ModifiedCount == 1.
    /// </summary>
    Task<RecordCodeClaimLockResult> LockIfUnlockedAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        string recordType,
        Guid recordId,
        string expectedCode,
        Guid lockedBy,
        DateTime lockedAtUtc,
        CancellationToken cancellationToken = default);

    Task<RecordCodeClaim?> FindActiveAsync(Guid tenantId, string recordType, Guid recordId, CancellationToken cancellationToken = default);

    Task<RecordCodeClaim?> FindActiveAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        string recordType,
        Guid recordId,
        CancellationToken cancellationToken = default);

    /// <summary>Whether any row of this tenant and type — every status, every record — holds <paramref name="code"/>.</summary>
    Task<bool> CodeExistsAsync(Guid tenantId, string recordType, string code, CancellationToken cancellationToken = default);

    /// <summary>Every row of the record, oldest first.</summary>
    Task<IReadOnlyList<RecordCodeClaim>> ListHistoryAsync(Guid tenantId, string recordType, Guid recordId, CancellationToken cancellationToken = default);
}

public sealed record RecordCodeClaimLockResult(bool Matched, bool LockedNow);

/// <summary>
/// DL-3 — the preview's read of a counter. A separate interface: <see cref="IRecordCodeCounterRepository"/> (only
/// <c>NextAsync</c>) does not change, so no store gains a way to touch an issued number.
/// </summary>
public interface IRecordCodeCounterReader
{
    /// <summary>The last number taken for (tenant, prefix, type); 0 when no counter document exists. Never creates one.</summary>
    Task<long> PeekLastNumberAsync(Guid tenantId, string prefix, string recordType, CancellationToken cancellationToken = default);
}

public enum RecordCodeGroupPrefixAlignment
{
    Inserted = 1,
    Updated = 2,
    Unchanged = 3,
    Locked = 4
}

// ── DL-4 §4.6 (Q-18 A) — the tenant-less (Platform) stores. Separate collections of GlobalEntity documents: no method takes a
// tenant, and every method requires the platform context (ITenantContext.IsPlatformContext) — called from a tenant context
// it throws RecordCodePlatformScopeViolationException and touches nothing. The five interfaces above are unchanged.

public interface IRecordCodePlatformCounterRepository
{
    /// <summary>
    /// Atomic <c>$inc</c> by one (upsert) INSIDE the consumer's transaction: an abort takes the increment back, so a
    /// tenant-less system code leaves no gap behind a failed creation. Returns the number now taken.
    /// </summary>
    Task<long> NextAsync(IPlatformTransactionSession session, string recordType, CancellationToken cancellationToken = default);

    /// <summary>The last number taken for the type; 0 when no counter document exists. Never creates one.</summary>
    Task<long> PeekLastNumberAsync(string recordType, CancellationToken cancellationToken = default);
}

/// <summary>The tenant-less ownership ledger: <see cref="IRecordCodeClaimRepository"/>'s methods without the tenant.</summary>
public interface IRecordCodePlatformClaimRepository
{
    /// <summary>Inside the business transaction. An E11000 becomes <c>RecordCodeClaimConflictException</c> naming the index.</summary>
    Task InsertAsync(IPlatformTransactionSession session, RecordCodePlatformClaim claim, CancellationToken cancellationToken = default);

    /// <summary>Retires the record's active row only while it still holds <paramref name="expectedCode"/> and is unlocked.</summary>
    Task<bool> RetireIfActiveAsync(
        IPlatformTransactionSession session,
        string recordType,
        Guid recordId,
        string expectedCode,
        Guid retiredBy,
        string replacedByCode,
        DateTime retiredAtUtc,
        CancellationToken cancellationToken = default);

    /// <summary>On the record's active row that still holds <paramref name="expectedCode"/>, writes the lock only when it is empty.</summary>
    Task<RecordCodeClaimLockResult> LockIfUnlockedAsync(
        IPlatformTransactionSession session,
        string recordType,
        Guid recordId,
        string expectedCode,
        Guid lockedBy,
        DateTime lockedAtUtc,
        CancellationToken cancellationToken = default);

    Task<RecordCodePlatformClaim?> FindActiveAsync(string recordType, Guid recordId, CancellationToken cancellationToken = default);

    Task<RecordCodePlatformClaim?> FindActiveAsync(
        IPlatformTransactionSession session,
        string recordType,
        Guid recordId,
        CancellationToken cancellationToken = default);

    /// <summary>Whether any row of this type — every status, every record — holds <paramref name="code"/>.</summary>
    Task<bool> CodeExistsAsync(string recordType, string code, CancellationToken cancellationToken = default);

    /// <summary>The same question inside the consumer's transaction (the row a change of this transaction just wrote is seen).</summary>
    Task<bool> CodeExistsAsync(
        IPlatformTransactionSession session,
        string recordType,
        string code,
        CancellationToken cancellationToken = default);

    /// <summary>Every row of the record, oldest first.</summary>
    Task<IReadOnlyList<RecordCodePlatformClaim>> ListHistoryAsync(string recordType, Guid recordId, CancellationToken cancellationToken = default);
}
