using System.Reflection;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Seed;

namespace Diten.AuthService.Application.Tests.Authorization;

/// <summary>
/// MOD-0018-FU36 DL-1 (AC-6, AC-7) — the three MOD-0251 keys are catalog rows of the PRODUCTION canonical seed, so a person can
/// assign them, and the seed's own MOD-0251 role lists carry none of them. The lists are read by reflection (they are private to
/// the seeder); what the seeder DOES with a list is measured on a real Mongo in <c>EmployeeExplicitGrantSeedMongoTests</c>.
/// </summary>
public sealed class EmployeeExplicitGrantPermissionSeedTests
{
    [Theory]
    [InlineData("mod0251.employee.read-tenant-wide", "read-tenant-wide")]
    [InlineData("mod0251.employee.cancel-any-draft", "cancel-any-draft")]
    [InlineData("mod0251.employee.link-account", "link-account")]
    public void The_key_is_one_tenant_scoped_system_row_of_the_catalog(string key, string action)
    {
        var row = Assert.Single(DataSeeder.BuildCanonicalPermissions(), p => p.Key == key);

        Assert.Equal(PermissionScope.Tenant, row.Scope);
        Assert.Equal("mod0251", row.Module);
        Assert.Equal("employee", row.Resource);
        Assert.Equal(action, row.Action);
        Assert.True(row.IsSystem);
        Assert.False(row.IsDeleted);
        Assert.False(string.IsNullOrWhiteSpace(row.Description));
        Assert.DoesNotMatch("[çğıöşüÇĞİÖŞÜ]", row.DisplayName + row.Description);
        Assert.True(DefaultRolePermissionTemplate.CanBeGrantedToHumanRole(row));
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(row));
    }

    [Theory]
    [InlineData("mod0251.employee.read-tenant-wide")]
    [InlineData("mod0251.employee.cancel-any-draft")]
    [InlineData("mod0251.employee.link-account")]
    public void The_seeded_key_is_explicit_grant_only(string key)
        => Assert.Contains(key, ExplicitGrantOnlyPermissions.Keys);

    [Theory]
    [InlineData("Mod0251AdminGrantKeys")]
    [InlineData("Mod0251ViewerGrantKeys")]
    public void A_seed_role_list_carries_no_explicit_grant_only_key(string list)
        => Assert.DoesNotContain(SeedList(list), key => ExplicitGrantOnlyPermissions.Keys.Contains(key));

    [Fact]
    public void The_Admin_seed_list_is_exactly_its_fourteen_keys()
        => Assert.Equal(
            new[]
            {
                "mod0251.data_quality.resolve",
                "mod0251.data_quality.view",
                "mod0251.employee.approve",
                "mod0251.employee.attach_evidence",
                "mod0251.employee.change_status",
                "mod0251.employee.create_draft",
                "mod0251.employee.edit_employment",
                "mod0251.employee.edit_legal",
                "mod0251.employee.export",
                "mod0251.employee.search",
                "mod0251.employee.submit",
                "mod0251.employee.view",
                "mod0251.employee.view_sensitive",
                "mod0251.employee.view_status_history"
            },
            SeedList("Mod0251AdminGrantKeys").Order(StringComparer.Ordinal));

    [Fact]
    public void The_Viewer_seed_list_is_exactly_its_three_keys()
        => Assert.Equal(
            new[] { "mod0251.employee.search", "mod0251.employee.view", "mod0251.employee.view_status_history" },
            SeedList("Mod0251ViewerGrantKeys").Order(StringComparer.Ordinal));

    private static IReadOnlySet<string> SeedList(string name)
    {
        var field = typeof(DataSeeder).GetField(name, BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException($"DataSeeder.{name} not found.");
        return Assert.IsAssignableFrom<IReadOnlySet<string>>(field.GetValue(null));
    }
}
