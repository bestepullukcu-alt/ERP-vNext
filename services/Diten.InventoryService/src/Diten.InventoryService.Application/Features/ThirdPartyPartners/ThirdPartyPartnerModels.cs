using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners;

// 3PL-BUNDLE v1 draft §3.1, §3.4 — every DTO of the DL-1 partner surface (Golden Slim: one models file). Empty optional members are not
// written (the service's serializer skips nulls). No DTO here has a member for a name, an address, a contact or a tax number of the
// business partner other than the display name read from MDM at read time — and none for a stock figure.

/// <summary>Draft §3.1 <c>ThirdPartyWarehouse</c> — a linked warehouse with its location rule, computed at read time.</summary>
public sealed record ThirdPartyWarehouseDto
{
    public required string WarehouseId { get; init; }
    public string? WarehouseCode { get; init; }
    public string? WarehouseName { get; init; }
    public required string LocationRule { get; init; }
    public string? StockLocationId { get; init; }
}

/// <summary>Draft §3.1 <c>ThirdPartyThresholds</c>.</summary>
public sealed record ThirdPartyThresholdsDto
{
    public required int ShipmentConfirmMaxMinutes { get; init; }
    public required int ReceiptConfirmMaxMinutes { get; init; }
    public required int StockReportMaxAgeHours { get; init; }
    public string? StockReportExpectedLocalTime { get; init; }
    public required decimal ErrorRateTargetPercent { get; init; }
}

/// <summary>Draft §3.1 <c>ThirdPartyPartner</c>.</summary>
public sealed record ThirdPartyPartnerDto
{
    public required string PartnerId { get; init; }
    public required string BusinessPartnerId { get; init; }
    public required string PartnerCode { get; init; }

    /// <summary>Only on the single-partner read: the business partner's display name, read from MDM (never stored here).</summary>
    public string? DisplayName { get; init; }

    /// <summary>Only on the single-partner read: <c>Available</c> | <c>Unavailable</c>.</summary>
    public string? MasterData { get; init; }

    public required IReadOnlyList<ThirdPartyWarehouseDto> Warehouses { get; init; }
    public required string ResponsibleUserId { get; init; }
    public string? ResponsibleUserName { get; init; }
    public string? ContractNote { get; init; }
    public required string Status { get; init; }
    public string? StatusReason { get; init; }
    public string? StatusChangedAt { get; init; }
    public string? StatusChangedBy { get; init; }
    public required ThirdPartyThresholdsDto Thresholds { get; init; }
    public required string CreatedBy { get; init; }
    public required string CreatedByName { get; init; }
    public required string CreatedAt { get; init; }
    public string? UpdatedAt { get; init; }
    public required int Version { get; init; }
    public string ContractVersion { get; init; } = ThirdPartyContract.ContractVersion;
}

/// <summary>Draft §3.4 page of partners.</summary>
public sealed record ThirdPartyPartnerPageDto(IReadOnlyList<ThirdPartyPartnerDto> Items, long Total, int Page, int PageSize)
{
    public string ContractVersion { get; init; } = ThirdPartyContract.ContractVersion;
}

/// <summary>The link form as it arrived (draft §4.1 <c>createThirdPartyPartner</c> / <c>updateThirdPartyPartner</c>).</summary>
public sealed record ThirdPartyPartnerFormInput(Guid? BusinessPartnerId, IReadOnlyList<Guid>? WarehouseIds, Guid? ResponsibleUserId, string? ResponsibleUserName,
    string? ContractNote);

/// <summary>The thresholds as they arrived (draft §4.1 <c>updateThirdPartyThresholds</c>): every member named.</summary>
public sealed record ThirdPartyThresholdsInput(int ShipmentConfirmMaxMinutes, int ReceiptConfirmMaxMinutes, int StockReportMaxAgeHours,
    string? StockReportExpectedLocalTime, decimal ErrorRateTargetPercent);

/// <summary>Stored partner → wire.</summary>
public static class ThirdPartyPartnerReads
{
    public static ThirdPartyPartnerDto Dto(ThirdPartyPartner p, IReadOnlyDictionary<Guid, ThirdPartyWarehouseView> warehouses, string? displayName = null,
        string? masterData = null) => new()
    {
        PartnerId = p.Id.ToString("D"),
        BusinessPartnerId = p.BusinessPartnerId.ToString("D"),
        PartnerCode = p.PartnerCode,
        DisplayName = displayName,
        MasterData = masterData,
        Warehouses = p.WarehouseIds.Select(id => Warehouse(id, warehouses.TryGetValue(id, out var view) ? view : null)).ToList(),
        ResponsibleUserId = p.ResponsibleUserId.ToString("D"),
        ResponsibleUserName = p.ResponsibleUserName,
        ContractNote = p.ContractNote,
        Status = p.Status.ToString(),
        StatusReason = p.StatusReason,
        StatusChangedAt = ThirdPartySupport.Wire(p.StatusChangedAt),
        StatusChangedBy = p.StatusChangedBy?.ToString("D"),
        Thresholds = new ThirdPartyThresholdsDto
        {
            ShipmentConfirmMaxMinutes = p.Thresholds.ShipmentConfirmMaxMinutes,
            ReceiptConfirmMaxMinutes = p.Thresholds.ReceiptConfirmMaxMinutes,
            StockReportMaxAgeHours = p.Thresholds.StockReportMaxAgeHours,
            StockReportExpectedLocalTime = p.Thresholds.StockReportExpectedLocalTime,
            ErrorRateTargetPercent = p.Thresholds.ErrorRateTargetPercent
        },
        CreatedBy = p.CreatedBy.ToString("D"),
        CreatedByName = p.CreatedByName,
        CreatedAt = ThirdPartySupport.Wire(p.CreatedAt),
        UpdatedAt = ThirdPartySupport.Wire(p.UpdatedAt),
        Version = p.Version
    };

    /// <summary>A linked warehouse and its location rule NOW (pack §8.10.1): a warehouse LOCATION no longer shows counts as "no stock location".</summary>
    private static ThirdPartyWarehouseDto Warehouse(Guid id, ThirdPartyWarehouseView? view)
    {
        var state = ThirdPartyLocationRule.Evaluate(view?.StockLocationIds.Count ?? 0);
        return new ThirdPartyWarehouseDto
        {
            WarehouseId = id.ToString("D"),
            WarehouseCode = view?.Code,
            WarehouseName = view?.Name,
            LocationRule = state.ToString(),
            StockLocationId = state == Domain.ThirdPartyLogistics.Enums.ThirdPartyLocationRuleState.Valid ? view!.StockLocationIds[0].ToString("D") : null
        };
    }
}
