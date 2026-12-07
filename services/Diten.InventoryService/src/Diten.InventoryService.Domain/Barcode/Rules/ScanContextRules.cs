using Diten.InventoryService.Domain.Barcode.Enums;

namespace Diten.InventoryService.Domain.Barcode.Rules;

/// <summary>A scan's verdict: the outcome, its reason code (null when accepted) and whether a supervisor PIN may override it.</summary>
public sealed record ScanVerdict(ScanOutcome Outcome, string? ReasonCode, bool Overridable)
{
    public static readonly ScanVerdict Accepted = new(ScanOutcome.Accepted, null, false);

    public bool IsAccepted => Outcome == ScanOutcome.Accepted;
}

/// <summary>
/// MOD-0182 context comparison and overridability (pack §8.4, §8.5; SCAN-BUNDLE draft §6.3, §6.5) — pure. The handlers read the context and the
/// scanned object; these rules decide. Overridability is ONE matrix: v1's only overridable result is a Putaway WRONG_LOCATION warning (Q-3 = A).
/// </summary>
public static class ScanContextRules
{
    private static readonly IReadOnlyDictionary<ScanContextKind, IReadOnlySet<ScanStep>> Steps = new Dictionary<ScanContextKind, IReadOnlySet<ScanStep>>
    {
        [ScanContextKind.Putaway] = new HashSet<ScanStep> { ScanStep.Product, ScanStep.Lot, ScanStep.Location },
        [ScanContextKind.Pick] = new HashSet<ScanStep> { ScanStep.Location, ScanStep.Product, ScanStep.Lot, ScanStep.Serial },
        [ScanContextKind.Count] = new HashSet<ScanStep> { ScanStep.Location, ScanStep.Product, ScanStep.Lot },
        [ScanContextKind.Pack] = new HashSet<ScanStep> { ScanStep.Product, ScanStep.Lot, ScanStep.Package },
        [ScanContextKind.Query] = new HashSet<ScanStep> { ScanStep.Location, ScanStep.Product, ScanStep.Lot }
    };

    /// <summary>Is <paramref name="step"/> a step of <paramref name="kind"/> (draft §6.3)?</summary>
    public static bool IsStepOf(ScanContextKind kind, ScanStep step) => Steps[kind].Contains(step);

    /// <summary>A Query carries no session, no work reference and no line; every other context needs the session and the reference.</summary>
    public static bool NeedsWork(ScanContextKind kind) => kind != ScanContextKind.Query;

    /// <summary>
    /// THE overridability matrix (pack §8.5; AC-11, AC-12, AC-13): true only for Putaway × WRONG_LOCATION × Warning. Every other cell is false —
    /// Pick never, DIFFERENT_LOT / LOT_EXPIRED / LOT_RECALLED never, a Rejected WRONG_LOCATION never.
    /// </summary>
    public static bool IsOverridable(ScanContextKind kind, ScanOutcome outcome, string? reasonCode)
        => kind == ScanContextKind.Putaway && outcome == ScanOutcome.Warning && reasonCode == ScanReasonCodes.WrongLocation;

    private static ScanVerdict Verdict(ScanContextKind kind, ScanOutcome outcome, string reasonCode)
        => new(outcome, reasonCode, IsOverridable(kind, outcome, reasonCode));

    public static ScanVerdict Rejected(ScanContextKind kind, string reasonCode) => Verdict(kind, ScanOutcome.Rejected, reasonCode);

    public static ScanVerdict Warning(ScanContextKind kind, string reasonCode) => Verdict(kind, ScanOutcome.Warning, reasonCode);

    /// <summary>
    /// Putaway target bin (pack §8.4; r4 CT decision). <paramref name="passesTargetRules"/> = MOD-0178's own target checks accept the scanned
    /// bin. With a suggestion: the suggested bin is accepted; another bin that passes is the overridable warning; one that does not pass is
    /// rejected (an override cannot allow a target MOD-0178 would refuse). Without a suggestion: a passing bin is accepted, any other rejected.
    /// </summary>
    public static ScanVerdict PutawayLocation(Guid? suggestedLocationId, Guid scannedLocationId, bool passesTargetRules)
    {
        if (!passesTargetRules) return Rejected(ScanContextKind.Putaway, ScanReasonCodes.WrongLocation);
        if (suggestedLocationId is null || suggestedLocationId == scannedLocationId) return ScanVerdict.Accepted;
        return Warning(ScanContextKind.Putaway, ScanReasonCodes.WrongLocation);
    }

    /// <summary>Pick source bin (pack §8.4): another bin than the task's source is rejected and can never be overridden (Q-3 = A).</summary>
    public static ScanVerdict PickLocation(Guid sourceLocationId, Guid scannedLocationId)
        => sourceLocationId == scannedLocationId ? ScanVerdict.Accepted : Rejected(ScanContextKind.Pick, ScanReasonCodes.WrongLocation);

    /// <summary>Count bin (pack §8.4): a bin outside the count's scope is rejected.</summary>
    public static ScanVerdict CountLocation(bool inScope)
        => inScope ? ScanVerdict.Accepted : Rejected(ScanContextKind.Count, ScanReasonCodes.WrongLocation);

    /// <summary>
    /// Product identity (pack §8.3, §8.4; r4 F-7). A GS1 string without a product identifier on the Product step is REJECTED
    /// PRODUCT_NOT_VERIFIABLE (a logistic label — never accepted, even with the expected lot). With one: the expected SKU's master-data GTIN
    /// must equal it (WRONG_PRODUCT otherwise); an expected SKU without a master-data GTIN is the informational WARNING.
    /// </summary>
    public static ScanVerdict Product(ScanContextKind kind, string? scannedGtin, string? expectedGtin)
    {
        if (string.IsNullOrEmpty(scannedGtin)) return Rejected(kind, ScanReasonCodes.ProductNotVerifiable);
        if (string.IsNullOrEmpty(expectedGtin)) return Warning(kind, ScanReasonCodes.ProductNotVerifiable);
        return string.Equals(scannedGtin, expectedGtin, StringComparison.Ordinal) ? ScanVerdict.Accepted : Rejected(kind, ScanReasonCodes.WrongProduct);
    }

    /// <summary>
    /// Lot gates in their binding order (pack §8.3, §8.4): recall → expiry → code-vs-record expiry mismatch → the context's lot. None can be
    /// overridden — DIFFERENT_LOT in no context (Q-3 confirmation).
    /// </summary>
    public static ScanVerdict Lot(ScanContextKind kind, bool recalled, bool expired, bool expiryMismatch, bool matchesContextLot)
    {
        // Owner decision 2026-11-13 (CT FIX-01): a COUNT counts what is on the shelf — an expired or recalled lot is not refused there; the
        // scan is taken and carries the same code as a warning. Putaway / Pick / Pack refuse it as before.
        if (recalled) return kind == ScanContextKind.Count ? Warning(kind, ScanReasonCodes.LotRecalled) : Rejected(kind, ScanReasonCodes.LotRecalled);
        if (expired) return kind == ScanContextKind.Count ? Warning(kind, ScanReasonCodes.LotExpired) : Rejected(kind, ScanReasonCodes.LotExpired);
        if (expiryMismatch) return Rejected(kind, ScanReasonCodes.LotDataMismatch);
        return matchesContextLot ? ScanVerdict.Accepted : Rejected(kind, ScanReasonCodes.DifferentLot);
    }

    /// <summary>The same serial a second time in one session (pack §8.4): a warning that cannot be overridden; the second scan does not count.</summary>
    public static ScanVerdict Serial(ScanContextKind kind, bool seenInSession)
        => seenInSession ? Warning(kind, ScanReasonCodes.SerialDuplicate) : ScanVerdict.Accepted;

    /// <summary>
    /// The device's state as a scan result (pack §8.2): a Pending or Blocked device's scan IS written, rejected; a device bound to a warehouse
    /// scanning in another one is rejected. null = the device may scan here.
    /// </summary>
    public static ScanVerdict? Device(ScanContextKind kind, ScanDeviceStatus status, Guid? deviceWarehouseId, Guid scanWarehouseId)
    {
        if (status == ScanDeviceStatus.Pending) return Rejected(kind, ScanReasonCodes.DevicePending);
        if (status == ScanDeviceStatus.Blocked) return Rejected(kind, ScanReasonCodes.DeviceBlocked);
        if (deviceWarehouseId is { } bound && bound != scanWarehouseId) return Rejected(kind, ScanReasonCodes.DeviceWrongWarehouse);
        return null;
    }

    /// <summary>
    /// The raw value's shape (pack §12): 1..500 characters; printable characters plus the GS separator U+001D; any other control character is
    /// refused (400). The value is never trimmed or rewritten.
    /// </summary>
    public static bool IsRawValue(string? raw)
        => raw is { Length: >= 1 and <= MaxRawValueLength } && raw.All(c => c == GroupSeparator || !char.IsControl(c));

    public const int MaxRawValueLength = 500;
    public const int MaxLineRefLength = 100;
    public const int MinManualNoteLength = 10;
    public const int MaxManualNoteLength = 500;
    public const int MaxOverrideNoteLength = 500;
    public const char GroupSeparator = '\u001D';

    /// <summary>Manual entry (pack §8.5, S-10): <see cref="ManualReasonCode.Other"/> needs a 10..500 note; any note is at most 500.</summary>
    public static bool IsManualNote(ManualReasonCode reason, string? note)
    {
        var trimmed = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        if (trimmed is null) return reason != ManualReasonCode.Other;
        return trimmed.Length <= MaxManualNoteLength && (reason != ManualReasonCode.Other || trimmed.Length >= MinManualNoteLength);
    }

    /// <summary>
    /// DL-3 (pack §8.7): the steps of a session whose last event must be taken before a confirmation — Putaway Product + Location; Pick
    /// Location + Product; Count Location + Product. Kept here, beside the step table (the step's name is the wire value).
    /// </summary>
    public static IReadOnlyList<ScanStep> SessionRequiredSteps(ScanContextKind kind) => kind switch
    {
        ScanContextKind.Putaway => [ScanStep.Product, ScanStep.Location],
        ScanContextKind.Pick => [ScanStep.Location, ScanStep.Product],
        _ => [ScanStep.Location, ScanStep.Product]
    };
}
