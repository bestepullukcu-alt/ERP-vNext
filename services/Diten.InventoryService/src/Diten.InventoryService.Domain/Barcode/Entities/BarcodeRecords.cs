using Diten.InventoryService.Domain.Entities;

namespace Diten.InventoryService.Domain.Barcode.Entities;

/// <summary>
/// A supervisor's PIN (pack §4.3, §8.5; Q-4 = A) — one per user and company. Only the PBKDF2-SHA256 hash, its salt and its iteration count are
/// stored. <see cref="FailedAttempts"/> / <see cref="LockedUntil"/> change only by the single-document atomic writes of an override attempt;
/// they never raise <see cref="EntityBase.Version"/>. The PIN and its hash appear in no answer, log, trace, audit record or idempotency record.
/// </summary>
public sealed class SupervisorPin : EntityBase
{
    public Guid UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string PinHash { get; set; } = string.Empty;

    public string Salt { get; set; } = string.Empty;

    public int Iterations { get; set; }

    public DateTimeOffset SetAt { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }

    public int FailedAttempts { get; set; }

    public DateTimeOffset? LockedUntil { get; set; }
}

/// <summary>The company's MOD-0182 setting (pack §4.4) — one per company, compare-and-set on <see cref="EntityBase.Version"/>. DL-1 members + DL-3's list.</summary>
public sealed class BarcodeSettings : EntityBase
{
    public int SilentDeviceHours { get; set; }

    public int LowBatteryPercent { get; set; }

    public int PinMaxAttempts { get; set; }

    public int PinLockMinutes { get; set; }

    public int PinValidityDays { get; set; }

    public int ScanSessionMaxMinutes { get; set; }

    /// <summary>
    /// DL-3 (pack §4.4, Q-9 = A): the company's warehouses where a MOD-0178 / MOD-0181 confirmation needs a scan session. Empty by default (no
    /// warehouse is scan-required); a record written before DL-3 has none stored and reads as empty.
    /// </summary>
    public List<Guid> ScanRequiredWarehouseIds { get; set; } = [];
}

/// <summary>
/// The idempotency record of every MOD-0182 write command EXCEPT the scan (its key is on the event) and the heartbeat (none) — pack §4.11,
/// §8.1 (r4 F-4). Insert-only, written in the command's own transaction: a failed command leaves none. It carries NO secret:
/// <see cref="ResponseBody"/> is the secret-free answer and <see cref="RequestFingerprint"/> never includes a PIN.
/// </summary>
public sealed class BarcodeCommandRequest : EntityBase
{
    /// <summary>The SCAN-BUNDLE operationId (e.g. <c>registerScanDevice</c>, <c>overrideScan</c>).</summary>
    public string RequestOp { get; set; } = string.Empty;

    public Guid ActorUserId { get; set; }

    public string IdempotencyKey { get; set; } = string.Empty;

    public string RequestFingerprint { get; set; } = string.Empty;

    public Guid? TargetId { get; set; }

    public int ResponseStatus { get; set; }

    public string ResponseBody { get; set; } = string.Empty;
}

