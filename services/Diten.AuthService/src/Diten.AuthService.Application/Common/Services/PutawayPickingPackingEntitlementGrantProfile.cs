using System.Security.Cryptography;
using System.Text;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Application.Common.Services;

/// <summary>
/// MOD-0018-FU31 — the exact entitlement grant profile of MOD-0178's <c>PUTAWAY-PICKING-PACKING</c> module (normalized
/// <c>putaway-picking-packing</c>). Pure mapping, no I/O: the Admin receives every declared key, the Viewer the declared
/// <c>read</c> keys minus <see cref="DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions"/> (the outbound read
/// carries the ship-to personal data, Q-10a), and three dedicated tenant system roles receive their template ∩ the
/// declaration. The profile is recognised by the MODULE CODE only — never by the <c>warehouse.</c> prefix alone:
/// MOD-0180 (<c>WAVE-PLANNING</c>) declares <c>warehouse.waves.*</c> under its own code and stays on the general loop.
/// </summary>
public static class PutawayPickingPackingEntitlementGrantProfile
{
    public const string ModuleCode = "putaway-picking-packing";
    public const string PermissionPrefix = "warehouse.";

    // S1
    public const string PutawayTasksRead = PermissionPrefix + "putaway-tasks.read";
    public const string PutawayTasksCreate = PermissionPrefix + "putaway-tasks.create";
    public const string PutawayTasksUpdate = PermissionPrefix + "putaway-tasks.update";
    public const string PutawayTasksConfirm = PermissionPrefix + "putaway-tasks.confirm";
    public const string PutawayTasksCancel = PermissionPrefix + "putaway-tasks.cancel";
    public const string PutawayTasksResolve = PermissionPrefix + "putaway-tasks.resolve";
    public const string LocationRolesRead = PermissionPrefix + "location-roles.read";
    public const string LocationRolesManage = PermissionPrefix + "location-roles.manage";
    public const string OutboundShipmentsRead = PermissionPrefix + "outbound-shipments.read";

    // S2
    public const string OutboundShipmentsCreate = PermissionPrefix + "outbound-shipments.create";
    public const string OutboundShipmentsUpdate = PermissionPrefix + "outbound-shipments.update";
    public const string OutboundShipmentsCancel = PermissionPrefix + "outbound-shipments.cancel";
    public const string OutboundShipmentsRelease = PermissionPrefix + "outbound-shipments.release";
    public const string PickTasksRead = PermissionPrefix + "pick-tasks.read";
    public const string PickTasksUpdate = PermissionPrefix + "pick-tasks.update";
    public const string PickTasksConfirm = PermissionPrefix + "pick-tasks.confirm";
    public const string PickTasksResolve = PermissionPrefix + "pick-tasks.resolve";
    public const string PackagesRead = PermissionPrefix + "packages.read";
    public const string PackagesCreate = PermissionPrefix + "packages.create";
    public const string PackagesUpdate = PermissionPrefix + "packages.update";

    // S3 (K-3: known in advance; the manifest declares them since MOD-0178 DL-7)
    public const string ExceptionsRead = PermissionPrefix + "exceptions.read";
    public const string ActivityRead = PermissionPrefix + "activity.read";
    public const string IntegrationMonitorRead = PermissionPrefix + "integration-monitor.read";

    // MOD-0018-FU32 DL-6 (a) (K-16 (a), decision record 12): MOD-0178-FU02's 3D warehouse view read — known here before
    // FU02 declares it in the PUTAWAY-PICKING-PACKING manifest.
    public const string LayoutViewRead = PermissionPrefix + "layout-view.read";

    /// <summary>The personal-data read (ship-to name / address) the Viewer never receives automatically.</summary>
    public const string PersonalDataReadKey = OutboundShipmentsRead;

    public const string SupervisorRole = "WarehouseSupervisor";
    public const string ShippingPlannerRole = "ShippingPlanner";
    public const string OperatorRole = "WarehouseOperator";

    /// <summary>The 20 S1 + S2 keys (pack Authorization Convention table).</summary>
    public static readonly IReadOnlySet<string> CoreKeys = new HashSet<string>(StringComparer.Ordinal)
    {
        PutawayTasksRead, PutawayTasksCreate, PutawayTasksUpdate, PutawayTasksConfirm, PutawayTasksCancel, PutawayTasksResolve,
        LocationRolesRead, LocationRolesManage,
        OutboundShipmentsRead, OutboundShipmentsCreate, OutboundShipmentsUpdate, OutboundShipmentsCancel, OutboundShipmentsRelease,
        PickTasksRead, PickTasksUpdate, PickTasksConfirm, PickTasksResolve,
        PackagesRead, PackagesCreate, PackagesUpdate
    };

    /// <summary>The three S3 monitoring reads (K-3, decision 02 / 3).</summary>
    public static readonly IReadOnlySet<string> S3Keys = new HashSet<string>(StringComparer.Ordinal)
    {
        ExceptionsRead, ActivityRead, IntegrationMonitorRead
    };

    /// <summary>K-3 — the known set: 20 core + 3 S3 + the 3D view read (FU32 DL-6 (a)) = 24. A declared <c>warehouse.</c> key outside it is refused (Ordinal).</summary>
    public static readonly IReadOnlySet<string> KnownKeys =
        new HashSet<string>(CoreKeys.Concat(S3Keys).Append(LayoutViewRead), StringComparer.Ordinal);

    public static readonly IReadOnlyList<PutawayPickingPackingRoleGrantTemplate> DedicatedRoles =
    [
        new(
            SupervisorRole,
            "Warehouse Supervisor",
            "Manages all warehouse tasks, location roles, outbound shipments and packages, including integrity resolution.",
            new HashSet<string>(KnownKeys, StringComparer.Ordinal)),
        new(
            ShippingPlannerRole,
            "Shipping Planner",
            "Plans and releases outbound shipments and reads packages; sees the ship-to address.",
            new HashSet<string>(StringComparer.Ordinal)
            {
                OutboundShipmentsRead, OutboundShipmentsCreate, OutboundShipmentsUpdate, OutboundShipmentsCancel,
                OutboundShipmentsRelease, PackagesRead, ExceptionsRead, ActivityRead, IntegrationMonitorRead, LayoutViewRead
            }),
        new(
            OperatorRole,
            "Warehouse Operator",
            "Confirms putaway and pick tasks and packs; does not see the ship-to address.",
            new HashSet<string>(StringComparer.Ordinal)
            {
                PutawayTasksRead, PutawayTasksConfirm, PickTasksRead, PickTasksConfirm, PackagesRead, PackagesCreate, PackagesUpdate,
                LayoutViewRead
            })
    ];

    /// <summary>The profile applies to the PUTAWAY-PICKING-PACKING module code — and to nothing else (not the prefix).</summary>
    public static bool AppliesTo(string? normalizedModuleCode)
        => string.Equals(
            ModulePermissionResolver.NormalizeModuleCode(normalizedModuleCode),
            ModuleCode,
            StringComparison.OrdinalIgnoreCase);

    /// <summary>A key in the depot namespace. Only meaningful inside the module's own catalog (see <see cref="AppliesTo"/>).</summary>
    public static bool IsWarehouseKey(string? permissionKey)
        => !string.IsNullOrWhiteSpace(permissionKey)
           && permissionKey.StartsWith(PermissionPrefix, StringComparison.OrdinalIgnoreCase);

    public static bool IsDedicatedRole(string? roleName)
        => DedicatedRoles.Any(template => string.Equals(template.RoleName, roleName, StringComparison.Ordinal));

    /// <summary>
    /// K-3 (decision 02 / 3): the module's declaration is a NON-EMPTY subset of <see cref="KnownKeys"/>. A missing
    /// key is not an error (an older InventoryService; the roles take the intersection). An unknown key — also an upper-case
    /// spelling (<c>WAREHOUSE.…</c>), a wildcard (<c>warehouse.*</c>) or any key outside the <c>warehouse.</c> namespace
    /// declared under this module code (AC-8: e.g. a PlatformAdmin-scoped key) — is refused by name (Ordinal).
    /// </summary>
    public static void ValidateDeclaredPermissionSet(IEnumerable<string> permissionKeys)
    {
        var supplied = permissionKeys.ToList();
        var unknown = supplied
            .Where(key => !KnownKeys.Contains(key))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
        if (unknown.Count > 0)
        {
            throw new InvalidOperationException(
                UnknownKeyMessage + " Unknown: " + string.Join(", ", unknown) + ".");
        }

        if (!supplied.Any(KnownKeys.Contains))
        {
            throw new InvalidOperationException(EmptyDeclarationMessage);
        }
    }

    public const string UnknownKeyMessage =
        "Putaway / Picking / Packing entitlement reconciliation refuses a warehouse permission outside the known key set.";

    public const string EmptyDeclarationMessage =
        "Putaway / Picking / Packing entitlement reconciliation requires at least one known warehouse permission.";

    public const string DefinitionMessage =
        "Putaway / Picking / Packing permission catalog definitions do not match the approved contract.";

    /// <summary>
    /// The catalog definition of EVERY declared key of the module (AC-8): a depot key, live, <c>Scope = Tenant</c>,
    /// <c>Module = putaway-picking-packing</c>, resource and action exactly as the key spells them (Ordinal). A key outside
    /// the <c>warehouse.</c> namespace is refused here too, not skipped.
    /// </summary>
    public static void ValidatePermissionDefinitions(IEnumerable<Permission> permissions)
    {
        foreach (var permission in permissions)
        {
            var key = permission.Key;
            if (string.IsNullOrEmpty(key) || !key.StartsWith(PermissionPrefix, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(DefinitionMessage);
            }

            var lastDot = key.LastIndexOf('.');
            var expectedResource = lastDot > PermissionPrefix.Length ? key[PermissionPrefix.Length..lastDot] : string.Empty;
            var expectedAction = key[(lastDot + 1)..];
            if (permission.IsDeleted
                || permission.Scope != PermissionScope.Tenant
                || !string.Equals(permission.Module, ModuleCode, StringComparison.Ordinal)
                || !string.Equals(permission.Resource, expectedResource, StringComparison.Ordinal)
                || !string.Equals(permission.Action, expectedAction, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(DefinitionMessage);
            }
        }
    }

    /// <summary>Admin: every declared key.</summary>
    public static IReadOnlyList<string> AdminKeys(IEnumerable<string> declaredKeys)
        => declaredKeys.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();

    /// <summary>Viewer: the declared <c>read</c> keys minus the never-auto-granted keys (the outbound read).</summary>
    public static IReadOnlyList<string> ViewerKeys(IEnumerable<string> declaredKeys)
        => declaredKeys
            .Where(key => string.Equals(key[(key.LastIndexOf('.') + 1)..], DefaultRolePermissionTemplate.ReadAction, StringComparison.Ordinal)
                          && !DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions.Contains(key))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

    /// <summary>A dedicated role: its template ∩ the declaration.</summary>
    public static IReadOnlyList<string> RoleKeys(PutawayPickingPackingRoleGrantTemplate template, IEnumerable<string> declaredKeys)
        => declaredKeys
            .Where(template.PermissionKeys.Contains)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
}

public sealed record PutawayPickingPackingRoleGrantTemplate(
    string RoleName,
    string DisplayName,
    string Description,
    IReadOnlySet<string> PermissionKeys);

/// <summary>
/// MOD-0018-FU31 — the deterministic ids of the depot path's local audit rows (design record 01, K-A; the
/// <c>BaselineGrantRetraction</c> MD5 pattern). An id is derived from a row that exists when it is written: a grant's
/// lifetime <c>L = (Id, AssignedAt)</c> (UTC, truncated to the millisecond Mongo keeps), a role's id, or the skip decision.
/// The same fact therefore always gets the same id — a repeated, concurrent or post-crash run writes no second row.
/// </summary>
public static class PutawayPickingPackingAuditIds
{
    public const string Source = "fu31-putaway-picking-packing-sync";

    /// <summary>The local-only withdrawal event (design record 01, F-3) — the name the Q358 runner already writes.</summary>
    public const string NotAppliedEventName = "role_permission_retraction_not_applied";
    public const string SkipReason = "name_conflict_non_system";

    public static DateTime Lifetime(DateTime assignedAt)
    {
        var utc = assignedAt.Kind == DateTimeKind.Local ? assignedAt.ToUniversalTime() : DateTime.SpecifyKind(assignedAt, DateTimeKind.Utc);
        return new DateTime(utc.Ticks - utc.Ticks % TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);
    }

    public static string LifetimeText(DateTime assignedAt) => Lifetime(assignedAt).ToString("O");

    public static Guid Granted(Guid grantId, DateTime assignedAt)
        => Deterministic($"fu31-granted|{grantId:N}|{Lifetime(assignedAt).Ticks}");

    public static Guid Revoked(Guid grantId, DateTime assignedAt, int generation)
        => Deterministic($"fu31-revoked|{grantId:N}|{Lifetime(assignedAt).Ticks}|{generation}");

    public static Guid NotApplied(Guid revokedAuditId)
        => Deterministic($"fu31-not_applied|{revokedAuditId:N}");

    public static Guid RoleCreated(Guid roleId)
        => Deterministic($"fu31-role_created|{roleId:N}");

    public static Guid Skipped(Guid tenantId, string roleName, Guid customRoleId)
        => Deterministic($"fu31-skip|{tenantId:N}|{roleName}|{customRoleId:N}|{SkipReason}");

    private static Guid Deterministic(string name) => new(MD5.HashData(Encoding.UTF8.GetBytes(name)));
}
