using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Entities;

namespace Diten.InventoryService.Domain.Barcode.Entities;

/// <summary>What the parser read from the raw value (pack §4.2) — from MOD-0174's GS1 parser; MOD-0182 has no parser of its own.</summary>
public sealed class ScanParsed
{
    public ScanParsedKind Kind { get; set; }

    public string? Gtin { get; set; }

    public string? Lot { get; set; }

    /// <summary>The expiry as it stands in the code (YYMMDD).</summary>
    public string? ExpiryRaw { get; set; }

    public DateOnly? Expiry { get; set; }

    public string? Serial { get; set; }

    public string? Sscc { get; set; }
}

/// <summary>What the scanned value resolved to (pack §4.2). Codes and names are copied at scan time — a screen never shows an id.</summary>
public sealed class ScanResolved
{
    public Guid? LocationId { get; set; }

    public string? LocationCode { get; set; }

    public Guid? SkuId { get; set; }

    public Guid? ItemId { get; set; }

    public string? SkuLevel { get; set; }

    public string? SkuCode { get; set; }

    public string? SkuName { get; set; }

    public Guid? LotId { get; set; }

    public string? LotNumber { get; set; }

    public Guid? PackageId { get; set; }

    public string? PackageNumber { get; set; }
}

/// <summary>The work and the step a scan answers (pack §4.2).</summary>
public sealed class ScanContext
{
    public ScanContextKind Kind { get; set; }

    public Guid? RefId { get; set; }

    public string? LineRef { get; set; }

    public ScanStep Step { get; set; }
}

/// <summary>The reason of a typed-in value (pack §4.2, S-10).</summary>
public sealed class ScanManual
{
    public ManualReasonCode ReasonCode { get; set; }

    public string? Note { get; set; }
}

/// <summary>
/// MOD-0182 scan event (pack §3, §4.2, §8.3) — the Blueprint SoR object "scan events". INSERT-ONLY: nothing updates or deletes one (AC-8); an
/// override is its own <see cref="ScanOverride"/> record and the "overridden" view is joined at read time. It is not stock and carries no
/// quantity, no expected value and no balance (pack §2.3 rules 1 and 4). <see cref="EntityBase.Version"/> stays 0.
/// </summary>
public sealed class ScanEvent : EntityBase
{
    /// <summary>The client's id of the scans leading to one task-line confirmation; absent in a Query. The session belongs to its first event's user.</summary>
    public Guid? SessionId { get; set; }

    public Guid DeviceId { get; set; }

    public string DeviceNumber { get; set; } = string.Empty;

    public string DeviceName { get; set; } = string.Empty;

    public Guid WarehouseId { get; set; }

    public Guid UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public ScanSource Source { get; set; }

    /// <summary>Stored UNCHANGED — FNC1 / GS (U+001D) and a symbology identifier included (AC-10).</summary>
    public string RawValue { get; set; } = string.Empty;

    public ScanParsed Parsed { get; set; } = new();

    public ScanResolved Resolved { get; set; } = new();

    public ScanContext Context { get; set; } = new();

    public ScanOutcome Outcome { get; set; }

    /// <summary>A scan result code (<c>ScanReasonCodes</c>); null when accepted.</summary>
    public string? ReasonCode { get; set; }

    public bool Overridable { get; set; }

    public ScanManual? Manual { get; set; }

    /// <summary>Count context: the scanned SKU / lot is on none of the count's lines.</summary>
    public bool FoundStock { get; set; }

    /// <summary>The server's time — the only time that counts.</summary>
    public DateTimeOffset ReceivedAt { get; set; }

    /// <summary>The client's time; information only (a place for the offline-replay follow-up).</summary>
    public DateTimeOffset? CapturedAt { get; set; }

    public string IdempotencyKey { get; set; } = string.Empty;

    public string RequestFingerprint { get; set; } = string.Empty;

    public Guid CorrelationId { get; set; }

    /// <summary>The answer the first request got (status 201) — what a replay returns unchanged. No secret, no quantity.</summary>
    public string ResponseBody { get; set; } = string.Empty;
}

/// <summary>
/// A supervisor's override of ONE scan event (pack §4.3, §8.5). Insert-only; at most one per event (unique index). The event is not changed.
/// No PIN and nothing derived from it.
/// </summary>
public sealed class ScanOverride : EntityBase
{
    public Guid ScanId { get; set; }

    public string OverriddenReasonCode { get; set; } = string.Empty;

    public Guid SupervisorUserId { get; set; }

    public string SupervisorName { get; set; } = string.Empty;

    public Guid DeviceId { get; set; }

    public DateTimeOffset ApprovedAt { get; set; }

    public string? Note { get; set; }

    public Guid RequestedBy { get; set; }
}

/// <summary>
/// A FAILED override attempt's local trail (pack §4.3, §8.5; r4 F-5). Insert-only, written outside the override transaction (it stays although
/// the command answered 422 / 423). No PIN, no hash and nothing derived from the typed value; no central record.
/// </summary>
public sealed class ScanOverrideAttempt : EntityBase
{
    public Guid ScanId { get; set; }

    public Guid DeviceId { get; set; }

    public string DeviceNumber { get; set; } = string.Empty;

    public Guid AttemptedBy { get; set; }

    public string AttemptedByName { get; set; } = string.Empty;

    public Guid SupervisorUserId { get; set; }

    public string SupervisorName { get; set; } = string.Empty;

    public OverrideAttemptResult Result { get; set; }

    public int FailedAttemptsAfter { get; set; }

    public DateTimeOffset? LockedUntil { get; set; }

    public DateTimeOffset At { get; set; }
}
