using Diten.SupplyChainService.Application.Features.SupplierPerformance;
namespace Diten.SupplyChainService.Api.Features.SupplierPerformance;

/// <summary>
/// Endpoint metadata only, no authorization: the non-disclosing 404 code of MOD-0147 §0.5 stages 3a / 3b — the operation's declared
/// 404 object. An action without it answers NOT_FOUND (the lists). The permission comes from [HasPermission], never from here.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class SupplierPerformanceScopeNotFoundAttribute(string code) : Attribute
{
    public string Code { get; } = code;
    public static string For(Endpoint endpoint) =>
        endpoint.Metadata.GetMetadata<SupplierPerformanceScopeNotFoundAttribute>()?.Code ?? SupplierPerformanceErrorCodes.NotFound;
}
