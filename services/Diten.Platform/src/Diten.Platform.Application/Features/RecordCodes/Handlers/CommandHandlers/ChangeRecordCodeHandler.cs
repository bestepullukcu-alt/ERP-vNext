using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using Diten.Platform.Domain.Entities.RecordCodes;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Enums.RecordCodes;
using Diten.Platform.Domain.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;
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
/// </summary>
public sealed class ChangeRecordCodeHandler : IRequestHandler<ChangeRecordCodeCommand, Response<RecordCodeChangeResult>>
{
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITransactionalAuditOutboxWriter _auditWriter;
    private readonly ITransactionalAuditRefusalWriter _refusalWriter;
    private readonly ITenantRegistryRepository _tenants;
    private readonly IRecordCodeClaimRepository _claims;
    private readonly ILogger<ChangeRecordCodeHandler> _logger;

    public ChangeRecordCodeHandler(
        IPlatformTransactionExecutor transactions,
        ITransactionalAuditOutboxWriter auditWriter,
        ITransactionalAuditRefusalWriter refusalWriter,
        ITenantRegistryRepository tenants,
        IRecordCodeClaimRepository claims,
        ILogger<ChangeRecordCodeHandler> logger)
    {
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        _refusalWriter = refusalWriter ?? throw new ArgumentNullException(nameof(refusalWriter));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response<RecordCodeChangeResult>> Handle(ChangeRecordCodeCommand command, CancellationToken cancellationToken)
    {
        var info = new RecordCodeAssignmentRequestInfo(command.TenantId, command.CallerService, RecordCodeAuditIntent.ChangeRequestType,
            AuditOperation.Update, command.RecordType, command.RecordId, command.CorrelationId);

        // Steps 1–5.
        var (definition, refusal) = await RecordCodeAssignmentSteps.CommonAsync(
            _tenants, command.TenantId, command.RecordType, command.AllowedRecordTypes, command.HasRequiredPermission, cancellationToken);
        if (refusal is not null)
        {
            return await RefuseAsync(info, refusal, null, cancellationToken);
        }

        // Step 6 — the request.
        if (command.RecordId == Guid.Empty)
        {
            return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.RequestInvalid, 6), null, cancellationToken);
        }

        // Step 7 — the record's active code; none (absent, or another tenant's record) is the one 404 body.
        var recordType = definition!.RecordType;
        var active = await _claims.FindActiveAsync(command.TenantId, recordType, command.RecordId, cancellationToken);
        if (active is null)
        {
            return await RefuseAsync(info, Verdict(404, RecordCodeReasonCodes.NotAssigned, 7), null, cancellationToken);
        }

        // Step 8 — the caller changes the code it saw.
        if (!string.Equals(command.ExpectedCurrentCode, active.Code, StringComparison.Ordinal))
        {
            return await RefuseAsync(info, Verdict(409, RecordCodeReasonCodes.Conflict, 8), null, cancellationToken);
        }

        // Step 9 — a locked code no longer changes.
        if (active.LockedAtUtc is not null)
        {
            return await RefuseAsync(info, Verdict(409, RecordCodeReasonCodes.Locked, 9), null, cancellationToken);
        }

        // Step 10 — the reason.
        if (!RecordCodeManualCode.TryReason(command.Reason, out var reason))
        {
            return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.ReasonRequired, 10), null, cancellationToken);
        }

        // Step 11 — the new code's format and the automatic-pattern ban.
        switch (RecordCodeManualCode.Validate(command.NewCode, out var newCode))
        {
            case RecordCodeManualCodeVerdict.FormatInvalid:
                return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.ManualFormatInvalid, 11), null, cancellationToken);
            case RecordCodeManualCodeVerdict.PatternReserved:
                return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.PatternReserved, 11), null, cancellationToken);
        }

        // Step 12 — a change changes something.
        if (string.Equals(newCode, active.Code, StringComparison.Ordinal))
        {
            return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.Unchanged, 12), newCode, cancellationToken);
        }

        // Step 13 — taken: every status and record, the record's own retired codes included (Q-14 A).
        if (await _claims.CodeExistsAsync(command.TenantId, recordType, newCode, cancellationToken))
        {
            return await RefuseAsync(info, Verdict(409, RecordCodeReasonCodes.Taken, 13), newCode, cancellationToken);
        }

        // Step 15 — one transaction.
        var now = DateTime.UtcNow;
        var replacement = new RecordCodeClaim
        {
            Id = Guid.NewGuid(),
            TenantId = command.TenantId,
            RecordType = recordType,
            RecordId = command.RecordId,
            Code = newCode,
            Origin = RecordCodeClaimOrigin.Manual,
            Status = RecordCodeClaimStatus.Active,
            Reason = reason,
            ClaimedAtUtc = now,
            ClaimedBy = command.OnBehalfOfUserId,
            CorrelationId = command.CorrelationId,
            CreatedBy = command.CallerService
        };
        try
        {
            await _transactions.ExecuteAsync(
                async (session, token) =>
                {
                    if (!await _claims.RetireIfActiveAsync(
                            session, command.TenantId, recordType, command.RecordId, active.Code, command.OnBehalfOfUserId, newCode, now, token))
                    {
                        throw new RetirementMissedException();
                    }

                    await _claims.InsertAsync(session, command.TenantId, replacement, token);
                    if (!await RecordCodeAuditIntent.EnqueueChangedAsync(
                            _auditWriter, session, active, replacement, command.CallerService, token))
                    {
                        throw new RecordCodeAuditOutboxInvariantException();
                    }

                    return true;
                },
                cancellationToken);
        }
        catch (RetirementMissedException)
        {
            // The pre-check raced a lock or another change; the transaction aborted. The row as it is now decides.
            var current = await _transactions.ExecuteAsync(
                (session, token) => _claims.FindActiveAsync(session, command.TenantId, recordType, command.RecordId, token),
                cancellationToken);
            var reasonCode = current is not null
                             && string.Equals(current.Code, active.Code, StringComparison.Ordinal)
                             && current.LockedAtUtc is not null
                ? RecordCodeReasonCodes.Locked
                : RecordCodeReasonCodes.Conflict;
            return await RefuseAsync(info, Verdict(409, reasonCode, 15), newCode, cancellationToken);
        }
        catch (RecordCodeClaimConflictException)
        {
            // The new code was claimed meanwhile (the code index); the retirement rolled back with it.
            return await RefuseAsync(info, Verdict(409, RecordCodeReasonCodes.Taken, 15), newCode, cancellationToken);
        }
        catch (RecordCodeAuditOutboxInvariantException)
        {
            _logger.LogError("Record-code change audit row for tenant {TenantId} was not inserted; nothing was written.", command.TenantId);
            return await RefuseAsync(info, Verdict(503, RecordCodeReasonCodes.Unavailable, 15), newCode, cancellationToken);
        }
        catch (PlatformTransactionUnavailableException exception)
        {
            _logger.LogWarning(exception,
                "Record-code change for record {RecordId} in tenant {TenantId} could not complete; nothing was written.",
                command.RecordId, command.TenantId);
            return await RefuseAsync(info, Verdict(503, RecordCodeReasonCodes.Unavailable, 15), newCode, cancellationToken);
        }

        return Response<RecordCodeChangeResult>.Success(
            new RecordCodeChangeResult(active.Code, newCode), 200, command.CorrelationId);
    }

    private static RecordCodeAssignmentVerdict Verdict(int statusCode, string reasonCode, int step) =>
        new(statusCode, reasonCode, statusCode is 403 or 404 ? AuditOutcome.Denied : AuditOutcome.Failed, step);

    private Task<Response<RecordCodeChangeResult>> RefuseAsync(
        RecordCodeAssignmentRequestInfo info, RecordCodeAssignmentVerdict verdict, string? attemptedCode, CancellationToken cancellationToken) =>
        RecordCodeAssignmentSteps.RefuseAsync<RecordCodeChangeResult>(
            _refusalWriter, _transactions, _logger, info, verdict, attemptedCode, cancellationToken);

    /// <summary>The conditional retirement matched nothing: abort the transaction (not a Mongo exception — rethrown as it is).</summary>
    private sealed class RetirementMissedException() : Exception("The active record code changed or was locked after the pre-check.");
}
