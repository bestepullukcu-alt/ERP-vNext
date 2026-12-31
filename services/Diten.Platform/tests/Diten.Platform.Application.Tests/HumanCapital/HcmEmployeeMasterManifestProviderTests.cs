using System.Text.RegularExpressions;
using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.Platform.Application.Features.HumanCapital.SelfRegistration;
using Xunit;

namespace Diten.Platform.Application.Tests.HumanCapital;

/// <summary>AC-100 — the employee module registers one page behind the tenant-wide key, and its three action keys.</summary>
public sealed class HcmEmployeeMasterManifestProviderTests
{
    private static readonly ModuleManifestDocument Manifest = new HcmEmployeeMasterManifestProvider().GetManifest();

    [Fact]
    public void T1_The_identity_is_unchanged_and_the_module_is_licensed()
    {
        Assert.Equal("HCM-EMPLOYEE-MASTER", Manifest.ModuleCode);
        Assert.Equal("Employee Master", Manifest.ModuleName);
        Assert.Equal("Employee Master", Manifest.DisplayName);
        Assert.Equal("Human Capital", Manifest.Domain);
        Assert.Equal("DitenHcmService", Manifest.Service);
        Assert.Equal("1.0.0", Manifest.ModuleVersion);
        Assert.Equal("bx-id-card", Manifest.Icon);
        Assert.Equal(75, Manifest.SortOrder);
        Assert.True(Manifest.IsTenantAssignable);
        Assert.False(Manifest.IsBaseline);
    }

    [Fact]
    public void T2_There_is_exactly_one_page_and_it_asks_for_the_tenant_wide_key()
    {
        var page = Assert.Single(Manifest.Pages);

        Assert.Equal(
            ("EMPLOYEE_MASTER", "Employee Master", "/HCM/Employees", "mod0251.employee.read-tenant-wide", null, true, "List", 10),
            (page.PageCode, page.DisplayName, page.RoutePath, page.RequiredPermission, page.ParentPageCode, page.IsNavigationVisible, page.PageType, page.SortOrder));
        Assert.Null(page.PermissionOwnerModuleCode);
    }

    [Fact]
    public void T3_There_are_exactly_three_actions_and_no_address_ends_in_Create()
    {
        Assert.Equal(
            new[]
            {
                new ModuleManifestAction("CREATE_DRAFT", "New Employee Draft", "mod0251.employee.create_draft", "Toolbar", 10, false, true, false),
                new ModuleManifestAction("VIEW_PROFILE", "View Employee Profile", "mod0251.employee.view", "RowAction", 20, false, false, true),
                new ModuleManifestAction("SEARCH", "Search Employees", "mod0251.employee.search", "Toolbar", 30, false, true, false)
            },
            Manifest.Pages.SelectMany(page => page.Actions));
        // The menu query publishes such an address as "add new", even for a hidden page.
        Assert.DoesNotContain(Manifest.Pages, page => page.RoutePath.TrimEnd('/').EndsWith("/Create", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void T4_The_keys_are_the_ones_the_services_enforce()
    {
        string[] controllers = ["Diten.HcmService", "src", "Diten.HcmService.Api", "Controllers", "Hcm"];
        var expected = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["CREATE_DRAFT"] = Constant("DraftPermission", [.. controllers, "EmployeeDraftsController.cs"]),
            ["VIEW_PROFILE"] = Constant("ViewPermission", [.. controllers, "EmployeesController.cs"]),
            ["SEARCH"] = Constant("SearchPermission", [.. controllers, "EmployeesController.cs"])
        };

        Assert.Equal(
            expected,
            new SortedDictionary<string, string>(
                Manifest.Pages.SelectMany(page => page.Actions).ToDictionary(action => action.ActionCode, action => action.PermissionKey),
                StringComparer.Ordinal));
        Assert.Equal(
            [Constant("EmployeeReadTenantWide", "Diten.AuthService", "src", "Diten.AuthService.Domain", "Authorization", "ExplicitGrantOnlyPermissions.cs")],
            Manifest.Pages.Select(page => page.RequiredPermission));
    }

    /// <summary>The value of a string constant, out of the source of another service. One that is not found fails the test.</summary>
    private static string Constant(string name, params string[] file)
    {
        var path = Path.Combine([RepoPaths.Services(), .. file]);
        Assert.True(File.Exists(path), $"The source file of the constant {name} was not found: {file[^1]}");
        var matches = Regex.Matches(File.ReadAllText(path), $"\\bconst\\s+string\\s+{Regex.Escape(name)}\\s*=\\s*\"([^\"]+)\"");
        Assert.True(matches.Count == 1, $"The constant {name} was found {matches.Count} times in {file[^1]}; exactly one is needed.");
        return matches[0].Groups[1].Value;
    }
}
