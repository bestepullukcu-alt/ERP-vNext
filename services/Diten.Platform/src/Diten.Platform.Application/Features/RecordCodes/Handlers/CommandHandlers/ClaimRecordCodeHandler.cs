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
/// MOD-0040-FU02 DL-3 §8.17 — the record's İKİSİ DE code at creation, in the pack's order: 1 tenant Active → 2 catalogue →
/// 3 caller → 4 permission → 5 class İKİSİ DE → 6 request (record id; no reason without a typed code) → 7 active claim (the
/// same code is a replay, another is 409) → typed code: 10 reason → 11 format and pattern ban → 13 taken (retired codes
/// included) → 15 ONE transaction (claim row + Table E). System code: the DL-1 allocation through <see cref="ISender"/> (no
/// rule copy; its own refusal row), then the claim row + Table E in a second transaction — two transactions in a fixed
/// order: a lost second one is 503 and the allocation stays a gap until the same record asks again (DL-1 step 9 answers the
/// same code).
/// </summary>
public sealed class ClaimRecordCodeHandler : IRequestHandler<ClaimRecordCodeCommand, Response<RecordCodeClaimResult>>
{
    private readonly ISender _sender;
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITransactionalAuditOutboxWriter _auditWriter;
    private readonly ITransactionalAuditRefusalWriter _refusalWriter;
    private readonly ITenantRegistryRepository _tenants;
    private readonly IRecordCodeClaimRepository _claims;
    private readonly ILogger<ClaimRecordCodeHandler> _logger;

    public ClaimRecordCodeHandler(
        ISender sender,
        IPlatformTransactionExecutor transactions,
        ITransactionalAuditOutboxWriter auditWriter,
        ITransactionalAuditRefusalWriter refusalWriter,
        ITenantRegistryRepository tenants,
        IRecordCodeClaimRepository claims,
        ILogger<ClaimRecordCodeHandler> logger)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        _refusalWriter = refusalWriter ?? throw new ArgumentNullException(nameof(refusalWriter));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response<RecordCodeClaimResult>> Handle(ClaimRecordCodeCommand command, CancellationToken cancellationToken)
    {
        var info = new RecordCodeAssignmentRequestInfo(command.TenantId, command.CallerService, RecordCodeAuditIntent.ClaimRequestType,
            AuditOperation.Create, command.RecordType, command.RecordId, command.CorrelationId);

        // Steps 1–5.
        var (definition, refusal) = await RecordCodeAssignmentSteps.CommonAsync(
            _tenants, command.TenantId, command.RecordType, command.AllowedRecordTypes, command.HasRequiredPermission, cancellationToken);
        if (refusal is not null)
        {
            return await RefuseAsync(info, refusal, null, cancellationToken);
        }

        // Step 6 — the request: a record id, and no reason without a typed code (never silently ignored).
        var manual = !string.IsNullOrWhiteSpace(command.ManualCode);
        if (command.RecordId == Guid.Empty || (!manual && !string.IsNullOrWhiteSpace(command.Reason)))
        {
            return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.RequestInvalid, 6), null, cancellationToken);
        }

        // Step 7 — the record already holds a code: the same one answers again, another one is refused.
        var active = await _claims.FindActiveAsync(command.TenantId, definition!.RecordType, command.RecordId, cancellationToken);
        if (active is not null)
        {
            return IsSameClaim(active, manual ? RecordCodeManualCode.Normalize(command.ManualCode) : null)
                ? Replay(active, command)
                : await RefuseAsync(info, Verdict(409, RecordCodeReasonCodes.AlreadyAssigned, 7), null, cancellationToken);
        }

        return manual
            ? await ClaimManualAsync(command, definition, info, cancellationToken)
            : await ClaimSystemAsync(command, definition, info, cancellationToken);
    }

    private async Task<Response<RecordCodeClaimResult>> ClaimManualAsync(
        ClaimRecordCodeCommand command,
        RecordCodeTypeDefinition definition,
        RecordCodeAssignmentRequestInfo info,
        CancellationToken cancellationToken)
    {
        // Step 10 — the reason (Q-9 A: a typed code needs one at creation too).
        if (!RecordCodeManualCode.TryReason(command.Reason, out var reason))
        {
            return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.ReasonRequired, 10), null, cancellationToken);
        }

        // Step 11 — the format and the automatic-pattern ban.
        switch (RecordCodeManualCode.Validate(command.ManualCode, out var code))
        {
            case RecordCodeManualCodeVerdict.FormatInvalid:
                return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.ManualFormatInvalid, 11), null, cancellationToken);
            case RecordCodeManualCodeVerdict.PatternReserved:
                return await RefuseAsync(info, Verdict(400, RecordCodeReasonCodes.PatternReserved, 11), null, cancellationToken);
        }

        // Step 13 — taken: this tenant and type, every status, every record (Q-13 A, Q-14 A). Refused here, not left to the index.
        if (await _claims.CodeExistsAsync(command.TenantId, definition.RecordType, code, cancellationToken))
        {
            return await RefuseAsync(info, Verdict(409, RecordCodeReasonCodes.Taken, 13), code, cancellationToken);
        }

        var claim = NewClaim(command, definition.RecordType, code, RecordCodeClaimOrigin.Manual, reason);
        return await WriteClaimAsync(command, info, claim, allocationIdempotencyKey: null, cancellationToken);
    }

    private async Task<Response<RecordCodeClaimResult>> ClaimSystemAsync(
        ClaimRecordCodeCommand command,
        RecordCodeTypeDefinition definition,
        RecordCodeAssignmentRequestInfo info,
        CancellationToken cancellationToken)
    {
        // Step 14 — the DL-1 allocation, its steps 4–13 and its own refusal row exactly as they are; the engine adds no row.
        var scope = definition.AllowedScopes.Count == 1 ? definition.AllowedScopes[0] : RecordCodePrefixScope.Group;
        var key = AllocationIdempotencyKey(definition.RecordType, command.RecordId);
        var allocated = await _sender.Send(
            new AllocateRecordCodeCommand(
                command.TenantId,
                command.OnBehalfOfUserId,
                command.CallerService,
                command.AllowedRecordTypes,
                new AllocateRecordCodeRequest(definition.RecordType, scope, null, key),
                [],
                command.HasRequiredPermission,
                command.CorrelationId),
            cancellationToken);
        if (!allocated.IsSuccessful || allocated.Data is not { } allocation)
        {
            return Response<RecordCodeClaimResult>.Fail(
                allocated.Errors.Count > 0 ? allocated.Errors : [RecordCodeAssignmentSteps.Describe(allocated.ReasonCode ?? RecordCodeReasonCodes.Unavailable)],
                allocated.StatusCode,
                allocated.ReasonCode,
                command.CorrelationId);
        }

        var claim = NewClaim(command, definition.RecordType, allocation.Code, RecordCodeClaimOrigin.System, reason: null);
        return await WriteClaimAsync(command, info, claim, key, cancellationToken);
    }

    /// <summary>Step 15 — the claim row and Table E in one transaction; a lost race on a unique index is re-read, never a 500.</summary>
    private async Task<Response<RecordCodeClaimResult>> WriteClaimAsync(
        ClaimRecordCodeCommand command,
        RecordCodeAssignmentRequestInfo info,
        RecordCodeClaim claim,
        string? allocationIdempotencyKey,
        CancellationToken cancellationToken)
    {
        try
        {
            await _transactions.ExecuteAsync(
                async (session, token) =>
                {
                    await _claims.InsertAsync(session, command.TenantId, claim, token);
                    if (!await RecordCodeAuditIntent.EnqueueClaimedAsync(
                            _auditWriter, session, claim, command.CallerService, allocationIdempotencyKey, token))
                    {
                        throw new RecordCodeAuditOutboxInvariantException();
                    }

                    return true;
                },
                cancellationToken);
        }
        catch (RecordCodeClaimConflictException conflict)
        {
            // A claim committed meanwhile. Whichever index the server named, the winner's row decides: this record holding
            // this code is a replay; otherwise the index says which refusal it is (§8.17, F-1).
            var winner = await _transactions.ExecuteAsync(
                (session, token) => _claims.FindActiveAsync(session, command.TenantId, claim.RecordType, claim.RecordId, token),
                cancellationToken);
            if (winner is not null && IsSameClaim(winner, claim.Origin == RecordCodeClaimOrigin.Manual ? claim.Code : null, claim.Code))
            {
                return Replay(winner, command);
            }

            var reasonCode = string.Equals(conflict.IndexName, RecordCodeClaimConflictException.ActiveRecordIndex, StringComparison.Ordinal)
                ? RecordCodeReasonCodes.AlreadyAssigned
                : RecordCodeReasonCodes.Taken;
            return await RefuseAsync(info, Verdict(409, reasonCode, 15), claim.Code, cancellationToken);
        }
        catch (RecordCodeAuditOutboxInvariantException)
        {
            _logger.LogError("Record-code claim audit row for tenant {TenantId} was not inserted; nothing was written.", command.TenantId);
            return await RefuseAsync(info, Verdict(503, RecordCodeReasonCodes.Unavailable, 15), claim.Code, cancellationToken);
        }
        catch (PlatformTransactionUnavailableException exception)
        {
            _logger.LogWarning(exception,
                "Record-code claim for record {RecordId} in tenant {TenantId} could not complete; nothing was written.",
                claim.RecordId, command.TenantId);
            return await RefuseAsync(info, Verdict(503, RecordCodeReasonCodes.Unavailable, 15), claim.Code, cancellationToken);
        }

        return Response<RecordCodeClaimResult>.Success(
            new RecordCodeClaimResult(claim.Code, claim.Origin, Replayed: false), 200, command.CorrelationId);
    }

    /// <summary><c>{type in lower case}:{record id:N}</c> — the DL-1 ledger key of a system claim (TTY → <c>tty:…</c>, 36 characters).</summary>
    internal static string AllocationIdempotencyKey(string recordType, Guid recordId) =>
        $"{recordType.ToLowerInvariant()}:{recordId:N}";

    /// <summary>Same claim: a typed code equal after normalisation, or — with no typed code — a system code.</summary>
    private static bool IsSameClaim(RecordCodeClaim active, string? normalizedManualCode, string? systemCode = null) =>
        normalizedManualCode is not null
            ? active.Origin == RecordCodeClaimOrigin.Manual && string.Equals(active.Code, normalizedManualCode, StringComparison.Ordinal)
            : active.Origin == RecordCodeClaimOrigin.System
              && (systemCode is null || string.Equals(active.Code, systemCode, StringComparison.Ordinal));

    private static Response<RecordCodeClaimResult> Replay(RecordCodeClaim active, ClaimRecordCodeCommand command) =>
        Response<RecordCodeClaimResult>.Success(
            new RecordCodeClaimResult(active.Code, active.Origin, Replayed: true), 200, command.CorrelationId);

    private static RecordCodeClaim NewClaim(
        ClaimRecordCodeCommand command, string recordType, string code, RecordCodeClaimOrigin origin, string? reason) => new()
    {
        Id = Guid.NewGuid(),
        TenantId = command.TenantId,
        RecordType = recordType,
        RecordId = command.RecordId,
        Code = code,
        Origin = origin,
        Status = RecordCodeClaimStatus.Active,
        Reason = reason,
        ClaimedAtUtc = DateTime.UtcNow,
        ClaimedBy = command.OnBehalfOfUserId,
        CorrelationId = command.CorrelationId,
        CreatedBy = command.CallerService
    };

    private static RecordCodeAssignmentVerdict Verdict(int statusCode, string reasonCode, int step) =>
        new(statusCode, reasonCode, statusCode is 403 or 404 ? AuditOutcome.Denied : AuditOutcome.Failed, step);

    private Task<Response<RecordCodeClaimResult>> RefuseAsync(
        RecordCodeAssignmentRequestInfo info, RecordCodeAssignmentVerdict verdict, string? attemptedCode, CancellationToken cancellationToken) =>
        RecordCodeAssignmentSteps.RefuseAsync<RecordCodeClaimResult>(
            _refusalWriter, _transactions, _logger, info, verdict, attemptedCode, cancellationToken);
}
