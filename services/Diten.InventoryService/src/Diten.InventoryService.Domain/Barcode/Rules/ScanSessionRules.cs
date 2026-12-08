using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;

namespace Diten.InventoryService.Domain.Barcode.Rules;

/// <summary>What the gate decided about a confirmation's scanRef before any session is read (pack §8.7; CCC-79).</summary>
public enum ScanGateEntry
{
    /// <summary>Not gated: the setting is off for the warehouse and the scanRef has no <c>scan-session:</c> prefix (or there is none) — today's behaviour.</summary>
    Open,

    /// <summary>Gated, and the scanRef names a session (<see cref="ScanSessionRules.TryParseSession"/>).</summary>
    Session,

    /// <summary>Scan-required warehouse, no scanRef (absent or empty) → 422 <c>BARCODE_SESSION_REQUIRED</c>.</summary>
    Required,

    /// <summary>Gated, but no valid uuid after the prefix, or (CCC-79) an unprefixed scanRef in a scan-required warehouse → 422 <c>BARCODE_SESSION_INVALID</c>.</summary>
    Invalid
}

/// <summary>Why a session does not validate a confirmation (each is 422 <c>BARCODE_SESSION_INVALID</c>; the name is for the log and the tests).</summary>
public enum ScanSessionFault
{
    None,
    NoOwnEvent,
    StepMissing,
    StepNotTaken,
    OtherBin,
    TooOld
}

/// <summary>The gate's verdict on a session: valid or the fault; the counted events and the overridden WRONG_LOCATION of a putaway's bin step.</summary>
public sealed record ScanSessionVerdict(ScanSessionFault Fault, IReadOnlyList<Guid> ScanIds, ScanOverride? LocationOverride)
{
    public bool IsValid => Fault == ScanSessionFault.None;
}

/// <summary>
/// MOD-0182 DL-3 — the session gate's rules (pack §5.1 X-2 / X-3, §8.7, r9 F-4 / F-5; SCAN-BUNDLE draft §7) — pure. The caller reads the
/// setting, the session's events and their overrides; these rules decide. The binding of a valid session is written by the gate inside the
/// confirmation's own transaction (not here).
/// </summary>
public static class ScanSessionRules
{
    /// <summary>The scanRef prefix reserved for MOD-0182 (WMS-BUNDLE / WMS-COUNT-BUNDLE 1.4.0): <c>scan-session:{sessionId}</c>.</summary>
    public const string Prefix = "scan-session:";

    /// <summary>The scanRef of a session, as a client writes it.</summary>
    public static string ScanRef(Guid sessionId) => Prefix + sessionId.ToString("D");

    public static bool IsPrefixed(string? scanRef) => scanRef is not null && scanRef.StartsWith(Prefix, StringComparison.Ordinal);

    /// <summary>The session id after the prefix: a uuid in its canonical 8-4-4-4-12 form (either case); anything else is not one.</summary>
    public static bool TryParseSession(string? scanRef, out Guid sessionId)
    {
        sessionId = Guid.Empty;
        return IsPrefixed(scanRef) && Guid.TryParseExact(scanRef![Prefix.Length..], "D", out sessionId);
    }

    /// <summary>
    /// The entry rule (pack §8.7; X-2 (1) / (2); CCC-79). Gated = the warehouse is scan-required OR the scanRef carries the prefix (whatever the
    /// setting). Setting off and no prefix → <see cref="ScanGateEntry.Open"/> (opaque, unchecked — AC-41). Scan-required and no scanRef →
    /// <see cref="ScanGateEntry.Required"/>; a scanRef without the prefix there, or a prefix without a uuid anywhere → <see cref="ScanGateEntry.Invalid"/>.
    /// </summary>
    public static ScanGateEntry Entry(bool scanRequired, string? scanRef)
    {
        var value = string.IsNullOrWhiteSpace(scanRef) ? null : scanRef.Trim();
        if (!scanRequired && !IsPrefixed(value)) return ScanGateEntry.Open;
        if (value is null) return ScanGateEntry.Required;
        return TryParseSession(value, out _) ? ScanGateEntry.Session : ScanGateEntry.Invalid;
    }

    /// <summary>The scan context of a confirmation kind.</summary>
    public static ScanContextKind ContextOf(ScanSessionTargetKind kind) => kind switch
    {
        ScanSessionTargetKind.PutawayConfirmation => ScanContextKind.Putaway,
        ScanSessionTargetKind.PickConfirmation => ScanContextKind.Pick,
        _ => ScanContextKind.Count
    };

    /// <summary>The steps whose last event must be taken (pack §8.7) — <see cref="ScanContextRules.SessionRequiredSteps"/>.</summary>
    public static IReadOnlyList<ScanStep> RequiredSteps(ScanContextKind kind) => ScanContextRules.SessionRequiredSteps(kind);

    /// <summary>
    /// Is an event of the confirmation's work? Same context kind and work (<c>refId</c>); an event with a <c>lineRef</c> counts only for the same
    /// line (an event without one counts for every line of the work).
    /// </summary>
    public static bool IsOfTarget(ScanEvent e, ScanContextKind kind, Guid refId, string? lineRef)
        => e.Context.Kind == kind && e.Context.RefId == refId
           && (string.IsNullOrEmpty(e.Context.LineRef) || string.Equals(e.Context.LineRef, lineRef, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Is the step's last event TAKEN (pack §8.7)? Accepted; overridden (a supervisor's PIN — only a putaway WRONG_LOCATION can be); and the
    /// three-code exception — a <c>Warning</c> <c>PRODUCT_NOT_VERIFIABLE</c> in every context (r9 F-5, a SKU without a master-data GTIN) and a
    /// <c>Warning</c> <c>LOT_EXPIRED</c> / <c>LOT_RECALLED</c> in a Count (r8: a count counts what is on the shelf). Every other Warning
    /// (<c>SERIAL_DUPLICATE</c>, a WRONG_LOCATION not overridden) and every Rejected is not.
    /// </summary>
    public static bool IsTaken(ScanEvent e, ScanContextKind kind, bool overridden)
    {
        if (e.Outcome == ScanOutcome.Accepted || overridden) return true;
        if (e.Outcome != ScanOutcome.Warning) return false;
        if (e.ReasonCode == ScanReasonCodes.ProductNotVerifiable) return true;
        return kind == ScanContextKind.Count && e.ReasonCode is ScanReasonCodes.LotExpired or ScanReasonCodes.LotRecalled;
    }

    /// <summary>
    /// The session check (pack §8.7; AC-42 … AC-45). Only the confirming user's own events of the work count (another user's event neither
    /// validates nor invalidates — r3 F-11); there must be one. Each required step's LAST event is taken, and so is the last event of any other
    /// step that was scanned (a lot or serial scan after the item). Bin equality (r6 F-1): the Location step's last event read
    /// <paramref name="locationId"/>. The newest counted event is at most <paramref name="maxMinutes"/> old. A putaway whose bin step is an
    /// overridden WRONG_LOCATION hands the override back (the server writes the deviation reason — X-2 (3)).
    /// </summary>
    public static ScanSessionVerdict Evaluate(IEnumerable<ScanEvent> sessionEvents, IReadOnlyDictionary<Guid, ScanOverride> overrides, Guid userId,
        ScanSessionTargetKind target, Guid refId, string? lineRef, Guid locationId, DateTimeOffset now, int maxMinutes)
    {
        var kind = ContextOf(target);
        var own = sessionEvents.Where(e => e.UserId == userId && IsOfTarget(e, kind, refId, lineRef))
            .OrderBy(e => e.ReceivedAt).ThenBy(e => e.Id).ToList();
        if (own.Count == 0) return Fail(ScanSessionFault.NoOwnEvent);

        var last = own.GroupBy(e => e.Context.Step).ToDictionary(g => g.Key, g => g.Last());
        if (RequiredSteps(kind).Any(step => !last.ContainsKey(step))) return Fail(ScanSessionFault.StepMissing);
        if (last.Values.Any(e => !IsTaken(e, kind, overrides.ContainsKey(e.Id)))) return Fail(ScanSessionFault.StepNotTaken);

        var bin = last[ScanStep.Location];
        if (bin.Resolved.LocationId != locationId) return Fail(ScanSessionFault.OtherBin);
        if (own[^1].ReceivedAt < now.AddMinutes(-maxMinutes)) return Fail(ScanSessionFault.TooOld);

        var binOverride = kind == ScanContextKind.Putaway && bin is { Outcome: ScanOutcome.Warning, ReasonCode: ScanReasonCodes.WrongLocation }
                                                         && overrides.TryGetValue(bin.Id, out var o)
            ? o
            : null;
        return new ScanSessionVerdict(ScanSessionFault.None, own.Select(e => e.Id).ToList(), binOverride);
    }

    private static ScanSessionVerdict Fail(ScanSessionFault fault) => new(fault, [], null);

    /// <summary>The server's deviation reason is cut to MOD-0178's 1000-character bound (it is at least 10 by its fixed words).</summary>
    public const int MaxServerReasonLength = 1000;
}
