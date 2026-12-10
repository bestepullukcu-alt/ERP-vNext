using System.Text.RegularExpressions;using MongoDB.Driver;
namespace Diten.SupplyChainService.Persistence.Features.SandopPlans;
/// <summary>DL-4 plan status (pack §27.5, AA-11 / S-D3, GG-3). Only a sign-off on the plan's CURRENT snapshot can move it:
/// Rejected there rejects at once; Approved there approves when each of the five roles holds an active Approved on that
/// snapshot (this one included). A sign-off on an older snapshot is recorded and changes nothing.</summary>
public static class SandopPlanStatusRule
{ public static readonly IReadOnlyList<string> Roles=["DemandPlanning","SupplyPlanning","Finance","Operations","Executive"];
 public static string After(bool signedSnapshotIsCurrent,string decision,IReadOnlyCollection<string> approvedRolesOnCurrent)
 { if(!signedSnapshotIsCurrent)return "InReview";
  if(decision=="Rejected")return "Rejected";
  return decision=="Approved"&&Roles.All(approvedRolesOnCurrent.Contains)?"Approved":"InReview"; } }

/// <summary>DL-4 (pack §27.4 r8 F-5): the code of a duplicate-key sign-off. sandop_role_snapshot → SIGN_OFF_ALREADY_RECORDED;
/// sandop_actor_snapshot → SIGN_OFF_ALREADY_RECORDED when the same role already holds an active sign-off on the snapshot
/// (a double collision: the r1 answer wins), otherwise SIGN_OFF_SAME_ACTOR; an unknown index or a failed look-up → null
/// (the caller answers 503: a duplicate key of unknown origin is no evidence of a conflict).</summary>
public static class SandopSignOffConflict
{ static readonly Regex Index=new("index: (?<name>[A-Za-z0-9_]+) dup key",RegexOptions.CultureInvariant);
 public static string? IndexOf(Exception ex)=>ex is MongoWriteException w&&w.WriteError?.Message is { } m&&Index.Match(m) is {Success:true} hit?hit.Groups["name"].Value:null;
 public static string? Classify(string? index,bool? sameRoleExists)=>index switch
 { SandopSchema.RoleSnapshot=>"SIGN_OFF_ALREADY_RECORDED",
   SandopSchema.ActorSnapshot=>sameRoleExists switch{true=>"SIGN_OFF_ALREADY_RECORDED",false=>"SIGN_OFF_SAME_ACTOR",_=>null},
   _=>null }; }
