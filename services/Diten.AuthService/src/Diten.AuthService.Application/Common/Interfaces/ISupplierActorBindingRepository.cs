using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;

namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>What a binding write did. Exactly one of these is true of every call; none of them is a guess.</summary>
public enum SupplierBindingWriteOutcome
{
    /// <summary>The business write AND its outcome audit row are committed (one transaction).</summary>
    Written = 1,

    /// <summary>Nothing written: the tenant + legal entity + user already holds an active binding (unique index).</summary>
    DuplicateActiveBinding = 2,

    /// <summary>Nothing written: the e-mail already belongs to a live account of the tenant (unique index).</summary>
    EmailTaken = 3,

    /// <summary>Nothing written: the stored revision is not the expected one (or the binding is no longer active).</summary>
    RevisionConflict = 4,

    /// <summary>Nothing written: a concurrent transaction touched the same keys and this one was aborted before commit.</summary>
    ConcurrentWrite = 5,

    /// <summary>The commit was sent and its result is not known. The caller reads its outcome audit id; it never writes again.</summary>
    CommitUnknown = 6
}

/// <summary>List filter. Every member is optional; <see cref="Status"/> null means active bindings only.</summary>
public sealed record SupplierBindingListFilter(
    Guid? LegalEntityId,
    string? SupplierCode,
    string? Email,
    SupplierActorBindingStatus? Status,
    bool IncludeRevoked,
    int Page,
    int PageSize);

public sealed record SupplierBindingPage(IReadOnlyList<SupplierActorBinding> Items, long Total);

/// <summary>
/// MOD-0360-FU01 — the supplier actor binding store. EVERY member takes the tenant and filters by it: a binding of
/// another tenant does not exist for the caller. There is no physical delete member: removal is
/// <see cref="SaveRevisionAsync"/> of a revoked binding (soft delete).
///
/// <para>The two write members run ONE Mongo transaction that holds the business write(s) and the outcome audit row(s)
/// of the supplier access history; they commit once, and never retry a commit.</para>
/// </summary>
public interface ISupplierActorBindingRepository
{
    /// <summary>The binding of this tenant with this id — active or revoked — or null.</summary>
    Task<SupplierActorBinding?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct);

    /// <summary>The ACTIVE binding of this tenant + legal entity + user, or null.</summary>
    Task<SupplierActorBinding?> GetActiveAsync(Guid tenantId, Guid legalEntityId, Guid userId, CancellationToken ct);

    Task<SupplierBindingPage> ListAsync(Guid tenantId, SupplierBindingListFilter filter, CancellationToken ct);

    /// <summary>Every active binding of the tenant (the drift query).</summary>
    Task<IReadOnlyList<SupplierActorBinding>> ListActiveAsync(Guid tenantId, CancellationToken ct);

    /// <summary>
    /// The live account of this tenant with this e-mail (case-insensitive), whatever its kind — platform accounts
    /// included, so an address that is taken is never mistaken for a free one.
    /// </summary>
    Task<User?> FindAccountByEmailAsync(Guid tenantId, string email, CancellationToken ct);

    /// <summary>The accounts of this tenant behind the given ids (for the e-mail and name a binding row shows).</summary>
    Task<IReadOnlyDictionary<Guid, User>> GetAccountsAsync(Guid tenantId, IReadOnlyCollection<Guid> userIds, CancellationToken ct);

    /// <summary>
    /// One transaction: the new supplier account (when <paramref name="newAccount"/> is given), the binding, and the
    /// outcome audit rows.
    /// </summary>
    Task<SupplierBindingWriteOutcome> CreateAsync(
        SupplierActorBinding binding,
        User? newAccount,
        IReadOnlyList<SupplierAccessAuditEntry> outcomes,
        CancellationToken ct);

    /// <summary>
    /// One transaction: the binding as it now is (code corrected or revoked), written ONLY if the stored document is
    /// still active at <paramref name="expectedRevision"/>, and the outcome audit row.
    /// </summary>
    Task<SupplierBindingWriteOutcome> SaveRevisionAsync(
        SupplierActorBinding binding,
        int expectedRevision,
        SupplierAccessAuditEntry outcome,
        CancellationToken ct);
}
