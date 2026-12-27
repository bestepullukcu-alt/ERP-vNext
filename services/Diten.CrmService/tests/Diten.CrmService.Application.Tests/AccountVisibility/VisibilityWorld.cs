using System.Text.RegularExpressions;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account;
using Diten.CrmService.Application.Features.Account.Handlers.QueryHandlers;
using Diten.CrmService.Application.Features.Account.Queries;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.AccountContact;
using Diten.CrmService.Application.Features.AccountContact.Handlers;
using Diten.CrmService.Application.Features.AccountContact.Queries;
using Diten.CrmService.Application.Features.AccountRelationship;
using Diten.CrmService.Application.Features.AccountRelationship.Handlers;
using Diten.CrmService.Application.Features.AccountRelationship.Queries;
using Diten.CrmService.Application.Features.Contact;
using Diten.CrmService.Application.Features.Contact.Handlers.QueryHandlers;
using Diten.CrmService.Application.Features.Contact.Queries;
using Diten.CrmService.Application.Features.DoctorInsights;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Application.Tests.Territory;
using Diten.CrmService.Application.Tests.VisitScope;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Infrastructure.ConsentPreference;
using Microsoft.Extensions.Logging.Abstractions;
using AccountEntity = Diten.CrmService.Domain.Entities.Account;
using DomainRel = Diten.CrmService.Domain.Entities.AccountRelationship;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 — one tenant's CRM world for the row-visibility tests: İstanbul (zone) → Şişli (area), Ankara beside, a
/// current territory model; accounts, contacts, links and relationships in memory. Every handler is the PRODUCTION handler
/// and the visibility is the REAL <see cref="AccountVisibility"/> (only the stores are in memory). The in-memory account
/// store applies the same row filter as the Mongo repository (ids ∪ country variants ∪ the unrecognized branch with
/// <see cref="CountryCodes.CanonicalStoredPattern"/>), so a handler that forgets to pass the filter is visible here.
/// </summary>
internal sealed class VisibilityWorld
{
    public static readonly Guid Tenant = Guid.Parse("97c59330-dbc4-4665-b29c-0c26dbb5cc93");
    public static readonly Guid OtherTenant = Guid.Parse("0f0f0f0f-0000-4000-8000-0000000000f2");
    public const string Rep = "aaaaaaaa-0000-4000-8000-000000000001";

    public FakeTerritoryModelRepo Models { get; } = new();
    public FakeTerritoryNodeRepo Nodes { get; } = new();
    public FakeAccountTerritoryAssignmentRepo AccountAssignments { get; } = new();
    public FakeTerritoryResourceAssignmentRepo ResourceAssignments { get; } = new();
    public VisibilityAccounts Accounts { get; } = new();
    public InMemoryAccountContactLinks Links { get; } = new();
    public VisibilityContacts Contacts { get; } = new();
    public VisibilityRelationships Relationships { get; } = new();
    public CountingCompanyReader Companies { get; } = new();
    public Guid ModelId { get; } = Guid.NewGuid();
    public Guid Istanbul { get; } = Guid.NewGuid();
    public Guid Sisli { get; } = Guid.NewGuid();
    public Guid Ankara { get; } = Guid.NewGuid();

    public VisibilityWorld()
    {
        var from = DateTimeOffset.UtcNow.AddYears(-1);
        Models.Items.Add(new TerritoryModel { Id = ModelId, TenantId = Tenant, ModelCode = "TR", Status = "active", EffectiveFrom = from });
        Nodes.Items.Add(Node(Istanbul, null, "IST", "İstanbul", "zone", from));
        Nodes.Items.Add(Node(Sisli, Istanbul, "IST-SISLI", "Şişli", "area", from));
        Nodes.Items.Add(Node(Ankara, null, "ANK", "Ankara", "zone", from));
    }

    private TerritoryNode Node(Guid id, Guid? parent, string code, string name, string level, DateTimeOffset from) => new()
    {
        Id = id, TenantId = Tenant, ModelId = ModelId, ParentTerritoryId = parent, TerritoryCode = code, Name = name,
        TerritoryLevel = level, Status = "active", EffectiveFrom = from
    };

    // ─────────────────────────────────────────── data ───────────────────────────────────────────

    public AccountEntity Account(string name, Guid? node = null, string? country = "TR", Guid? parent = null,
        Guid? tenant = null, bool deleted = false, string type = "clinic")
    {
        var a = new AccountEntity
        {
            Id = Guid.NewGuid(), TenantId = tenant ?? Tenant, AccountName = name, AccountCode = "ACC-" + name.Replace(' ', '-'),
            AccountType = type, Status = "active", CountryRef = country, ParentAccountId = parent, IsDeleted = deleted,
            DeletedAt = deleted ? DateTimeOffset.UtcNow : null, Version = 1
        };
        Accounts.Items.Add(a);
        if (node is { } n)
        {
            AccountAssignments.Items.Add(new AccountTerritoryAssignment
            {
                Id = Guid.NewGuid(), TenantId = a.TenantId, AccountId = a.Id, TerritoryModelId = ModelId, TerritoryNodeId = n,
                TerritoryNodeCode = Nodes.Items.First(x => x.Id == n).TerritoryCode,
                TerritoryNodeName = Nodes.Items.First(x => x.Id == n).Name, AssignmentStatus = "active",
                EffectiveFrom = DateTimeOffset.UtcNow.AddYears(-1)
            });
        }

        return a;
    }

    public Contact Contact(string name, Guid? tenant = null)
    {
        var c = new Contact { Id = Guid.NewGuid(), TenantId = tenant ?? Tenant, DisplayName = name, Status = "active" };
        Contacts.Items.Add(c);
        return c;
    }

    public AccountContactLink Link(AccountEntity account, Contact contact, string status = "active", DateTimeOffset? validTo = null)
    {
        var l = new AccountContactLink
        {
            Id = Guid.NewGuid(), TenantId = account.TenantId, AccountId = account.Id, ContactId = contact.Id, RoleCode = "doctor",
            Status = status, ValidTo = validTo
        };
        Links.Items.Add(l);
        return l;
    }

    public DomainRel Relate(AccountEntity source, AccountEntity target, string type = "associated-with")
    {
        var r = new DomainRel
        {
            Id = Guid.NewGuid(), TenantId = source.TenantId, SourceAccountId = source.Id, TargetAccountId = target.Id,
            RelationshipType = type, Status = "active"
        };
        Relationships.Items.Add(r);
        return r;
    }

    public TerritoryResourceAssignment AssignRep(Guid node, string scope = TerritoryCoverageScopes.ExactTerritory, string resource = Rep,
        DateTimeOffset? validFrom = null, DateTimeOffset? validTo = null)
    {
        var a = new TerritoryResourceAssignment
        {
            Id = Guid.NewGuid(), TenantId = Tenant, ModelId = ModelId, TerritoryId = node,
            Resource = new TerritoryResourceRef { ResourceId = resource, ResourceType = "user" },
            CoverageScope = scope, Status = "active",
            ValidFrom = validFrom ?? DateTimeOffset.UtcNow.AddMonths(-1),
            ValidTo = validTo ?? DateTimeOffset.UtcNow.AddMonths(6)
        };
        ResourceAssignments.Items.Add(a);
        return a;
    }

    // ─────────────────────────────────────────── callers ───────────────────────────────────────────

    /// <summary>The REAL resolver for a caller (<paramref name="me"/> null = no identity).</summary>
    public AccountVisibility Visibility(string? me = Rep, params string[] permissions)
        => new(new TestCallerScope(me, permissions), new TeamScopeResolver(ResourceAssignments, Models, Nodes), Nodes,
            AccountAssignments, Models, Links, Accounts, Companies);

    /// <summary>The REAL resolver with another company-country port (e.g. the real MDM reader over fakes).</summary>
    public AccountVisibility VisibilityWith(ICompanyCountryReader companies, string? me = Rep, params string[] permissions)
        => new(new TestCallerScope(me, permissions), new TeamScopeResolver(ResourceAssignments, Models, Nodes), Nodes,
            AccountAssignments, Models, Links, Accounts, companies);

    public static TenantContext Ctx(Guid? tenant = null) => TenantFactory.Tenant(tenant ?? Tenant);

    // ─────────────────────────────────────────── handlers ───────────────────────────────────────────

    public Task<Response<PagedResult<AccountListItemDto>>> AccountList(IAccountVisibility v, GetAccountListQuery? q = null)
        => new GetAccountListHandler(Ctx(), Accounts, AccountAssignments, Models, Nodes, Links, Contacts, v)
            .Handle(q ?? new GetAccountListQuery(null, 1, 50), default);

    public Task<Response<AccountDetailDto>> AccountDetail(IAccountVisibility v, Guid id)
        => new GetAccountByIdHandler(Ctx(), Accounts, new NoAccountRefs(), new NoAttributes(), v).Handle(new GetAccountByIdQuery(id), default);

    public Task<Response<AccountOverviewDto>> AccountOverview(IAccountVisibility v, Guid id)
        => new GetAccountOverviewHandler(Ctx(), Accounts, new NoAccountRefs(), new NoAttributes(), v).Handle(new GetAccountOverviewQuery(id), default);

    public Task<Response<AccountHierarchyNodeDto>> AccountHierarchy(IAccountVisibility v, Guid id)
        => new GetAccountHierarchyHandler(Ctx(), Accounts, v).Handle(new GetAccountHierarchyQuery(id), default);

    public Task<Response<PagedResult<ContactListItemDto>>> ContactList(IAccountVisibility v, string? search = null)
        => new ListContactsHandler(Ctx(), Contacts, Links, AccountAssignments, Models, v)
            .Handle(new ListContactsQuery(search, 1, 50), default);

    public Task<Response<IReadOnlyList<ContactSearchResultDto>>> ContactSearch(IAccountVisibility v, string? search = null)
        => new SearchContactsHandler(Ctx(), Contacts, v).Handle(new SearchContactsQuery(search, 50), default);

    public Task<Response<ContactDetailDto>> ContactDetail(IAccountVisibility v, Guid id)
        => new GetContactByIdHandler(Ctx(), Contacts, new NoContactRefs(), v).Handle(new GetContactByIdQuery(id), default);

    public Task<Response<ContactOverviewDto>> ContactOverview(IAccountVisibility v, Guid id)
        => new GetContactOverviewHandler(Ctx(), Contacts, new NoContactRefs(), Links, Accounts, new NullContactConsentPreferenceReader(),
            AccountAssignments, Models, NullLogger<GetContactOverviewHandler>.Instance, v).Handle(new GetContactOverviewQuery(id), default);

    public Task<Response<IReadOnlyList<AccountRelatedContactDto>>> ContactsForAccount(IAccountVisibility v, Guid accountId)
        => new ListContactsForAccountHandler(Ctx(), Accounts, Contacts, Links, v).Handle(new ListContactsForAccountQuery(accountId), default);

    public Task<Response<IReadOnlyList<ContactLinkedAccountDto>>> AccountsForContact(IAccountVisibility v, Guid contactId)
        => new ListAccountsForContactHandler(Ctx(), Accounts, Contacts, Links, v).Handle(new ListAccountsForContactQuery(contactId), default);

    public Task<Response<AccountContactLinkDto>> ContactLink(IAccountVisibility v, Guid accountId, Guid linkId)
        => new GetAccountContactLinkByIdHandler(Ctx(), Links, Accounts, v).Handle(new GetAccountContactLinkByIdQuery(accountId, linkId), default);

    public Task<Response<IReadOnlyList<RelatedAccountDto>>> RelationshipsFor(IAccountVisibility v, Guid accountId)
        => new ListRelationshipsForAccountHandler(Ctx(), Accounts, Relationships, new FakeMetadataReader(), v)
            .Handle(new ListRelationshipsForAccountQuery(accountId), default);

    public Task<Response<AccountRelationshipDto>> Relationship(IAccountVisibility v, Guid accountId, Guid relationshipId)
        => new GetAccountRelationshipByIdHandler(Ctx(), Relationships, Accounts, v)
            .Handle(new GetAccountRelationshipByIdQuery(accountId, relationshipId), default);

    public Task<Response<RelatedAccountsBulkDto>> RelatedBulk(IAccountVisibility v, params Guid[] ids)
        => new ListRelatedAccountsBulkQueryHandler(Ctx(), Accounts, Relationships, new FakeMetadataReader(), v)
            .Handle(new ListRelatedAccountsBulkQuery(string.Join(',', ids)), default);
}

/// <summary>The company-country port as a counting double (S-14: the rep path must leave <see cref="Calls"/> at 0). Its
/// default answer is <see cref="CompanyCountries.Unavailable"/>, so an unexpected call shows as a 503.</summary>
public sealed class CountingCompanyReader : ICompanyCountryReader
{
    public CompanyCountries Answer { get; set; } = CompanyCountries.Unavailable;
    public int Calls { get; private set; }
    public List<Guid> Callers { get; } = new();

    public void Resolve(params string[] countries) => Answer = new CompanyCountries(CompanyCountryOutcome.Resolved, countries);

    public Task<CompanyCountries> ReadAsync(Guid callerId, CancellationToken ct)
    {
        Calls++;
        Callers.Add(callerId);
        return Task.FromResult(Answer);
    }
}

/// <summary>The in-memory account store: tenant + soft delete like production; the row filter applied as in Mongo.</summary>
internal sealed class VisibilityAccounts : IAccountRepository
{
    private static readonly Regex Canonical = new(CountryCodes.CanonicalStoredPattern, RegexOptions.CultureInvariant);

    public List<AccountEntity> Items { get; } = new();
    public List<AccountRowFilter?> RowFilters { get; } = new();
    public int UnfilteredListCalls { get; private set; }

    private IEnumerable<AccountEntity> Live(Guid tenantId) => Items.Where(a => a.TenantId == tenantId && !a.IsDeleted);

    public static bool Matches(AccountRowFilter filter, AccountEntity a)
        => filter.Ids.Contains(a.Id)
           || (a.CountryRef is not null && filter.CountryVariants.Contains(a.CountryRef, StringComparer.Ordinal))
           || (filter.IncludeUnrecognized && (a.CountryRef is null || !Canonical.IsMatch(a.CountryRef)));

    public Task<AccountEntity?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct)
        => Task.FromResult(Live(tenantId).FirstOrDefault(a => a.Id == id));

    public Task<IReadOnlyList<AccountEntity>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<AccountEntity>>(Live(tenantId).Where(a => ids.Contains(a.Id)).ToList());

    public Task<AccountEntity?> GetByCodeAsync(Guid tenantId, string accountCode, CancellationToken ct)
        => Task.FromResult(Live(tenantId).FirstOrDefault(a => a.AccountCode == accountCode));

    public Task<bool> ExistsByCodeAsync(Guid tenantId, string accountCode, Guid? excludeId, CancellationToken ct)
        => Task.FromResult(Live(tenantId).Any(a => a.AccountCode == accountCode && a.Id != excludeId));

    public Task<(IReadOnlyList<AccountEntity> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, CancellationToken ct)
        => ListAsync(tenantId, search, page, pageSize, sortBy, sortDir, statuses, accountTypes, accountIdScope, null, ct);

    public Task<(IReadOnlyList<AccountEntity> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excludedAccountIds, CancellationToken ct)
    {
        UnfilteredListCalls++;
        return Task.FromResult(Core(Live(tenantId).ToList(), search, page, pageSize, statuses, accountTypes, accountIdScope, excludedAccountIds));
    }

    public Task<(IReadOnlyList<AccountEntity> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excludedAccountIds, AccountRowFilter rowFilter,
        CancellationToken ct)
    {
        RowFilters.Add(rowFilter);
        var scoped = Live(tenantId).Where(a => Matches(rowFilter, a)).ToList();
        return Task.FromResult(Core(scoped, search, page, pageSize, statuses, accountTypes, accountIdScope, excludedAccountIds));
    }

    private static (IReadOnlyList<AccountEntity>, long, long) Core(List<AccountEntity> baseRows, string? search, int page, int pageSize,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excluded)
    {
        var q = baseRows.Where(a => (accountIdScope is null || accountIdScope.Contains(a.Id))
                                    && (excluded is null || !excluded.Contains(a.Id))
                                    && (search is null || a.AccountName.Contains(search, StringComparison.OrdinalIgnoreCase))
                                    && (statuses is null || statuses.Contains(a.Status))
                                    && (accountTypes is null || accountTypes.Contains(a.AccountType)))
            .OrderBy(a => a.AccountName, StringComparer.Ordinal).ThenBy(a => a.Id)
            .ToList();
        return (q.Skip((page - 1) * pageSize).Take(pageSize).ToList(), q.Count, baseRows.Count);
    }

    public Task<IReadOnlyList<Guid>> ListIdsByCountryVariantsAsync(
        Guid tenantId, IReadOnlyCollection<string> countryVariants, bool includeUnrecognized, CancellationToken ct)
    {
        var filter = new AccountRowFilter(Array.Empty<Guid>(), countryVariants, includeUnrecognized);
        return Task.FromResult<IReadOnlyList<Guid>>(Live(tenantId).Where(a => Matches(filter, a)).Select(a => a.Id).ToList());
    }

    /// <summary>The service-to-service lookup search (never row-scoped).</summary>
    public Task<(IReadOnlyList<AccountEntity> Items, long Total)> SearchLookupAsync(
        Guid tenantId, string search, string? status, int page, int pageSize, CancellationToken ct)
    {
        var q = Live(tenantId).Where(a => a.AccountName.Contains(search, StringComparison.OrdinalIgnoreCase)
                                          && (status is null || a.Status == status))
            .OrderBy(a => a.AccountName, StringComparer.Ordinal).ThenBy(a => a.Id).ToList();
        return Task.FromResult<(IReadOnlyList<AccountEntity>, long)>((q.Skip((page - 1) * pageSize).Take(pageSize).ToList(), q.Count));
    }

    public Task<IReadOnlyList<AccountEntity>> GetChildrenAsync(Guid tenantId, Guid parentId, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<AccountEntity>>(Live(tenantId).Where(a => a.ParentAccountId == parentId).ToList());

    public Task<bool> WouldCreateCycleAsync(Guid tenantId, Guid accountId, Guid candidateParentId, CancellationToken ct)
        => Task.FromResult(false);

    public Task InsertAsync(AccountEntity account, CancellationToken ct) { Writes++; Items.Add(account); return Task.CompletedTask; }

    /// <summary>Every write the handlers made (update, conditional replace, insert) — a refused write leaves it unchanged.</summary>
    public int Writes { get; private set; }

    public Task UpdateAsync(AccountEntity account, CancellationToken ct) { Writes++; return Task.CompletedTask; }

    public Task<bool> ReplaceIfVersionAsync(AccountEntity account, int expectedVersion, CancellationToken ct)
    {
        // like production: the store advances the version on the conditional write
        if (account.Version != expectedVersion) return Task.FromResult(false);
        Writes++;
        account.Version = expectedVersion + 1;
        return Task.FromResult(true);
    }
}

/// <summary>The in-memory contact store; the scoped overload records the id set it was given (null ⇒ tenant-wide).</summary>
internal sealed class VisibilityContacts : IContactRepository
{
    public List<Contact> Items { get; } = new();
    public List<IReadOnlyCollection<Guid>?> Scopes { get; } = new();

    private IEnumerable<Contact> Live(Guid tenantId) => Items.Where(c => c.TenantId == tenantId && !c.IsDeleted);

    public Task<Contact?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct)
        => Task.FromResult(Live(tenantId).FirstOrDefault(c => c.Id == id));

    public Task<IReadOnlyList<Contact>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Contact>>(Live(tenantId).Where(c => ids.Contains(c.Id)).ToList());

    public Task<IReadOnlyCollection<Guid>> ListDeletedIdsAsync(Guid tenantId, CancellationToken ct)
        => Task.FromResult<IReadOnlyCollection<Guid>>(Items.Where(c => c.TenantId == tenantId && c.IsDeleted).Select(c => c.Id).ToList());

    public Task<(IReadOnlyList<Contact> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? contactTypes, CancellationToken ct)
    {
        Scopes.Add(null);
        return Task.FromResult(Core(Live(tenantId).ToList(), search, page, pageSize));
    }

    public Task<(IReadOnlyList<Contact> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? contactTypes, IReadOnlyCollection<Guid>? contactIdScope,
        CancellationToken ct)
    {
        Scopes.Add(contactIdScope);
        if (contactIdScope is null || contactIdScope.Count == 0)
        {
            return Task.FromResult<(IReadOnlyList<Contact>, long, long)>((Array.Empty<Contact>(), 0, 0));
        }

        return Task.FromResult(Core(Live(tenantId).Where(c => contactIdScope.Contains(c.Id)).ToList(), search, page, pageSize));
    }

    private static (IReadOnlyList<Contact>, long, long) Core(List<Contact> rows, string? search, int page, int pageSize)
    {
        var q = rows.Where(c => search is null || c.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.DisplayName, StringComparer.Ordinal).ThenBy(c => c.Id).ToList();
        return (q.Skip((page - 1) * pageSize).Take(pageSize).ToList(), q.Count, rows.Count);
    }

    public Task<IReadOnlyList<Contact>> ListAllAsync(Guid tenantId, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Contact>>(Live(tenantId).ToList());

    public int Writes { get; private set; }

    public Task InsertAsync(Contact contact, CancellationToken ct) { Writes++; Items.Add(contact); return Task.CompletedTask; }

    public Task UpdateAsync(Contact contact, CancellationToken ct) { Writes++; return Task.CompletedTask; }
}

internal sealed class VisibilityRelationships : IAccountRelationshipRepository
{
    public List<DomainRel> Items { get; } = new();

    private IEnumerable<DomainRel> Live(Guid t) => Items.Where(r => r.TenantId == t && !r.IsDeleted);

    public Task<DomainRel?> GetByIdAsync(Guid t, Guid id, CancellationToken ct) => Task.FromResult(Live(t).FirstOrDefault(r => r.Id == id));

    public Task<IReadOnlyList<DomainRel>> ListAllAsync(Guid t, CancellationToken ct) => Task.FromResult<IReadOnlyList<DomainRel>>(Live(t).ToList());

    public Task<bool> ExistsActivePairAsync(Guid t, Guid s, Guid tg, string type, bool includeReverse, Guid? ex, CancellationToken ct)
        => Task.FromResult(false);

    public Task<IReadOnlyList<DomainRel>> ListByAccountAsync(Guid t, Guid a, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<DomainRel>>(Live(t).Where(r => r.SourceAccountId == a || r.TargetAccountId == a).ToList());

    public int Writes { get; private set; }

    public Task InsertAsync(DomainRel r, CancellationToken ct) { Writes++; Items.Add(r); return Task.CompletedTask; }

    public Task UpdateAsync(DomainRel r, CancellationToken ct) { Writes++; return Task.CompletedTask; }
}

internal sealed class NoAccountRefs : IAccountExternalReferenceRepository
{
    public Task<bool> ExistsBySourceExternalAsync(Guid tenantId, string sourceSystem, string externalId, Guid? excludeId, CancellationToken ct) => Task.FromResult(false);
    public Task<IReadOnlyList<AccountExternalReference>> ListByAccountAsync(Guid tenantId, Guid accountId, CancellationToken ct) => Task.FromResult<IReadOnlyList<AccountExternalReference>>(Array.Empty<AccountExternalReference>());
    public Task InsertAsync(AccountExternalReference reference, CancellationToken ct) => Task.CompletedTask;
}

internal sealed class NoAttributes : IAccountAttributeValueRepository
{
    public Task<IReadOnlyList<AccountAttributeValue>> ListByAccountAsync(Guid tenantId, Guid accountId, CancellationToken ct) => Task.FromResult<IReadOnlyList<AccountAttributeValue>>(Array.Empty<AccountAttributeValue>());
    public Task UpsertAsync(AccountAttributeValue attribute, CancellationToken ct) => Task.CompletedTask;
}

internal sealed class NoContactRefs : IContactExternalReferenceRepository
{
    public Task<bool> ExistsBySourceExternalAsync(Guid tenantId, string sourceSystem, string externalId, Guid? excludeId, CancellationToken ct) => Task.FromResult(false);
    public Task<ContactExternalReference?> GetBySourceExternalAsync(Guid tenantId, string sourceSystem, string externalId, CancellationToken ct) => Task.FromResult<ContactExternalReference?>(null);
    public Task<IReadOnlyList<ContactExternalReference>> ListByContactAsync(Guid tenantId, Guid contactId, CancellationToken ct) => Task.FromResult<IReadOnlyList<ContactExternalReference>>(Array.Empty<ContactExternalReference>());
    public Task<IReadOnlyList<ContactExternalReference>> ListAllAsync(Guid tenantId, CancellationToken ct) => Task.FromResult<IReadOnlyList<ContactExternalReference>>(Array.Empty<ContactExternalReference>());
    public Task InsertAsync(ContactExternalReference reference, CancellationToken ct) => Task.CompletedTask;
}
