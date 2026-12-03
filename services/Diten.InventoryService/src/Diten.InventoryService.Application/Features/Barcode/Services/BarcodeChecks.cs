using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Common.Upstream;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Repositories;
using Diten.InventoryService.Domain.Warehouse.Rules;

namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>
/// The reads a device registration needs (pack §8.2, §8.13, §12): the warehouse in LOCATION, the company's code prefix from MDM and the
/// device number from MOD-0178's temporary counter (type DVC — MOD-0182 writes no counter of its own, AC-24). Read only.
/// </summary>
public sealed class BarcodeChecks
{
    private readonly ILocationRepository _locations;
    private readonly ILegalEntityMasterClient _legalEntities;
    private readonly IWarehouseRecordCodeAllocator _numbers;
    private readonly BarcodeSupport _support;

    public BarcodeChecks(ILocationRepository locations, ILegalEntityMasterClient legalEntities, IWarehouseRecordCodeAllocator numbers, BarcodeSupport support)
    {
        _locations = locations;
        _legalEntities = legalEntities;
        _numbers = numbers;
        _support = support;
    }

    /// <summary>The company's ACTIVE warehouse, or the refusal: 422 <c>UNKNOWN_LOCATION</c>; 503 when LOCATION cannot be read.</summary>
    public async Task<(Location? Warehouse, Response<T>? Refusal)> WarehouseAsync<T>(Guid warehouseId, CancellationToken ct)
    {
        Location? node;
        try
        {
            node = await _locations.FindAsync(warehouseId, ct);
        }
        catch (Exception ex) when (ex is TimeoutException or BarcodeStoreUnavailableException || ex.GetType().Namespace?.StartsWith("MongoDB", StringComparison.Ordinal) == true)
        {
            return (null, _support.Unavailable<T>());
        }

        return node is { IsDeleted: false, Type: LocationType.Warehouse, Status: LocationStatus.Active }
            ? (node, null)
            : (null, _support.Fail<T>(InventoryErrorCodes.UnknownLocation, 422, new Dictionary<string, object?> { ["locationId"] = warehouseId.ToString("D") }));
    }

    /// <summary>The company prefix (MDM legal-entity <c>Code</c>, <c>^[A-Z]{2,5}$</c>) or the refusal.</summary>
    public async Task<(string? Code, Response<T>? Refusal)> CompanyCodeAsync<T>(CancellationToken ct)
    {
        LegalEntityName? company;
        try
        {
            company = await _legalEntities.GetLegalEntityNameAsync(_support.LegalEntityId, ct);
        }
        catch (LegalEntityMasterUnavailableException)
        {
            company = null;
        }

        if (company is null) return (null, _support.Fail<T>(InventoryErrorCodes.LegalEntityMasterUnavailable, 503));
        return WarehouseRecordCodeRules.IsValidCompanyCode(company.Code)
            ? (company.Code, null)
            : (null, _support.Fail<T>(BarcodeErrorCodes.CompanyCodeInvalid, 422, new Dictionary<string, object?> { ["companyCode"] = company.Code }));
    }

    /// <summary>The next device number, <c>{COMPANY}-DVC-{000001}</c>, from MOD-0178's counter — or 503 (no device is created).</summary>
    public async Task<(string? Number, Response<T>? Refusal)> DeviceNumberAsync<T>(string companyCode, CancellationToken ct)
    {
        try
        {
            return (await _numbers.NextAsync(companyCode, BarcodeContract.DeviceRecordType, ct), null);
        }
        catch (Exception ex) when (ex is WarehouseRecordCodeUnavailableException or ArgumentException)
        {
            return (null, _support.Fail<T>(BarcodeErrorCodes.RecordCodeUnavailable, 503));
        }
    }

    /// <summary>The next label print job number, <c>{COMPANY}-LBL-{000001}</c>, from MOD-0178's counter (X-4) — or 503 (no job is written).</summary>
    public async Task<(string? Number, Response<T>? Refusal)> LabelNumberAsync<T>(string companyCode, CancellationToken ct)
    {
        try
        {
            return (await _numbers.NextAsync(companyCode, BarcodeContract.LabelRecordType, ct), null);
        }
        catch (Exception ex) when (ex is WarehouseRecordCodeUnavailableException or ArgumentException)
        {
            return (null, _support.Fail<T>(BarcodeErrorCodes.RecordCodeUnavailable, 503));
        }
    }
}
