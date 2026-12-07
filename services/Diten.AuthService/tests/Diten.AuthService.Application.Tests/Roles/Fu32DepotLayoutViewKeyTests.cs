using System.Security.Cryptography;
using System.Text;
using Diten.AuthService.Application.Common.Services;
using Fu31 = Diten.AuthService.Application.Tests.Roles.PutawayPickingPackingEntitlementGrantProfileTests;
using Profile = Diten.AuthService.Application.Common.Services.PutawayPickingPackingEntitlementGrantProfile;

namespace Diten.AuthService.Application.Tests.Roles;

/// <summary>
/// MOD-0018-FU32 DL-6 (a) (K-16 (a), decision record 12; AC-35) — MOD-0178-FU02's 3D warehouse view read
/// (<c>warehouse.layout-view.read</c>) is a KNOWN key of the FU31 depot profile before FU02 declares it. The fixture is built
/// from the FU31 test's own public values: the 23-key declaration = Fixture20 + S3 (state 1, today), the 24-key declaration
/// = the same + the 3D view read (state 2, after FU02 DL-1). Expected counts come from the pack's Repo Scope DL-6 table:
/// 23 / 7 / 23 / 9 / 7 and 24 / 8 / 24 / 10 / 8 (Admin, Viewer, WarehouseSupervisor, ShippingPlanner, WarehouseOperator).
/// </summary>
public sealed class Fu32DepotLayoutViewKeyTests
{
    private const string LayoutView = "warehouse.layout-view.read";

    private static IReadOnlyList<string> Declaration23 => Fu31.Fixture20.Concat(Fu31.S3).ToArray();

    private static IReadOnlyList<string> Declaration24 => Declaration23.Append(LayoutView).ToArray();

    private static PutawayPickingPackingRoleGrantTemplate Template(string roleName)
        => Profile.DedicatedRoles.Single(template => template.RoleName == roleName);

    private static string[] Sorted(IEnumerable<string> keys) => keys.Order(StringComparer.Ordinal).ToArray();

    private static int[] Counts(IReadOnlyList<string> declared) =>
    [
        Profile.AdminKeys(declared).Count,
        Profile.ViewerKeys(declared).Count,
        Profile.RoleKeys(Template(Profile.SupervisorRole), declared).Count,
        Profile.RoleKeys(Template(Profile.ShippingPlannerRole), declared).Count,
        Profile.RoleKeys(Template(Profile.OperatorRole), declared).Count
    ];

    // AC-35 (i). Sabotage S1: the key out of the KnownKeys initializer → the 24-key declaration is refused → red.
    [Fact]
    public void AC35_i_the_23_key_and_the_24_key_declarations_are_both_accepted()
    {
        Assert.Equal(23, Declaration23.Count);
        Assert.Equal(24, Declaration24.Count);
        Assert.Null(Record.Exception(() => Profile.ValidateDeclaredPermissionSet(Declaration23)));
        Assert.Null(Record.Exception(() => Profile.ValidateDeclaredPermissionSet(Declaration24)));
    }

    // AC-35 (ii). Sabotage S2: the key out of the WarehouseOperator template → 24 / 8 / 24 / 10 / 7 → red.
    [Fact]
    public void AC35_ii_23_keys_map_as_today_and_24_keys_give_the_3D_view_read_to_Admin_Viewer_and_the_three_depot_roles()
    {
        var declared23 = Declaration23;
        var expected23 = Fu31.ExpectedProduction(declared23);
        Assert.Equal(expected23["Admin"], Profile.AdminKeys(declared23));
        Assert.Equal(expected23["Viewer"], Profile.ViewerKeys(declared23));
        foreach (var template in Profile.DedicatedRoles)
        {
            Assert.Equal(expected23[template.RoleName], Profile.RoleKeys(template, declared23));
        }

        Assert.Equal([23, 7, 23, 9, 7], Counts(declared23));

        var declared24 = Declaration24;
        Assert.Equal([24, 8, 24, 10, 8], Counts(declared24));

        // State 2 is state 1 plus exactly the 3D view read, for Admin, Viewer and every dedicated role.
        Assert.Equal(Sorted(Profile.AdminKeys(declared23).Append(LayoutView)), Profile.AdminKeys(declared24));
        Assert.Equal(Sorted(Profile.ViewerKeys(declared23).Append(LayoutView)), Profile.ViewerKeys(declared24));
        foreach (var template in Profile.DedicatedRoles)
        {
            Assert.Equal(Sorted(Profile.RoleKeys(template, declared23).Append(LayoutView)), Profile.RoleKeys(template, declared24));
        }

        Assert.Contains(LayoutView, Profile.AdminKeys(declared24));
        Assert.Contains(LayoutView, Profile.ViewerKeys(declared24));
        Assert.Contains(LayoutView, Profile.RoleKeys(Template(Profile.SupervisorRole), declared24));
        Assert.Contains(LayoutView, Profile.RoleKeys(Template(Profile.ShippingPlannerRole), declared24));
        Assert.Contains(LayoutView, Profile.RoleKeys(Template(Profile.OperatorRole), declared24));
    }

    // AC-35 (iii). The known set grows by the one key only; the personal-data read, the role names, the fu31- audit ids and
    // the refusal of a key outside the known set (warehouse.layout-view.export) are unchanged.
    [Fact]
    public void AC35_iii_known_set_is_core_plus_S3_plus_the_3D_view_read_and_personal_data_audit_ids_and_refusal_are_unchanged()
    {
        Assert.Equal(24, Profile.KnownKeys.Count);
        Assert.Equal(Sorted(Profile.CoreKeys.Concat(Profile.S3Keys).Append(LayoutView)), Sorted(Profile.KnownKeys));
        Assert.Equal(20, Profile.CoreKeys.Count);
        Assert.Equal(3, Profile.S3Keys.Count);
        Assert.Equal(LayoutView, Profile.LayoutViewRead);

        Assert.Equal("warehouse.outbound-shipments.read", Profile.PersonalDataReadKey);
        Assert.DoesNotContain(Profile.PersonalDataReadKey, Profile.ViewerKeys(Declaration24));
        Assert.DoesNotContain(Profile.PersonalDataReadKey, Profile.RoleKeys(Template(Profile.OperatorRole), Declaration24));
        Assert.Equal(["WarehouseSupervisor", "ShippingPlanner", "WarehouseOperator"], Profile.DedicatedRoles.Select(r => r.RoleName).ToArray());

        Assert.Equal("fu31-putaway-picking-packing-sync", PutawayPickingPackingAuditIds.Source);
        var grantId = Guid.Parse("5b0c5c7e-7c3e-4d0f-9a51-3f0c7e1d2a11");
        var roleId = Guid.Parse("0e8a3f42-1b9d-4c6e-8f7a-2d5b6c4e9a30");
        var tenantId = Guid.Parse("7a1d9e3c-4b2f-4e8a-9c6d-1f3e5a7b9c02");
        var assignedAt = new DateTime(2026, 12, 7, 10, 11, 12, 345, DateTimeKind.Utc);
        var ticks = PutawayPickingPackingAuditIds.Lifetime(assignedAt).Ticks;
        Assert.Equal(Md5Id($"fu31-granted|{grantId:N}|{ticks}"), PutawayPickingPackingAuditIds.Granted(grantId, assignedAt));
        Assert.Equal(Md5Id($"fu31-revoked|{grantId:N}|{ticks}|1"), PutawayPickingPackingAuditIds.Revoked(grantId, assignedAt, 1));
        Assert.Equal(Md5Id($"fu31-role_created|{roleId:N}"), PutawayPickingPackingAuditIds.RoleCreated(roleId));
        Assert.Equal(
            Md5Id($"fu31-skip|{tenantId:N}|{Profile.OperatorRole}|{roleId:N}|name_conflict_non_system"),
            PutawayPickingPackingAuditIds.Skipped(tenantId, Profile.OperatorRole, roleId));

        var refused = Assert.Throws<InvalidOperationException>(
            () => Profile.ValidateDeclaredPermissionSet(Declaration24.Append("warehouse.layout-view.export")));
        Assert.StartsWith(Profile.UnknownKeyMessage, refused.Message, StringComparison.Ordinal);
        Assert.Contains("warehouse.layout-view.export", refused.Message, StringComparison.Ordinal);
    }

    private static Guid Md5Id(string name) => new(MD5.HashData(Encoding.UTF8.GetBytes(name)));
}
