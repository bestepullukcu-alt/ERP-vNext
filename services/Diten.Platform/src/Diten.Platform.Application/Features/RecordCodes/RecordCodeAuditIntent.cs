using System.Globalization;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Domain.Entities.RecordCodes;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Enums.RecordCodes;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Features.RecordCodes;

/// <summary>
/// MOD-0040-FU02 §21.3, §21.5 — the record-code audit records, said as INTENTS on the in-transaction door
/// (<c>CanonicalTransactionalAuditOutboxWriter</c>): the canonical payload and the actor are built there. One method per
/// table — A (allocation), B (allocation refusal), C (group-prefix alignment), D (alignment refusal) and, from DL-3, E (claim),
/// F (reasoned change), G (usage lock), H (claim / change / lock refusal). Public because the
/// trusted executor in the API layer writes the platform-actor refusal too (pack §8.5 (a)). No outbox key ever derives
/// from the client's idempotency key: an allocation's from the allocation id, a refusal's from a new Guid.
/// </summary>
public static class RecordCodeAuditIntent
{
    public const string SourceModule = "MOD-0040-FU02";
    public const string AllocateRequestType = "AllocateRecordCodeCommand";
    public const string AllocationEntityType = "RecordCodeAllocation";
    public const string AllocatedEventName = "platform.record-code.allocated";
    public const string AllocationRefusedEventName = "platform.record-code.allocation-refused";

    public const string AlignRequestType = "AlignRecordCodeGroupPrefixCommand";
    public const string GroupPrefixEntityType = "RecordCodeGroupPrefix";
    public const string GroupPrefixAlignedEventName = "platform.record-code.group-prefix.aligned";
    public const string GroupPrefixAlignRefusedEventName = "platform.record-code.group-prefix.align-refused";

    /// <summary>Table A — a new allocation, in the allocation's own transaction.</summary>
    public static Task<bool> EnqueueAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        RecordCodeAllocation allocation,
        string callerService,
        bool groupPrefixLockedNow,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(allocation);
        return writer.TryEnqueueAsync(session, new AuditOutboxWriteRequest
        {
            TenantId = allocation.TenantId,
            CorrelationId = Guid.NewGuid(),
            IdempotencyKey = $"record-code:allocated:{allocation.Id:N}",
            RequestType = AllocateRequestType,
            Operation = AuditOperation.Create,
            EntityType = AllocationEntityType,
            EntityId = allocation.Id,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.PlatformConfiguration,
                TargetTenantId = allocation.TenantId,
                SourceService = callerService,
                SourceModule = SourceModule,
                AfterState = new Dictionary<string, object?>
                {
                    ["Code"] = allocation.Code,
                    ["Sequence"] = allocation.Sequence,
                    ["RecordType"] = allocation.RecordType,
                    ["PrefixScope"] = allocation.PrefixScope.ToString(),
                    ["Prefix"] = allocation.Prefix,
                    ["LegalEntityId"] = allocation.LegalEntityId?.ToString("D")
                },
                Metadata = new Dictionary<string, object?>
                {
                    ["EventName"] = AllocatedEventName,
                    ["IdempotencyKey"] = allocation.IdempotencyKey,
                    ["GroupPrefixLockedNow"] = groupPrefixLockedNow
                }
            }
        }, cancellationToken);
    }

    /// <summary>
    /// Table B — a refused allocation, in its OWN short transaction (never the business transaction). Body keys are written
    /// only when the body was parsed (steps 6–13), <c>Prefix</c> only when a prefix was resolved; no code, no sequence.
    /// </summary>
    public static Task<bool> EnqueueRefusalAsync(
        ITransactionalAuditRefusalWriter writer,
        IPlatformTransactionExecutor transactions,
        RecordCodeAllocationRefusal refusal,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(refusal);

        var metadata = new Dictionary<string, object?>
        {
            ["EventName"] = AllocationRefusedEventName,
            ["ReasonCode"] = refusal.ReasonCode,
            ["EvaluationStep"] = refusal.EvaluationStep
        };
        if (refusal.Body is { } body)
        {
            metadata["IdempotencyKey"] = body.IdempotencyKey;
            metadata["RecordType"] = body.RecordType;
            metadata["PrefixScope"] = body.PrefixScope.ToString();
            if (body.LegalEntityId is { } legalEntityId)
            {
                metadata["LegalEntityId"] = legalEntityId.ToString("D");
            }
        }

        if (refusal.Prefix is not null)
        {
            metadata["Prefix"] = refusal.Prefix;
        }

        var request = new AuditOutboxWriteRequest
        {
            TenantId = refusal.RecordTenantId,
            CorrelationId = Guid.NewGuid(),
            IdempotencyKey = $"record-code:refused:{Guid.NewGuid():N}",
            RequestType = AllocateRequestType,
            Operation = AuditOperation.Create,
            EntityType = AllocationEntityType,
            EntityId = null,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.PlatformConfiguration,
                TargetTenantId = refusal.TargetTenantId,
                SourceService = refusal.SourceService,
                SourceModule = SourceModule,
                Metadata = metadata
            }
        };
        return transactions.ExecuteAsync(
            (session, token) => writer.TryEnqueueRefusalAsync(session, request, refusal.Outcome, token),
            cancellationToken);
    }

    /// <summary>
    /// Table C — a group-prefix alignment that changed the setting, in the setting write's transaction. The first alignment
    /// is a Create with no before-state; every later one is an Update whose before-state names both keys.
    /// </summary>
    public static Task<bool> EnqueueGroupPrefixAlignedAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        Guid tenantId,
        Guid settingId,
        RecordCodeGroupPrefix? before,
        string afterGroupPrefix,
        DateTime? afterLockedAtUtc,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        return writer.TryEnqueueAsync(session, new AuditOutboxWriteRequest
        {
            TenantId = tenantId,
            CorrelationId = Guid.NewGuid(),
            IdempotencyKey = $"record-code:group-prefix-aligned:{Guid.NewGuid():N}",
            RequestType = AlignRequestType,
            Operation = before is null ? AuditOperation.Create : AuditOperation.Update,
            EntityType = GroupPrefixEntityType,
            EntityId = settingId,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.PlatformConfiguration,
                TargetTenantId = tenantId,
                SourceModule = SourceModule,
                BeforeState = before is null
                    ? null
                    : new Dictionary<string, object?>
                    {
                        ["GroupPrefix"] = before.GroupPrefix,
                        ["LockedAtUtc"] = Iso(before.LockedAtUtc)
                    },
                AfterState = new Dictionary<string, object?>
                {
                    ["GroupPrefix"] = afterGroupPrefix,
                    ["LockedAtUtc"] = Iso(afterLockedAtUtc)
                },
                Metadata = new Dictionary<string, object?> { ["EventName"] = GroupPrefixAlignedEventName }
            }
        }, cancellationToken);
    }

    /// <summary>Table D — a refused alignment, in its OWN short transaction; always <c>Failed</c>.</summary>
    public static Task<bool> EnqueueGroupPrefixAlignRefusalAsync(
        ITransactionalAuditRefusalWriter writer,
        IPlatformTransactionExecutor transactions,
        Guid recordTenantId,
        Guid? targetTenantId,
        AuditOperation operation,
        Guid? settingId,
        IReadOnlyDictionary<string, object?> metadata,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(transactions);
        var values = new Dictionary<string, object?> { ["EventName"] = GroupPrefixAlignRefusedEventName };
        foreach (var pair in metadata)
        {
            values[pair.Key] = pair.Value;
        }

        var request = new AuditOutboxWriteRequest
        {
            TenantId = recordTenantId,
            CorrelationId = Guid.NewGuid(),
            IdempotencyKey = $"record-code:group-prefix-align-refused:{Guid.NewGuid():N}",
            RequestType = AlignRequestType,
            Operation = operation,
            EntityType = GroupPrefixEntityType,
            EntityId = settingId,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.PlatformConfiguration,
                TargetTenantId = targetTenantId,
                SourceModule = SourceModule,
                Metadata = values
            }
        };
        return transactions.ExecuteAsync(
            (session, token) => writer.TryEnqueueRefusalAsync(session, request, AuditOutcome.Failed, token),
            cancellationToken);
    }

    // ── DL-3 (§21.5) — the İKİSİ DE engine: Tables E, F, G in the business transaction, H in its own short transaction ──

    public const string ClaimRequestType = "ClaimRecordCodeCommand";
    public const string ChangeRequestType = "ChangeRecordCodeCommand";
    public const string LockRequestType = "LockRecordCodeCommand";
    public const string ClaimEntityType = "RecordCodeClaim";
    public const string ClaimedEventName = "platform.record-code.claimed";
    public const string ChangedEventName = "platform.record-code.changed";
    public const string LockedEventName = "platform.record-code.locked";
    public const string ClaimRefusedEventName = "platform.record-code.claim-refused";
    public const string ChangeRefusedEventName = "platform.record-code.change-refused";
    public const string LockRefusedEventName = "platform.record-code.lock-refused";

    /// <summary>
    /// Table E — a claim, in the claim row's transaction. <c>EntityId</c> is the RECORD (the claim id is in the metadata and
    /// the outbox key); the reason only for a typed code, the DL-1 ledger key only for a system code.
    /// </summary>
    public static Task<bool> EnqueueClaimedAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        RecordCodeClaim claim,
        string callerService,
        string? allocationIdempotencyKey,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(claim);
        return EnqueueClaimedAsync(writer, session, claim, claim.TenantId, claim.TenantId, callerService, allocationIdempotencyKey, cancellationToken);
    }

    /// <summary>
    /// DL-4 (§21.6) — Table E with the tenant the row is filed under and its target named by the caller: the tenant arm
    /// passes the claim's tenant twice; the Platform arm (Table E-P) files under the platform audit tenant with no target
    /// and has no DL-1 ledger key (a tenant-less system code comes from the platform counter).
    /// </summary>
    public static Task<bool> EnqueueClaimedAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        RecordCodeClaim claim,
        Guid recordTenantId,
        Guid? targetTenantId,
        string callerService,
        string? allocationIdempotencyKey,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(claim);
        var metadata = new Dictionary<string, object?>
        {
            ["EventName"] = ClaimedEventName,
            ["RecordType"] = claim.RecordType,
            ["ClaimId"] = claim.Id.ToString("D")
        };
        if (claim.Origin == RecordCodeClaimOrigin.Manual)
        {
            metadata["Reason"] = claim.Reason;
        }
        else if (targetTenantId is not null)
        {
            metadata["AllocationIdempotencyKey"] = allocationIdempotencyKey;
        }

        return writer.TryEnqueueAsync(session, new AuditOutboxWriteRequest
        {
            TenantId = recordTenantId,
            CorrelationId = CorrelationOf(claim.CorrelationId),
            IdempotencyKey = $"record-code:claimed:{claim.Id:N}",
            RequestType = ClaimRequestType,
            Operation = AuditOperation.Create,
            EntityType = ClaimEntityType,
            EntityId = claim.RecordId,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.PlatformConfiguration,
                TargetTenantId = targetTenantId,
                SourceService = callerService,
                SourceModule = SourceModule,
                AfterState = new Dictionary<string, object?>
                {
                    ["Code"] = claim.Code,
                    ["Origin"] = claim.Origin.ToString(),
                    ["Status"] = RecordCodeClaimStatus.Active.ToString(),
                    ["RecordType"] = claim.RecordType,
                    ["RecordId"] = claim.RecordId.ToString("D")
                },
                Metadata = metadata
            }
        }, cancellationToken);
    }

    /// <summary>
    /// Table F — a reasoned change, in the retirement's and the new row's transaction: old code, new code, reason, person
    /// (the door's actor), time (the door's <c>OccurredAtUtc</c>) on one row (RCS-001 §2).
    /// </summary>
    public static Task<bool> EnqueueChangedAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        RecordCodeClaim retired,
        RecordCodeClaim replacement,
        string callerService,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(replacement);
        return EnqueueChangedAsync(writer, session, retired, replacement, replacement.TenantId, replacement.TenantId, callerService, cancellationToken);
    }

    /// <summary>DL-4 (§21.6) — Table F with the filing tenant and the target named by the caller (Table F-P: platform audit tenant, no target).</summary>
    public static Task<bool> EnqueueChangedAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        RecordCodeClaim retired,
        RecordCodeClaim replacement,
        Guid recordTenantId,
        Guid? targetTenantId,
        string callerService,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(retired);
        ArgumentNullException.ThrowIfNull(replacement);
        return writer.TryEnqueueAsync(session, new AuditOutboxWriteRequest
        {
            TenantId = recordTenantId,
            CorrelationId = CorrelationOf(replacement.CorrelationId),
            IdempotencyKey = $"record-code:changed:{replacement.Id:N}",
            RequestType = ChangeRequestType,
            Operation = AuditOperation.Update,
            EntityType = ClaimEntityType,
            EntityId = replacement.RecordId,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.PlatformConfiguration,
                TargetTenantId = targetTenantId,
                SourceService = callerService,
                SourceModule = SourceModule,
                BeforeState = new Dictionary<string, object?> { ["Code"] = retired.Code },
                AfterState = new Dictionary<string, object?> { ["Code"] = replacement.Code },
                Metadata = new Dictionary<string, object?>
                {
                    ["EventName"] = ChangedEventName,
                    ["RecordType"] = replacement.RecordType,
                    ["Reason"] = replacement.Reason,
                    ["RetiredClaimId"] = retired.Id.ToString("D"),
                    ["NewClaimId"] = replacement.Id.ToString("D")
                }
            }
        }, cancellationToken);
    }

    /// <summary>Table G — the usage lock, only when this transaction wrote it (an already-locked row writes nothing).</summary>
    public static Task<bool> EnqueueLockedAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        RecordCodeClaim claim,
        DateTime lockedAtUtc,
        string callerService,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(claim);
        return EnqueueLockedAsync(writer, session, claim, lockedAtUtc, claim.TenantId, claim.TenantId, callerService, cancellationToken);
    }

    /// <summary>DL-4 (§21.6) — Table G with the filing tenant and the target named by the caller.</summary>
    public static Task<bool> EnqueueLockedAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        RecordCodeClaim claim,
        DateTime lockedAtUtc,
        Guid recordTenantId,
        Guid? targetTenantId,
        string callerService,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(claim);
        return writer.TryEnqueueAsync(session, new AuditOutboxWriteRequest
        {
            TenantId = recordTenantId,
            CorrelationId = CorrelationOf(claim.CorrelationId),
            IdempotencyKey = $"record-code:locked:{claim.Id:N}",
            RequestType = LockRequestType,
            Operation = AuditOperation.Update,
            EntityType = ClaimEntityType,
            EntityId = claim.RecordId,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.PlatformConfiguration,
                TargetTenantId = targetTenantId,
                SourceService = callerService,
                SourceModule = SourceModule,
                BeforeState = new Dictionary<string, object?> { ["LockedAtUtc"] = null },
                AfterState = new Dictionary<string, object?> { ["LockedAtUtc"] = Iso(lockedAtUtc) },
                Metadata = new Dictionary<string, object?>
                {
                    ["EventName"] = LockedEventName,
                    ["RecordType"] = claim.RecordType,
                    ["Code"] = claim.Code
                }
            }
        }, cancellationToken);
    }

    /// <summary>
    /// Table H — a refused claim, change or lock, in its OWN short transaction; never the reason text. <c>RecordType</c> only
    /// once step 2 passed, <c>AttemptedCode</c> only once step 11 passed (the normalised code).
    /// </summary>
    public static Task<bool> EnqueueAssignmentRefusalAsync(
        ITransactionalAuditRefusalWriter writer,
        IPlatformTransactionExecutor transactions,
        RecordCodeAssignmentRefusal refusal,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(refusal);
        return EnqueueAssignmentRefusalAsync(writer, transactions, refusal, refusal.RecordTenantId, refusal.TargetTenantId, cancellationToken);
    }

    /// <summary>
    /// DL-4 (§21.6) — Table H with the filing tenant and the target named by the caller; the two tenant members of
    /// <paramref name="refusal"/> are not read. The Platform arm files under the platform audit tenant with no target.
    /// </summary>
    public static Task<bool> EnqueueAssignmentRefusalAsync(
        ITransactionalAuditRefusalWriter writer,
        IPlatformTransactionExecutor transactions,
        RecordCodeAssignmentRefusal refusal,
        Guid recordTenantId,
        Guid? targetTenantId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(refusal);
        var metadata = new Dictionary<string, object?>
        {
            ["EventName"] = refusal.RequestType switch
            {
                ChangeRequestType => ChangeRefusedEventName,
                LockRequestType => LockRefusedEventName,
                _ => ClaimRefusedEventName
            },
            ["ReasonCode"] = refusal.ReasonCode,
            ["EvaluationStep"] = refusal.EvaluationStep
        };
        if (refusal.RecordType is not null)
        {
            metadata["RecordType"] = refusal.RecordType;
        }

        if (refusal.AttemptedCode is not null)
        {
            metadata["AttemptedCode"] = refusal.AttemptedCode;
        }

        var request = new AuditOutboxWriteRequest
        {
            TenantId = recordTenantId,
            CorrelationId = CorrelationOf(refusal.CorrelationId),
            IdempotencyKey = $"record-code:assignment-refused:{Guid.NewGuid():N}",
            RequestType = refusal.RequestType,
            Operation = refusal.Operation,
            EntityType = ClaimEntityType,
            EntityId = refusal.RecordId,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.PlatformConfiguration,
                TargetTenantId = targetTenantId,
                SourceService = refusal.SourceService,
                SourceModule = SourceModule,
                Metadata = metadata
            }
        };
        return transactions.ExecuteAsync(
            (session, token) => writer.TryEnqueueRefusalAsync(session, request, refusal.Outcome, token),
            cancellationToken);
    }

    /// <summary>The command's correlation when it is a Guid; the door uses the request's own when one is in scope anyway.</summary>
    private static Guid CorrelationOf(string? correlationId) =>
        Guid.TryParse(correlationId, out var parsed) && parsed != Guid.Empty ? parsed : Guid.NewGuid();

    private static string? Iso(DateTime? value) =>
        value is { } utc ? DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToString("O", CultureInfo.InvariantCulture) : null;
}

/// <summary>
/// One refused allocation as Table B records it. <see cref="RecordTenantId"/> is where the record is filed (the token
/// tenant; the platform audit tenant for a platform actor or an absent tenant); <see cref="Body"/> is null before step 6.
/// </summary>
public sealed record RecordCodeAllocationRefusal(
    Guid RecordTenantId,
    Guid? TargetTenantId,
    string? SourceService,
    AuditOutcome Outcome,
    string ReasonCode,
    int EvaluationStep,
    AllocateRecordCodeRequest? Body,
    string? Prefix);

/// <summary>
/// MOD-0040-FU02 DL-3 — one refused claim, change or lock as Table H records it. <see cref="RecordTenantId"/> is where the row is
/// filed (the token tenant; the platform audit tenant when the tenant record is absent); <see cref="RecordId"/> is null for an
/// empty record id; the reason text is never carried.
/// </summary>
public sealed record RecordCodeAssignmentRefusal(
    Guid RecordTenantId,
    Guid TargetTenantId,
    string SourceService,
    AuditOutcome Outcome,
    string RequestType,
    AuditOperation Operation,
    string ReasonCode,
    int EvaluationStep,
    string? RecordType,
    Guid? RecordId,
    string? AttemptedCode,
    string CorrelationId);
