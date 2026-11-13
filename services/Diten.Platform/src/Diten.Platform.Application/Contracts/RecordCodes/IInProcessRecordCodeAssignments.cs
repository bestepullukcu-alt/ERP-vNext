using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.RecordCodes;

namespace Diten.Platform.Application.Contracts.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the İKİSİ DE engine's only surface (Q-15 A: no HTTP endpoint, no Gateway route, no screen, no
/// new permission key). A Platform consumer (DL-4) calls it from its own <c>[HasPermission]</c>-gated command; the engine
/// answers in the <see cref="Response{T}"/> envelope with a <c>reason_code</c> on every refusal.
/// </summary>
public interface IInProcessRecordCodeAssignments
{
    /// <summary>The type's next system code, NOT reserved: no counter moves, nothing is written, nothing is audited.</summary>
    Task<Response<RecordCodePreviewResult>> PreviewAsync(string recordType, CancellationToken ct);

    /// <summary>The record's code at creation: the system code (no manual code, no reason) or a typed code with a reason.</summary>
    Task<Response<RecordCodeClaimResult>> ClaimAsync(InProcessRecordCodeClaimRequest request, CancellationToken ct);

    /// <summary>A reasoned change: the active code retires (never given again) and the new typed code takes its place.</summary>
    Task<Response<RecordCodeChangeResult>> ChangeAsync(InProcessRecordCodeChangeRequest request, CancellationToken ct);

    /// <summary>The usage lock: once the consumer says the code is in use, it no longer changes. Never undone.</summary>
    Task<Response<RecordCodeLockResult>> LockAsync(string recordType, Guid recordId, CancellationToken ct);

    /// <summary>Every ownership row of the record, oldest first.</summary>
    Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> GetHistoryAsync(string recordType, Guid recordId, CancellationToken ct);
}

public sealed record InProcessRecordCodeClaimRequest(string RecordType, Guid RecordId, string? ManualCode, string? Reason);

public sealed record InProcessRecordCodeChangeRequest(
    string RecordType, Guid RecordId, string ExpectedCurrentCode, string NewCode, string Reason);
