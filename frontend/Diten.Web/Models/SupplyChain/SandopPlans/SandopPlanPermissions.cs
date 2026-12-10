namespace Diten.Web.Models.SupplyChain.SandopPlans;

/// <summary>MOD-0190 permission keys, mirrored from SandopPermissions.cs (backend). Display decisions only — the
/// service's [SandopPermission] stays the authority.</summary>
public static class SandopUiPermissions
{
    public const string Read = "supplychain.sandop-plans.read";
    public const string Create = "supplychain.sandop-plans.create";
    public const string Capture = "supplychain.sandop-plans.snapshot.capture";
    public const string SignOff = "supplychain.sandop-plans.sign-off.record";
    // DL-4 (pack §27.3 S-D1, §27.10): one key per sign-off role. .sign-off.record alone still signs for every role.
    public const string SignOffDemandPlanning = "supplychain.sandop-plans.sign-off.demand-planning.record";
    public const string SignOffSupplyPlanning = "supplychain.sandop-plans.sign-off.supply-planning.record";
    public const string SignOffFinance = "supplychain.sandop-plans.sign-off.finance.record";
    public const string SignOffOperations = "supplychain.sandop-plans.sign-off.operations.record";
    public const string SignOffExecutive = "supplychain.sandop-plans.sign-off.executive.record";

    /// <summary>The five roles in the panel's order, each with its own key.</summary>
    public static readonly IReadOnlyList<(string Role, string Key)> SignOffRoleKeys =
    [
        ("DemandPlanning", SignOffDemandPlanning), ("SupplyPlanning", SignOffSupplyPlanning), ("Finance", SignOffFinance),
        ("Operations", SignOffOperations), ("Executive", SignOffExecutive)
    ];

    /// <summary>Any one of these six opens the sign-off action (the service's gate takes the same six).</summary>
    public static readonly IReadOnlyList<string> SignOffAny =
        [SignOff, SignOffDemandPlanning, SignOffSupplyPlanning, SignOffFinance, SignOffOperations, SignOffExecutive];
}

/// <summary>The page's display flags, computed once on the server and handed to the script as JSON. SignOffRoles: every
/// role with .sign-off.record, otherwise only the roles whose key the user holds (pack §27.10 r8).</summary>
public sealed record SandopPagePermissions(bool CanCreate, bool CanCapture, bool CanSignOff, IReadOnlyList<string> SignOffRoles)
{
    public static SandopPagePermissions From(Func<string, bool> has)
    {
        var roles = has(SandopUiPermissions.SignOff)
            ? SandopUiPermissions.SignOffRoleKeys.Select(r => r.Role).ToArray()
            : SandopUiPermissions.SignOffRoleKeys.Where(r => has(r.Key)).Select(r => r.Role).ToArray();
        return new(has(SandopUiPermissions.Create), has(SandopUiPermissions.Capture), SandopUiPermissions.SignOffAny.Any(has), roles);
    }
}
