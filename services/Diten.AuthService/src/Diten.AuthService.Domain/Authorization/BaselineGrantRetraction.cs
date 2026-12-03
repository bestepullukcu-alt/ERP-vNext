using System.Security.Cryptography;
using System.Text;
using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Domain.Authorization;

/// <summary>
/// The pure decision behind taking back a TEMPORARY widening of the tenant Admin baseline. While a module code stood in
/// <see cref="DefaultRolePermissionTemplate.AdminModules"/>, every tenant activated got that module's keys on its Admin role
/// as SYSTEM grants. Removing the list entry does not take them back: default-role setup only adds, and the entitlement sync
/// skips a (role, permission) pair that already has a grant of any source — so even an entitled tenant keeps them as System.
/// Each widening is one <see cref="Definition"/> (Q358: <see cref="Q358ShipmentGrantRetraction"/>, G7:
/// <see cref="G7SandopCapacityGrantRetraction"/>, q10a: <see cref="Q10aViewerOutboundReadRetraction"/>); the Mongo executor
/// is <c>Q358ShipmentGrantRetractionRunner</c>.
/// <para>Per tenant role of the definition (<see cref="Definition.TargetRoleName"/>, default Admin), per candidate grant of a
/// definition's key (<see cref="IsCandidate"/>; default: System-sourced only), under
/// <see cref="Policy.EntitlementAware"/> (the default):</para>
/// <list type="bullet">
/// <item>tenant entitled to THAT key's module → <see cref="Action.ConvertToModule"/> (access kept, source corrected);</item>
/// <item>tenant NOT entitled to it → <see cref="Action.SoftDelete"/> (the widening is taken back);</item>
/// <item>entitlement unknown (Platform unreachable / unconfigured) → <see cref="Action.Skip"/>: nothing is changed.</item>
/// </list>
/// Under <see cref="Policy.AlwaysRevoke"/> the entitlement is not read: every candidate is <see cref="Action.SoftDelete"/>.
/// Non-candidate grants (Manual always; Module unless the definition names that module), other roles and other keys are
/// never touched.
/// </summary>
public static class BaselineGrantRetraction
{
    public const string ConvertedEventName = "role_permission_source_corrected";
    public const string RevokedEventName = "role_permission_revoked";
    public const string AdminRoleName = "Admin";

    public enum Mode { Off, DryRun, Apply }

    public enum Action { ConvertToModule, SoftDelete, Skip }

    /// <summary>How a candidate is decided. <see cref="EntitlementAware"/>: by the tenant's entitlement to the key's module
    /// (Q358, G7). <see cref="AlwaysRevoke"/>: the entitlement is never read; every candidate is soft-deleted and there is no
    /// unknown-tenant branch (q10a: the key never goes to the role automatically, entitled or not).</summary>
    public enum Policy { EntitlementAware, AlwaysRevoke }

    /// <summary>Which audit ids and records a definition writes. <see cref="PerDecision"/>: <see cref="AuditId"/> /
    /// <see cref="NotAppliedAuditId"/> rows written straight to the local log (Q358, G7, unchanged). <see cref="RowLifetime"/>:
    /// the depot path's lifetime ids (design record 01 K-A; <c>PutawayPickingPackingAuditIds</c>), the "revoked" record
    /// through the role audit recorder — q10a only (design record 02, D-1, D-3).</summary>
    public enum AuditScheme { PerDecision, RowLifetime }

    /// <summary>One module of a widening and the keys it brought. <paramref name="ModuleCode"/> is normalized
    /// (what <see cref="ModulePermissionResolver.NormalizeModuleCode"/> yields).</summary>
    public sealed record RetractedModule(string ModuleCode, IReadOnlyList<string> Keys);

    /// <param name="Name">Short id; prefixes the deterministic audit ids (<c>{Name}-retraction|…</c>).</param>
    /// <param name="TargetRoleName">The tenant system role whose grants are decided (default <see cref="AdminRoleName"/>).</param>
    /// <param name="RetractionPolicy">How a candidate is decided (default <see cref="Policy.EntitlementAware"/>).</param>
    /// <param name="CandidateModuleCode">The candidate source set: System (and a legacy document without the field) always;
    /// when set, ALSO a Module grant whose source module is this code (ASCII case-insensitive). Default null: System only.</param>
    /// <param name="Audit">The audit scheme (default <see cref="AuditScheme.PerDecision"/>).</param>
    public sealed record Definition(
        string Name, string ConfigurationKey, string AuditSource, string DecisionRef, IReadOnlyList<RetractedModule> Modules,
        string TargetRoleName = AdminRoleName,
        Policy RetractionPolicy = Policy.EntitlementAware,
        string? CandidateModuleCode = null,
        AuditScheme Audit = AuditScheme.PerDecision)
    {
        public IReadOnlyList<string> AllKeys => Modules.SelectMany(m => m.Keys).ToList();

        public string? ModuleOf(string key) => Modules.FirstOrDefault(m => m.Keys.Contains(key, StringComparer.Ordinal))?.ModuleCode;
    }

    /// <summary>A live grant as the decision needs it. <paramref name="SourceModuleCode"/> and <paramref name="AssignedAt"/>
    /// (the row's lifetime stamp) are what the stored row carries.</summary>
    public sealed record Grant(
        Guid GrantId, Guid TenantId, Guid RoleId, Guid PermissionId, string PermissionKey, GrantSource Source,
        string? SourceModuleCode = null, DateTime AssignedAt = default);

    /// <param name="ModuleCode">The module the key belongs to (the Module grant's source after a conversion).</param>
    public sealed record Planned(Grant Grant, Action Action, string ModuleCode);

    /// <summary>Parses the configured mode; anything unrecognised is <see cref="Mode.Off"/> (fail safe: never Apply by accident).</summary>
    public static Mode ParseMode(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "dryrun" or "dry-run" => Mode.DryRun,
        "apply" => Mode.Apply,
        _ => Mode.Off
    };

    /// <summary>
    /// THE candidate condition (the plan and the runner's tenant skip both use it): the key is the definition's, and the
    /// source is in the definition's candidate set — System; Module only when its source module equals
    /// <see cref="Definition.CandidateModuleCode"/>. The module comparison ignores case in ASCII letters only; a value with any
    /// non-ASCII character must match ordinally (the same answer as the runner's anchored, case-insensitive filter regex).
    /// The role condition is not here: it is the runner's role query.
    /// </summary>
    public static bool IsCandidate(Definition definition, Grant grant)
    {
        if (definition.ModuleOf(grant.PermissionKey) is null) return false;
        return grant.Source switch
        {
            GrantSource.System => true,
            GrantSource.Module => definition.CandidateModuleCode is { } code && SameModuleCode(grant.SourceModuleCode, code),
            _ => false
        };
    }

    private static bool SameModuleCode(string? value, string code)
    {
        if (value is null) return false;
        return IsAscii(value) && IsAscii(code)
            ? string.Equals(value, code, StringComparison.OrdinalIgnoreCase)
            : string.Equals(value, code, StringComparison.Ordinal);
    }

    private static bool IsAscii(string value) => value.All(c => c <= '\u007F');

    /// <summary>
    /// The decision for one tenant. <paramref name="entitledModuleCodes"/> null means UNKNOWN (the read failed) — under
    /// <see cref="Policy.EntitlementAware"/> every candidate is skipped; under <see cref="Policy.AlwaysRevoke"/> it is not read
    /// and every candidate is soft-deleted. Candidates are chosen by <paramref name="isCandidate"/> — <see cref="IsCandidate"/>
    /// unless a test seam replaces it; each EntitlementAware candidate is decided by the entitlement of its OWN module.
    /// </summary>
    public static IReadOnlyList<Planned> Plan(
        Definition definition, IEnumerable<Grant> grants, IReadOnlyCollection<string>? entitledModuleCodes,
        Func<Definition, Grant, bool>? isCandidate = null)
    {
        var candidate = isCandidate ?? IsCandidate;
        var candidates = grants
            .Where(g => candidate(definition, g))
            .OrderBy(g => g.PermissionKey, StringComparer.Ordinal)
            .ToList();
        if (definition.RetractionPolicy == Policy.AlwaysRevoke)
            return candidates.Select(g => new Planned(g, Action.SoftDelete, definition.ModuleOf(g.PermissionKey) ?? string.Empty)).ToList();
        if (entitledModuleCodes is null)
            return candidates.Select(g => new Planned(g, Action.Skip, definition.ModuleOf(g.PermissionKey)!)).ToList();
        var entitled = entitledModuleCodes.Select(ModulePermissionResolver.NormalizeModuleCode).ToHashSet(StringComparer.Ordinal);
        return candidates.Select(g =>
        {
            var module = definition.ModuleOf(g.PermissionKey)!;
            return new Planned(g, entitled.Contains(module) ? Action.ConvertToModule : Action.SoftDelete, module);
        }).ToList();
    }

    /// <summary>The id of THE audit row of one grant's retraction: written once however often the run is repeated
    /// (<see cref="AuditScheme.PerDecision"/>).</summary>
    public static Guid AuditId(Definition definition, Guid tenantId, Guid roleId, string permissionKey, Action action)
        => Deterministic($"{definition.Name}-retraction|{action}|{tenantId:N}|{roleId:N}|{permissionKey}");

    /// <summary>The id of the row that withdraws <paramref name="auditId"/> when its change did not happen.</summary>
    public static Guid NotAppliedAuditId(Definition definition, Guid auditId)
        => Deterministic($"{definition.Name}-retraction-not-applied|{auditId:N}");

    private static Guid Deterministic(string name) => new(MD5.HashData(Encoding.UTF8.GetBytes(name)));
}

/// <summary>G7 clean-up (decision docs/records/decisions/2026-10/mvp6-0190-0192-g7-role-grants-owner-decision-01.md): the
/// eight S&amp;OP (MOD-0190) and Capacity (MOD-0192) keys the "sop-workflow-signoffs" / "capacity-planning" Admin baseline
/// entries gave tenants activated on hosts where the modules are composed (never production: they are composed only on a
/// non-production demand fixture). The Viewer's two .read keys come from the read rule and are not part of G7.</summary>
public static class G7SandopCapacityGrantRetraction
{
    public const string SopModuleCode = "sop-workflow-signoffs";
    public const string CapacityModuleCode = "capacity-planning";

    public static readonly BaselineGrantRetraction.Definition Definition = new(
        "g7", "G7Retraction:Mode", "g7-sandop-capacity-grant-retraction",
        "docs/records/decisions/2026-10/mvp6-0190-0192-g7-role-grants-owner-decision-01.md",
        [
            new(SopModuleCode,
            [
                "supplychain.sandop-plans.read",
                "supplychain.sandop-plans.create",
                "supplychain.sandop-plans.snapshot.capture",
                "supplychain.sandop-plans.sign-off.record"
            ]),
            new(CapacityModuleCode,
            [
                "supplychain.capacity-plans.read",
                "supplychain.capacity-plans.create",
                "supplychain.capacity-plans.scenario.create",
                "supplychain.capacity-plans.evaluate"
            ])
        ]);
}
