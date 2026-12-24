using Diten.CrmService.Application.Features.Account.Visibility;
using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 — the contact rule on the PRODUCTION contact handlers with the REAL resolver: a contact is visible when
/// one of its ACTIVE links is to an account of the caller's contact account set (S-4, S-8, S-35 territory half / OD-3).
/// </summary>
public sealed class ContactVisibilityTests
{
    [Fact] // S-4 · AC-3
    public async Task Only_actively_linked_contacts_are_visible()
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var other = w.Account("C Ankara", w.Ankara);
        var active = w.Contact("Dr Active");
        var ended = w.Contact("Dr Ended");
        var inactive = w.Contact("Dr Inactive");
        var elsewhere = w.Contact("Dr Elsewhere");
        w.Link(mine, active);
        w.Link(mine, ended, status: "ended");
        w.Link(mine, inactive, status: "Inactive");
        w.Link(other, elsewhere);
        w.AssignRep(w.Sisli);
        var v = w.Visibility();

        var list = (await w.ContactList(v)).Data!;
        Assert.Equal(new[] { active.Id }, list.Items.Select(i => i.Id));
        Assert.Equal(1, list.Total);
        Assert.Equal(1, list.UnfilteredTotal); // scoped, never the tenant's 4
        Assert.Equal(CompanyScopes.None, list.Visibility!.CompanyScope);
        Assert.Equal(VisibilityTerritoryStatuses.Assigned, list.Visibility.TerritoryStatus);

        Assert.Equal(200, (await w.ContactDetail(v, active.Id)).StatusCode);
        var missing = await w.ContactDetail(v, Guid.NewGuid());
        foreach (var hidden in new[] { ended, inactive, elsewhere })
        {
            var detail = await w.ContactDetail(v, hidden.Id);
            Assert.Equal(404, detail.StatusCode);
            Assert.Equal(missing.Errors, detail.Errors);
            Assert.Equal(404, (await w.ContactOverview(v, hidden.Id)).StatusCode);
        }

        Assert.Equal(new[] { active.Id }, (await w.ContactSearch(v, "Dr")).Data!.Select(r => r.Id));
    }

    [Fact] // S-8 · AC-3
    public async Task Contact_overview_uses_visible_accounts_only()
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var other = w.Account("C Ankara", w.Ankara);
        var both = w.Contact("Dr Both");
        w.Link(mine, both);
        w.Link(other, both);
        w.AssignRep(w.Sisli);
        var v = w.Visibility();

        var overview = (await w.ContactOverview(v, both.Id)).Data!;

        Assert.Equal(new[] { mine.Id }, overview.LinkedAccounts.Select(a => a.AccountId));
        Assert.Equal(new[] { mine.Id }, overview.TerritoryCoverage.Select(c => c.AccountId).Distinct());

        // the list's territory column is built from the visible accounts only, too.
        var row = Assert.Single((await w.ContactList(v)).Data!.Items);
        Assert.Equal(new[] { "Şişli" }, row.TerritoryNodeNames);
    }

    [Fact] // S-35 (territory half) · OD-3
    public async Task Orphan_contact_hidden_outside_tenant_wide()
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var linked = w.Contact("Dr Linked");
        var orphan = w.Contact("Dr Orphan");
        w.Link(mine, linked);
        w.AssignRep(w.Sisli);
        var v = w.Visibility();

        Assert.DoesNotContain(orphan.Id, (await w.ContactList(v)).Data!.Items.Select(i => i.Id));
        Assert.DoesNotContain(orphan.Id, (await w.ContactSearch(v, "Dr")).Data!.Select(r => r.Id));
        Assert.Equal(404, (await w.ContactDetail(v, orphan.Id)).StatusCode);

        // the contact list of a rep never goes to the unfiltered overload (that one is for tenant-wide only).
        Assert.DoesNotContain(null, w.Contacts.Scopes);
    }

    [Fact] // S-25 · AC-23 — each read-all key widens ONLY its own list.
    public async Task Each_read_all_key_widens_its_own_list()
    {
        var w = new VisibilityWorld();
        var baku = w.Account("Baku", country: "AZ");
        var drBaku = w.Contact("Dr Baku");
        w.Link(baku, drBaku);
        w.Companies.Resolve("AZ");

        var accountKey = w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.AccountReadAll);
        Assert.Equal(new[] { baku.Id }, (await w.AccountList(accountKey)).Data!.Items.Select(i => i.Id));
        Assert.Empty((await w.ContactList(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.AccountReadAll))).Data!.Items);
        Assert.Equal(404, (await w.ContactDetail(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.AccountReadAll), drBaku.Id)).StatusCode);

        var contactKey = w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll);
        Assert.Equal(new[] { drBaku.Id }, (await w.ContactList(contactKey)).Data!.Items.Select(i => i.Id));
        Assert.Empty((await w.AccountList(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll))).Data!.Items);
        Assert.Equal(404, (await w.AccountDetail(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll), baku.Id)).StatusCode);
    }

    [Fact] // S-34 · AC-23 (OD-2 contact branch)
    public async Task Contact_of_unrecognized_country_account_is_visible_to_contact_read_all()
    {
        var w = new VisibilityWorld();
        var unrecognized = w.Account("Somewhere", country: "Azerbaijan");
        var uz = w.Account("Tashkent", country: "UZ");
        var drSomewhere = w.Contact("Dr Somewhere");
        var drTashkent = w.Contact("Dr Tashkent");
        w.Link(unrecognized, drSomewhere);
        w.Link(uz, drTashkent);
        w.Companies.Resolve("AZ");
        var v = w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll);

        Assert.Equal(new[] { drSomewhere.Id }, (await w.ContactList(v)).Data!.Items.Select(i => i.Id));
        Assert.Equal(200, (await w.ContactDetail(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll), drSomewhere.Id)).StatusCode);
        Assert.Equal(404, (await w.ContactDetail(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll), drTashkent.Id)).StatusCode);
    }

    [Fact] // S-35 · AC-21 (tur 1 F-2) — tenant-wide contact read: no row filter, orphans included.
    public async Task Tenant_wide_contact_list_includes_orphans()
    {
        var w = new VisibilityWorld();
        var a = w.Account("Anywhere", country: "UZ");
        var linked = w.Contact("Dr Linked");
        var orphan = w.Contact("Dr Orphan");
        w.Link(a, linked);
        w.Companies.Answer = CompanyCountries.NoCompany;

        var list = (await w.ContactList(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll))).Data!;

        Assert.Equal(new[] { linked.Id, orphan.Id }.OrderBy(x => x), list.Items.Select(i => i.Id).OrderBy(x => x));
        Assert.Equal(2, list.UnfilteredTotal);
        Assert.Equal(CompanyScopes.TenantWide, list.Visibility!.CompanyScope);
        Assert.Null(w.Contacts.Scopes.Single()); // the unfiltered overload: no $in of active-linked ids
        Assert.Equal(200, (await w.ContactDetail(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll), orphan.Id)).StatusCode);
    }

    [Fact] // S-35 (tur 2 F-2) — the search path: orphans for tenant-wide only, never for resolved or a rep.
    public async Task Tenant_wide_contact_search_includes_orphans()
    {
        var w = new VisibilityWorld();
        var baku = w.Account("Baku", w.Sisli, country: "AZ");
        var linked = w.Contact("Dr Linked");
        var orphan = w.Contact("Dr Orphan");
        w.Link(baku, linked);
        w.AssignRep(w.Sisli);

        w.Companies.Answer = CompanyCountries.NoCompany;
        Assert.Contains(orphan.Id, (await w.ContactSearch(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll), "Dr")).Data!.Select(r => r.Id));

        w.Companies.Resolve("AZ");
        var resolved = (await w.ContactSearch(w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.ContactReadAll), "Dr")).Data!.Select(r => r.Id).ToList();
        Assert.Contains(linked.Id, resolved);
        Assert.DoesNotContain(orphan.Id, resolved);

        Assert.DoesNotContain(orphan.Id, (await w.ContactSearch(w.Visibility(), "Dr")).Data!.Select(r => r.Id));
    }

    public static TheoryData<string, string, string, string> PerListRows => new()
    {
        // key, company answer, account list scope, contact list scope
        { AccountVisibilityPermissions.AccountReadAll, "resolved", CompanyScopes.Resolved, CompanyScopes.None },
        { AccountVisibilityPermissions.AccountReadAll, "no-company", CompanyScopes.TenantWide, CompanyScopes.None },
        { AccountVisibilityPermissions.ContactReadAll, "resolved", CompanyScopes.None, CompanyScopes.Resolved },
    };

    [Theory] // S-40 · AC-23 — the company scope is per list.
    [MemberData(nameof(PerListRows))]
    public async Task Company_scope_is_per_list(string key, string answer, string accountScope, string contactScope)
    {
        var w = new VisibilityWorld();
        w.Account("Baku", country: "AZ");
        if (answer == "resolved") w.Companies.Resolve("AZ"); else w.Companies.Answer = CompanyCountries.NoCompany;

        var accounts = (await w.AccountList(w.Visibility(VisibilityWorld.Rep, key))).Data!.Visibility!;
        var contacts = (await w.ContactList(w.Visibility(VisibilityWorld.Rep, key))).Data!.Visibility!;

        Assert.Equal(accountScope, accounts.CompanyScope);
        Assert.Equal(contactScope, contacts.CompanyScope);
        Assert.Equal(accountScope == CompanyScopes.Resolved ? new[] { "AZ" } : Array.Empty<string>(), accounts.Countries);
        Assert.Equal(contactScope == CompanyScopes.Resolved ? new[] { "AZ" } : Array.Empty<string>(), contacts.Countries);
    }

    [Fact] // S-10 contact half · AC-5, AC-6
    public async Task Unassigned_or_anonymous_caller_sees_no_contact()
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var linked = w.Contact("Dr Linked");
        w.Link(mine, linked);
        w.AssignRep(w.Sisli);

        foreach (var v in new[] { w.Visibility(me: null), w.Visibility(me: "nobody") })
        {
            var list = (await w.ContactList(v)).Data!;
            Assert.Empty(list.Items);
            Assert.Equal(0, list.UnfilteredTotal);
            Assert.Equal(VisibilityTerritoryStatuses.Unassigned, list.Visibility!.TerritoryStatus);
            Assert.Equal(404, (await w.ContactDetail(v, linked.Id)).StatusCode);
            Assert.Empty((await w.ContactSearch(v, "Dr")).Data!);
        }
    }
}
