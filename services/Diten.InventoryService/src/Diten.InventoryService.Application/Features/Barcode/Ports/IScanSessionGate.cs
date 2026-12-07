using Diten.InventoryService.Domain.Barcode.Enums;

namespace Diten.InventoryService.Application.Features.Barcode.Ports;

/// <summary>The confirmation a session is checked against (pack §8.7 <c>target</c>): its kind, its work, its line and its bin.</summary>
/// <param name="Kind">putaway / pick confirmation, count entry or found line.</param>
/// <param name="RefId">the task (putaway / pick) or the count.</param>
/// <param name="LineRef">the count line's id for an entry; null for a task confirmation and a found line.</param>
/// <param name="LocationId">the confirmation's bin: putaway <c>toLocationId</c>, pick the task's source, count the counted location.</param>
public sealed record ScanSessionTarget(ScanSessionTargetKind Kind, Guid RefId, string? LineRef, Guid LocationId);

/// <summary>What a MOD-0178 / MOD-0181 confirmation hands the gate: the warehouse, its scanRef as received (trimmed), the target and the user.</summary>
public sealed record ScanGateRequest(Guid WarehouseId, string? ScanRef, ScanSessionTarget Target, Guid UserId);

/// <summary>A valid session, ready to be bound inside the confirmation's transaction.</summary>
public sealed record ScanSessionClaim(Guid SessionId, ScanSessionTarget Target, IReadOnlyList<Guid> ScanIds, Guid UserId);

/// <summary>
/// The gate's answer (pack §8.7). <see cref="Gated"/> false = the setting is off and the scanRef is not a session — the confirmation behaves
/// as before DL-3. Refused = <see cref="ErrorCode"/> (422 <c>BARCODE_SESSION_REQUIRED</c> / <c>_INVALID</c> / <c>_CONSUMED</c>) with its text
/// in the request's language; nothing may be written. Passed = <see cref="Claim"/>; for a putaway whose bin step is an overridden
/// WRONG_LOCATION, <see cref="ServerDeviationReason"/> is the reason the server writes instead of the client's (X-2 (3)).
/// </summary>
public sealed record ScanGateDecision(bool Gated, string? ErrorCode, string? Message, ScanSessionClaim? Claim, string? ServerDeviationReason)
{
    public static readonly ScanGateDecision Open = new(false, null, null, null, null);

    public bool IsRefused => ErrorCode is not null;

    /// <summary>The HTTP status of a refusal (every gate refusal is 422).</summary>
    public const int RefusalStatus = 422;
}

/// <summary>The session was bound by another confirmation between the check and the write (the unique session index — AC-43): 422 <c>BARCODE_SESSION_CONSUMED</c>.</summary>
public sealed class ScanSessionConsumedException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// MOD-0182 DL-3 — the scan-session gate of the MOD-0178 / MOD-0181 confirmations (pack §5.1 X-2 / X-3, §8.7; XMC-001 CCC-33 / CCC-34). The
/// confirmation's handler calls <see cref="CheckAsync"/> BEFORE its own reason / target rules (the bin-equality 422 precedes 400
/// <c>REASON_REQUIRED</c>); it reads only (<c>Find</c>). The binding is written by <see cref="ConsumeAsync"/> INSIDE the confirmation's own
/// transaction — the caller passes its write session — so a confirmation that is rolled back leaves no binding, and of two confirmations with
/// one session exactly one commits. MOD-0178 writes its confirmation in <c>PutawayPostingEngine.SaveAsync</c>: the handler parks the claim
/// with <see cref="Hold"/> and the engine's optional port takes it there (<see cref="TakeHeld"/>). Scoped: one request, one gate.
/// </summary>
public interface IScanSessionGate
{
    /// <summary>Decides (reads only): open, refused or passed.</summary>
    Task<ScanGateDecision> CheckAsync(ScanGateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the <c>ScanSessionBinding</c> inside the caller's transaction. <paramref name="callerSession"/> is the MOD-0178 / MOD-0181 write
    /// session of the running transaction; without one in a transaction nothing is written (fail-closed). A session bound meanwhile throws
    /// <see cref="ScanSessionConsumedException"/> (the transaction aborts — nothing of the confirmation is written).
    /// </summary>
    Task ConsumeAsync(object callerSession, ScanSessionClaim claim, CancellationToken cancellationToken = default);

    /// <summary>Parks the claim for the MOD-0178 engine's next task write (this request only).</summary>
    void Hold(ScanSessionClaim claim);

    /// <summary>The parked claim, removed — null when none (every other write, the reconciler, a confirmation that is not gated).</summary>
    ScanSessionClaim? TakeHeld();
}
