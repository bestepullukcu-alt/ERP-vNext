using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;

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

    /// <summary>
    /// DL-4 (Q-20 A) — <see cref="ClaimAsync"/> inside the CONSUMER's transaction: the ownership row and its audit row are
    /// written with <paramref name="session"/>, so the consumer's own record commits with them or not at all. A refusal found
    /// before anything is written comes back in the envelope and the consumer ends its transaction body without writing; a
    /// failure once writing began throws <see cref="RecordCodeAssignmentAbortedException"/> (the transaction aborts), which
    /// the consumer catches outside its body. A tenant system code is still allocated in its own transaction (a gap if the
    /// consumer's aborts); a Platform system code moves its counter in this transaction.
    /// </summary>
    Task<Response<RecordCodeClaimResult>> ClaimWithinAsync(
        IPlatformTransactionSession session, InProcessRecordCodeClaimRequest request, CancellationToken ct);

    /// <summary>DL-4 (Q-20 A) — <see cref="ChangeAsync"/> inside the consumer's transaction; the same rules as <see cref="ClaimWithinAsync"/>.</summary>
    Task<Response<RecordCodeChangeResult>> ChangeWithinAsync(
        IPlatformTransactionSession session, InProcessRecordCodeChangeRequest request, CancellationToken ct);
}

/// <param name="ExternalCodeTaken">DL-4 — the consumer's probe for a code it still holds OUTSIDE the ledger (records created
/// before the engine): a typed code it reports is 409 <c>RECORD_CODE_TAKEN</c>, a system code it reports is skipped. Honoured
/// by the session-bound methods only; <c>null</c> = the ledger alone is asked (DL-3).</param>
public sealed record InProcessRecordCodeClaimRequest(
    string RecordType, Guid RecordId, string? ManualCode, string? Reason,
    Func<string, CancellationToken, Task<bool>>? ExternalCodeTaken = null);

/// <param name="ExternalCodeTaken">As on <see cref="InProcessRecordCodeClaimRequest"/>.</param>
/// <param name="LegacyAdoption">DL-4 (F-1 c) — Platform arm only: when the record has no active ownership row, its stored code
/// (<paramref name="ExpectedCurrentCode"/>) is taken into the ledger by this change and retired with it. Filled on the tenant
/// arm it is 400 <c>RECORD_CODE_REQUEST_INVALID</c>.</param>
public sealed record InProcessRecordCodeChangeRequest(
    string RecordType, Guid RecordId, string ExpectedCurrentCode, string NewCode, string Reason,
    Func<string, CancellationToken, Task<bool>>? ExternalCodeTaken = null,
    RecordCodeLegacyAdoption? LegacyAdoption = null);

/// <summary>DL-4 (F-1 c) — when the record whose stored code is taken into the ledger was created (UTC): the legacy row's
/// claim time, so the history lists the old code before the new one.</summary>
public sealed record RecordCodeLegacyAdoption(DateTime RecordCreatedAtUtc);
