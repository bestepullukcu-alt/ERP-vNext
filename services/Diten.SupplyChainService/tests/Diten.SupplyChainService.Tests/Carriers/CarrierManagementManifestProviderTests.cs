using System.Reflection;
using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.SupplyChainService.Api.ModuleRegistration;
using Diten.SupplyChainService.Infrastructure.Features.Carriers;
using Xunit;

namespace Diten.SupplyChainService.Tests.Carriers;

// MOD-0184 Carrier Management — manifest completeness (pack §33.3, M-01…M-08; DL-3, AC-CR02). Each M row is its own fact.
// The provider uses its own private strings, not the CarrierPermissions constants, so only M-02 / M-03 catch a drift between
// the two lists: both directions are measured against the reflected public const string fields. M-04 compares a fixed route
// set and does not read SupplyChainCarriersController (pack F-3; §31 open gap 1 stays open).
public sealed class CarrierManagementManifestProviderTests
{
    private static readonly ModuleManifestDocument Manifest = new CarrierManagementManifestProvider().GetManifest();

    private static readonly HashSet<string> EnforcedPermissions = typeof(CarrierPermissions)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
        .Select(f => (string)f.GetRawConstantValue()!)
        .ToHashSet(StringComparer.Ordinal);

    // Reasoned API-only allow-list (pack §31 M-03): none expected — every constant is modeled as a page or an action.
    private static readonly IReadOnlyDictionary<string, string> ApiOnlyAllowList = new Dictionary<string, string>(StringComparer.Ordinal);

    // The frontend view-route set (pack §33.1 measurement 8): the list page only; the api/* adapters are JSON, not views.
    private static readonly HashSet<string> FrontendViewRoutes = new(StringComparer.Ordinal) { "/SupplyChain/Carriers" };

    private static readonly (string Code, string Name, string Key, string Placement, bool Dangerous)[] ExpectedActions =
    [
        ("CREATE", "Create", "supplychain.carriers.create", "Toolbar", false),
        ("CHANGE_STATUS", "Change Status", "supplychain.carriers.status.change", "RowAction", false)
    ];

    private static IEnumerable<string> ApiPermissionKeys =>
        (Manifest.ApiPermissions ?? Array.Empty<ModuleManifestPermission>()).Select(p => p.PermissionKey);

    [Fact] // M-01
    public void M01_Identity_is_exactly_the_pack_values()
    {
        Assert.Equal("carrier-management", Manifest.ModuleCode);
        Assert.Equal("CarrierManagement", Manifest.ModuleName);
        Assert.Equal("Carrier Management", Manifest.DisplayName);
        Assert.Equal("SupplyChainExecution", Manifest.Domain);
        Assert.Equal("DitenSupplyChainService", Manifest.Service);
        Assert.Equal("1.0.0", Manifest.ModuleVersion);
        Assert.True(Manifest.IsTenantAssignable);
        Assert.False(Manifest.IsBaseline);
        Assert.Equal(400, Manifest.SortOrder);
        Assert.Equal("bx-truck", Manifest.Icon);
    }

    [Fact] // M-02
    public void M02_Every_manifest_key_is_a_reflected_constant()
    {
        Assert.Equal(3, EnforcedPermissions.Count);
        foreach (var page in Manifest.Pages)
        {
            Assert.Contains(page.RequiredPermission, EnforcedPermissions);
            Assert.All(page.Actions, action => Assert.Contains(action.PermissionKey, EnforcedPermissions));
        }
        Assert.All(ApiPermissionKeys, key => Assert.Contains(key, EnforcedPermissions));
    }

    [Fact] // M-03
    public void M03_Every_reflected_key_is_declared()
    {
        Assert.Empty(ApiOnlyAllowList);
        Assert.True(Manifest.ApiPermissions is null || Manifest.ApiPermissions.Count == 0, "Carrier declares no API-only permission.");
        var declared = Manifest.Pages.SelectMany(p => p.Actions.Select(a => a.PermissionKey).Append(p.RequiredPermission))
            .Concat(ApiPermissionKeys)
            .ToHashSet(StringComparer.Ordinal);
        Assert.All(EnforcedPermissions, key => Assert.True(declared.Contains(key) || ApiOnlyAllowList.ContainsKey(key),
            $"'{key}' is enforced but never declared, so no role can hold it."));
        // With M-02: the manifest key set equals the constant set.
        Assert.True(declared.SetEquals(EnforcedPermissions), "The manifest key set differs from the CarrierPermissions constant set.");
    }

    [Fact] // M-04
    public void M04_Route_set_equals_the_carrier_view_route()
    {
        Assert.Equal(FrontendViewRoutes.Count, Manifest.Pages.Count);
        var routes = Manifest.Pages.Select(p => p.RoutePath).ToHashSet(StringComparer.Ordinal);
        Assert.True(routes.IsSubsetOf(FrontendViewRoutes), "A manifest route is not a Carrier view route.");
        Assert.True(FrontendViewRoutes.IsSubsetOf(routes), "A Carrier view route is not in the manifest.");
    }

    [Fact] // M-05
    public void M05_Page_and_actions_equal_the_pack_table()
    {
        var page = Assert.Single(Manifest.Pages);
        Assert.Equal("CARRIERS", page.PageCode);
        Assert.Equal("Carriers", page.DisplayName);
        Assert.Equal("List", page.PageType);
        Assert.Equal(10, page.SortOrder);
        Assert.Equal("supplychain.carriers.read", page.RequiredPermission);
        Assert.Equal(ExpectedActions.Length, page.Actions.Count);
        foreach (var expected in ExpectedActions)
        {
            var action = Assert.Single(page.Actions, a => a.ActionCode == expected.Code);
            Assert.Equal(expected.Name, action.DisplayName);
            Assert.Equal(expected.Key, action.PermissionKey);
            Assert.Equal(expected.Placement, action.ActionType);
            Assert.Equal(expected.Dangerous, action.IsDangerous);
            Assert.Equal(expected.Placement == "Toolbar", action.IsToolbarAction);
            Assert.Equal(expected.Placement == "RowAction", action.IsRowAction);
        }
    }

    [Fact] // M-06
    public void M06_Codes_and_routes_are_unique_case_insensitive()
    {
        AssertUnique(Manifest.Pages.Select(p => p.PageCode));
        AssertUnique(Manifest.Pages.Select(p => p.RoutePath));
        foreach (var page in Manifest.Pages) AssertUnique(page.Actions.Select(a => a.ActionCode));
    }

    [Fact] // M-07
    public void M07_Exactly_one_navigation_page_without_parent()
    {
        var nav = Assert.Single(Manifest.Pages, p => p.IsNavigationVisible);
        Assert.Equal("CARRIERS", nav.PageCode);
        Assert.Null(nav.ParentPageCode);
        Assert.All(Manifest.Pages.Where(p => !p.IsNavigationVisible), p => Assert.NotNull(p.ParentPageCode));
    }

    [Fact] // M-08
    public void M08_Every_route_is_tenant_and_none_is_platform()
    {
        Assert.All(Manifest.Pages, p =>
        {
            Assert.StartsWith("/SupplyChain/", p.RoutePath, StringComparison.Ordinal);
            Assert.False(p.RoutePath.StartsWith("/Platform/", StringComparison.OrdinalIgnoreCase));
        });
    }

    private static void AssertUnique(IEnumerable<string> values)
    {
        var list = values.ToList();
        Assert.Equal(list.Count, list.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }
}
