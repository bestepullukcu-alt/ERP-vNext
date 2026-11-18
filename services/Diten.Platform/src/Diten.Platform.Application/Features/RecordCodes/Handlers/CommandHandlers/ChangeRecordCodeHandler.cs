using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.RecordCodes.Handlers.CommandHandlers;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — a reasoned change (RCS-001 §2): 1–5 → 6 record id → 7 active claim (none: the one 404) →
/// 8 expected = active → 9 not locked → 10 reason → 11 format and pattern ban → 12 not the same code → 13 not taken (retired
/// codes included — the record's own too, Q-14 A) → 15 ONE transaction: retire the active row only while it still holds the
/// expected code and is unlocked, add the new row, write Table F (old code, new code, reason, person, time). All of it
/// commits or none of it. A retirement that matches nothing re-reads the row in a fresh short transaction: locked → 409
/// <c>RECORD_CODE_LOCKED</c>, otherwise 409 <c>RECORD_CODE_CONFLICT</c>. A system code is never the target: the new code is
/// always typed (the pattern ban refuses the system pattern).
///
/// <para>DL-4 (§8.18): the order itself lives in <see cref="RecordCodeAssignmentWriter"/>, shared with the session-bound port
/// methods; this handler runs it in its own transaction and writes Table F through the in-transaction door.</para>
/// </summary>
public sealed class ChangeRecordCodeHandler : IRequestHandler<ChangeRecordCodeCommand, Response<RecordCodeChangeResult>>
{
    private readonly RecordCodeAssignmentWriter _writer;
    private readonly ITransactionalAuditOutboxWriter _auditWriter;
    private readonly ILogger<ChangeRecordCodeHandler> _logger;

    public ChangeRecordCodeHandler(
        RecordCodeAssignmentWriter writer,
        ITransactionalAuditOutboxWriter auditWriter,
        ILogger<ChangeRecordCodeHandler> logger)
    {
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task<Response<RecordCodeChangeResult>> Handle(ChangeRecordCodeCommand command, CancellationToken cancellationToken) =>
        _writer.ChangeAsync(
            command,
            new RecordCodeAssignmentScope(_logger),
            // Table F — in the retirement's and the new row's transaction (step 15).
            (session, retired, replacement, recordTenantId, targetTenantId, callerService, token) =>
                RecordCodeAuditIntent.EnqueueChangedAsync(
                    _auditWriter, session, retired, replacement, recordTenantId, targetTenantId, callerService, token),
            cancellationToken);
}
