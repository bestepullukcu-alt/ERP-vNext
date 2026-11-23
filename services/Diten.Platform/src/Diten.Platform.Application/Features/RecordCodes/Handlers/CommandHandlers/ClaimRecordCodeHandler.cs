using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.RecordCodes.Handlers.CommandHandlers;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the record's İKİSİ DE code at creation, in the pack's order: 1 tenant Active → 2 catalogue →
/// 3 caller → 4 permission → 5 class İKİSİ DE → 6 request (record id; no reason without a typed code) → 7 active claim (the
/// same code is a replay, another is 409) → typed code: 10 reason → 11 format and pattern ban → 13 taken (retired codes
/// included) → 15 ONE transaction (claim row + Table E). System code: the DL-1 allocation through <see cref="ISender"/> (no
/// rule copy; its own refusal row), then the claim row + Table E in a second transaction — two transactions in a fixed
/// order: a lost second one is 503 and the allocation stays a gap until the same record asks again (DL-1 step 9 answers the
/// same code).
///
/// <para>DL-4 (§8.18): the order itself lives in <see cref="RecordCodeAssignmentWriter"/>, shared with the session-bound port
/// methods; this handler runs it in its own transaction and writes Table E through the in-transaction door. A command with
/// no tenant (the port's Platform arm) takes the tenant-less arm there.</para>
/// </summary>
public sealed class ClaimRecordCodeHandler : IRequestHandler<ClaimRecordCodeCommand, Response<RecordCodeClaimResult>>
{
    private readonly RecordCodeAssignmentWriter _writer;
    private readonly ITransactionalAuditOutboxWriter _auditWriter;
    private readonly ILogger<ClaimRecordCodeHandler> _logger;

    public ClaimRecordCodeHandler(
        RecordCodeAssignmentWriter writer,
        ITransactionalAuditOutboxWriter auditWriter,
        ILogger<ClaimRecordCodeHandler> logger)
    {
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task<Response<RecordCodeClaimResult>> Handle(ClaimRecordCodeCommand command, CancellationToken cancellationToken) =>
        _writer.ClaimAsync(
            command,
            new RecordCodeAssignmentScope(_logger),
            // Table E — in the claim row's transaction (step 15).
            (session, claim, recordTenantId, targetTenantId, callerService, allocationIdempotencyKey, token) =>
                RecordCodeAuditIntent.EnqueueClaimedAsync(
                    _auditWriter, session, claim, recordTenantId, targetTenantId, callerService, allocationIdempotencyKey, token),
            cancellationToken);

    /// <summary><c>{type in lower case}:{record id:N}</c> — the DL-1 ledger key of a system claim (TTY → <c>tty:…</c>, 36 characters).</summary>
    internal static string AllocationIdempotencyKey(string recordType, Guid recordId) =>
        RecordCodeAssignmentWriter.AllocationIdempotencyKey(recordType, recordId);
}
