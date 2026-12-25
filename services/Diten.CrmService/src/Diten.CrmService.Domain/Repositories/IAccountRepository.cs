using Diten.CrmService.Domain.Entities;

namespace Diten.CrmService.Domain.Repositories;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);

    /// <summary>Resolve an active account by its AccountCode (import lookup). Null when missing/soft-deleted.</summary>
    Task<Account?> GetByCodeAsync(Guid tenantId, string accountCode, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(Guid tenantId, string accountCode, Guid? excludeId, CancellationToken cancellationToken);

    /// <summary>WP-VP-2 (B-8) — the non-deleted accounts with these ids in ONE read (display names at read time). The
    /// default goes through the id-scoped <see cref="ListAsync"/>; the Mongo repository answers with a single
    /// <c>$in</c> find.</summary>
    async Task<IReadOnlyList<Account>> ListByIdsAsync(
        Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids is null || ids.Count == 0)
        {
            return Array.Empty<Account>();
        }

        var page = await ListAsync(tenantId, null, 1, ids.Count, null, null, null, null, ids, cancellationToken);
        return page.Items;
    }

    /// <summary>Server-side paged list. <paramref name="sortBy"/> accepts "accountName"/"accountCode" (both
    /// backed by a {TenantId, field} index so descending stays an index scan, never a 32MB in-memory sort);
    /// any other value falls back to AccountName ascending. Returns the filtered <c>Total</c> plus the
    /// tenant-wide <c>UnfilteredTotal</c> (search ignored) for DataTables recordsTotal.
    /// <para><paramref name="accountIdScope"/> is the MOD-0151 territory-coverage account-id constraint (the grid's
    /// Territory Node / Country Scope chips, resolved to current-coverage account ids in the handler). Null skips the
    /// predicate entirely; a non-null but EMPTY set means "nothing matched the coverage filter" and yields zero rows
    /// (while UnfilteredTotal stays the tenant-wide count).</para></summary>
    Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, CancellationToken cancellationToken);

    /// <summary>WP-VP-2B (R2) — <see cref="ListAsync(Guid,string?,int,int,string?,string?,IReadOnlyCollection{string}?,IReadOnlyCollection{string}?,IReadOnlyCollection{Guid}?,CancellationToken)"/>
    /// plus an EXCLUSION set (<c>Id NIN</c>) — the "accounts without active contacts" filter. Everything else (search,
    /// chips, inclusion scope, paging, sorting, totals) is identical. The default only supports an empty exclusion;
    /// production applies it in the same query.</summary>
    Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excludedAccountIds,
        CancellationToken cancellationToken)
        => excludedAccountIds is null || excludedAccountIds.Count == 0
            ? ListAsync(tenantId, search, page, pageSize, sortBy, sortDir, statuses, accountTypes, accountIdScope, cancellationToken)
            : throw new NotSupportedException("This repository does not support an account-id exclusion.");

    /// <summary>MOD-0149-FU02 (§4.3) — the exclusion overload plus the caller's ROW VISIBILITY (<paramref name="rowFilter"/>),
    /// written into the same query right after the tenant filter; search, chips, the inclusion scope, the exclusion and the
    /// sort are ANDed inside it. <c>UnfilteredTotal</c> is then the SCOPED count (tenant + row filter; search and chips
    /// ignored) — never the tenant-wide count, which would leak the tenant's size. A row filter with no branch is answered
    /// without a query (zero rows, <c>UnfilteredTotal = 0</c>). The existing two signatures stay row-filter free. The default
    /// refuses: only the Mongo repository answers it.</summary>
    Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excludedAccountIds,
        AccountRowFilter rowFilter, CancellationToken cancellationToken)
        => throw new NotSupportedException("This repository does not support the account row filter.");

    /// <summary>MOD-0149-FU02 (§4.3) — the ids (a projection) of the tenant's non-deleted accounts whose stored
    /// <c>CountryRef</c> is one of <paramref name="countryVariants"/> (exact, <c>$in</c>) or, with
    /// <paramref name="includeUnrecognized"/>, not a canonical two-letter code at all (OD-2). The contact read-all rule's
    /// account set. The default refuses: only the Mongo repository answers it.</summary>
    Task<IReadOnlyList<Guid>> ListIdsByCountryVariantsAsync(
        Guid tenantId, IReadOnlyCollection<string> countryVariants, bool includeUnrecognized, CancellationToken cancellationToken)
        => throw new NotSupportedException("This repository does not support the country projection.");

    /// <summary>WP-VP-2B (R3-a) — the distinct account-type codes of the tenant's accounts, optionally only of
    /// <paramref name="accountIdScope"/>. Production: one <c>distinct</c>.</summary>
    async Task<IReadOnlyList<string>> ListDistinctAccountTypesAsync(
        Guid tenantId, IReadOnlyCollection<Guid>? accountIdScope, CancellationToken cancellationToken)
    {
        var page = await ListAsync(tenantId, null, 1, int.MaxValue, null, null, null, null, accountIdScope, cancellationToken);
        return page.Items.Select(a => a.AccountType).Where(t => !string.IsNullOrWhiteSpace(t)).Distinct().OrderBy(t => t, StringComparer.Ordinal).ToList();
    }

    /// <summary>MOD-0149 §30 U-3 (Treasury AR picker): the caller's tenant's non-deleted accounts whose name or code
    /// CONTAINS <paramref name="search"/> as literal text (escaped, Turkish-i insensitive, as <see cref="ListAsync(Guid,string?,int,int,string?,string?,IReadOnlyCollection{string}?,IReadOnlyCollection{string}?,IReadOnlyCollection{Guid}?,CancellationToken)"/>),
    /// optionally only <paramref name="status"/>; ALWAYS sorted name ascending then <c>_id</c> ascending (stable paging,
    /// served by <c>ix_accounts_tenant_name_id</c>). <c>Total</c> is the filtered count. The list page never uses this
    /// sort. The default refuses: only the Mongo repository answers it.</summary>
    Task<(IReadOnlyList<Account> Items, long Total)> SearchLookupAsync(
        Guid tenantId, string search, string? status, int page, int pageSize, CancellationToken cancellationToken)
        => throw new NotSupportedException("This repository does not support the account lookup search.");

    Task<IReadOnlyList<Account>> GetChildrenAsync(Guid tenantId, Guid parentId, CancellationToken cancellationToken);

    /// <summary>Walks the parent chain from <paramref name="candidateParentId"/> to detect whether linking it under
    /// <paramref name="accountId"/> would create a cycle (candidate is the account itself or one of its descendants).</summary>
    Task<bool> WouldCreateCycleAsync(Guid tenantId, Guid accountId, Guid candidateParentId, CancellationToken cancellationToken);

    Task InsertAsync(Account account, CancellationToken cancellationToken);

    /// <summary>An unconditional write of the account (delete, hierarchy link / unlink). It advances <c>Version</c> too, so an
    /// edit that read the account before such a write finds its version stale (CRM-ACC-EDIT).</summary>
    Task UpdateAsync(Account account, CancellationToken cancellationToken);

    /// <summary>WP-CRM-MOBILE-REQ CRM-ACC-EDIT — the ONE optimistic write of an edit: replaces the live account only while its
    /// stored <c>Version</c> equals <paramref name="expectedVersion"/> (one filter on Id, TenantId, not deleted, Version), sets
    /// <c>Version = expectedVersion + 1</c>. False = it changed meanwhile (or was deleted) — nothing written.</summary>
    Task<bool> ReplaceIfVersionAsync(Account account, int expectedVersion, CancellationToken cancellationToken)
        => throw new NotSupportedException("This account store does not support the optimistic edit.");

    /// <summary>WP-VW-W3E (W3E-BE-a) — the ids of the tenant's non-deleted accounts in <paramref name="cityRef"/>: the QR
    /// bulk page's city filter, used as an account-id scope of <see cref="ListAsync"/>. W3E-CITY — matched by
    /// <see cref="CityRefMatcher"/> (a full TR-42-KONYA reference exactly, a reference-data code "konya" against the
    /// NAME). The default goes through the id-free list; the Mongo repository answers with one projection.</summary>
    async Task<IReadOnlyList<Guid>> ListIdsByCityAsync(Guid tenantId, string cityRef, CancellationToken cancellationToken)
    {
        var page = await ListAsync(tenantId, null, 1, int.MaxValue, null, null, null, null, null, cancellationToken);
        return page.Items.Where(a => CityRefMatcher.Matches(cityRef, a.CityRef)).Select(a => a.Id).ToList();
    }
}

/// <summary>MOD-0149-FU02 (§4.3) — a caller's row visibility as the account query needs it: the OR of the territory
/// branch (<see cref="Ids"/>, <c>_id $in</c>), the country branch (<see cref="CountryVariants"/>, exact stored spellings,
/// <c>CountryRef $in</c>) and — with <see cref="IncludeUnrecognized"/> — the unrecognized-country branch (OD-2). An empty
/// branch is not written; no branch at all = no visible row.</summary>
public sealed record AccountRowFilter(
    IReadOnlyCollection<Guid> Ids,
    IReadOnlyCollection<string> CountryVariants,
    bool IncludeUnrecognized)
{
    public bool HasAnyBranch => Ids.Count > 0 || CountryVariants.Count > 0 || IncludeUnrecognized;
}
