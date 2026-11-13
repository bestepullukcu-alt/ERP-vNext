using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.RecordCodes.Handlers.CommandHandlers;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 — the usage lock (RCS-001 §5.4 pattern): 1–3, 5 (no permission step — the consumer's own
/// <c>[HasPermission]</c> command asks for it) → 6 record id → 7 active claim (none: the one 404) → 9 already locked: 200,
/// <c>LockedNow = false</c>, nothing written → 15 ONE transaction: write <c>LockedAtUtc</c> once (<c>$ifNull</c>) on the row that
/// still holds the code read in step 7, and Table G when this transaction wrote it. A row that no longer matches (retired or
/// changed after the read — CT decision on review F-1: the filter carries the code) is re-read and answered 409
/// <c>RECORD_CODE_CONFLICT</c>: a code the caller never saw is never locked, and a miss is never a success (S-116). A lock is
/// never undone.
/// </summary>
public sealed class LockRecordCodeHandler : IRequestHandler<LockRecordCodeCommand, Response<RecordCodeLockResult>>
{
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITransactionalAuditOutboxWriter _auditWriter;
    private readonly ITransactionalAuditRefusalWriter _refusalWriter;
    private readonly ITenantRegistryRepository _tenants;
    private readonly IRecordCodeClaimRepository _claims;
    private readonly ILogger<LockRecordCodeHandler> _logger;

    public LockRecordCodeHandler(
        IPlatformTransactionExecutor transactions,
        ITransactionalAuditOutboxWriter auditWriter,
        ITransactionalAuditRefusalWriter refusalWriter,
        ITenantRegistryRepository tenants,
        IRecordCodeClaimRepository claims,
        ILogger<LockRecordCodeHandler> logger)
    {
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        _refusalWriter = refusalWriter ?? throw new ArgumentNullException(nameof(refusalWriter));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response<RecordCodeLockResult>> Handle(LockRecordCodeCommand command, CancellationToken cancellationToken)
    {
        var info = new RecordCodeAssignmentRequestInfo(command.TenantId, command.CallerService, RecordCodeAuditIntent.LockRequestType,
            AuditOperation.Update, command.RecordType, command.RecordId, command.CorrelationId);

        // Steps 1–3 and 5 (step 4 is absent on purpose).
        var (definition, refusal) = await RecordCodeAssignmentSteps.CommonAsync(
            _tenants, command.TenantId, command.RecordType, command.AllowedRecordTypes, hasRequiredPermission: null, cancellationToken);
        if (refusal is not null)
        {
            return await RefuseAsync(info, refusal, cancellationToken);
        }

        // Step 6 — the request.
        if (command.RecordId == Guid.Empty)
        {
            return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.RequestInvalid, 6), cancellationToken);
        }

        // Step 7 — the record's active code.
        var recordType = definition!.RecordType;
        var active = await _claims.FindActiveAsync(command.TenantId, recordType, command.RecordId, cancellationToken);
        if (active is null)
        {
            return await RefuseAsync(info, Verdict(404, RecordCodeReasonCodes.NotAssigned, 7), cancellationToken);
        }

        // Step 9 — already locked: nothing to write.
        if (active.LockedAtUtc is { } lockedAt)
        {
            return Response<RecordCodeLockResult>.Success(
                new RecordCodeLockResult(active.Code, LockedNow: false, lockedAt), 200, command.CorrelationId);
        }

        // Step 15 — one transaction.
        var now = DateTime.UtcNow;
        RecordCodeClaimLockResult result;
        try
        {
            result = await _transactions.ExecuteAsync(
                async (session, token) =>
                {
                    var locked = await _claims.LockIfUnlockedAsync(
                        session, command.TenantId, recordType, command.RecordId, active.Code, command.OnBehalfOfUserId, now, token);
                    if (!locked.Matched)
                    {
                        throw new LockMissedException();
                    }

                    if (locked.LockedNow
                        && !await RecordCodeAuditIntent.EnqueueLockedAsync(_auditWriter, session, active, now, command.CallerService, token))
                    {
                        throw new RecordCodeAuditOutboxInvariantException();
                    }

                    return locked;
                },
                cancellationToken);
        }
        catch (LockMissedException)
        {
            // The row read in step 7 retired or changed meanwhile; the transaction aborted. Re-read and refuse — never a success.
            var current = await _transactions.ExecuteAsync(
                (session, token) => _claims.FindActiveAsync(session, command.TenantId, recordType, command.RecordId, token),
                cancellationToken);
            _logger.LogWarning(
                "Record-code lock for record {RecordId} in tenant {TenantId} missed: the code read was {ReadCode}, the active code is {ActiveCode}.",
                command.RecordId, command.TenantId, active.Code, current?.Code);
            return await RefuseAsync(info, Verdict(409, RecordCodeReasonCodes.Conflict, 15), cancellationToken);
        }
        catch (RecordCodeAuditOutboxInvariantException)
        {
            _logger.LogError("Record-code lock audit row for tenant {TenantId} was not inserted; nothing was written.", command.TenantId);
            return await RefuseAsync(info, Verdict(503, RecordCodeReasonCodes.Unavailable, 15), cancellationToken);
        }
        catch (PlatformTransactionUnavailableException exception)
        {
            _logger.LogWarning(exception,
                "Record-code lock for record {RecordId} in tenant {TenantId} could not complete; nothing was written.",
                command.RecordId, command.TenantId);
            return await RefuseAsync(info, Verdict(503, RecordCodeReasonCodes.Unavailable, 15), cancellationToken);
        }

        if (result.LockedNow)
        {
            return Response<RecordCodeLockResult>.Success(
                new RecordCodeLockResult(active.Code, LockedNow: true, now), 200, command.CorrelationId);
        }

        // Matched but another lock was first: answer the stored time.
        var stored = await _claims.FindActiveAsync(command.TenantId, recordType, command.RecordId, cancellationToken);
        return Response<RecordCodeLockResult>.Success(
            new RecordCodeLockResult(active.Code, LockedNow: false, stored?.LockedAtUtc), 200, command.CorrelationId);
    }

    private static RecordCodeAssignmentVerdict Verdict(int statusCode, string reasonCode, int step) =>
        new(statusCode, reasonCode, statusCode is 403 or 404 ? AuditOutcome.Denied : AuditOutcome.Failed, step);

    private Task<Response<RecordCodeLockResult>> RefuseAsync(
        RecordCodeAssignmentRequestInfo info, RecordCodeAssignmentVerdict verdict, CancellationToken cancellationToken) =>
        RecordCodeAssignmentSteps.RefuseAsync<RecordCodeLockResult>(
            _refusalWriter, _transactions, _logger, info, verdict, attemptedCode: null, cancellationToken);

    /// <summary>The conditional lock matched nothing: abort the transaction (not a Mongo exception — rethrown as it is).</summary>
    private sealed class LockMissedException() : Exception("The active record code changed after it was read.");
}
