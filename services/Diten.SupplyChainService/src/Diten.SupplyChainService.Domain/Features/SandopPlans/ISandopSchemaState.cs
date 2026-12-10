namespace Diten.SupplyChainService.Domain.Features.SandopPlans;
/// <summary>DL-4 (pack §27.4, r8 F-3): whether the S&amp;OP schema (indexes and the GG-2 migration) is fully installed.
/// While it is not, the six S&amp;OP operations answer 503 DEPENDENCY_UNAVAILABLE; the rest of the service is unaffected.</summary>
public interface ISandopSchemaState { bool IsAvailable {get;} }
