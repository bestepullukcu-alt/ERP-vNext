namespace Diten.SupplyChainService.Infrastructure.Features.SandopPlans;
// DL-4 (pack §27.6 step 2): an endpoint may be opened by any one of several keys — recordSandopSignOff takes
// .sign-off.record or any of the five role keys. The other five endpoints keep their single key.
[AttributeUsage(AttributeTargets.Method)]
public sealed class SandopPermissionAttribute(params string[] permissions):Attribute
{ public IReadOnlyList<string> Permissions {get;}=permissions; }
