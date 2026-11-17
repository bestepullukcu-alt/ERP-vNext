using System.Globalization;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices;
using Diten.InventoryService.Domain.Barcode.Entities;

namespace Diten.InventoryService.Application.Features.BarcodeScans;

// SCAN-BUNDLE v1 draft §3.3 – §3.8, §3.10 — every DTO of the DL-1 scan surface (Golden Slim: one models file). Empty optional members are not
// written (draft §1 rule 4). NO DTO here has an expected quantity, a bin stock total outside ScanQuerySummary, a PIN or an attempt count.

/// <summary>Draft §3.3 <c>parsed</c>.</summary>
public sealed record ScanParsedDto
{
    public required string Kind { get; init; }
    public string? Gtin { get; init; }
    public string? Lot { get; init; }
    public string? ExpiryRaw { get; init; }
    public string? Expiry { get; init; }
    public string? Serial { get; init; }
    public string? Sscc { get; init; }
}

/// <summary>Draft §3.3 <c>resolved</c> — codes and names, never only ids.</summary>
public sealed record ScanResolvedDto
{
    public string? LocationId { get; init; }
    public string? LocationCode { get; init; }
    public string? SkuId { get; init; }
    public string? ItemId { get; init; }
    public string? SkuLevel { get; init; }
    public string? SkuCode { get; init; }
    public string? SkuName { get; init; }
    public string? LotId { get; init; }
    public string? LotNumber { get; init; }
    public string? PackageId { get; init; }
    public string? PackageNumber { get; init; }
}

/// <summary>Draft §3.4 <c>buckets[]</c> — a status bucket and its on-hand quantity (decimal string).</summary>
public sealed record ScanStockBucketDto(string Status, string Quantity, string? BaseUomId);

/// <summary>Draft §3.4 <c>ScanQuerySummary</c> ("what is this?"). Under an open blind count the buckets are NOT written and the flag is.</summary>
public sealed record ScanQuerySummaryDto
{
    public required string Kind { get; init; }
    public string? Expiry { get; init; }
    public bool? Recalled { get; init; }
    public IReadOnlyList<ScanStockBucketDto>? Buckets { get; init; }
    public bool? QuantitiesHidden { get; init; }
    public string? HiddenReason { get; init; }
}

/// <summary>Draft §3.3 <c>ScanResult</c> — the answer of <c>recordScan</c> (HTTP 201 whatever the outcome).</summary>
public sealed record ScanResultDto
{
    public required string ScanId { get; init; }
    public required string Outcome { get; init; }
    public string? ReasonCode { get; init; }
    public required bool Overridable { get; init; }
    public required string Message { get; init; }
    public required ScanParsedDto Parsed { get; init; }
    public required ScanResolvedDto Resolved { get; init; }

    /// <summary>Count context only, and only when true.</summary>
    public bool? FoundStock { get; init; }

    /// <summary>Query context only.</summary>
    public ScanQuerySummaryDto? Query { get; init; }

    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.5 <c>context</c>.</summary>
public sealed record ScanContextDto(string Kind, string? RefId, string? LineRef, string Step);

/// <summary>Draft §3.5 <c>manual</c>.</summary>
public sealed record ScanManualDto(string ReasonCode, string? Note);

/// <summary>Draft §3.5 <c>override</c> — the supervisor's override joined to the event at read time. No PIN.</summary>
public sealed record ScanOverrideDto
{
    public required string OverriddenReasonCode { get; init; }
    public required string SupervisorUserId { get; init; }
    public required string SupervisorName { get; init; }
    public required string DeviceId { get; init; }
    public required string ApprovedAt { get; init; }
    public string? Note { get; init; }
}

/// <summary>Draft §3.5 <c>ScanEvent</c>.</summary>
public sealed record ScanEventDto
{
    public required string ScanId { get; init; }
    public string? SessionId { get; init; }
    public required string DeviceId { get; init; }
    public required string DeviceNumber { get; init; }
    public required string DeviceName { get; init; }
    public required string WarehouseId { get; init; }
    public required string UserId { get; init; }
    public required string UserName { get; init; }
    public required string Source { get; init; }
    public required string RawValue { get; init; }
    public required ScanParsedDto Parsed { get; init; }
    public required ScanResolvedDto Resolved { get; init; }
    public required ScanContextDto Context { get; init; }
    public required string Outcome { get; init; }
    public string? ReasonCode { get; init; }
    public required bool Overridable { get; init; }
    public ScanManualDto? Manual { get; init; }
    public required string ReceivedAt { get; init; }
    public string? CapturedAt { get; init; }
    public ScanOverrideDto? Override { get; init; }

    /// <summary>Only on the single-event read: every failed override attempt of the event, oldest first.</summary>
    public IReadOnlyList<ScanOverrideAttemptDto>? OverrideAttempts { get; init; }

    /// <summary>Only on the single-event read.</summary>
    public string? ContractVersion { get; init; }
}

/// <summary>Draft §3.7 <c>ScanOverrideResult</c>.</summary>
public sealed record ScanOverrideResultDto
{
    public required string ScanId { get; init; }
    public required ScanOverrideDto Override { get; init; }
    public required string Message { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.12 page of scan events.</summary>
public sealed record ScanEventPageDto(IReadOnlyList<ScanEventDto> Items, long Total, int Page, int PageSize)
{
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.8 <c>ScanEventDashboard</c> — computed at read time.</summary>
public sealed record ScanEventDashboardDto
{
    public required string WarehouseId { get; init; }
    public required string From { get; init; }
    public required string To { get; init; }
    public required long ScanCount { get; init; }
    public required long RejectedCount { get; init; }
    public required decimal RejectRatePercent { get; init; }
    public string? TopRejectReason { get; init; }
    public required long ManualCount { get; init; }
    public required decimal ManualRatePercent { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.10 <c>SupervisorPin</c> — the dates only; never the PIN, its hash, its salt or its counter.</summary>
public sealed record SupervisorPinDto
{
    public required string SetAt { get; init; }
    public required string ExpiresAt { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>
/// Draft §3.13 <c>SupervisorPinStatus</c> (<c>getSupervisorPinStatus</c>) — the caller's own PIN dates. The closed list: these four optional
/// members and the contract version. The type has no place for the PIN, its hash, its salt, its rounds, its counter or its version.
/// </summary>
public sealed record SupervisorPinStatusDto
{
    public string? SetAt { get; init; }
    public string? ExpiresAt { get; init; }
    public string? LockedUntil { get; init; }
    public string? LastLockedUntil { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>The scan body as it arrived (draft §4.1 <c>recordScan</c>).</summary>
public sealed record RecordScanInput(Guid? SessionId, Guid? WarehouseId, string? Source, string? RawValue, string? ContextKind, Guid? RefId, string? LineRef,
    string? Step, bool HasManual, string? ManualReasonCode, string? ManualNote, string? CapturedAt);

/// <summary>The override body as it arrived (draft §4.1 <c>overrideScan</c>).</summary>
public sealed record OverrideScanInput(Guid? SupervisorUserId, string? Pin, string? Note)
{
    /// <summary>The PIN is never printed (CT FIX-01).</summary>
    public override string ToString() => $"{nameof(OverrideScanInput)} {{ SupervisorUserId = {SupervisorUserId}, Pin = ***, Note = {Note} }}";
}

/// <summary>Stored scan records → wire.</summary>
public static class BarcodeScanReads
{
    public static ScanParsedDto Parsed(ScanParsed p) => new()
    {
        Kind = p.Kind.ToString(),
        Gtin = p.Gtin,
        Lot = p.Lot,
        ExpiryRaw = p.ExpiryRaw,
        Expiry = p.Expiry?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        Serial = p.Serial,
        Sscc = p.Sscc
    };

    public static ScanResolvedDto Resolved(ScanResolved r) => new()
    {
        LocationId = r.LocationId?.ToString("D"),
        LocationCode = r.LocationCode,
        SkuId = r.SkuId?.ToString("D"),
        ItemId = r.ItemId?.ToString("D"),
        SkuLevel = r.SkuLevel,
        SkuCode = r.SkuCode,
        SkuName = r.SkuName,
        LotId = r.LotId?.ToString("D"),
        LotNumber = r.LotNumber,
        PackageId = r.PackageId?.ToString("D"),
        PackageNumber = r.PackageNumber
    };

    public static ScanOverrideDto Override(ScanOverride o) => new()
    {
        OverriddenReasonCode = o.OverriddenReasonCode,
        SupervisorUserId = o.SupervisorUserId.ToString("D"),
        SupervisorName = o.SupervisorName,
        DeviceId = o.DeviceId.ToString("D"),
        ApprovedAt = BarcodeSupport.Wire(o.ApprovedAt),
        Note = o.Note
    };

    public static ScanEventDto Event(ScanEvent s, ScanOverride? scanOverride, IReadOnlyList<ScanOverrideAttempt>? attempts = null, bool single = false) => new()
    {
        ScanId = s.Id.ToString("D"),
        SessionId = s.SessionId?.ToString("D"),
        DeviceId = s.DeviceId.ToString("D"),
        DeviceNumber = s.DeviceNumber,
        DeviceName = s.DeviceName,
        WarehouseId = s.WarehouseId.ToString("D"),
        UserId = s.UserId.ToString("D"),
        UserName = s.UserName,
        Source = s.Source.ToString(),
        RawValue = s.RawValue,
        Parsed = Parsed(s.Parsed),
        Resolved = Resolved(s.Resolved),
        Context = new ScanContextDto(s.Context.Kind.ToString(), s.Context.RefId?.ToString("D"), s.Context.LineRef, s.Context.Step.ToString()),
        Outcome = s.Outcome.ToString(),
        ReasonCode = s.ReasonCode,
        Overridable = s.Overridable,
        Manual = s.Manual is null ? null : new ScanManualDto(s.Manual.ReasonCode.ToString(), s.Manual.Note),
        ReceivedAt = BarcodeSupport.Wire(s.ReceivedAt),
        CapturedAt = BarcodeSupport.Wire(s.CapturedAt),
        Override = scanOverride is null ? null : Override(scanOverride),
        OverrideAttempts = attempts?.Select(ScanDeviceReads.Attempt).ToList(),
        ContractVersion = single ? BarcodeContract.ContractVersion : null
    };

    /// <summary>A rate in percent with one decimal; 0 when there is nothing to divide by.</summary>
    public static decimal Rate(long part, long whole) => whole == 0 ? 0m : Math.Round(part * 100m / whole, 1, MidpointRounding.AwayFromZero);
}
