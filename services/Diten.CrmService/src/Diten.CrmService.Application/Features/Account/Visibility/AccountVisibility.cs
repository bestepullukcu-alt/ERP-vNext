using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.DoctorInsights;
using Diten.CrmService.Application.Features.Territory.AccountAssignments;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using DomainAccount = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Features.Account.Visibility;

/// <summary>
/// MOD-0149-FU02 (§3.1) — one caller's row scope over the CRM accounts and contacts, computed once per request.
/// <list type="bullet">
/// <item><see cref="TerritoryAccountIds"/> — the accounts whose CURRENT coverage is on a node the caller's CURRENT
/// assignments cover (exact ⇒ the node, subtree ⇒ the node + its active descendants; K-VIS-1, K-VIS-3);</item>
/// <item><see cref="AccountCompanyScope"/> / <see cref="ContactCompanyScope"/> — PER LIST (tur 2 F-4): each looks only at
/// its own read-all key (<c>none</c> = key not held); <see cref="AccountCountries"/> / <see cref="ContactCountries"/> are
/// filled only when that list is <c>resolved</c> (normalised, upper case, sorted).</item>
/// </list>
/// </summary>
public sealed record AccountRowScope(
    IReadOnlySet<Guid> TerritoryAccountIds,
    IReadOnlyList<string> AccountCountries,
    IReadOnlyList<string> ContactCountries,
    string TerritoryStatus,
    string AccountCompanyScope,
    string ContactCompanyScope)
{
    /// <summary>OD-1: the account read-all key is held but there is no company record ⇒ the whole tenant.</summary>
    public bool AccountTenantWide => AccountCompanyScope == CompanyScopes.TenantWide;

    /// <summary>OD-1 / tur 1 F-2: the contact read-all key with no company record ⇒ every contact, orphans included.</summary>
    public bool ContactTenantWide => ContactCompanyScope == CompanyScopes.TenantWide;

    public bool AccountResolved => AccountCompanyScope == CompanyScopes.Resolved;

    public bool ContactResolved => ContactCompanyScope == CompanyScopes.Resolved;

    public bool IsEmptyForAccounts => !AccountTenantWide && !AccountResolved && TerritoryAccountIds.Count == 0;

    public bool IsEmptyForContacts => !ContactTenantWide && !ContactResolved && TerritoryAccountIds.Count == 0;

    /// <summary>The account list's row filter (§4.3); null = tenant-wide (no row filter).</summary>
    public AccountRowFilter? AccountRowFilter => AccountTenantWide
        ? null
        : new AccountRowFilter(
            TerritoryAccountIds,
            AccountResolved ? CountryCodes.StoredVariants(AccountCountries) : Array.Empty<string>(),
            AccountResolved);

    /// <summary>The <c>visibility</c> block of the account list (§4.4).</summary>
    public ListVisibilityDto AccountListVisibility
        => new(TerritoryStatus, AccountCompanyScope, AccountResolved ? AccountCountries : Array.Empty<string>());

    /// <summary>The <c>visibility</c> block of the contact list (§4.4).</summary>
    public ListVisibilityDto ContactListVisibility
        => new(TerritoryStatus, ContactCompanyScope, ContactResolved ? ContactCountries : Array.Empty<string>());

    /// <summary>The account rule, in memory — the SAME decision as the list query (AC-19).</summary>
    public bool SeesAccount(DomainAccount account)
    {
        if (AccountTenantWide || TerritoryAccountIds.Contains(account.Id))
        {
            return true;
        }

        return AccountResolved && CompanyCountryMatches(account.CountryRef, AccountCountries);
    }

    /// <summary>The contact rule's account set (§3.1): territory accounts ∪ (contact read-all <c>resolved</c>) accounts of
    /// a company country or of an unrecognized country (OD-2 contact branch).</summary>
    public bool ContactRuleCoversAccount(DomainAccount account)
    {
        if (TerritoryAccountIds.Contains(account.Id))
        {
            return true;
        }

        return ContactResolved && CompanyCountryMatches(account.CountryRef, ContactCountries);
    }

    private static bool CompanyCountryMatches(string? stored, IReadOnlyList<string> countries)
        => !CountryCodes.IsCanonicalStored(stored)
           || countries.Contains(CountryCodes.Normalize(stored)!, StringComparer.Ordinal);
}

/// <summary>MOD-0149-FU02 — the scope, or "the company scope could not be asked" (→ 503).</summary>
public sealed record VisibilityOutcome(AccountRowScope? Scope)
{
    public static readonly VisibilityOutcome CompanyUnavailable = new((AccountRowScope?)null);

    public bool IsUnavailable => Scope is null;
}

/// <summary>MOD-0149-FU02 (§3.1) — the ONE entry point of the account / contact row visibility. Every in-scope handler asks
/// it; the repositories only apply the filter they are given.</summary>
public interface IAccountVisibility
{
    /// <summary>The caller's scope (once per request), or <see cref="VisibilityOutcome.CompanyUnavailable"/> when a read-all
    /// holder's company scope could not be asked (both lists then answer 503).</summary>
    Task<VisibilityOutcome> ScopeAsync(Guid tenantId, CancellationToken ct);

    /// <summary>The list query's decision for one loaded account (AC-19).</summary>
    Task<bool> CanSeeAccountAsync(Guid tenantId, AccountRowScope scope, DomainAccount account, CancellationToken ct);

    /// <summary>Which of <paramref name="candidates"/> the caller sees (missing ids are never returned).</summary>
    Task<IReadOnlySet<Guid>> VisibleAccountIdsAsync(Guid tenantId, AccountRowScope scope, IReadOnlyCollection<Guid> candidates,
        CancellationToken ct);

    /// <summary>The visible contacts: ACTIVELY linked to an account of the contact rule's account set. Never called for a
    /// tenant-wide contact scope (that list carries no row filter).</summary>
    Task<IReadOnlySet<Guid>> ContactIdsAsync(Guid tenantId, AccountRowScope scope, CancellationToken ct);

    /// <summary>The visible (non-deleted) accounts of the account rule as an id set — the exports' filter (§3.2): the
    /// territory ids plus, for a resolved account read-all, the company-country / unrecognized-country ids (the same
    /// branches as the list's row filter). Never called for a tenant-wide account scope.</summary>
    Task<IReadOnlySet<Guid>> AccountIdsAsync(Guid tenantId, AccountRowScope scope, CancellationToken ct);

    /// <summary>May the caller see this contact? Tenant-wide: yes (orphans included); otherwise one of its ACTIVE links is
    /// to an account of the contact rule's set (an orphan is never visible — OD-3).</summary>
    Task<bool> CanSeeContactAsync(Guid tenantId, AccountRowScope scope, Guid contactId, CancellationToken ct);
}

/// <summary>
/// MOD-0149-FU02 (§3.1, §4.1) — the row visibility of the CRM accounts and contacts. The territory part reuses the shared
/// coverage rule (<see cref="TeamScopeResolver"/>, <see cref="RepTerritoryCoverage"/>,
/// <see cref="AccountCurrentCoverageResolver"/>); a caller without a current assignment, or without an identity, has no
/// territory accounts (K-VIS-2, fail-closed — unlike "my accounts"). The scope is cached for the request only.
/// </summary>
public sealed class AccountVisibility : IAccountVisibility
{
    private readonly ICallerScope _caller;
    private readonly TeamScopeResolver _team;
    private readonly ITerritoryNodeRepository _nodes;
    private readonly IAccountTerritoryAssignmentRepository _accountAssignments;
    private readonly ITerritoryModelRepository _models;
    private readonly IAccountContactLinkRepository _links;
    private readonly IAccountRepository _accounts;
    private readonly ICompanyCountryReader _companies;
    private readonly TimeProvider _clock;
    private VisibilityOutcome? _cached;
    private Guid _cachedTenant;

    public AccountVisibility(
        ICallerScope caller,
        TeamScopeResolver team,
        ITerritoryNodeRepository nodes,
        IAccountTerritoryAssignmentRepository accountAssignments,
        ITerritoryModelRepository models,
        IAccountContactLinkRepository links,
        IAccountRepository accounts,
        ICompanyCountryReader companies,
        TimeProvider? clock = null)
    {
        _caller = caller;
        _team = team;
        _nodes = nodes;
        _accountAssignments = accountAssignments;
        _models = models;
        _links = links;
        _accounts = accounts;
        _companies = companies;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<VisibilityOutcome> ScopeAsync(Guid tenantId, CancellationToken ct)
    {
        if (_cached is not null && _cachedTenant == tenantId)
        {
            return _cached;
        }

        var outcome = await ComputeAsync(tenantId, ct);
        _cached = outcome;
        _cachedTenant = tenantId;
        return outcome;
    }

    private async Task<VisibilityOutcome> ComputeAsync(Guid tenantId, CancellationToken ct)
    {
        // §3.1 company part — ONLY for a read-all holder (one read for both keys; the rep path never asks Platform / MDM,
        // S-14). Each key writes only its own list's scope (tur 2 F-4). "Could not ask" is 503 for BOTH lists of the caller
        // (tur 3 F-4), never the territory part alone, never tenant-wide (S-12). A read-all holder without a usable
        // identity cannot be asked about a seat ⇒ the same 503.
        var holdsAccountKey = _caller.HasPermission(AccountVisibilityPermissions.AccountReadAll);
        var holdsContactKey = _caller.HasPermission(AccountVisibilityPermissions.ContactReadAll);
        var accountCompany = CompanyScopes.None;
        var contactCompany = CompanyScopes.None;
        IReadOnlyList<string> countries = Array.Empty<string>();
        if (holdsAccountKey || holdsContactKey)
        {
            if (!Guid.TryParse(_caller.CallerResourceId, out var callerId) || callerId == Guid.Empty)
            {
                return VisibilityOutcome.CompanyUnavailable;
            }

            var company = await _companies.ReadAsync(callerId, ct);
            string held;
            switch (company.Outcome)
            {
                case CompanyCountryOutcome.Resolved:
                    held = CompanyScopes.Resolved;
                    countries = company.Countries
                        .Select(CountryCodes.Normalize)
                        .Where(c => c is not null)
                        .Select(c => c!)
                        .Distinct(StringComparer.Ordinal)
                        .OrderBy(c => c, StringComparer.Ordinal)
                        .ToList();
                    if (countries.Count == 0)
                    {
                        held = CompanyScopes.TenantWide; // OD-1: no valid country ⇒ no company record
                    }

                    break;
                case CompanyCountryOutcome.NoCompany:
                    held = CompanyScopes.TenantWide; // OD-1 (owner decision 2026-12-15)
                    break;
                default:
                    return VisibilityOutcome.CompanyUnavailable;
            }

            accountCompany = holdsAccountKey ? held : CompanyScopes.None;
            contactCompany = holdsContactKey ? held : CompanyScopes.None;
        }

        var now = _clock.GetUtcNow();
        IReadOnlySet<Guid> territory = new HashSet<Guid>();
        var status = VisibilityTerritoryStatuses.Unassigned;
        if (_caller.CallerResourceId is { } me && !string.IsNullOrWhiteSpace(me))
        {
            var current = await _team.CurrentAsync(tenantId, me, now, ct);
            if (current.Count > 0)
            {
                status = VisibilityTerritoryStatuses.Assigned;
                var nodes = await RepTerritoryCoverage.CoveredNodesAsync(_nodes, tenantId, current, now, ct);
                territory = await AccountCurrentCoverageResolver.ResolveCoveredAccountIdsByNodesAsync(
                    _accountAssignments, _models, tenantId, nodes, now, ct);
            }
        }

        return new VisibilityOutcome(new AccountRowScope(
            territory,
            accountCompany == CompanyScopes.Resolved ? countries : Array.Empty<string>(),
            contactCompany == CompanyScopes.Resolved ? countries : Array.Empty<string>(),
            status, accountCompany, contactCompany));
    }

    public Task<bool> CanSeeAccountAsync(Guid tenantId, AccountRowScope scope, DomainAccount account, CancellationToken ct)
        => Task.FromResult(account is not null && account.TenantId == tenantId && !account.IsDeleted && scope.SeesAccount(account));

    public async Task<IReadOnlySet<Guid>> VisibleAccountIdsAsync(
        Guid tenantId, AccountRowScope scope, IReadOnlyCollection<Guid> candidates, CancellationToken ct)
    {
        if (candidates.Count == 0 || scope.IsEmptyForAccounts)
        {
            return new HashSet<Guid>();
        }

        var accounts = await _accounts.ListByIdsAsync(tenantId, candidates.Distinct().ToList(), ct);
        return accounts
            .Where(a => a.TenantId == tenantId && !a.IsDeleted && scope.SeesAccount(a))
            .Select(a => a.Id)
            .ToHashSet();
    }

    public async Task<IReadOnlySet<Guid>> AccountIdsAsync(Guid tenantId, AccountRowScope scope, CancellationToken ct)
    {
        if (scope.AccountTenantWide)
        {
            throw new InvalidOperationException("A tenant-wide account scope has no account-id set; the export carries no row filter.");
        }

        if (scope.IsEmptyForAccounts)
        {
            return new HashSet<Guid>();
        }

        var ids = new HashSet<Guid>();
        if (scope.AccountResolved)
        {
            ids.UnionWith(await _accounts.ListIdsByCountryVariantsAsync(
                tenantId, CountryCodes.StoredVariants(scope.AccountCountries), includeUnrecognized: true, ct));
        }

        if (scope.TerritoryAccountIds.Count > 0)
        {
            // the territory ids, minus deleted ones (the list's ActiveTenant does the same)
            ids.UnionWith((await _accounts.ListByIdsAsync(tenantId, scope.TerritoryAccountIds.ToList(), ct))
                .Where(a => a.TenantId == tenantId && !a.IsDeleted)
                .Select(a => a.Id));
        }

        return ids;
    }

    public async Task<IReadOnlySet<Guid>> ContactIdsAsync(Guid tenantId, AccountRowScope scope, CancellationToken ct)
    {
        if (scope.ContactTenantWide)
        {
            throw new InvalidOperationException("A tenant-wide contact scope has no contact-id set; the list carries no row filter.");
        }

        var accountIds = new HashSet<Guid>(scope.TerritoryAccountIds);
        if (scope.ContactResolved)
        {
            accountIds.UnionWith(await _accounts.ListIdsByCountryVariantsAsync(
                tenantId, CountryCodes.StoredVariants(scope.ContactCountries), includeUnrecognized: true, ct));
        }

        if (accountIds.Count == 0)
        {
            return new HashSet<Guid>();
        }

        return (await _links.ListByAccountIdsAsync(tenantId, accountIds, ct))
            .Where(l => l.TenantId == tenantId && RelationshipLifecycle.IsActiveLink(l, contactExists: true))
            .Select(l => l.ContactId)
            .ToHashSet();
    }

    public async Task<bool> CanSeeContactAsync(Guid tenantId, AccountRowScope scope, Guid contactId, CancellationToken ct)
    {
        if (scope.ContactTenantWide)
        {
            return true;
        }

        if (scope.IsEmptyForContacts)
        {
            return false;
        }

        var accountIds = (await _links.ListByContactAsync(tenantId, contactId, ct))
            .Where(l => l.TenantId == tenantId && RelationshipLifecycle.IsActiveLink(l, contactExists: true))
            .Select(l => l.AccountId)
            .Distinct()
            .ToList();
        if (accountIds.Count == 0)
        {
            return false;
        }

        if (accountIds.Any(scope.TerritoryAccountIds.Contains))
        {
            return true;
        }

        if (!scope.ContactResolved)
        {
            return false;
        }

        return (await _accounts.ListByIdsAsync(tenantId, accountIds, ct))
            .Any(a => a.TenantId == tenantId && !a.IsDeleted && scope.ContactRuleCoversAccount(a));
    }
}
