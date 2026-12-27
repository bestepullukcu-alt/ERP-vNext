using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account; // PagedResult<T>
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.ConsentPreference;
using Diten.CrmService.Application.Features.Contact.Queries;
using Diten.CrmService.Application.Features.Territory.AccountAssignments; // AccountCurrentCoverageResolver
using Diten.CrmService.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.CrmService.Application.Features.Contact.Handlers.QueryHandlers;

public sealed class GetContactByIdHandler : IRequestHandler<GetContactByIdQuery, Response<ContactDetailDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IContactRepository _contacts;
    private readonly IContactExternalReferenceRepository _externalRefs;
    private readonly IAccountVisibility _visibility;

    public GetContactByIdHandler(ITenantContext tenant, IContactRepository contacts, IContactExternalReferenceRepository externalRefs,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _visibility = visibility;
        _contacts = contacts;
        _externalRefs = externalRefs;
    }

    public async Task<Response<ContactDetailDto>> Handle(GetContactByIdQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<ContactDetailDto>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — scope before the load; a contact outside it answers exactly like a missing one.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<ContactDetailDto>();
        }

        var contact = await _contacts.GetByIdAsync(tenantId, request.Id, cancellationToken);
        if (contact is null || !await _visibility.CanSeeContactAsync(tenantId, scope, contact.Id, cancellationToken))
        {
            return Response<ContactDetailDto>.Fail("Contact not found.", 404);
        }

        var externalRefs = (await _externalRefs.ListByContactAsync(tenantId, contact.Id, cancellationToken))
            .Select(ContactMapper.ToDto).ToList();

        return Response<ContactDetailDto>.Success(ContactMapper.ToDetail(contact, externalRefs));
    }
}

public sealed class GetContactOverviewHandler : IRequestHandler<GetContactOverviewQuery, Response<ContactOverviewDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IContactRepository _contacts;
    private readonly IContactExternalReferenceRepository _externalRefs;
    private readonly IAccountContactLinkRepository _links;
    private readonly IAccountRepository _accounts;
    private readonly IContactConsentPreferenceReader _consentPreference;
    private readonly IAccountTerritoryAssignmentRepository _territoryAssignments;
    private readonly ITerritoryModelRepository _territoryModels;
    private readonly ILogger<GetContactOverviewHandler> _logger;
    private readonly IAccountVisibility _visibility;

    public GetContactOverviewHandler(
        ITenantContext tenant, IContactRepository contacts, IContactExternalReferenceRepository externalRefs,
        IAccountContactLinkRepository links, IAccountRepository accounts,
        IContactConsentPreferenceReader consentPreference,
        IAccountTerritoryAssignmentRepository territoryAssignments, ITerritoryModelRepository territoryModels,
        ILogger<GetContactOverviewHandler> logger,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _visibility = visibility;
        _contacts = contacts;
        _externalRefs = externalRefs;
        _links = links;
        _accounts = accounts;
        _consentPreference = consentPreference;
        _territoryAssignments = territoryAssignments;
        _territoryModels = territoryModels;
        _logger = logger;
    }

    public async Task<Response<ContactOverviewDto>> Handle(GetContactOverviewQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<ContactOverviewDto>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — scope first; a contact outside it is 404; the linked accounts (and so the territory coverage)
        // are only the accounts the caller sees.
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<ContactOverviewDto>();
        }

        var contact = await _contacts.GetByIdAsync(tenantId, request.Id, cancellationToken);
        if (contact is null || !await _visibility.CanSeeContactAsync(tenantId, scope, contact.Id, cancellationToken))
        {
            return Response<ContactOverviewDto>.Fail("Contact not found.", 404);
        }

        var externalRefs = (await _externalRefs.ListByContactAsync(tenantId, contact.Id, cancellationToken))
            .Select(ContactMapper.ToDto).ToList();
        var detail = ContactMapper.ToDetail(contact, externalRefs);

        // FU03 — real linked accounts (AccountContactLink join). Best-effort: skip links whose account was soft-deleted.
        var links = await _links.ListByContactAsync(tenantId, contact.Id, cancellationToken);
        var linkedAccounts = new List<ContactAccountLinkSummaryDto>();
        foreach (var link in links)
        {
            var account = await _accounts.GetByIdAsync(tenantId, link.AccountId, cancellationToken);
            if (account is not null && await _visibility.CanSeeAccountAsync(tenantId, scope, account, cancellationToken))
            {
                linkedAccounts.Add(new ContactAccountLinkSummaryDto(
                    link.Id, link.AccountId, account.AccountName, account.AccountCode, account.AccountType,
                    link.RoleCode, link.IsPrimary, link.Status));
            }
        }

        // FU05 — read-only consent/preference seam (MOD-0164). Masked when the caller carries neither
        // crm.contact.consent.read nor crm.contact.preference.read; otherwise fail-soft (reader never breaks 360).
        ContactConsentPreferenceSummaryDto consentPreference;
        if (!request.CanReadConsent && !request.CanReadPreference)
        {
            consentPreference = ContactConsentPreferenceSummaryDto.NotAuthorized(contact.Id);
        }
        else
        {
            try
            {
                consentPreference = await _consentPreference.GetSummaryAsync(tenantId, contact.Id, cancellationToken);
            }
            catch (Exception ex)
            {
                // Soft dependency: an erroring MOD-0164 seam must never break Contact 360.
                _logger.LogWarning(ex, "Consent/preference seam failed for contact {ContactId}; returning not-available.", contact.Id);
                consentPreference = ContactConsentPreferenceSummaryDto.NotAvailable(contact.Id);
            }
        }

        // MOD-0151 — a contact has no territory of its own; its coverage is the current territory of each linked
        // account (can be several). Read-only projection; degrades to empty when no linked account is currently covered.
        var accountById = linkedAccounts
            .GroupBy(a => a.AccountId)
            .ToDictionary(g => g.Key, g => g.First());
        var coverage = await AccountCurrentCoverageResolver.ResolveAsync(
            _territoryAssignments, _territoryModels, tenantId, accountById.Keys.ToList(), DateTimeOffset.UtcNow, cancellationToken);
        var territoryCoverage = coverage
            .Select(c => new ContactTerritoryCoverageDto(
                c.AccountId,
                accountById.GetValueOrDefault(c.AccountId)?.AccountName ?? string.Empty,
                accountById.GetValueOrDefault(c.AccountId)?.AccountCode ?? string.Empty,
                c.TerritoryNodeId, c.TerritoryNodeCode, c.TerritoryNodeName, c.CountryScope,
                c.AssignmentStatus, c.EffectiveFrom, c.EffectiveTo))
            .OrderBy(x => x.AccountName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.TerritoryNodeName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var overview = new ContactOverviewDto(detail, linkedAccounts, consentPreference, territoryCoverage);
        return Response<ContactOverviewDto>.Success(overview);
    }
}

public sealed class ListContactsHandler : IRequestHandler<ListContactsQuery, Response<PagedResult<ContactListItemDto>>>
{
    private readonly ITenantContext _tenant;
    private readonly IContactRepository _contacts;
    private readonly IAccountContactLinkRepository _links;
    private readonly IAccountTerritoryAssignmentRepository _territoryAssignments;
    private readonly ITerritoryModelRepository _territoryModels;
    private readonly IAccountVisibility _visibility;

    public ListContactsHandler(
        ITenantContext tenant,
        IContactRepository contacts,
        IAccountContactLinkRepository links,
        IAccountTerritoryAssignmentRepository territoryAssignments,
        ITerritoryModelRepository territoryModels,
        IAccountVisibility visibility)
    {
        _tenant = tenant;
        _visibility = visibility;
        _contacts = contacts;
        _links = links;
        _territoryAssignments = territoryAssignments;
        _territoryModels = territoryModels;
    }

    public async Task<Response<PagedResult<ContactListItemDto>>> Handle(ListContactsQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<PagedResult<ContactListItemDto>>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — the contact rule: contacts ACTIVELY linked to an account of the caller's contact account set;
        // a tenant-wide contact read-all writes no row filter (orphans included — tur 1 F-2).
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<PagedResult<ContactListItemDto>>();
        }

        var contactIdScope = scope.ContactTenantWide ? null : await _visibility.ContactIdsAsync(tenantId, scope, cancellationToken);

        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 200 ? 25 : request.PageSize;

        // Multi-select chips arrive as comma-separated codes; split into distinct, non-empty equality values.
        var statuses = SplitFilterCsv(request.Status);
        var contactTypes = SplitFilterCsv(request.ContactType);

        var (items, total, unfilteredTotal) = contactIdScope is null
            ? await _contacts.ListAsync(
                tenantId, request.Search, page, pageSize, request.SortBy, request.SortDir, statuses, contactTypes, cancellationToken)
            : await _contacts.ListAsync(
                tenantId, request.Search, page, pageSize, request.SortBy, request.SortDir, statuses, contactTypes, contactIdScope,
                cancellationToken);
        var dtos = items.Select(ContactMapper.ToListItem).ToList();

        await EnrichLinkedTerritoryAsync(tenantId, scope, dtos, cancellationToken);

        return Response<PagedResult<ContactListItemDto>>.Success(
            new PagedResult<ContactListItemDto>(dtos, total, page, pageSize, unfilteredTotal, scope.ContactListVisibility));
    }

    /// <summary>Splits a comma-separated chip value (multi-select) into distinct, trimmed, non-empty codes.
    /// Returns null when nothing is selected so the repository skips the predicate entirely.</summary>
    private static IReadOnlyCollection<string>? SplitFilterCsv(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var parts = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        return parts.Length > 0 ? parts : null;
    }

    /// <summary>Projects the contact's current territory coverage onto each list row so the grid can show/filter it.
    /// A contact's coverage is the union of its linked accounts' current territory nodes (and their models' country
    /// scopes) — a contact linked to several accounts can therefore carry several nodes / scopes.</summary>
    private async Task EnrichLinkedTerritoryAsync(Guid tenantId, AccountRowScope scope, List<ContactListItemDto> dtos, CancellationToken cancellationToken)
    {
        if (dtos.Count == 0) return;

        var contactIds = dtos.Select(d => d.Id).ToList();
        var allLinks = await _links.ListByContactIdsAsync(tenantId, contactIds, cancellationToken);
        if (allLinks.Count == 0) return;

        // MOD-0149-FU02 — the territory column comes only from the accounts the caller sees.
        var visibleAccounts = await _visibility.VisibleAccountIdsAsync(
            tenantId, scope, allLinks.Select(l => l.AccountId).Distinct().ToList(), cancellationToken);
        var links = allLinks.Where(l => visibleAccounts.Contains(l.AccountId)).ToList();
        if (links.Count == 0) return;

        var accountsByContact = links
            .GroupBy(l => l.ContactId)
            .ToDictionary(g => g.Key, g => g.Select(l => l.AccountId).Distinct().ToList());

        var coverage = await AccountCurrentCoverageResolver.ResolveAsync(
            _territoryAssignments, _territoryModels, tenantId,
            links.Select(l => l.AccountId).Distinct().ToList(), DateTimeOffset.UtcNow, cancellationToken);
        if (coverage.Count == 0) return;

        var coverageByAccount = coverage
            .GroupBy(c => c.AccountId)
            .ToDictionary(g => g.Key, g => g.ToList());

        for (var i = 0; i < dtos.Count; i++)
        {
            if (!accountsByContact.TryGetValue(dtos[i].Id, out var accountIds)) continue;

            var rows = accountIds
                .Where(coverageByAccount.ContainsKey)
                .SelectMany(id => coverageByAccount[id])
                .ToList();
            if (rows.Count == 0) continue;

            var scopes = rows
                .Select(r => r.CountryScope)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                .ToList();
            var nodeNames = rows
                .Select(r => r.TerritoryNodeName)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .ToList();

            dtos[i] = dtos[i] with { TerritoryCountryScopes = scopes, TerritoryNodeNames = nodeNames };
        }
    }
}

public sealed class SearchContactsHandler : IRequestHandler<SearchContactsQuery, Response<IReadOnlyList<ContactSearchResultDto>>>
{
    private readonly ITenantContext _tenant;
    private readonly IContactRepository _contacts;
    private readonly IAccountVisibility _visibility;

    public SearchContactsHandler(ITenantContext tenant, IContactRepository contacts, IAccountVisibility visibility)
    {
        _tenant = tenant;
        _contacts = contacts;
        _visibility = visibility;
    }

    public async Task<Response<IReadOnlyList<ContactSearchResultDto>>> Handle(SearchContactsQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<IReadOnlyList<ContactSearchResultDto>>.Fail("Tenant context is required.", 400);
        }

        // MOD-0149-FU02 — the same contact rule as the list (tenant-wide contact read-all: no row filter).
        if ((await _visibility.ScopeAsync(tenantId, cancellationToken)).Scope is not { } scope)
        {
            return AccountVisibilityErrors.Unavailable<IReadOnlyList<ContactSearchResultDto>>();
        }

        var limit = request.Limit is < 1 or > 50 ? 20 : request.Limit;
        var (items, _, _) = scope.ContactTenantWide
            ? await _contacts.ListAsync(tenantId, request.Search, 1, limit, null, null, null, null, cancellationToken)
            : await _contacts.ListAsync(tenantId, request.Search, 1, limit, null, null, null, null,
                await _visibility.ContactIdsAsync(tenantId, scope, cancellationToken), cancellationToken);
        IReadOnlyList<ContactSearchResultDto> results = items.Select(ContactMapper.ToSearchResult).ToList();

        return Response<IReadOnlyList<ContactSearchResultDto>>.Success(results);
    }
}
