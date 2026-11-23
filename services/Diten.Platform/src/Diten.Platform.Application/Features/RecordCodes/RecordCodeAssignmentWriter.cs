using System.Globalization;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using Diten.Platform.Domain.Entities.Audit;
using Diten.Platform.Domain.Entities.RecordCodes;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Enums.RecordCodes;
using Diten.Platform.Domain.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-4 §8.18 — the in-transaction core of an İKİSİ DE claim and reasoned change. The DL-3 handlers
/// (<c>ClaimRecordCodeHandler</c>, <c>ChangeRecordCodeHandler</c>) and the session-bound port methods
/// (<c>ClaimWithinAsync</c>, <c>ChangeWithinAsync</c>) call the same code, so the evaluation order (§8.17) exists once.
///
/// <para><b>Two arms.</b> A command with a tenant runs the tenant arm exactly as DL-3 wrote it (tenant ledger, DL-1
/// allocation for a system code). A command with NO tenant (<see cref="Guid.Empty"/> — only the port's platform defence
/// builds one) runs the Platform arm: no step 1, the tenant-less ledger and counter, the code <c>{TYPE}-{n}</c>, the audit
/// rows filed under <see cref="AuditTenantIds.PlatformSystemTenantId"/> with no target tenant (Q-18 A, Q-19 A).</para>
///
/// <para><b>Two transaction modes.</b> Without a session the core owns step 15's transaction and answers every outcome in
/// the envelope (DL-3). With the consumer's session (Q-20 A) step 15's writes join the consumer's transaction: a refusal
/// found BEFORE any write is answered in the envelope and the consumer ends its body without writing; a failure once
/// writing began throws <see cref="RecordCodeAssignmentAbortedException"/> so the consumer's transaction aborts as a whole —
/// the consumer catches it and takes the answer from it.</para>
/// </summary>
public sealed class RecordCodeAssignmentWriter
{
    /// <summary>A system code that meets a code already in use is asked for again, at most this many times in all (§8.18 item 5).</summary>
    internal const int MaximumSystemCodeAttempts = 3;

    private readonly ISender _sender;
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITransactionalAuditRefusalWriter _refusalWriter;
    private readonly ITenantRegistryRepository _tenants;
    private readonly IRecordCodeClaimRepository _claims;
    private readonly IRecordCodePlatformClaimRepository? _platformClaims;
    private readonly IRecordCodePlatformCounterRepository? _platformCounters;

    /// <param name="platformClaims">Optional, with <paramref name="platformCounters"/>: a host that wires the tenant engine
    /// alone (the DL-3 hosts) still builds; the Platform arm then answers 503.</param>
    public RecordCodeAssignmentWriter(
        ISender sender,
        IPlatformTransactionExecutor transactions,
        ITransactionalAuditRefusalWriter refusalWriter,
        ITenantRegistryRepository tenants,
        IRecordCodeClaimRepository claims,
        IRecordCodePlatformClaimRepository? platformClaims = null,
        IRecordCodePlatformCounterRepository? platformCounters = null)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _refusalWriter = refusalWriter ?? throw new ArgumentNullException(nameof(refusalWriter));
        _tenants = tenants ?? throw new ArgumentNullException(nameof(tenants));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _platformClaims = platformClaims;
        _platformCounters = platformCounters;
    }

    /// <summary><c>{TYPE}-{n, at least six digits}</c> — a tenant-less system code (RCS-001 §5.3 <c>PLN-000001</c>).</summary>
    internal static string PlatformCode(string recordType, long sequence)
    {
        var code = string.Concat(
            recordType,
            "-",
            sequence.ToString("D" + RecordCodeFormat.MinimumCounterDigits.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture));
        return RecordCodeFormat.IsValidPlatformCode(code)
            ? code
            : throw new ArgumentException("A platform record code is a 3-capital type and a counter that starts at 1.", nameof(recordType));
    }

    /// <summary><c>{type in lower case}:{record id:N}</c>, then <c>…:2</c>, <c>…:3</c> for a skipped number (the DL-2 §8.15 pattern).</summary>
    internal static string AllocationIdempotencyKey(string recordType, Guid recordId, int attempt = 1) =>
        attempt <= 1
            ? $"{recordType.ToLowerInvariant()}:{recordId:N}"
            : $"{recordType.ToLowerInvariant()}:{recordId:N}:{attempt.ToString(CultureInfo.InvariantCulture)}";

    // ── claim ───────────────────────────────────────────────────────────────────────────────────────────────

    /// <param name="audit">Table E, written by the CALLER through the in-transaction door (the handler or the port names the
    /// write member — the audit ledger credits the one that calls it); the core decides when, inside step 15's transaction.</param>
    public async Task<Response<RecordCodeClaimResult>> ClaimAsync(
        ClaimRecordCodeCommand command, RecordCodeAssignmentScope scope, RecordCodeClaimedAudit audit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(audit);
        var arm = ArmOf(command.TenantId, command.CallerService, RecordCodeAuditIntent.ClaimRequestType, AuditOperation.Create,
            command.RecordType, command.RecordId, command.CorrelationId, scope);

        // Steps 1–5 (the Platform arm has no step 1).
        var (definition, refusal) = await arm.CommonAsync(command.AllowedRecordTypes, command.HasRequiredPermission, cancellationToken);
        if (refusal is not null)
        {
            return await arm.RefuseAsync<RecordCodeClaimResult>(refusal, null, cancellationToken);
        }

        // Step 6 — the request: a record id, and no reason without a typed code (never silently ignored).
        var manual = !string.IsNullOrWhiteSpace(command.ManualCode);
        if (command.RecordId == Guid.Empty || (!manual && !string.IsNullOrWhiteSpace(command.Reason)))
        {
            return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(400, RecordCodeReasonCodes.RequestInvalid, 6), null, cancellationToken);
        }

        // Step 7 — the record already holds a code: the same one answers again, another one is refused.
        var recordType = definition!.RecordType;
        var active = await arm.Ledger.FindActiveAsync(scope.Session, recordType, command.RecordId, cancellationToken);
        if (active is not null)
        {
            return IsSameClaim(active, manual ? RecordCodeManualCode.Normalize(command.ManualCode) : null)
                ? Replay(active, command.CorrelationId)
                : await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(409, RecordCodeReasonCodes.AlreadyAssigned, 7), null, cancellationToken);
        }

        if (!manual)
        {
            return arm.IsPlatform
                ? await ClaimPlatformSystemAsync(command, arm, recordType, audit, cancellationToken)
                : await ClaimTenantSystemAsync(command, arm, definition, audit, cancellationToken);
        }

        // Step 10 — the reason (Q-9 A: a typed code needs one at creation too).
        if (!RecordCodeManualCode.TryReason(command.Reason, out var reason))
        {
            return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(400, RecordCodeReasonCodes.ReasonRequired, 10), null, cancellationToken);
        }

        // Step 11 — the format and the automatic-pattern ban.
        switch (RecordCodeManualCode.Validate(command.ManualCode, out var code))
        {
            case RecordCodeManualCodeVerdict.FormatInvalid:
                return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(400, RecordCodeReasonCodes.ManualFormatInvalid, 11), null, cancellationToken);
            case RecordCodeManualCodeVerdict.PatternReserved:
                return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(400, RecordCodeReasonCodes.PatternReserved, 11), null, cancellationToken);
        }

        // Step 13 — taken: the ledger (every status, every record) or a code the consumer still holds outside it (§8.18 item 5).
        if (await arm.Ledger.CodeExistsAsync(scope.Session, recordType, code, cancellationToken)
            || await ExternallyTakenAsync(scope, code, cancellationToken))
        {
            return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(409, RecordCodeReasonCodes.Taken, 13), code, cancellationToken);
        }

        var claim = NewClaim(arm, command.OnBehalfOfUserId, recordType, command.RecordId, code, RecordCodeClaimOrigin.Manual, reason, DateTime.UtcNow);
        return await WriteClaimAsync(arm, claim, allocationIdempotencyKey: null, audit, (_, _) => Task.FromResult<RecordCodeClaim?>(claim), cancellationToken);
    }

    /// <summary>
    /// Step 14, tenant arm — the DL-1 allocation through <see cref="ISender"/>, its steps and its own refusal row exactly as
    /// they are, in its OWN transaction. A code the consumer still holds outside the ledger is skipped: the allocation is
    /// asked for again under the next key (each attempt its own DL-1 row — a gap), three attempts in all.
    /// </summary>
    private async Task<Response<RecordCodeClaimResult>> ClaimTenantSystemAsync(
        ClaimRecordCodeCommand command, Arm arm, RecordCodeTypeDefinition definition, RecordCodeClaimedAudit audit,
        CancellationToken cancellationToken)
    {
        var prefixScope = definition.AllowedScopes.Count == 1 ? definition.AllowedScopes[0] : RecordCodePrefixScope.Group;
        string? lastCode = null;
        for (var attempt = 1; attempt <= MaximumSystemCodeAttempts; attempt++)
        {
            var key = AllocationIdempotencyKey(definition.RecordType, command.RecordId, attempt);
            var allocated = await _sender.Send(
                new AllocateRecordCodeCommand(
                    command.TenantId,
                    command.OnBehalfOfUserId,
                    command.CallerService,
                    command.AllowedRecordTypes,
                    new AllocateRecordCodeRequest(definition.RecordType, prefixScope, null, key),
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

            lastCode = allocation.Code;
            if (await ExternallyTakenAsync(arm.Scope, allocation.Code, cancellationToken))
            {
                continue;
            }

            var claim = NewClaim(arm, command.OnBehalfOfUserId, definition.RecordType, command.RecordId, allocation.Code,
                RecordCodeClaimOrigin.System, reason: null, DateTime.UtcNow);
            return await WriteClaimAsync(arm, claim, key, audit, (_, _) => Task.FromResult<RecordCodeClaim?>(claim), cancellationToken);
        }

        return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(409, RecordCodeReasonCodes.Collision, 14), lastCode, cancellationToken);
    }

    /// <summary>
    /// Step 14, Platform arm — the tenant-less counter's <c>$inc</c> in the SAME transaction as the claim (an abort takes it
    /// back). A number whose code is taken — held outside the ledger by the consumer, or in the ledger (CT-1: a legacy code
    /// taken in by a change no longer stands in the consumer's collection) — is skipped by one more increment, three in all.
    /// </summary>
    private Task<Response<RecordCodeClaimResult>> ClaimPlatformSystemAsync(
        ClaimRecordCodeCommand command, Arm arm, string recordType, RecordCodeClaimedAudit audit, CancellationToken cancellationToken)
    {
        string? lastCode = null;
        return WriteClaimAsync(
            arm,
            claim: null,
            allocationIdempotencyKey: null,
            audit,
            async (session, token) =>
            {
                for (var attempt = 1; attempt <= MaximumSystemCodeAttempts; attempt++)
                {
                    var code = PlatformCode(recordType, await RequirePlatformCounters().NextAsync(session, recordType, token));
                    lastCode = code;
                    if (await ExternallyTakenAsync(arm.Scope, code, token)
                        || await arm.Ledger.CodeExistsAsync(session, recordType, code, token))
                    {
                        continue;
                    }

                    return NewClaim(arm, command.OnBehalfOfUserId, recordType, command.RecordId, code, RecordCodeClaimOrigin.System,
                        reason: null, DateTime.UtcNow);
                }

                return null;
            },
            cancellationToken,
            () => (Verdict(409, RecordCodeReasonCodes.Collision, 14), lastCode));
    }

    /// <summary>
    /// Step 15 — the claim row and Table E in one transaction: the core's own, or the consumer's. <paramref name="resolve"/>
    /// gives the row inside that transaction (the Platform system code reads its counter there); <c>null</c> = no code could be
    /// given (<paramref name="unresolved"/> names the refusal) and nothing but the skipped numbers is written.
    /// </summary>
    private async Task<Response<RecordCodeClaimResult>> WriteClaimAsync(
        Arm arm,
        RecordCodeClaim? claim,
        string? allocationIdempotencyKey,
        RecordCodeClaimedAudit audit,
        Func<IPlatformTransactionSession, CancellationToken, Task<RecordCodeClaim?>> resolve,
        CancellationToken cancellationToken,
        Func<(RecordCodeAssignmentVerdict Verdict, string? AttemptedCode)>? unresolved = null)
    {
        RecordCodeClaim? written = claim;
        async Task<bool> BodyAsync(IPlatformTransactionSession session, CancellationToken token)
        {
            written = await resolve(session, token);
            if (written is null)
            {
                return false;
            }

            await arm.Ledger.InsertAsync(session, written, token);
            if (!await audit(session, written, arm.RecordTenantId, arm.TargetTenantId, arm.Info.CallerService, allocationIdempotencyKey, token))
            {
                throw new RecordCodeAuditOutboxInvariantException();
            }

            return true;
        }

        bool inserted;
        if (arm.Scope.Session is { } consumerSession)
        {
            // The consumer's transaction: a failure once writing began aborts it as a whole (§8.18 item 1 (d)).
            try
            {
                inserted = await BodyAsync(consumerSession, cancellationToken);
            }
            catch (RecordCodeClaimConflictException conflict)
            {
                throw arm.Abort(Verdict(409, ClaimConflictReason(arm, conflict), 15), written?.Code);
            }
            catch (RecordCodeAuditOutboxInvariantException)
            {
                arm.Scope.Logger.LogError("Record-code claim audit row for tenant {TenantId} was not inserted; nothing was written.", arm.Info.TenantId);
                throw arm.Abort(Verdict(503, RecordCodeReasonCodes.Unavailable, 15), written?.Code);
            }
        }
        else
        {
            try
            {
                inserted = await _transactions.ExecuteAsync(BodyAsync, cancellationToken);
            }
            catch (RecordCodeClaimConflictException conflict)
            {
                // A claim committed meanwhile. Whichever index the server named, the winner's row decides: this record holding
                // this code is a replay; otherwise the index says which refusal it is (§8.17, F-1).
                var lost = written!;
                var winner = await _transactions.ExecuteAsync(
                    (session, token) => arm.Ledger.FindActiveAsync(session, lost.RecordType, lost.RecordId, token),
                    cancellationToken);
                if (winner is not null && IsSameClaim(winner, lost.Origin == RecordCodeClaimOrigin.Manual ? lost.Code : null, lost.Code))
                {
                    return Replay(winner, arm.Info.CorrelationId);
                }

                return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(409, ClaimConflictReason(arm, conflict), 15), lost.Code, cancellationToken);
            }
            catch (RecordCodeAuditOutboxInvariantException)
            {
                arm.Scope.Logger.LogError("Record-code claim audit row for tenant {TenantId} was not inserted; nothing was written.", arm.Info.TenantId);
                return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(503, RecordCodeReasonCodes.Unavailable, 15), written?.Code, cancellationToken);
            }
            catch (PlatformTransactionUnavailableException exception)
            {
                arm.Scope.Logger.LogWarning(exception,
                    "Record-code claim for record {RecordId} in tenant {TenantId} could not complete; nothing was written.",
                    arm.Info.RecordId, arm.Info.TenantId);
                return await arm.RefuseAsync<RecordCodeClaimResult>(Verdict(503, RecordCodeReasonCodes.Unavailable, 15), written?.Code, cancellationToken);
            }
        }

        if (!inserted)
        {
            var (verdict, attemptedCode) = unresolved?.Invoke() ?? (Verdict(503, RecordCodeReasonCodes.Unavailable, 15), null);
            return await arm.RefuseAsync<RecordCodeClaimResult>(verdict, attemptedCode, cancellationToken);
        }

        return Response<RecordCodeClaimResult>.Success(
            new RecordCodeClaimResult(written!.Code, written.Origin, Replayed: false), 200, arm.Info.CorrelationId);
    }

    // ── change ──────────────────────────────────────────────────────────────────────────────────────────────

    /// <param name="audit">Table F, written by the caller through the in-transaction door (see <see cref="ClaimAsync"/>).</param>
    public async Task<Response<RecordCodeChangeResult>> ChangeAsync(
        ChangeRecordCodeCommand command, RecordCodeAssignmentScope scope, RecordCodeChangedAudit audit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(audit);
        var arm = ArmOf(command.TenantId, command.CallerService, RecordCodeAuditIntent.ChangeRequestType, AuditOperation.Update,
            command.RecordType, command.RecordId, command.CorrelationId, scope);

        // Steps 1–5.
        var (definition, refusal) = await arm.CommonAsync(command.AllowedRecordTypes, command.HasRequiredPermission, cancellationToken);
        if (refusal is not null)
        {
            return await arm.RefuseAsync<RecordCodeChangeResult>(refusal, null, cancellationToken);
        }

        // Step 6 — the request. A legacy adoption belongs to the Platform arm alone (F-1 c; the tenant arm takes no code
        // into the ledger — Q-22 A), and the record it names was created before now (the history's order).
        var now = DateTime.UtcNow;
        if (command.RecordId == Guid.Empty
            || (scope.LegacyAdoption is not null && !arm.IsPlatform)
            || (scope.LegacyAdoption is { } adoption && AsUtc(adoption.RecordCreatedAtUtc) >= now))
        {
            return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(400, RecordCodeReasonCodes.RequestInvalid, 6), null, cancellationToken);
        }

        // Step 7 — the record's active code; none (absent, or another tenant's record) is the one 404 body — unless the
        // Platform consumer allowed its stored code to be taken into the ledger by this change (§8.18 item 5a).
        var recordType = definition!.RecordType;
        var active = await arm.Ledger.FindActiveAsync(scope.Session, recordType, command.RecordId, cancellationToken);
        RecordCodeClaim? legacy = null;
        if (active is null)
        {
            if (scope.LegacyAdoption is null)
            {
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(404, RecordCodeReasonCodes.NotAssigned, 7), null, cancellationToken);
            }

            if (string.IsNullOrWhiteSpace(command.ExpectedCurrentCode))
            {
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(400, RecordCodeReasonCodes.RequestInvalid, 7), null, cancellationToken);
            }

            // The stored code is already a ledger row of this type: the ledger and the record disagree (DL-6 / operations).
            if (await arm.Ledger.CodeExistsAsync(scope.Session, recordType, command.ExpectedCurrentCode!, cancellationToken))
            {
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(409, RecordCodeReasonCodes.Conflict, 7), null, cancellationToken);
            }

            legacy = NewClaim(arm, command.OnBehalfOfUserId, recordType, command.RecordId, command.ExpectedCurrentCode!,
                RecordCodeClaimOrigin.Legacy, reason: null, AsUtc(scope.LegacyAdoption.RecordCreatedAtUtc));
        }
        else
        {
            // Step 8 — the caller changes the code it saw.
            if (!string.Equals(command.ExpectedCurrentCode, active.Code, StringComparison.Ordinal))
            {
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(409, RecordCodeReasonCodes.Conflict, 8), null, cancellationToken);
            }

            // Step 9 — a locked code no longer changes.
            if (active.LockedAtUtc is not null)
            {
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(409, RecordCodeReasonCodes.Locked, 9), null, cancellationToken);
            }
        }

        var current = legacy ?? active!;

        // Step 10 — the reason.
        if (!RecordCodeManualCode.TryReason(command.Reason, out var reason))
        {
            return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(400, RecordCodeReasonCodes.ReasonRequired, 10), null, cancellationToken);
        }

        // Step 11 — the new code's format and the automatic-pattern ban (the old code is never re-validated).
        switch (RecordCodeManualCode.Validate(command.NewCode, out var newCode))
        {
            case RecordCodeManualCodeVerdict.FormatInvalid:
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(400, RecordCodeReasonCodes.ManualFormatInvalid, 11), null, cancellationToken);
            case RecordCodeManualCodeVerdict.PatternReserved:
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(400, RecordCodeReasonCodes.PatternReserved, 11), null, cancellationToken);
        }

        // Step 12 — a change changes something.
        if (string.Equals(newCode, current.Code, StringComparison.Ordinal))
        {
            return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(400, RecordCodeReasonCodes.Unchanged, 12), newCode, cancellationToken);
        }

        // Step 13 — taken: every status and record, the record's own retired codes included (Q-14 A), or held outside the ledger.
        if (await arm.Ledger.CodeExistsAsync(scope.Session, recordType, newCode, cancellationToken)
            || await ExternallyTakenAsync(scope, newCode, cancellationToken))
        {
            return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(409, RecordCodeReasonCodes.Taken, 13), newCode, cancellationToken);
        }

        // Step 15 — one transaction.
        var replacement = NewClaim(arm, command.OnBehalfOfUserId, recordType, command.RecordId, newCode, RecordCodeClaimOrigin.Manual, reason, now);
        async Task<bool> BodyAsync(IPlatformTransactionSession session, CancellationToken token)
        {
            if (legacy is not null)
            {
                // (i) the stored code enters the ledger as an Active row … (ii) … and retires below, like any other.
                try
                {
                    await arm.Ledger.InsertAsync(session, legacy, token);
                }
                catch (RecordCodeClaimConflictException conflict)
                {
                    throw new LegacyAdoptionLostException(conflict);
                }
            }

            if (!await arm.Ledger.RetireIfActiveAsync(session, recordType, command.RecordId, current.Code, command.OnBehalfOfUserId, newCode, now, token))
            {
                throw new RetirementMissedException();
            }

            await arm.Ledger.InsertAsync(session, replacement, token);
            if (!await audit(session, current, replacement, arm.RecordTenantId, arm.TargetTenantId, arm.Info.CallerService, token))
            {
                throw new RecordCodeAuditOutboxInvariantException();
            }

            return true;
        }

        if (scope.Session is { } consumerSession)
        {
            try
            {
                await BodyAsync(consumerSession, cancellationToken);
            }
            catch (LegacyAdoptionLostException)
            {
                throw arm.Abort(Verdict(409, RecordCodeReasonCodes.Conflict, 15), newCode);
            }
            catch (RetirementMissedException)
            {
                // No write error happened, so the consumer's transaction still reads: the row as it is now decides.
                var seen = await arm.Ledger.FindActiveAsync(consumerSession, recordType, command.RecordId, cancellationToken);
                throw arm.Abort(Verdict(409, MissedRetirementReason(seen, current), 15), newCode);
            }
            catch (RecordCodeClaimConflictException)
            {
                throw arm.Abort(Verdict(409, RecordCodeReasonCodes.Taken, 15), newCode);
            }
            catch (RecordCodeAuditOutboxInvariantException)
            {
                scope.Logger.LogError("Record-code change audit row for tenant {TenantId} was not inserted; nothing was written.", arm.Info.TenantId);
                throw arm.Abort(Verdict(503, RecordCodeReasonCodes.Unavailable, 15), newCode);
            }
        }
        else
        {
            try
            {
                await _transactions.ExecuteAsync(BodyAsync, cancellationToken);
            }
            catch (LegacyAdoptionLostException)
            {
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(409, RecordCodeReasonCodes.Conflict, 15), newCode, cancellationToken);
            }
            catch (RetirementMissedException)
            {
                // The pre-check raced a lock or another change; the transaction aborted. The row as it is now decides.
                var seen = await _transactions.ExecuteAsync(
                    (session, token) => arm.Ledger.FindActiveAsync(session, recordType, command.RecordId, token),
                    cancellationToken);
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(409, MissedRetirementReason(seen, current), 15), newCode, cancellationToken);
            }
            catch (RecordCodeClaimConflictException)
            {
                // The new code was claimed meanwhile (the code index); the retirement rolled back with it.
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(409, RecordCodeReasonCodes.Taken, 15), newCode, cancellationToken);
            }
            catch (RecordCodeAuditOutboxInvariantException)
            {
                scope.Logger.LogError("Record-code change audit row for tenant {TenantId} was not inserted; nothing was written.", arm.Info.TenantId);
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(503, RecordCodeReasonCodes.Unavailable, 15), newCode, cancellationToken);
            }
            catch (PlatformTransactionUnavailableException exception)
            {
                scope.Logger.LogWarning(exception,
                    "Record-code change for record {RecordId} in tenant {TenantId} could not complete; nothing was written.",
                    command.RecordId, arm.Info.TenantId);
                return await arm.RefuseAsync<RecordCodeChangeResult>(Verdict(503, RecordCodeReasonCodes.Unavailable, 15), newCode, cancellationToken);
            }
        }

        return Response<RecordCodeChangeResult>.Success(
            new RecordCodeChangeResult(current.Code, newCode), 200, command.CorrelationId);
    }

    // ── shared ──────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>The value as a UTC instant; an unspecified kind is read as UTC (the port's member is named <c>…Utc</c>).</summary>
    private static DateTime AsUtc(DateTime value) =>
        value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc);

    private static string MissedRetirementReason(RecordCodeClaim? seen, RecordCodeClaim expected) =>
        seen is not null && string.Equals(seen.Code, expected.Code, StringComparison.Ordinal) && seen.LockedAtUtc is not null
            ? RecordCodeReasonCodes.Locked
            : RecordCodeReasonCodes.Conflict;

    private static string ClaimConflictReason(Arm arm, RecordCodeClaimConflictException conflict) =>
        string.Equals(conflict.IndexName, arm.Ledger.ActiveRecordIndex, StringComparison.Ordinal)
            ? RecordCodeReasonCodes.AlreadyAssigned
            : RecordCodeReasonCodes.Taken;

    private static async Task<bool> ExternallyTakenAsync(RecordCodeAssignmentScope scope, string code, CancellationToken cancellationToken) =>
        scope.ExternalCodeTaken is { } probe && await probe(code, cancellationToken);

    /// <summary>Same claim: a typed code equal after normalisation, or — with no typed code — a system code.</summary>
    private static bool IsSameClaim(RecordCodeClaim active, string? normalizedManualCode, string? systemCode = null) =>
        normalizedManualCode is not null
            ? active.Origin == RecordCodeClaimOrigin.Manual && string.Equals(active.Code, normalizedManualCode, StringComparison.Ordinal)
            : active.Origin == RecordCodeClaimOrigin.System
              && (systemCode is null || string.Equals(active.Code, systemCode, StringComparison.Ordinal));

    private static Response<RecordCodeClaimResult> Replay(RecordCodeClaim active, string correlationId) =>
        Response<RecordCodeClaimResult>.Success(new RecordCodeClaimResult(active.Code, active.Origin, Replayed: true), 200, correlationId);

    private static RecordCodeClaim NewClaim(
        Arm arm, Guid userId, string recordType, Guid recordId, string code, RecordCodeClaimOrigin origin, string? reason, DateTime claimedAtUtc) => new()
    {
        Id = Guid.NewGuid(),
        TenantId = arm.RecordTenantId,
        RecordType = recordType,
        RecordId = recordId,
        Code = code,
        Origin = origin,
        Status = RecordCodeClaimStatus.Active,
        Reason = reason,
        ClaimedAtUtc = claimedAtUtc,
        ClaimedBy = userId,
        CorrelationId = arm.Info.CorrelationId,
        CreatedBy = arm.Info.CallerService
    };

    internal static RecordCodeAssignmentVerdict Verdict(int statusCode, string reasonCode, int step) =>
        new(statusCode, reasonCode, statusCode is 403 or 404 ? AuditOutcome.Denied : AuditOutcome.Failed, step);

    private IRecordCodePlatformCounterRepository RequirePlatformCounters() =>
        _platformCounters ?? throw new PlatformTransactionUnavailableException("The platform record-code counter store is not registered.");

    private Arm ArmOf(
        Guid tenantId, string callerService, string requestType, AuditOperation operation, string recordType, Guid recordId,
        string correlationId, RecordCodeAssignmentScope scope)
    {
        var platform = tenantId == Guid.Empty;
        var info = new RecordCodeAssignmentRequestInfo(tenantId, callerService, requestType, operation, recordType, recordId, correlationId);
        IRecordCodeLedger ledger = platform
            ? new PlatformLedger(_platformClaims
                                 ?? throw new PlatformTransactionUnavailableException("The platform record-code claim store is not registered."))
            : new TenantLedger(_claims, tenantId);
        return new Arm(this, info, scope, ledger, platform);
    }

    /// <summary>One request on one arm: where its rows are filed, which ledger holds its codes, how it is refused.</summary>
    private sealed class Arm(RecordCodeAssignmentWriter owner, RecordCodeAssignmentRequestInfo info, RecordCodeAssignmentScope scope, IRecordCodeLedger ledger, bool isPlatform)
    {
        public RecordCodeAssignmentRequestInfo Info { get; } = info;
        public RecordCodeAssignmentScope Scope { get; } = scope;
        public IRecordCodeLedger Ledger { get; } = ledger;
        public bool IsPlatform { get; } = isPlatform;

        /// <summary>The tenant the audit rows are filed under: the token tenant, or the platform audit tenant (Q-19 A).</summary>
        public Guid RecordTenantId => IsPlatform ? AuditTenantIds.PlatformSystemTenantId : Info.TenantId;

        public Guid? TargetTenantId => IsPlatform ? null : Info.TenantId;

        public Task<(RecordCodeTypeDefinition? Definition, RecordCodeAssignmentVerdict? Refusal)> CommonAsync(
            IReadOnlySet<string> allowedRecordTypes, bool hasRequiredPermission, CancellationToken cancellationToken) =>
            IsPlatform
                ? Task.FromResult(RecordCodePlatformSteps.Common(Info.RecordType, allowedRecordTypes, hasRequiredPermission))
                : RecordCodeAssignmentSteps.CommonAsync(owner._tenants, Info.TenantId, Info.RecordType, allowedRecordTypes, hasRequiredPermission, cancellationToken);

        /// <summary>The answer in the envelope and Table H in its own short transaction (never the consumer's).</summary>
        public Task<Response<T>> RefuseAsync<T>(RecordCodeAssignmentVerdict verdict, string? attemptedCode, CancellationToken cancellationToken) =>
            IsPlatform
                ? RecordCodePlatformSteps.RefuseAsync<T>(owner._refusalWriter, owner._transactions, Scope.Logger, Info, verdict, attemptedCode, cancellationToken)
                : RecordCodeAssignmentSteps.RefuseAsync<T>(owner._refusalWriter, owner._transactions, Scope.Logger, Info, verdict, attemptedCode, cancellationToken);

        public RecordCodeAssignmentAbortedException Abort(RecordCodeAssignmentVerdict verdict, string? attemptedCode) =>
            new(verdict.StatusCode, verdict.ReasonCode, Info.CorrelationId,
                token => RefuseAsync<bool>(verdict, attemptedCode, token));
    }

    /// <summary>The ledger of one arm, in the tenant ledger's row shape (a Platform row is shown under the platform audit tenant).</summary>
    private interface IRecordCodeLedger
    {
        string ActiveRecordIndex { get; }
        Task InsertAsync(IPlatformTransactionSession session, RecordCodeClaim claim, CancellationToken cancellationToken);
        Task<bool> RetireIfActiveAsync(IPlatformTransactionSession session, string recordType, Guid recordId, string expectedCode,
            Guid retiredBy, string replacedByCode, DateTime retiredAtUtc, CancellationToken cancellationToken);
        Task<RecordCodeClaim?> FindActiveAsync(IPlatformTransactionSession? session, string recordType, Guid recordId, CancellationToken cancellationToken);
        Task<bool> CodeExistsAsync(IPlatformTransactionSession? session, string recordType, string code, CancellationToken cancellationToken);
    }

    private sealed class TenantLedger(IRecordCodeClaimRepository claims, Guid tenantId) : IRecordCodeLedger
    {
        public string ActiveRecordIndex => RecordCodeClaimConflictException.ActiveRecordIndex;

        public Task InsertAsync(IPlatformTransactionSession session, RecordCodeClaim claim, CancellationToken cancellationToken) =>
            claims.InsertAsync(session, tenantId, claim, cancellationToken);

        public Task<bool> RetireIfActiveAsync(IPlatformTransactionSession session, string recordType, Guid recordId, string expectedCode,
            Guid retiredBy, string replacedByCode, DateTime retiredAtUtc, CancellationToken cancellationToken) =>
            claims.RetireIfActiveAsync(session, tenantId, recordType, recordId, expectedCode, retiredBy, replacedByCode, retiredAtUtc, cancellationToken);

        public Task<RecordCodeClaim?> FindActiveAsync(IPlatformTransactionSession? session, string recordType, Guid recordId, CancellationToken cancellationToken) =>
            session is null
                ? claims.FindActiveAsync(tenantId, recordType, recordId, cancellationToken)
                : claims.FindActiveAsync(session, tenantId, recordType, recordId, cancellationToken);

        // The tenant ledger's taken-check is DL-3's read (no session overload — the five DL-3 interfaces do not change).
        public Task<bool> CodeExistsAsync(IPlatformTransactionSession? session, string recordType, string code, CancellationToken cancellationToken) =>
            claims.CodeExistsAsync(tenantId, recordType, code, cancellationToken);
    }

    private sealed class PlatformLedger(IRecordCodePlatformClaimRepository claims) : IRecordCodeLedger
    {
        public string ActiveRecordIndex => RecordCodePlatformClaim.ActiveRecordIndex;

        public Task InsertAsync(IPlatformTransactionSession session, RecordCodeClaim claim, CancellationToken cancellationToken) =>
            claims.InsertAsync(session, new RecordCodePlatformClaim
            {
                Id = claim.Id,
                RecordType = claim.RecordType,
                RecordId = claim.RecordId,
                Code = claim.Code,
                Origin = claim.Origin,
                Status = claim.Status,
                Reason = claim.Reason,
                ClaimedAtUtc = claim.ClaimedAtUtc,
                ClaimedBy = claim.ClaimedBy,
                CorrelationId = claim.CorrelationId,
                CreatedBy = claim.CreatedBy
            }, cancellationToken);

        public Task<bool> RetireIfActiveAsync(IPlatformTransactionSession session, string recordType, Guid recordId, string expectedCode,
            Guid retiredBy, string replacedByCode, DateTime retiredAtUtc, CancellationToken cancellationToken) =>
            claims.RetireIfActiveAsync(session, recordType, recordId, expectedCode, retiredBy, replacedByCode, retiredAtUtc, cancellationToken);

        public async Task<RecordCodeClaim?> FindActiveAsync(IPlatformTransactionSession? session, string recordType, Guid recordId, CancellationToken cancellationToken) =>
            View(session is null
                ? await claims.FindActiveAsync(recordType, recordId, cancellationToken)
                : await claims.FindActiveAsync(session, recordType, recordId, cancellationToken));

        public Task<bool> CodeExistsAsync(IPlatformTransactionSession? session, string recordType, string code, CancellationToken cancellationToken) =>
            session is null
                ? claims.CodeExistsAsync(recordType, code, cancellationToken)
                : claims.CodeExistsAsync(session, recordType, code, cancellationToken);

        private static RecordCodeClaim? View(RecordCodePlatformClaim? row) => row is null ? null : new RecordCodeClaim
        {
            Id = row.Id,
            TenantId = AuditTenantIds.PlatformSystemTenantId,
            RecordType = row.RecordType,
            RecordId = row.RecordId,
            Code = row.Code,
            Origin = row.Origin,
            Status = row.Status,
            Reason = row.Reason,
            ClaimedAtUtc = row.ClaimedAtUtc,
            ClaimedBy = row.ClaimedBy,
            RetiredAtUtc = row.RetiredAtUtc,
            RetiredBy = row.RetiredBy,
            ReplacedByCode = row.ReplacedByCode,
            LockedAtUtc = row.LockedAtUtc,
            LockedBy = row.LockedBy,
            CorrelationId = row.CorrelationId,
            CreatedBy = row.CreatedBy
        };
    }

    /// <summary>The conditional retirement matched nothing: abort the transaction (not a Mongo exception — rethrown as it is).</summary>
    private sealed class RetirementMissedException() : Exception("The active record code changed or was locked after the pre-check.");

    /// <summary>The legacy row met a unique index: the stored code or the record's active slot was taken meanwhile.</summary>
    private sealed class LegacyAdoptionLostException(Exception innerException)
        : Exception("The stored record code could not be taken into the ledger.", innerException);
}

/// <summary>Table E as the caller writes it: the claim row, the tenant it is filed under, its target, the caller service, the DL-1 key.</summary>
public delegate Task<bool> RecordCodeClaimedAudit(
    IPlatformTransactionSession session, RecordCodeClaim claim, Guid recordTenantId, Guid? targetTenantId, string callerService,
    string? allocationIdempotencyKey, CancellationToken cancellationToken);

/// <summary>Table F as the caller writes it: the retired row, the new row, the tenant it is filed under, its target, the caller service.</summary>
public delegate Task<bool> RecordCodeChangedAudit(
    IPlatformTransactionSession session, RecordCodeClaim retired, RecordCodeClaim replacement, Guid recordTenantId, Guid? targetTenantId,
    string callerService, CancellationToken cancellationToken);

/// <summary>
/// How one claim or change runs: the caller's logger, and — for the session-bound port methods — the consumer's transaction
/// session, its probe for codes it still holds outside the ledger, and (Platform arm only) the permission to take the
/// record's stored code into the ledger by this change.
/// </summary>
public sealed record RecordCodeAssignmentScope(
    ILogger Logger,
    IPlatformTransactionSession? Session = null,
    Func<string, CancellationToken, Task<bool>>? ExternalCodeTaken = null,
    RecordCodeLegacyAdoption? LegacyAdoption = null);

/// <summary>
/// MOD-0040-FU02 DL-4 §8.18 item 1 (d) — a session-bound claim or change failed AFTER it began writing in the consumer's
/// transaction (a lost race on a unique index, a retirement that matched nothing, the audit door answering <c>false</c>).
/// Not a MongoException: the transaction executor aborts and rethrows it as it is. The consumer's handler catches it outside
/// its transaction body and takes the engine's answer — and the refusal row, written in its own short transaction — from
/// <see cref="ToResponseAsync{T}"/>.
/// </summary>
public sealed class RecordCodeAssignmentAbortedException : Exception
{
    private readonly Func<CancellationToken, Task<Response<bool>>> _refuse;

    internal RecordCodeAssignmentAbortedException(
        int statusCode, string reasonCode, string correlationId, Func<CancellationToken, Task<Response<bool>>> refuse)
        : base($"The record-code assignment aborted the consumer's transaction: {reasonCode}.")
    {
        StatusCode = statusCode;
        ReasonCode = reasonCode;
        CorrelationId = correlationId;
        _refuse = refuse;
    }

    public int StatusCode { get; }
    public string ReasonCode { get; }
    public string CorrelationId { get; }

    /// <summary>Writes the refusal row (best effort) and gives the engine's answer in the consumer's envelope.</summary>
    public async Task<Response<T>> ToResponseAsync<T>(CancellationToken cancellationToken)
    {
        var refusal = await _refuse(cancellationToken);
        return Response<T>.Fail(refusal.Errors, StatusCode, ReasonCode, CorrelationId);
    }
}

/// <summary>
/// MOD-0040-FU02 DL-4 §8.18 item 2 — the Platform arm's shared steps and refusal path. No step 1 (there is no tenant); step 3
/// also requires the catalogue's <see cref="RecordCodeTypeDefinition.PlatformBinding"/>, so a tenant type (<c>TTY</c>) is
/// never served here. Refusal rows are filed under the platform audit tenant with no target tenant (Q-19 A).
/// </summary>
internal static class RecordCodePlatformSteps
{
    /// <param name="hasRequiredPermission"><c>null</c> = the request has no step 4.</param>
    public static (RecordCodeTypeDefinition? Definition, RecordCodeAssignmentVerdict? Refusal) Common(
        string? recordType, IReadOnlySet<string> allowedRecordTypes, bool? hasRequiredPermission)
    {
        // Step 2 — the catalogue.
        if (recordType is null || !RecordCodeTypeCatalog.TryGet(recordType, out var definition))
        {
            return (null, new RecordCodeAssignmentVerdict(422, RecordCodeReasonCodes.RecordTypeUnknown, AuditOutcome.Failed, 2));
        }

        // Step 3 — a Platform type this caller may ask for.
        if (definition.PlatformBinding is null || !allowedRecordTypes.Contains(recordType))
        {
            return (definition, new RecordCodeAssignmentVerdict(403, RecordCodeReasonCodes.Forbidden, AuditOutcome.Denied, 3));
        }

        // Step 4 — the binding's key (not distinguishing for a platform actor; the protection is the port's defence).
        if (hasRequiredPermission == false)
        {
            return (definition, new RecordCodeAssignmentVerdict(403, RecordCodeReasonCodes.PermissionMissing, AuditOutcome.Denied, 4));
        }

        // Step 5 — only an İKİSİ DE type is claimed or changed here.
        if (!string.Equals(definition.Class, RecordCodeAssignmentSteps.BothClass, StringComparison.Ordinal))
        {
            return (definition, new RecordCodeAssignmentVerdict(409, RecordCodeReasonCodes.Immutable, AuditOutcome.Failed, 5));
        }

        return (definition, null);
    }

    public static async Task<Response<T>> RefuseAsync<T>(
        ITransactionalAuditRefusalWriter? refusalWriter,
        IPlatformTransactionExecutor transactions,
        ILogger logger,
        RecordCodeAssignmentRequestInfo request,
        RecordCodeAssignmentVerdict verdict,
        string? attemptedCode,
        CancellationToken cancellationToken)
    {
        logger.LogWarning(
            "Platform record-code {RequestType} refused: {ReasonCode} at step {Step}; correlation {CorrelationId}.",
            request.RequestType, verdict.ReasonCode, verdict.Step, request.CorrelationId);
        if (refusalWriter is not null)
        {
            try
            {
                var written = await RecordCodeAuditIntent.EnqueueAssignmentRefusalAsync(
                    refusalWriter,
                    transactions,
                    new RecordCodeAssignmentRefusal(
                        AuditTenantIds.PlatformSystemTenantId,
                        AuditTenantIds.PlatformSystemTenantId,
                        request.CallerService,
                        verdict.Outcome,
                        request.RequestType,
                        request.Operation,
                        verdict.ReasonCode,
                        verdict.Step,
                        verdict.Step > 2 ? request.RecordType : null,
                        request.RecordId == Guid.Empty ? null : request.RecordId,
                        verdict.Step > 11 ? attemptedCode : null,
                        request.CorrelationId),
                    AuditTenantIds.PlatformSystemTenantId,
                    targetTenantId: null,
                    cancellationToken);
                if (!written)
                {
                    logger.LogWarning("Platform record-code refusal record ({ReasonCode}) was not inserted.", verdict.ReasonCode);
                }
            }
            catch (Exception exception) when (exception is TransactionOwnedAuditRefusedException or PlatformTransactionUnavailableException)
            {
                logger.LogWarning(exception, "Platform record-code refusal record ({ReasonCode}) could not be written; the answer stands.", verdict.ReasonCode);
            }
        }

        return Response<T>.Fail(RecordCodeAssignmentSteps.Describe(verdict.ReasonCode), verdict.StatusCode, verdict.ReasonCode, request.CorrelationId);
    }
}
