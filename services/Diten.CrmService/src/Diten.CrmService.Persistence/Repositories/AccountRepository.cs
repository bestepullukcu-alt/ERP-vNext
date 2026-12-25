using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.CrmService.Persistence.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private const int MaxHierarchyWalk = 50;
    private readonly IMongoCollection<Account> _collection;

    public AccountRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Account>("accounts");
    }

    /// <summary>WP-VP-2 (B-8) — one <c>$in</c> read for a page's display names.</summary>
    public async Task<IReadOnlyList<Account>> ListByIdsAsync(
        Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids is null || ids.Count == 0)
        {
            return Array.Empty<Account>();
        }

        var filter = ActiveTenant(tenantId) & Builders<Account>.Filter.In(a => a.Id, ids);
        return await _collection.Find(filter).ToListAsync(cancellationToken);
    }

    /// <summary>WP-VW-W3E (W3E-BE-a) — the QR bulk page's city filter: ids only (a projection, never whole accounts).
    /// W3E-CITY (K-CITY a) — the filter is <see cref="CityRefMatcher"/>'s anchored, escaped pattern: a full reference
    /// (TR-42-KONYA) exactly, a reference-data code (konya) against the NAME after the "TR-NN-" prefix; one query.</summary>
    public async Task<IReadOnlyList<Guid>> ListIdsByCityAsync(Guid tenantId, string cityRef, CancellationToken cancellationToken)
    {
        var pattern = CityRefMatcher.Pattern(cityRef);
        if (pattern is null) return Array.Empty<Guid>();
        var city = new MongoDB.Bson.BsonRegularExpression(pattern, "i");
        var filter = ActiveTenant(tenantId) & Builders<Account>.Filter.Regex(a => a.CityRef, city);
        return await _collection.Find(filter).Project(a => a.Id).ToListAsync(cancellationToken);
    }

    private static FilterDefinition<Account> ActiveTenant(Guid tenantId)
        => Builders<Account>.Filter.Where(a => a.TenantId == tenantId && !a.IsDeleted);

    public async Task<Account?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var filter = ActiveTenant(tenantId) & Builders<Account>.Filter.Eq(a => a.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Account?> GetByCodeAsync(Guid tenantId, string accountCode, CancellationToken cancellationToken)
    {
        var filter = ActiveTenant(tenantId) & Builders<Account>.Filter.Eq(a => a.AccountCode, accountCode);
        return await _collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByCodeAsync(Guid tenantId, string accountCode, Guid? excludeId, CancellationToken cancellationToken)
    {
        var filter = ActiveTenant(tenantId) & Builders<Account>.Filter.Eq(a => a.AccountCode, accountCode);
        if (excludeId is { } id)
        {
            filter &= Builders<Account>.Filter.Ne(a => a.Id, id);
        }

        return await _collection.Find(filter).AnyAsync(cancellationToken);
    }

    public Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, CancellationToken cancellationToken)
        => ListAsync(tenantId, search, page, pageSize, sortBy, sortDir, statuses, accountTypes, accountIdScope, null,
            cancellationToken);

    /// <summary>WP-VP-2B (R3-a) — distinct type codes (one <c>distinct</c>).</summary>
    public async Task<IReadOnlyList<string>> ListDistinctAccountTypesAsync(
        Guid tenantId, IReadOnlyCollection<Guid>? accountIdScope, CancellationToken cancellationToken)
    {
        var filter = ActiveTenant(tenantId);
        if (accountIdScope is not null)
        {
            if (accountIdScope.Count == 0) return [];
            filter &= Builders<Account>.Filter.In(a => a.Id, accountIdScope);
        }

        var types = await _collection.Distinct(a => a.AccountType, filter).ToListAsync(cancellationToken);
        return types.Where(t => !string.IsNullOrWhiteSpace(t)).OrderBy(t => t, StringComparer.Ordinal).ToList();
    }

    public Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excludedAccountIds,
        CancellationToken cancellationToken)
        => ListCoreAsync(tenantId, search, page, pageSize, sortBy, sortDir, statuses, accountTypes, accountIdScope,
            excludedAccountIds, null, cancellationToken);

    /// <summary>MOD-0149-FU02 (§4.3) — the list with the caller's row visibility. The row filter is ANDed right after the
    /// tenant filter and <c>UnfilteredTotal</c> counts tenant + row filter (never the whole tenant). No branch ⇒ no query.</summary>
    public Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excludedAccountIds,
        AccountRowFilter rowFilter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rowFilter);
        return ListCoreAsync(tenantId, search, page, pageSize, sortBy, sortDir, statuses, accountTypes, accountIdScope,
            excludedAccountIds, rowFilter, cancellationToken);
    }

    /// <summary>MOD-0149-FU02 (§4.3) — the contact read-all rule's account ids: a projection over
    /// <c>ix_accounts_tenant_country</c>.</summary>
    public async Task<IReadOnlyList<Guid>> ListIdsByCountryVariantsAsync(
        Guid tenantId, IReadOnlyCollection<string> countryVariants, bool includeUnrecognized, CancellationToken cancellationToken)
    {
        var rows = RowFilter(new AccountRowFilter(Array.Empty<Guid>(), countryVariants ?? Array.Empty<string>(), includeUnrecognized));
        if (rows is null)
        {
            return Array.Empty<Guid>();
        }

        return await _collection.Find(ActiveTenant(tenantId) & rows).Project(a => a.Id).ToListAsync(cancellationToken);
    }

    /// <summary>MOD-0149-FU02 (§4.2 / §4.3) — <c>{ $or: [ { _id: { $in: Ids } }, { CountryRef: { $in: variants } },
    /// { CountryRef: { $not: /\A(?:[A-Z]{2}|[a-z]{2})\z/ } } ] }</c>; an empty branch is not written; null when no branch
    /// remains. The pattern carries no option and only the string anchors (<c>$</c> would let "TR\n" pass as canonical).</summary>
    public static FilterDefinition<Account>? RowFilter(AccountRowFilter rowFilter)
    {
        var branches = new List<FilterDefinition<Account>>();
        if (rowFilter.Ids.Count > 0)
        {
            branches.Add(Builders<Account>.Filter.In(a => a.Id, rowFilter.Ids));
        }

        if (rowFilter.CountryVariants.Count > 0)
        {
            branches.Add(Builders<Account>.Filter.In(a => a.CountryRef, rowFilter.CountryVariants));
        }

        if (rowFilter.IncludeUnrecognized)
        {
            branches.Add(Builders<Account>.Filter.Not(Builders<Account>.Filter.Regex(
                a => a.CountryRef, new MongoDB.Bson.BsonRegularExpression(Application.Features.Account.Visibility.CountryCodes.CanonicalStoredPattern))));
        }

        return branches.Count switch
        {
            0 => null,
            1 => branches[0],
            _ => Builders<Account>.Filter.Or(branches)
        };
    }

    private async Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> ListCoreAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excludedAccountIds,
        AccountRowFilter? rowFilter, CancellationToken cancellationToken)
    {
        var tenantFilter = ActiveTenant(tenantId);
        var hasRowFilter = rowFilter is not null;
        if (hasRowFilter)
        {
            // MOD-0149-FU02 — the caller's row visibility right after the tenant filter; it is the "unfiltered" base too.
            if (RowFilter(rowFilter!) is not { } rows)
            {
                return ([], 0, 0);
            }

            tenantFilter &= rows;
        }

        var filter = tenantFilter;

        // MOD-0151 territory-coverage constraint (Territory Node / Country Scope chips), pre-resolved by the handler to
        // the set of current-coverage account ids and ANDed on here. A non-null but empty set means the coverage filter
        // matched nothing, so short-circuit to zero rows without a query (UnfilteredTotal still reports tenant-wide).
        var hasIdScope = accountIdScope is not null;
        if (hasIdScope && accountIdScope!.Count == 0)
        {
            var unfilteredEmpty = await _collection.CountDocumentsAsync(tenantFilter, cancellationToken: cancellationToken);
            return ([], 0, unfilteredEmpty);
        }
        if (hasIdScope)
        {
            filter &= Builders<Account>.Filter.In(a => a.Id, accountIdScope!);
        }
        // WP-VP-2B (R2) — "without active contacts": the accounts that DO have one are excluded in the same query.
        var hasExclusion = excludedAccountIds is { Count: > 0 };
        if (hasExclusion)
        {
            filter &= Builders<Account>.Filter.Nin(a => a.Id, excludedAccountIds!);
        }
        var hasSearch = !string.IsNullOrWhiteSpace(search);
        if (hasSearch)
        {
            // WP-VP-FIX-2 (F-1) — literal, Turkish-insensitive "contains": "Hamidiye" finds "HAMİDİYE" (Mongo's i option
            // alone does not fold İ / ı); the term is escaped, so a regex character in it is plain text.
            var term = Application.Common.TurkishInsensitivePattern.Build(search!.Trim());
            var regex = Builders<Account>.Filter.Regex(a => a.AccountName, new MongoDB.Bson.BsonRegularExpression(term, "i"))
                        | Builders<Account>.Filter.Regex(a => a.AccountCode, new MongoDB.Bson.BsonRegularExpression(term, "i"));
            filter &= regex;
        }

        // Inline-filter chips: Status / AccountType are plain stored fields, so these are cheap equality (IN)
        // predicates ANDed onto the tenant filter. The {TenantId, ...} prefix narrows first and equality does not
        // trigger MongoDB's 32MB in-memory sort, so no extra index is required. Multi-select ⇒ Filter.In.
        var hasStatusFilter = statuses is { Count: > 0 };
        var hasTypeFilter = accountTypes is { Count: > 0 };
        if (hasStatusFilter)
        {
            filter &= Builders<Account>.Filter.In(a => a.Status, statuses!);
        }
        if (hasTypeFilter)
        {
            filter &= Builders<Account>.Filter.In(a => a.AccountType, accountTypes!);
        }

        // recordsFiltered (respects search + chip filters) and recordsTotal (tenant-wide, ignores both). When nothing
        // narrows the set the two are identical, so avoid the extra count round-trip.
        var total = await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var unfilteredTotal = (hasSearch || hasStatusFilter || hasTypeFilter || hasIdScope || hasExclusion)
            ? await _collection.CountDocumentsAsync(tenantFilter, cancellationToken: cancellationToken)
            : total;

        var items = await _collection.Find(filter)
            .Sort(BuildSort(sortBy, sortDir))
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total, unfilteredTotal);
    }

    // Only AccountName/AccountCode are allowed sort keys: each is the second field of a {TenantId, field} index, so
    // both ascending and descending are served as an index scan and never trigger MongoDB's 32MB in-memory sort on
    // the full tenant set. Any other (or missing) column falls back to AccountName ascending.
    private static SortDefinition<Account> BuildSort(string? sortBy, string? sortDir)
    {
        var descending = string.Equals(sortDir?.Trim(), "desc", StringComparison.OrdinalIgnoreCase);
        return (sortBy?.Trim().ToLowerInvariant()) switch
        {
            "accountcode" => descending
                ? Builders<Account>.Sort.Descending(a => a.AccountCode)
                : Builders<Account>.Sort.Ascending(a => a.AccountCode),
            "accountname" => descending
                ? Builders<Account>.Sort.Descending(a => a.AccountName)
                : Builders<Account>.Sort.Ascending(a => a.AccountName),
            _ => Builders<Account>.Sort.Ascending(a => a.AccountName)
        };
    }

    /// <summary>MOD-0149 §30 U-3 sort: name ascending, then <c>_id</c> ascending. The second key is what makes paging
    /// stable for equal names (a row never shows on two pages or none). Used ONLY by <see cref="SearchLookupAsync"/>;
    /// <see cref="BuildSort"/> (the list page) is untouched. Served by <c>ix_accounts_tenant_name_id</c>.</summary>
    public static readonly SortDefinition<Account> LookupSort =
        Builders<Account>.Sort.Ascending(a => a.AccountName).Ascending(a => a.Id);

    public async Task<(IReadOnlyList<Account> Items, long Total)> SearchLookupAsync(
        Guid tenantId, string search, string? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        // The same predicate ListAsync builds for its search: tenant + not deleted, then a literal (escaped),
        // Turkish-i insensitive "contains" on the name or the code.
        var term = Application.Common.TurkishInsensitivePattern.Build(search.Trim());
        var filter = ActiveTenant(tenantId)
                     & (Builders<Account>.Filter.Regex(a => a.AccountName, new MongoDB.Bson.BsonRegularExpression(term, "i"))
                        | Builders<Account>.Filter.Regex(a => a.AccountCode, new MongoDB.Bson.BsonRegularExpression(term, "i")));
        if (status is not null)
        {
            filter &= Builders<Account>.Filter.Eq(a => a.Status, status);
        }

        var total = await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var items = await _collection.Find(filter)
            .Sort(LookupSort)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<IReadOnlyList<Account>> GetChildrenAsync(Guid tenantId, Guid parentId, CancellationToken cancellationToken)
    {
        var filter = ActiveTenant(tenantId) & Builders<Account>.Filter.Eq(a => a.ParentAccountId, parentId);
        return await _collection.Find(filter).SortBy(a => a.AccountName).ToListAsync(cancellationToken);
    }

    public async Task<bool> WouldCreateCycleAsync(Guid tenantId, Guid accountId, Guid candidateParentId, CancellationToken cancellationToken)
    {
        var current = (Guid?)candidateParentId;
        var steps = 0;
        while (current is { } cursor && steps++ < MaxHierarchyWalk)
        {
            if (cursor == accountId)
            {
                return true;
            }

            var node = await GetByIdAsync(tenantId, cursor, cancellationToken);
            current = node?.ParentAccountId;
        }

        return false;
    }

    public async Task InsertAsync(Account account, CancellationToken cancellationToken)
        => await _collection.InsertOneAsync(account, cancellationToken: cancellationToken);

    public async Task UpdateAsync(Account account, CancellationToken cancellationToken)
    {
        var filter = Builders<Account>.Filter.Where(a => a.Id == account.Id && a.TenantId == account.TenantId);
        account.Version++; // every write advances the version (CRM-ACC-EDIT): an edit that read before it is then stale
        await _collection.ReplaceOneAsync(filter, account, cancellationToken: cancellationToken);
    }

    public async Task<bool> ReplaceIfVersionAsync(Account account, int expectedVersion, CancellationToken cancellationToken)
    {
        // A script-loaded account (TR demo load, imports) may carry no Version / IsDeleted field at all: it reads as version 0
        // and live — the filter must say so too, or every edit of such an account would be a 409 forever.
        var b = Builders<Account>.Filter;
        var version = b.Eq(a => a.Version, expectedVersion);
        if (expectedVersion == 0)
        {
            version = b.Or(version, b.Exists(a => a.Version, false));
        }

        var filter = b.Eq(a => a.Id, account.Id) & b.Eq(a => a.TenantId, account.TenantId) & b.Ne(a => a.IsDeleted, true) & version;
        account.Version = expectedVersion + 1;
        var result = await _collection.ReplaceOneAsync(filter, account, cancellationToken: cancellationToken);
        if (result.MatchedCount == 1)
        {
            return true;
        }

        account.Version = expectedVersion;
        return false;
    }
}
