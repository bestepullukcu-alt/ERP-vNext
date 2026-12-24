using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 §4.1 — the rule table on the REAL <see cref="AccountVisibility"/> (in-memory stores only): the territory
/// part (exact ⇒ the node, subtree ⇒ node + active descendants, the assignment window) and the per-list company scope of
/// the scope record (S-11, S-40).
/// </summary>
public sealed class AccountVisibilityResolverTests
{
    [Fact] // S-11 · AC-7, AC-8
    public async Task Subtree_exact_and_window_rules()
    {
        var w = new VisibilityWorld();
        var sisli = w.Account("Şişli Klinik", w.Sisli);
        var istanbul = w.Account("İstanbul Hastane", w.Istanbul);
        var ankara = w.Account("Ankara Klinik", w.Ankara);

        // exact on İstanbul ⇒ only the node's own accounts, never the child's.
        w.AssignRep(w.Istanbul, TerritoryCoverageScopes.ExactTerritory);
        Assert.Equal(new[] { istanbul.Id }, await Territory(w));

        // subtree on İstanbul ⇒ the node + its active descendant (Şişli); Ankara never.
        w.ResourceAssignments.Items.Clear();
        w.AssignRep(w.Istanbul, TerritoryCoverageScopes.TerritorySubtree);
        Assert.Equal(new[] { istanbul.Id, sisli.Id }.OrderBy(x => x), await Territory(w));

        // an expired assignment and a future one count for nothing.
        w.ResourceAssignments.Items.Clear();
        w.AssignRep(w.Istanbul, TerritoryCoverageScopes.TerritorySubtree, validFrom: DateTimeOffset.UtcNow.AddYears(-2), validTo: DateTimeOffset.UtcNow.AddDays(-1));
        w.AssignRep(w.Ankara, TerritoryCoverageScopes.ExactTerritory, validFrom: DateTimeOffset.UtcNow.AddDays(3));
        var expired = (await w.Visibility().ScopeAsync(VisibilityWorld.Tenant, default)).Scope!;
        Assert.Empty(expired.TerritoryAccountIds);
        Assert.Equal(VisibilityTerritoryStatuses.Unassigned, expired.TerritoryStatus);
        Assert.False(expired.SeesAccount(ankara));
    }

    [Fact] // S-40 · AC-23
    public void Scope_record_carries_account_and_contact_company_scope()
    {
        var none = new HashSet<Guid>();
        var accountOnly = new AccountRowScope(none, new[] { "AZ" }, Array.Empty<string>(), VisibilityTerritoryStatuses.Assigned,
            CompanyScopes.Resolved, CompanyScopes.None);

        Assert.Equal(CompanyScopes.Resolved, accountOnly.AccountListVisibility.CompanyScope);
        Assert.Equal(new[] { "AZ" }, accountOnly.AccountListVisibility.Countries);
        Assert.Equal(CompanyScopes.None, accountOnly.ContactListVisibility.CompanyScope);
        Assert.Empty(accountOnly.ContactListVisibility.Countries);
        Assert.True(accountOnly.AccountRowFilter!.IncludeUnrecognized);
        Assert.Equal(new[] { "AZ", "az" }, accountOnly.AccountRowFilter.CountryVariants);
        Assert.False(accountOnly.ContactResolved);

        var contactTenantWide = new AccountRowScope(none, Array.Empty<string>(), Array.Empty<string>(),
            VisibilityTerritoryStatuses.Unassigned, CompanyScopes.None, CompanyScopes.TenantWide);
        Assert.Equal(CompanyScopes.None, contactTenantWide.AccountListVisibility.CompanyScope);
        Assert.Equal(CompanyScopes.TenantWide, contactTenantWide.ContactListVisibility.CompanyScope);
        Assert.True(contactTenantWide.IsEmptyForAccounts);
        Assert.False(contactTenantWide.IsEmptyForContacts);
        Assert.NotNull(contactTenantWide.AccountRowFilter); // the account list is NOT tenant-wide for a contact-only key
        Assert.False(contactTenantWide.AccountRowFilter!.HasAnyBranch);
    }

    private static async Task<IEnumerable<Guid>> Territory(VisibilityWorld w)
        => (await w.Visibility().ScopeAsync(VisibilityWorld.Tenant, default)).Scope!.TerritoryAccountIds.OrderBy(x => x).ToList();
}
