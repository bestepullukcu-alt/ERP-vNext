namespace Diten.SupplyChainService.Infrastructure.Features.SupplierPortal;

/// <summary>
/// MOD-0148 Supplier Portal — the two permission keys of pack §14 (P4, T-0148-V1-CAT-01). Only these two: there is no
/// <c>.review</c> key (pack §0.0 P4). The spelling must stay byte-equal to Auth's <c>ExplicitGrantOnlyPermissions</c>
/// (<c>SupplierPortalRead</c>, <c>SupplierPortalSubmit</c>), or Auth's ban on automatic grants would not cover these keys;
/// the manifest test measures that equality.
/// </summary>
public static class SupplierPortalPermissions
{
    public const string Read = "supplychain.supplier-portal.read";
    public const string Submit = "supplychain.supplier-portal.submit";
}
