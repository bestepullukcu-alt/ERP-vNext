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
