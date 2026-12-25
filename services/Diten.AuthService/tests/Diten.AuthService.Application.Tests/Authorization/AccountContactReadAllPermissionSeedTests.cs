using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Seed;

namespace Diten.AuthService.Application.Tests.Authorization;

/// <summary>
/// MOD-0149-FU02 (§3.5, AC-15, S-18; OD-11 / OD-11b) — <c>crm.account.read-all</c> and <c>crm.contact.read-all</c> are
/// catalog rows of the PRODUCTION canonical seed (English descriptions, tenant scope, the module of the read they widen)
/// and explicit-grant-only: no default role template (SuperAdmin full catalog included) carries them.
/// Mirrors <see cref="DoctorInsightsPermissionSeedTests"/>, but reads the built catalog, not the source text.
/// </summary>
public sealed class AccountContactReadAllPermissionSeedTests
{
    public static TheoryData<string, string> Keys => new()
    {
        { "crm.account.read-all", "crm-account" },
        { "crm.contact.read-all", "crm-contact" },
    };

    [Theory]
    [MemberData(nameof(Keys))]
    public void The_key_is_one_tenant_scoped_catalog_row_with_an_english_description(string key, string module)
    {
        var row = Assert.Single(DataSeeder.BuildCanonicalPermissions(), p => p.Key == key);

        Assert.Equal(PermissionScope.Tenant, row.Scope);
        Assert.Equal(module, row.Module);
        Assert.Equal("read-all", row.Action);
        Assert.False(row.IsDeleted);
        Assert.False(string.IsNullOrWhiteSpace(row.Description));
        Assert.DoesNotMatch("[çğıöşüÇĞİÖŞÜ]", row.DisplayName + row.Description);
        Assert.DoesNotContain(module, DefaultRolePermissionTemplate.PlatformAdminModules);
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void The_key_is_explicit_grant_only(string key, string module)
    {
        _ = module;
        Assert.Contains(key, ExplicitGrantOnlyPermissions.Keys);
        Assert.True(DefaultRolePermissionTemplate.CanBeGrantedToHumanRole(
            Assert.Single(DataSeeder.BuildCanonicalPermissions(), p => p.Key == key)));
    }

    [Theory]
    [InlineData(DefaultRolePermissionTemplate.SuperAdminRole)]
    [InlineData(DefaultRolePermissionTemplate.AdminRole)]
    [InlineData(DefaultRolePermissionTemplate.ViewerRole)]
    public void No_default_role_template_grants_either_key(string role)
    {
        var granted = DefaultRolePermissionTemplate.SelectFor(role, DataSeeder.BuildCanonicalPermissions()).Select(p => p.Key).ToList();

        Assert.DoesNotContain("crm.account.read-all", granted);
        Assert.DoesNotContain("crm.contact.read-all", granted);
    }

    [Fact]
    public void The_read_they_widen_is_unchanged_and_still_granted_to_the_admin()
    {
        // The two reads stay ordinary (not explicit-grant-only): the new keys widen them, they do not replace them.
        var admin = DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.AdminRole, DataSeeder.BuildCanonicalPermissions())
            .Select(p => p.Key).ToList();

        Assert.Contains("crm.account.read", admin);
        Assert.Contains("crm.contact.read", admin);
        Assert.DoesNotContain("crm.account.read", ExplicitGrantOnlyPermissions.Keys);
        Assert.DoesNotContain("crm.contact.read", ExplicitGrantOnlyPermissions.Keys);
    }
}
