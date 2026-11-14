using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Common.Upstream;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Rules;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;

namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;

/// <summary>
/// The reads a MOD-0179 command needs before it writes (pack §4.1, §4.10, §8.10.1, §12): the business partner in MDM (read-only port), the
/// warehouses in LOCATION (Find-only reader) and a SKU in PRODUCT-MASTER. Read only — each answers the value or the refusal.
/// </summary>
public sealed class ThirdPartyChecks
{
    private static readonly SkuLevel[] SkuLevels = Enum.GetValues<SkuLevel>();

    private readonly IBusinessPartnerDirectory _partners;
    private readonly IThirdPartyWarehouseReader _warehouses;
    private readonly IProductMasterClient _products;
    private readonly ThirdPartySupport _support;

    public ThirdPartyChecks(IBusinessPartnerDirectory partners, IThirdPartyWarehouseReader warehouses, IProductMasterClient products, ThirdPartySupport support)
    {
        _partners = partners;
        _warehouses = warehouses;
        _products = products;
        _support = support;
    }

    /// <summary>
    /// The business partner a link may be created for (pack §4.1, AC-2): known (else 404), ACTIVE and holding the role
    /// <c>ThirdPartyLogistics</c> (else 422 <c>TPL_PARTNER_NOT_3PL</c>); 503 <c>TPL_MDM_UNAVAILABLE</c> when MDM cannot be read.
    /// </summary>
    public async Task<(BusinessPartnerView? Partner, Response<T>? Refusal)> LinkablePartnerAsync<T>(Guid businessPartnerId, CancellationToken ct)
    {
        BusinessPartnerView? partner;
        try
        {
            partner = await _partners.GetAsync(businessPartnerId, ct);
        }
        catch (BusinessPartnerDirectoryUnavailableException)
        {
            return (null, _support.Fail<T>(ThirdPartyErrorCodes.MdmUnavailable, 503));
        }

        if (partner is null) return (null, _support.NotFound<T>());
        var linkable = string.Equals(partner.Status, ThirdPartyContract.BusinessPartnerActive, StringComparison.Ordinal)
                       && partner.Roles.Contains(ThirdPartyContract.BusinessPartnerRole, StringComparer.Ordinal);
        return linkable ? (partner, null) : (null, _support.Fail<T>(ThirdPartyErrorCodes.PartnerNot3Pl, 422));
    }

    /// <summary>The master data for display; null when it is unknown there or cannot be read (the caller shows the code and a badge).</summary>
    public async Task<BusinessPartnerView?> MasterForDisplayAsync(Guid businessPartnerId, CancellationToken ct)
    {
        try
        {
            return await _partners.GetAsync(businessPartnerId, ct);
        }
        catch (BusinessPartnerDirectoryUnavailableException)
        {
            return null;
        }
    }

    /// <summary>The LOCATION view of the warehouses (for a DTO); a warehouse that is no longer readable is absent.</summary>
    public Task<IReadOnlyDictionary<Guid, ThirdPartyWarehouseView>> WarehouseViewsAsync(IReadOnlyCollection<Guid> warehouseIds, CancellationToken ct)
        => _warehouses.WarehousesAsync(warehouseIds, ct);

    /// <summary>
    /// The warehouses a partner may be linked to (pack §4.1, §8.10.1; AC-3, AC-61): each is an ACTIVE warehouse of the company in operating
    /// mode <c>external-integrated</c> (else 422 <c>TPL_WAREHOUSE_NOT_EXTERNAL</c>) with EXACTLY ONE active stockable location under it
    /// (else 422 <c>TPL_WAREHOUSE_STOCK_LOCATION</c>).
    /// </summary>
    public async Task<(IReadOnlyDictionary<Guid, ThirdPartyWarehouseView>? Warehouses, Response<T>? Refusal)> LinkableWarehousesAsync<T>(
        IReadOnlyList<Guid> warehouseIds, CancellationToken ct)
    {
        var found = await _warehouses.WarehousesAsync(warehouseIds, ct);
        foreach (var id in warehouseIds)
        {
            if (!found.TryGetValue(id, out var warehouse) || !warehouse.IsActive
                || !string.Equals(warehouse.OperatingMode, LocationHierarchyRules.OperatingModeExternalIntegrated, StringComparison.Ordinal))
            {
                return (null, _support.Fail<T>(ThirdPartyErrorCodes.WarehouseNotExternal, 422, new Dictionary<string, object?> { ["warehouseId"] = id.ToString("D") }));
            }

            if (!ThirdPartyLocationRule.IsValid(warehouse.StockLocationIds.Count))
            {
                return (null, _support.Fail<T>(ThirdPartyErrorCodes.WarehouseStockLocation, 422, new Dictionary<string, object?>
                {
                    ["warehouseId"] = id.ToString("D"), ["stockLocationCount"] = warehouse.StockLocationIds.Count
                }));
            }
        }

        return (found, null);
    }

    /// <summary>
    /// The display code of the SKU an SKU mapping names (CT decision B-8): the SKU in PRODUCT-MASTER at any level, or 422
    /// <c>TPL_MAPPING_REF_UNKNOWN</c>; 503 <c>TPL_INVENTORY_UNAVAILABLE</c> when PRODUCT-MASTER cannot be read.
    /// </summary>
    public async Task<(string? Display, Response<T>? Refusal)> SkuAsync<T>(Guid skuId, CancellationToken ct)
    {
        try
        {
            foreach (var level in SkuLevels)
            {
                if (await _products.GetSkuAsync(skuId, level, ct) is { } sku) return (sku.CanonicalCode ?? sku.Name ?? skuId.ToString("D"), null);
            }
        }
        catch (ProductMasterUnavailableException)
        {
            return (null, _support.Unavailable<T>());
        }

        return (null, _support.Fail<T>(ThirdPartyErrorCodes.MappingRefUnknown, 422));
    }
}
