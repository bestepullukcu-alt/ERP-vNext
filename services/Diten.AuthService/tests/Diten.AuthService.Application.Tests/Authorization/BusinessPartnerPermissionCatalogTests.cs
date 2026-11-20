using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Seed;

namespace Diten.AuthService.Application.Tests.Authorization;

/// <summary>
/// MOD-0049-FU01 FIX-02 (XMC-001: Auth owner Ali, 2026-11-20) — the Business Partner Master keys in the REAL seed catalog
/// (<see cref="DataSeeder.BuildCanonicalPermissions"/>), which the Role Permissions screen reads through
/// GET api/permissions/tenant-assignable.
/// <para>The expected keys are the six that MDM's BusinessPartnersController enforces with [HasPermission], verbatim. The
/// catalog carries exactly these — no delete key: a business partner ends deactivated (soft lifecycle), so a delete key
/// would advertise a capability no layer has.</para>
/// <para>Catalog only: role templates are X-10 (A-2), a separate work package, so the tenant Admin template must not pick
/// them up implicitly.</para>
/// </summary>
public sealed class BusinessPartnerPermissionCatalogTests
{
    private const string ModuleCode = "business-partner-master";
    private const string KeyPrefix = "mdm.business-partners.";

    private static readonly string[] ExpectedKeys =
    {
        "mdm.business-partners.read",
        "mdm.business-partners.export",
        "mdm.business-partners.create",
        "mdm.business-partners.update",
        "mdm.business-partners.deactivate",
        "mdm.business-partners.activate"
    };

    private static List<Permission> BusinessPartnerRows()
        => DataSeeder.BuildCanonicalPermissions()
            .Where(p => p.Key.StartsWith(KeyPrefix, StringComparison.OrdinalIgnoreCase))
            .ToList();

    [Fact]
    public void The_catalog_carries_exactly_the_six_business_partner_keys()
    {
        var keys = BusinessPartnerRows().Select(p => p.Key).OrderBy(k => k, StringComparer.Ordinal).ToList();

        Assert.Equal(ExpectedKeys.OrderBy(k => k, StringComparer.Ordinal).ToList(), keys);
    }

    [Theory]
    [InlineData("mdm.business-partners.read")]
    [InlineData("mdm.business-partners.export")]
    [InlineData("mdm.business-partners.create")]
    [InlineData("mdm.business-partners.update")]
    [InlineData("mdm.business-partners.deactivate")]
    [InlineData("mdm.business-partners.activate")]
    public void Each_key_is_a_tenant_key_of_business_partner_master(string key)
    {
        var permission = Assert.Single(DataSeeder.BuildCanonicalPermissions(), p => p.Key == key);

        Assert.Equal(ModuleCode, permission.Module);
        Assert.Equal(PermissionScope.Tenant, permission.Scope);
        Assert.False(permission.IsDeleted);
    }

    [Fact]
    public void No_delete_key_is_seeded_for_business_partners()
    {
        Assert.DoesNotContain(BusinessPartnerRows(), p => p.Action.Contains("delete", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void The_tenant_Admin_template_does_not_grant_the_business_partner_keys()
    {
        Assert.DoesNotContain(ModuleCode, DefaultRolePermissionTemplate.AdminModules);

        var admin = DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.AdminRole, DataSeeder.BuildCanonicalPermissions());

        Assert.DoesNotContain(admin, p => p.Key.StartsWith(KeyPrefix, StringComparison.OrdinalIgnoreCase));
    }
}
