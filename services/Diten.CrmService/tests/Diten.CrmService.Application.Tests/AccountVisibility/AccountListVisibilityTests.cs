using Diten.CrmService.Application.Features.Account.Queries;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Application.Tests.VisitScope;
using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 — the account list and detail on the PRODUCTION handlers with the REAL resolver (S-1, S-2, S-3, S-10,
/// S-17). The in-memory store applies the row filter it is given exactly like the Mongo repository; a handler that drops the
/// filter (or calls the old, unfiltered overload) lists the whole tenant here.
/// </summary>
public sealed class AccountListVisibilityTests
{
    [Fact] // S-1 · AC-1
    public async Task Rep_sees_only_covered_accounts()
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        w.Account("B İstanbul", w.Istanbul);
        w.Account("C Ankara", w.Ankara);
        w.Account("D Unassigned");
        w.Account("E Other tenant", tenant: VisibilityWorld.OtherTenant);
        w.AssignRep(w.Sisli);

        var page = (await w.AccountList(w.Visibility())).Data!;

        Assert.Equal(new[] { mine.Id }, page.Items.Select(i => i.Id));
        Assert.Equal(1, page.Total);
        Assert.Equal(1, page.UnfilteredTotal); // the scoped count, never the tenant's 4
        Assert.Equal(VisibilityTerritoryStatuses.Assigned, page.Visibility!.TerritoryStatus);
        Assert.Equal(CompanyScopes.None, page.Visibility.CompanyScope);
        Assert.Empty(page.Visibility.Countries);
        Assert.Equal(0, w.Accounts.UnfilteredListCalls);
    }

    [Fact] // S-2 · AC-1, AC-11
    public async Task Chips_intersect_the_scope()
    {
        var w = new VisibilityWorld();
        var sisli = w.Account("A Şişli", w.Sisli);
        var istanbul = w.Account("B İstanbul", w.Istanbul);
        w.Account("C Ankara", w.Ankara);
        w.AssignRep(w.Istanbul, TerritoryCoverageScopes.TerritorySubtree);
        var v = w.Visibility();

        // the Ankara chip covers an account, but outside the scope ⇒ nothing (never OR-ed).
        var ankara = (await w.AccountList(v, new GetAccountListQuery(null, 1, 50, TerritoryNodeId: w.Ankara.ToString()))).Data!;
        Assert.Empty(ankara.Items);
        Assert.Equal(0, ankara.Total);
        Assert.Equal(2, ankara.UnfilteredTotal);

        var sisliChip = (await w.AccountList(v, new GetAccountListQuery(null, 1, 50, TerritoryNodeId: w.Sisli.ToString()))).Data!;
        Assert.Equal(new[] { sisli.Id }, sisliChip.Items.Select(i => i.Id));

        var search = (await w.AccountList(v, new GetAccountListQuery("Ankara", 1, 50))).Data!;
        Assert.Empty(search.Items);

        var all = (await w.AccountList(v)).Data!;
        Assert.Equal(new[] { sisli.Id, istanbul.Id }.OrderBy(x => x), all.Items.Select(i => i.Id).OrderBy(x => x));
    }

    [Fact] // S-3 · AC-2
    public async Task Out_of_scope_detail_is_404()
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var other = w.Account("C Ankara", w.Ankara);
        w.AssignRep(w.Sisli);
        var v = w.Visibility();

        Assert.Equal(200, (await w.AccountDetail(v, mine.Id)).StatusCode);

        var outOfScope = await w.AccountDetail(v, other.Id);
        var missing = await w.AccountDetail(v, Guid.NewGuid());
        Assert.Equal(404, outOfScope.StatusCode);
        Assert.Equal(missing.StatusCode, outOfScope.StatusCode);
        Assert.Equal(missing.Errors, outOfScope.Errors);

        Assert.Equal(404, (await w.AccountOverview(v, other.Id)).StatusCode);
        Assert.Equal((await w.AccountOverview(v, Guid.NewGuid())).Errors, (await w.AccountOverview(v, other.Id)).Errors);
        Assert.Equal(404, (await w.AccountHierarchy(v, other.Id)).StatusCode);
        Assert.Equal((await w.AccountHierarchy(v, Guid.NewGuid())).Errors, (await w.AccountHierarchy(v, other.Id)).Errors);
    }

    [Fact] // S-10 · AC-5
    public async Task Unassigned_rep_sees_nothing()
    {
        var w = new VisibilityWorld();
        var a = w.Account("A Şişli", w.Sisli);
        w.Account("D Unassigned");
        w.AssignRep(w.Sisli, resource: "someone-else");

        var page = (await w.AccountList(w.Visibility())).Data!;

        Assert.Empty(page.Items);
        Assert.Equal(0, page.Total);
        Assert.Equal(0, page.UnfilteredTotal);
        Assert.Equal(VisibilityTerritoryStatuses.Unassigned, page.Visibility!.TerritoryStatus);
        Assert.Equal(404, (await w.AccountDetail(w.Visibility(), a.Id)).StatusCode);
        Assert.Equal(0, w.Accounts.UnfilteredListCalls);
    }

    [Fact] // S-10 · AC-6
    public async Task Caller_without_identity_sees_nothing()
    {
        var w = new VisibilityWorld();
        var a = w.Account("A Şişli", w.Sisli);
        w.AssignRep(w.Sisli);

        var page = (await w.AccountList(w.Visibility(me: null))).Data!;

        Assert.Empty(page.Items);
        Assert.Equal(0, page.UnfilteredTotal);
        Assert.Equal(VisibilityTerritoryStatuses.Unassigned, page.Visibility!.TerritoryStatus);
        Assert.Equal(404, (await w.AccountDetail(w.Visibility(me: null), a.Id)).StatusCode);
    }

    [Fact] // S-14 · AC-5, AC-22 — no read-all key ⇒ Platform / MDM are never asked; a holder asks once per request.
    public async Task Rep_path_never_calls_platform_or_mdm()
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var seen = w.Contact("Dr Seen");
        w.Link(mine, seen);
        w.AssignRep(w.Sisli);

        var rep = w.Visibility();
        await w.AccountList(rep);
        await w.AccountDetail(rep, mine.Id);
        await w.ContactList(rep);
        await w.ContactDetail(rep, seen.Id);
        await w.ContactsForAccount(rep, mine.Id);
        Assert.Equal(0, w.Companies.Calls);

        w.Companies.Resolve("TR");
        var holder = w.Visibility(VisibilityWorld.Rep, AccountVisibilityPermissions.AccountReadAll, AccountVisibilityPermissions.ContactReadAll);
        await holder.ScopeAsync(VisibilityWorld.Tenant, default);
        await holder.ScopeAsync(VisibilityWorld.Tenant, default);
        Assert.Equal(1, w.Companies.Calls); // both keys, one request ⇒ one read
        Assert.Equal(new[] { Guid.Parse(VisibilityWorld.Rep) }, w.Companies.Callers);
    }

    [Fact] // S-17 · AC-14 — my-accounts keeps K-5 (an unassigned rep gets the tenant), the list does not.
    public async Task My_accounts_K5_unchanged()
    {
        var w = new VisibilityWorld();
        w.Account("A Şişli", w.Sisli);
        w.Account("D Unassigned");

        var my = (await new GetMyAccountsQueryHandler(VisibilityWorld.Ctx(), new TestCallerScope(VisibilityWorld.Rep),
                w.ResourceAssignments, w.Nodes, w.Models, w.AccountAssignments, w.Accounts, w.Links, w.Contacts)
            .Handle(new GetMyAccountsQuery(), default)).Data!;

        Assert.Equal(VisibilityTerritoryStatuses.Unassigned, my.TerritoryStatus);
        Assert.Equal(2, my.TotalCount);
        Assert.Empty((await w.AccountList(w.Visibility())).Data!.Items);
    }
}
