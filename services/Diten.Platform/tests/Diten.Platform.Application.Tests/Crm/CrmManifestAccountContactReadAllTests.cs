using Diten.Platform.Application.Features.Crm.SelfRegistration;
using Xunit;

namespace Diten.Platform.Application.Tests.Crm;

// MOD-0149-FU02 (§3.5, AC-15, S-18) — the two explicit-grant-only company-country reads have a manifest home on the page
// whose list they widen (a Toolbar AUTHORITY, the crm.visit-plan.read-all precedent), so an authorized person can grant
// them to a tenant role. Measured on the PRODUCTION CrmManifestProvider.
public sealed class CrmManifestAccountContactReadAllTests
{
    private static readonly Diten.BuildingBlocks.ModuleRegistration.Abstractions.ModuleManifestDocument Manifest =
        new CrmManifestProvider().GetManifest();

    [Theory]
    [InlineData("ACCOUNTS", "crm.account.read-all", "Read All Accounts (Company Countries)", 30)]
    [InlineData("CONTACTS", "crm.contact.read-all", "Read All Contacts (Company Countries)", 50)]
    public void The_read_all_key_is_a_toolbar_action_of_its_list_page(string pageCode, string key, string name, int sortOrder)
    {
        var page = Assert.Single(Manifest.Pages, p => p.PageCode == pageCode);
        var action = Assert.Single(page.Actions, a => a.ActionCode == "READ_ALL");

        Assert.Equal(key, action.PermissionKey);
        Assert.Equal(name, action.DisplayName);
        Assert.Equal("Toolbar", action.ActionType);
        Assert.Equal(sortOrder, action.SortOrder);
        Assert.True(action.IsToolbarAction);
        Assert.False(action.IsRowAction);
        Assert.False(action.IsDangerous);
    }

    [Theory]
    [InlineData("crm.account.read-all")]
    [InlineData("crm.contact.read-all")]
    public void The_key_is_declared_once_and_on_no_page_gate(string key)
    {
        Assert.Single(Manifest.Pages.SelectMany(p => p.Actions), a => a.PermissionKey == key);
        Assert.DoesNotContain(Manifest.Pages, p => p.RequiredPermission == key);
    }

    [Fact]
    public void The_existing_list_actions_and_page_gates_are_unchanged()
    {
        var accounts = Assert.Single(Manifest.Pages, p => p.PageCode == "ACCOUNTS");
        Assert.Equal("crm.account.read", accounts.RequiredPermission);
        Assert.Equal(
            new[] { "crm.account.create", "crm.account.update", "crm.account.read-all" },
            accounts.Actions.OrderBy(a => a.SortOrder).Select(a => a.PermissionKey).ToArray());

        var contacts = Assert.Single(Manifest.Pages, p => p.PageCode == "CONTACTS");
        Assert.Equal("crm.contact.read", contacts.RequiredPermission);
        Assert.Equal(
            new[] { "crm.contact.create", "crm.contact.import", "crm.contact.export", "crm.contact.update", "crm.contact.read-all" },
            contacts.Actions.OrderBy(a => a.SortOrder).Select(a => a.PermissionKey).ToArray());
    }
}
