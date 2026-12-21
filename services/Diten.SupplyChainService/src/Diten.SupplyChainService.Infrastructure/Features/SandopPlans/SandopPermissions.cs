namespace Diten.SupplyChainService.Infrastructure.Features.SandopPlans;
// DL-4 (pack §27.3, S-D1; r8 F-2): nine constants. SignOff (.sign-off.record) keeps its published meaning and alone opens a
// sign-off in any of the five roles (PKS-001 §2). Each role key is a separate permission that alone opens its own role only.
public static class SandopPermissions
{ public const string Read="supplychain.sandop-plans.read";public const string Create="supplychain.sandop-plans.create";public const string Capture="supplychain.sandop-plans.snapshot.capture";public const string SignOff="supplychain.sandop-plans.sign-off.record";
 public const string SignOffDemandPlanning="supplychain.sandop-plans.sign-off.demand-planning.record";
 public const string SignOffSupplyPlanning="supplychain.sandop-plans.sign-off.supply-planning.record";
 public const string SignOffFinance="supplychain.sandop-plans.sign-off.finance.record";
 public const string SignOffOperations="supplychain.sandop-plans.sign-off.operations.record";
 public const string SignOffExecutive="supplychain.sandop-plans.sign-off.executive.record";
 /// <summary>RecordSignOffRequest.role → the key that alone opens that role.</summary>
 public static readonly IReadOnlyDictionary<string,string> SignOffRoleKeys=new Dictionary<string,string>(StringComparer.Ordinal)
 { ["DemandPlanning"]=SignOffDemandPlanning,["SupplyPlanning"]=SignOffSupplyPlanning,["Finance"]=SignOffFinance,["Operations"]=SignOffOperations,["Executive"]=SignOffExecutive };
 /// <summary>The six keys any one of which opens the sign-off endpoint (§27.6 step 2).</summary>
 public static readonly IReadOnlyList<string> SignOffAny=[SignOff,SignOffDemandPlanning,SignOffSupplyPlanning,SignOffFinance,SignOffOperations,SignOffExecutive];
 /// <summary>The roles a caller may sign for, from the token's permission claims: all five with .sign-off.record, otherwise
 /// exactly the roles whose own key is held (§27.3 "Rol kümesi").</summary>
 public static IReadOnlySet<string> SignOffRoles(Func<string,bool> has)=>has(SignOff)
  ?SignOffRoleKeys.Keys.ToHashSet(StringComparer.Ordinal)
  :SignOffRoleKeys.Where(r=>has(r.Value)).Select(r=>r.Key).ToHashSet(StringComparer.Ordinal);
}
