using System.Text.RegularExpressions;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Domain.Entities;
using Profile = Diten.AuthService.Application.Common.Services.PutawayPickingPackingEntitlementGrantProfile;

namespace Diten.AuthService.Application.Tests.Roles;

/// <summary>
/// MOD-0018-FU31 — the pure depot profile. Expected role sets come ONLY from the pack's Authorization Convention table
/// (20 keys: Admin 20, Viewer 4, WarehouseSupervisor 20, ShippingPlanner 6, WarehouseOperator 7) and, for the production
/// declaration, from MOD-0178's own source (<c>WarehousePermissions.Implemented</c>, 23 keys: 23 / 7 / 23 / 9 / 7).
/// </summary>
public sealed class PutawayPickingPackingEntitlementGrantProfileTests
{
    // The pack's Authorization Convention table, row by row (Admin, Viewer, Supervisor, Planner, Operator).
    public static readonly (string Key, bool Admin, bool Viewer, bool Supervisor, bool Planner, bool Operator)[] ConventionTable =
    [
        ("warehouse.putaway-tasks.read", true, true, true, false, true),
        ("warehouse.putaway-tasks.create", true, false, true, false, false),
        ("warehouse.putaway-tasks.update", true, false, true, false, false),
        ("warehouse.putaway-tasks.confirm", true, false, true, false, true),
        ("warehouse.putaway-tasks.cancel", true, false, true, false, false),
        ("warehouse.putaway-tasks.resolve", true, false, true, false, false),
        ("warehouse.location-roles.read", true, true, true, false, false),
        ("warehouse.location-roles.manage", true, false, true, false, false),
        ("warehouse.outbound-shipments.read", true, false, true, true, false),
        ("warehouse.outbound-shipments.create", true, false, true, true, false),
        ("warehouse.outbound-shipments.update", true, false, true, true, false),
        ("warehouse.outbound-shipments.cancel", true, false, true, true, false),
        ("warehouse.outbound-shipments.release", true, false, true, true, false),
        ("warehouse.pick-tasks.read", true, true, true, false, true),
        ("warehouse.pick-tasks.update", true, false, true, false, false),
        ("warehouse.pick-tasks.confirm", true, false, true, false, true),
        ("warehouse.pick-tasks.resolve", true, false, true, false, false),
        ("warehouse.packages.read", true, true, true, true, true),
        ("warehouse.packages.create", true, false, true, false, true),
        ("warehouse.packages.update", true, false, true, false, true)
    ];

    // K-3 (decision 02 / 3): S3 keys go to Admin, Viewer, Supervisor, Planner — never to the Operator.
    public static readonly string[] S3 = ["warehouse.exceptions.read", "warehouse.activity.read", "warehouse.integration-monitor.read"];

    public static IReadOnlyList<string> Fixture20 => ConventionTable.Select(row => row.Key).ToArray();

    public static IReadOnlyDictionary<string, string[]> Expected20 => new Dictionary<string, string[]>
    {
        ["Admin"] = ConventionTable.Where(r => r.Admin).Select(r => r.Key).Order(StringComparer.Ordinal).ToArray(),
        ["Viewer"] = ConventionTable.Where(r => r.Viewer).Select(r => r.Key).Order(StringComparer.Ordinal).ToArray(),
        [Profile.SupervisorRole] = ConventionTable.Where(r => r.Supervisor).Select(r => r.Key).Order(StringComparer.Ordinal).ToArray(),
        [Profile.ShippingPlannerRole] = ConventionTable.Where(r => r.Planner).Select(r => r.Key).Order(StringComparer.Ordinal).ToArray(),
        [Profile.OperatorRole] = ConventionTable.Where(r => r.Operator).Select(r => r.Key).Order(StringComparer.Ordinal).ToArray()
    };

    public static IReadOnlyDictionary<string, string[]> ExpectedProduction(IReadOnlyCollection<string> declared) => new Dictionary<string, string[]>
    {
        ["Admin"] = declared.Order(StringComparer.Ordinal).ToArray(),
        ["Viewer"] = Expected20["Viewer"].Concat(S3).Concat(declared.Where(key => key == "warehouse.layout-view.read")).Order(StringComparer.Ordinal).ToArray(),
        [Profile.SupervisorRole] = declared.Order(StringComparer.Ordinal).ToArray(),
        [Profile.ShippingPlannerRole] = Expected20[Profile.ShippingPlannerRole].Concat(S3).Concat(declared.Where(key => key == "warehouse.layout-view.read")).Order(StringComparer.Ordinal).ToArray(),
        [Profile.OperatorRole] = Expected20[Profile.OperatorRole].Concat(declared.Where(key => key == "warehouse.layout-view.read")).Order(StringComparer.Ordinal).ToArray()
    };

    /// <summary>
    /// The production declaration, read from MOD-0178's source (no project reference: InventoryService is not touched):
    /// <c>WarehousePermissions.Implemented = [.. S1, .. Dl4, .. Dl5, .. Dl7]</c> resolved through its own constants.
    /// </summary>
    public static IReadOnlyList<string> ProductionDeclaration()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "AGENTS.md"))) root = root.Parent ?? throw new InvalidOperationException("Checkout required");
        var source = File.ReadAllText(Path.Combine(root.FullName,
            "services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/WarehousePermissions.cs"));
        var constants = Regex.Matches(source, @"public const string (?<name>\w+) = ""(?<value>[^""]+)"";")
            .ToDictionary(m => m.Groups["name"].Value, m => m.Groups["value"].Value, StringComparer.Ordinal);
        IReadOnlyList<string> List(string name)
        {
            var body = Regex.Match(source, @"IReadOnlyList<string> " + name + @"\s*=\s*\[(?<body>[^\]]*)\]").Groups["body"].Value;
            return body.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .SelectMany(item => item.StartsWith("..", StringComparison.Ordinal) ? List(item[2..].Trim()) : [constants[item]])
                .ToList();
        }

        return List("Implemented");
    }

    private static Permission Definition(string key, string? module = Profile.ModuleCode, PermissionScope scope = PermissionScope.Tenant)
    {
        var lastDot = key.LastIndexOf('.');
        return new Permission("warehouse", key["warehouse.".Length..lastDot], key[(lastDot + 1)..], key, null, moduleOverride: module, scope: scope);
    }

    private static string[] Sorted(IEnumerable<string> keys) => keys.Order(StringComparer.Ordinal).ToArray();

    [Fact]
    public void Known_set_is_the_20_core_keys_plus_the_3_S3_reads_and_the_constants_match_the_pack()
    {
        Assert.Equal(Sorted(Fixture20), Sorted(Profile.CoreKeys));
        Assert.Equal(Sorted(S3), Sorted(Profile.S3Keys));
        Assert.Equal(24, Profile.KnownKeys.Count);
        Assert.Equal("putaway-picking-packing", Profile.ModuleCode);
        Assert.Equal("warehouse.", Profile.PermissionPrefix);
        Assert.Equal("warehouse.outbound-shipments.read", Profile.PersonalDataReadKey);
        Assert.Equal(["WarehouseSupervisor", "ShippingPlanner", "WarehouseOperator"], Profile.DedicatedRoles.Select(r => r.RoleName).ToArray());
    }

    // AC-2 (profile half) — Admin 20, Viewer 4, Supervisor 20, Planner 6, Operator 7.
    [Fact]
    public void AC2_the_20_key_declaration_maps_exactly_to_the_Authorization_Convention_table()
    {
        var declared = Fixture20;
        Assert.Equal(Expected20["Admin"], Profile.AdminKeys(declared));
        Assert.Equal(Expected20["Viewer"], Profile.ViewerKeys(declared));
        foreach (var template in Profile.DedicatedRoles)
        {
            Assert.Equal(Expected20[template.RoleName], Profile.RoleKeys(template, declared));
        }

        Assert.Equal([20, 4, 20, 6, 7], new[]
        {
            Profile.AdminKeys(declared).Count, Profile.ViewerKeys(declared).Count,
            Profile.RoleKeys(Profile.DedicatedRoles[0], declared).Count, Profile.RoleKeys(Profile.DedicatedRoles[1], declared).Count,
            Profile.RoleKeys(Profile.DedicatedRoles[2], declared).Count
        });
    }

    // Prompt NASIL (1): the production declaration — state 1 (23 keys): 23 / 7 / 23 / 9 / 7; state 2 (+ warehouse.layout-view.read, FU32 DL-6 (a)): 24 / 8 / 24 / 10 / 8.
    // Sabotage: the S3 keys out of the known set → ValidateDeclaredPermissionSet refuses the real manifest and this is red.
    [Fact]
    public void Production_declaration_of_23_keys_is_accepted_and_maps_to_23_7_23_9_7()
    {
        var declared = ProductionDeclaration();
        var hasLayoutView = declared.Contains("warehouse.layout-view.read", StringComparer.Ordinal);
        Assert.Equal(hasLayoutView ? 24 : 23, declared.Count);
        Assert.Equal(Sorted(hasLayoutView ? Fixture20.Concat(S3).Append("warehouse.layout-view.read") : Fixture20.Concat(S3)), Sorted(declared));

        Profile.ValidateDeclaredPermissionSet(declared);
        var expected = ExpectedProduction(declared);
        Assert.Equal(expected["Admin"], Profile.AdminKeys(declared));
        Assert.Equal(expected["Viewer"], Profile.ViewerKeys(declared));
        foreach (var template in Profile.DedicatedRoles)
        {
            Assert.Equal(expected[template.RoleName], Profile.RoleKeys(template, declared));
        }

        Assert.Equal(hasLayoutView ? new[] { 24, 8, 24, 10, 8 } : new[] { 23, 7, 23, 9, 7 }, new[]
        {
            Profile.AdminKeys(declared).Count, Profile.ViewerKeys(declared).Count,
            Profile.RoleKeys(Profile.DedicatedRoles[0], declared).Count, Profile.RoleKeys(Profile.DedicatedRoles[1], declared).Count,
            Profile.RoleKeys(Profile.DedicatedRoles[2], declared).Count
        });
    }

    // AC-3 (profile half) — sabotage (dx): the outbound read added to the Operator template → red.
    [Fact]
    public void AC3_Operator_has_exactly_seven_keys_without_the_outbound_read_and_resolve_is_Admin_and_Supervisor_only()
    {
        var declared = Fixture20;
        var operatorKeys = Profile.RoleKeys(Profile.DedicatedRoles.Single(r => r.RoleName == Profile.OperatorRole), declared);
        Assert.Equal(7, operatorKeys.Count);
        Assert.DoesNotContain("warehouse.outbound-shipments.read", operatorKeys);
        Assert.DoesNotContain(Profile.DedicatedRoles.Single(r => r.RoleName == Profile.OperatorRole).PermissionKeys, k => S3.Contains(k));

        var resolveHolders = Profile.DedicatedRoles
            .Where(t => Profile.RoleKeys(t, declared).Any(k => k.EndsWith(".resolve", StringComparison.Ordinal)))
            .Select(t => t.RoleName).ToArray();
        Assert.Equal([Profile.SupervisorRole], resolveHolders);
        Assert.Contains(Profile.AdminKeys(declared), k => k.EndsWith(".resolve", StringComparison.Ordinal));
        Assert.DoesNotContain(Profile.ViewerKeys(declared), k => k.EndsWith(".resolve", StringComparison.Ordinal));
    }

    // AC-25 (profile half) — K-3 partial declaration: only S1 (9) → 9 / 2 / 9 / 1 / 2, no error.
    // Sabotage: a "all 20 core keys present" condition in the set rule → ValidateDeclaredPermissionSet throws → red.
    [Fact]
    public void AC25_partial_S1_declaration_is_no_error_and_the_roles_take_the_intersection()
    {
        string[] s1 =
        [
            "warehouse.putaway-tasks.read", "warehouse.putaway-tasks.create", "warehouse.putaway-tasks.update",
            "warehouse.putaway-tasks.confirm", "warehouse.putaway-tasks.cancel", "warehouse.putaway-tasks.resolve",
            "warehouse.location-roles.read", "warehouse.location-roles.manage", "warehouse.outbound-shipments.read"
        ];
        Profile.ValidateDeclaredPermissionSet(s1);
        Assert.Equal(9, Profile.AdminKeys(s1).Count);
        Assert.Equal(["warehouse.location-roles.read", "warehouse.putaway-tasks.read"], Profile.ViewerKeys(s1));
        Assert.Equal(9, Profile.RoleKeys(Profile.DedicatedRoles[0], s1).Count);
        Assert.Equal(["warehouse.outbound-shipments.read"], Profile.RoleKeys(Profile.DedicatedRoles[1], s1));
        Assert.Equal(["warehouse.putaway-tasks.confirm", "warehouse.putaway-tasks.read"], Profile.RoleKeys(Profile.DedicatedRoles[2], s1));
    }

    // AC-7 (iv) — the K-3 set rule refuses unknown, upper-case and wildcard keys by name.
    // Sabotage: ValidateDeclaredPermissionSet accepts the unknown → the three cases are red.
    [Theory]
    [InlineData("warehouse.outbound-shipments.export")]
    [InlineData("WAREHOUSE.PUTAWAY-TASKS.READ")]
    [InlineData("warehouse.*")]
    public void AC7_iv_unknown_upper_case_and_wildcard_keys_are_refused_by_the_set_rule(string unknown)
    {
        var declared = Fixture20.Concat([unknown]).ToArray();
        var error = Assert.Throws<InvalidOperationException>(() => Profile.ValidateDeclaredPermissionSet(declared));
        Assert.StartsWith(Profile.UnknownKeyMessage, error.Message);
        Assert.Contains(unknown, error.Message);
    }

    // AC-8 (CT round 1, item 1) — K-3 covers EVERY declared key of the module, not only the warehouse. namespace.
    // Sabotage: the unknown filter limited to IsWarehouseKey again → both cases are red.
    [Theory]
    [InlineData("platform.tenants.manage")]
    [InlineData("goldenslim.records.read")]
    public void AC8_a_declared_key_outside_the_warehouse_namespace_is_refused_by_the_set_rule(string outside)
    {
        var error = Assert.Throws<InvalidOperationException>(() => Profile.ValidateDeclaredPermissionSet(Fixture20.Append(outside)));
        Assert.StartsWith(Profile.UnknownKeyMessage, error.Message);
        Assert.Contains(outside, error.Message);
    }

    [Fact]
    public void K3_a_declaration_without_any_known_key_is_refused()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Profile.ValidateDeclaredPermissionSet(Array.Empty<string>()));
        Assert.Equal(Profile.EmptyDeclarationMessage, error.Message);
    }

    // AC-8 (profile half) — sabotage: ValidatePermissionDefinitions emptied → the PlatformAdmin case is red.
    public static IEnumerable<object[]> WrongDefinitions()
    {
        yield return ["platform-admin-scope", Definition("warehouse.packages.read", scope: PermissionScope.PlatformAdmin)];
        yield return ["other-module", Definition("warehouse.packages.read", module: "other-module")];
        var deleted = Definition("warehouse.packages.read");
        deleted.IsDeleted = true;
        yield return ["deleted", deleted];
        // CT round 1, item 1: a key outside the warehouse. namespace under the module code is refused, not skipped.
        yield return ["outside-namespace-platform-admin", new Permission("platform", "tenants", "manage", "platform.tenants.manage", null,
            moduleOverride: Profile.ModuleCode, scope: PermissionScope.PlatformAdmin)];
        yield return ["outside-namespace-tenant", new Permission("goldenslim", "records", "read", "goldenslim.records.read", null,
            moduleOverride: Profile.ModuleCode)];
    }

    [Theory]
    [MemberData(nameof(WrongDefinitions))]
    public void AC8_a_wrong_catalog_definition_is_refused(string name, Permission wrong)
    {
        Assert.NotNull(name);
        var definitions = Fixture20.Where(k => k != wrong.Key).Select(k => Definition(k)).Append(wrong).ToList();
        var error = Assert.Throws<InvalidOperationException>(() => Profile.ValidatePermissionDefinitions(definitions));
        Assert.Equal(Profile.DefinitionMessage, error.Message);
    }

    [Fact]
    public void The_exact_definitions_of_the_production_declaration_are_accepted()
        => Profile.ValidatePermissionDefinitions(ProductionDeclaration().Select(k => Definition(k)));

    // AC-11 / prompt NASIL (2): the profile is recognised by the MODULE CODE only.
    [Theory]
    [InlineData("putaway-picking-packing", true)]
    [InlineData("PUTAWAY-PICKING-PACKING", true)]
    [InlineData("  PUTAWAY-PICKING-PACKING  ", true)]
    [InlineData("wave-planning", false)]
    [InlineData("WAVE-PLANNING", false)]
    [InlineData("product-item-sku-master", false)]
    [InlineData("", false)]
    public void Applies_to_the_depot_module_code_and_nothing_else(string code, bool applies)
        => Assert.Equal(applies, Profile.AppliesTo(code));

    [Fact]
    public void Audit_ids_are_deterministic_per_lifetime_and_generation()
    {
        var grant = Guid.NewGuid();
        var at = new DateTime(2026, 11, 17, 10, 0, 0, DateTimeKind.Utc).AddTicks(12_345);
        Assert.Equal(PutawayPickingPackingAuditIds.Granted(grant, at), PutawayPickingPackingAuditIds.Granted(grant, at.AddTicks(-2_345)));
        Assert.NotEqual(PutawayPickingPackingAuditIds.Granted(grant, at), PutawayPickingPackingAuditIds.Granted(grant, at.AddMilliseconds(1)));
        Assert.NotEqual(PutawayPickingPackingAuditIds.Revoked(grant, at, 0), PutawayPickingPackingAuditIds.Revoked(grant, at, 1));
        Assert.NotEqual(PutawayPickingPackingAuditIds.Granted(grant, at), PutawayPickingPackingAuditIds.Revoked(grant, at, 0));
        var tenant = Guid.NewGuid();
        var custom = Guid.NewGuid();
        Assert.Equal(
            new Guid(System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes(
                $"fu31-skip|{tenant:N}|ShippingPlanner|{custom:N}|name_conflict_non_system"))),
            PutawayPickingPackingAuditIds.Skipped(tenant, "ShippingPlanner", custom));
    }
}
