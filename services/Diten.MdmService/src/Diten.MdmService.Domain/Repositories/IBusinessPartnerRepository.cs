using Diten.MdmService.Domain.Entities;

namespace Diten.MdmService.Domain.Repositories;

/// <summary>
/// MOD-0049-FU01 — the business partner store. Every read and write is scoped to the tenant of the request (another
/// tenant's partner is simply not there). Reads plus CONDITIONAL writes only: there is no delete, no whole-document
/// replace and no write that does not say which version it was made on. Every write lands together with its
/// <see cref="BusinessPartnerHistoryEntry"/> (one transaction).
/// </summary>
public interface IBusinessPartnerRepository
{
    Task<BusinessPartner?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Another partner of the tenant already has this normalised short name.</summary>
    Task<bool> ExistsByShortNameAsync(string shortNameNormalized, Guid? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>Another partner of the tenant already has this (country, normalised tax number).</summary>
    Task<bool> ExistsByTaxNumberAsync(
        string countryCode, string taxNumberNormalized, Guid? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>One page of the tenant's partners that match, and how many match in all.</summary>
    Task<BusinessPartnerPage> ListAsync(
        BusinessPartnerListCriteria criteria, int skip, int take, CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserts the partner and its history entry together. A short name, (country, tax number) or code another partner
    /// holds — also one written by a concurrent request after the pre-checks — is its own outcome, never an exception.
    /// </summary>
    Task<BusinessPartnerWriteOutcome> CreateWithHistoryAsync(
        BusinessPartner partner, BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the editable fields of <paramref name="proposed"/> — never Code, Roles, Status, the creator or the tenant —
    /// and only while the stored partner is Active and still at <paramref name="expectedVersion"/>. A partner whose tax
    /// number was cleared loses the two tax fields (they are removed, not nulled). Contacts are written per contact
    /// (<paramref name="contacts"/>), never as one replaced list.
    /// </summary>
    Task<BusinessPartnerWriteOutcome> UpdateWithHistoryAsync(
        BusinessPartner proposed, int expectedVersion, BusinessPartnerContactChanges contacts,
        BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default);

    /// <summary>
    /// Moves the partner from <paramref name="fromStatus"/> to <paramref name="toStatus"/>, only while it is still in
    /// <paramref name="fromStatus"/> and at <paramref name="expectedVersion"/>; the history entry is written with it.
    /// </summary>
    Task<BusinessPartnerWriteOutcome> ChangeStatusWithHistoryAsync(
        Guid id, int expectedVersion, string fromStatus, string toStatus, string reason, string? actor,
        BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default);
}

/// <summary>The list's server-applied filters and order. Null = not filtered.</summary>
public sealed record BusinessPartnerListCriteria(
    string? Role,
    string? Status,
    string? SearchNormalized,
    string? CountryCode,
    BusinessPartnerSortField SortField,
    bool Descending);

public enum BusinessPartnerSortField
{
    ShortName,
    Code,
    LegalName,
    Status,
    UpdatedAt
}

public sealed record BusinessPartnerPage(IReadOnlyList<BusinessPartner> Items, long TotalCount);

/// <summary>An edit's effect on the contact list, contact by contact.</summary>
public sealed record BusinessPartnerContactChanges(
    IReadOnlyList<Guid> Removed,
    IReadOnlyList<BusinessPartnerContact> Changed,
    IReadOnlyList<BusinessPartnerContact> Added)
{
    public static BusinessPartnerContactChanges None { get; } = new([], [], []);

    public bool Any => Removed.Count > 0 || Changed.Count > 0 || Added.Count > 0;
}

public enum BusinessPartnerWriteOutcome
{
    Written,
    DuplicateShortName,
    DuplicateTaxNumber,
    DuplicateCode,

    /// <summary>The conditional write matched nothing: changed, moved to another status, or gone meanwhile.</summary>
    Stale,

    /// <summary>The store could not write atomically, or its unique indexes are not in place; nothing written (503).</summary>
    Unavailable,

    /// <summary>The commit's result stayed unknown after every retry: the write may or may not have landed (503).</summary>
    Ambiguous
}
