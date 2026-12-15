using System.Text.Json;
namespace Diten.SupplyChainService.Application.Features.SandopPlans;
/// <summary>DL-4 (pack §27.3, S-D1): the role in a valid RecordSignOffRequest body must be one the caller may sign for.
/// The role set comes from the token alone (gate); the body, another service or a cache is never its source.</summary>
public static class SandopSignOffAuthorization
{ public static bool Allows(IReadOnlySet<string>? roles,JsonElement body)=>
   roles is {Count:>0}&&body.TryGetProperty("role",out var role)&&role.ValueKind==JsonValueKind.String&&roles.Contains(role.GetString()!); }
