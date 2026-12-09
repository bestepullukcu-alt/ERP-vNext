using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using Microsoft.Extensions.Logging;

namespace Diten.ProcurementService.Application.Features.Grn.Services;

/// <summary>Which command drives the posting: the form (<c>RecordGrn</c>, key path) or the record itself (<c>RetryGrnPosting</c>).</summary>
public enum GrnPostingOrigin
{
    Form = 0,
    Retry = 1
}

/// <summary>
/// MOD-0142-FU01 §8.2 — the Draft-first state machine of a goods receipt's stock posting: LOCATION check (2a), lease (2b),
/// lots (3), movements (4), compensation of a definite rejection (5) and the uncertain stop (6). The handlers only build,
/// call and answer (handler-design: an external HTTP orchestration is not a handler's job).
///
/// <para>ONE WORKER PER GRN: every continuation takes the lease with an atomic conditional write and renews it right before
/// EVERY upstream call; a write or renewal that does not hold means another request took over — this one stops without a
/// new upstream call (503 <c>GRN_POSTING_UNCERTAIN</c>).</para>
///
/// <para>STABLE REQUESTS: <c>GrnId</c>, <c>ReceivedAt</c> and each line's <c>CompensationStartedAt</c> are written once;
/// the upstream keys are derived from the record's own <c>IdempotencyKey</c> (<c>{key}#lot#{n}</c>, <c>{key}#a{attempt}#{i}</c>,
/// <c>{key}#a{attempt}#{i}#comp</c>) — a continuation re-sends byte-identical requests and INVENTORY / TRACE replay.</para>
///
/// <para>NO SHADOW STOCK: only the returned <c>transactionId</c> / <c>lotId</c> references are stored.</para>
/// </summary>
public sealed class GrnInventoryPostingService
{
    private readonly IGrnRepository _repository;
    private readonly IInventoryPostingClient _inventory;
    private readonly ITraceLotClient _trace;
    private readonly ILocationReferenceClient _locations;
    private readonly IUpstreamCallContext _context;
    private readonly GrnPostingOptions _options;
    private readonly TimeProvider _clock;
    private readonly ILogger<GrnInventoryPostingService> _logger;

    /// <summary>MOD-0142 DL-6 §8 (c): the order whose status the completion writes (resolved by DI; null only in the FU01-era test kit).</summary>
    private readonly IPurchaseOrderRepository? _purchaseOrders;

    public GrnInventoryPostingService(
        IGrnRepository repository,
        IInventoryPostingClient inventory,
        ITraceLotClient trace,
        ILocationReferenceClient locations,
        IUpstreamCallContext context,
        GrnPostingOptions options,
        TimeProvider clock,
        ILogger<GrnInventoryPostingService> logger,
        IPurchaseOrderRepository? purchaseOrders = null)
    {
        _purchaseOrders = purchaseOrders;
        _repository = repository;
        _inventory = inventory;
        _trace = trace;
        _locations = locations;
        _context = context;
        _options = options;
        _clock = clock;
        _logger = logger;
    }

    /// <summary>The work of one request on one GRN: the claimed record and the lease token it writes with.</summary>
    private sealed record Session(GoodsReceipt Entity, string Token, GrnPostingOrigin Origin, int SuccessStatus);

    private sealed record Rejection(string UpstreamCode, string ResponseCode, int ResponseStatus);

    // ── entry points ────────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// §8.2 step 2 (ix): a new receipt. LOCATION first (2a — no Draft, no lease, no stock or lot effect), then the Draft
    /// (the request that writes it holds the lease), then lots and movements. The key index refusing the Draft surfaces as
    /// <see cref="GrnIdempotencyKeyConflictException"/> for the handler's single re-read.
    /// </summary>
    /// <remarks>MOD-0142 DL-6 §8 (e): with <paramref name="guard"/> (a receipt against a purchase order) the Draft is written in the
    /// receipt-guard transaction; its refusal surfaces as <see cref="GrnReceiptGuardConflictException"/> for the handler.</remarks>
    public async Task<Response<GrnResponseDto>> StartNewAsync(GoodsReceipt draft, CancellationToken cancellationToken, GrnReceiptGuardWrite? guard = null)
    {
        var location = await _locations.ValidateReceivingLocationAsync(draft.WarehouseId, draft.LocationId!, _ => Task.FromResult(true), cancellationToken);
        if (location != LocationCheckResult.Valid)
        {
            return LocationFailure(location);
        }

        draft.Status = GrnStatus.Draft;
        draft.PostingState = GrnPostingState.InProgress;
        draft.PostingAttempt = 1;
        draft.ReceivedAt = GrnClock.NowMs(_clock);
        draft.ClaimToken = Guid.NewGuid().ToString("D");
        draft.ClaimExpiresAt = LeaseEnd();

        var created = guard is null ? await _repository.CreateDraftAsync(draft, cancellationToken) : await _repository.CreateDraftWithReceiptGuardAsync(draft, guard, cancellationToken);
        return await RunAttemptAsync(new Session(created, created.ClaimToken!, GrnPostingOrigin.Form, 201), cancellationToken);
    }

    /// <summary>
    /// §8.2 step 2 (vi)–(viii) and 2c: continue an existing Draft from where it stopped. The caller already settled the
    /// deleted / fingerprint / <c>Completed</c> / <c>ManuallyResolved</c> items for the key path; the state rules of the
    /// retry endpoint (2c) are applied here.
    /// </summary>
    public async Task<Response<GrnResponseDto>> ResumeAsync(GoodsReceipt entity, GrnPostingOrigin origin, CancellationToken cancellationToken)
    {
        var state = entity.EffectivePostingState();
        var resumable = state is GrnPostingState.InProgress or GrnPostingState.Uncertain
            or GrnPostingState.CompensationPending or GrnPostingState.CompensationBlocked;

        // 2c: the retry endpoint continues a half-way record only; the key path may also start the next attempt of a
        // Compensated one (viii).
        if (!resumable && !(origin == GrnPostingOrigin.Form && state == GrnPostingState.Compensated))
        {
            return Fail(GrnErrorCodes.InvalidState, 409);
        }

        // (viii): the attempt limit, before the lease and before any call.
        if (state == GrnPostingState.Compensated && AttemptsExhausted(entity))
        {
            return Fail(GrnErrorCodes.AttemptsExhausted, 409);
        }

        // 2b: the lease — one atomic conditional write.
        var now = _clock.GetUtcNow();
        var claimed = await _repository.TryAcquireClaimAsync(entity.Id, entity.Version, now, LeaseEnd(), cancellationToken);
        if (claimed is null)
        {
            // One re-read that also sees a soft-deleted record (r4, F-2@bdea9ecf). WP F-3: the deleted record is the key
            // rule (409) only on the key path; the retry endpoint has no key — 404.
            var again = await _repository.GetByIdIncludingDeletedAsync(entity.Id, cancellationToken);
            if (again is { IsDeleted: true })
            {
                return origin == GrnPostingOrigin.Form
                    ? Fail(GrnErrorCodes.IdempotencyKeyReused, 409)
                    : Fail(GrnErrorCodes.NotFound, 404);
            }

            return Fail(GrnErrorCodes.PostingInProgress, 409);
        }

        var session = new Session(claimed, claimed.ClaimToken!, origin, origin == GrnPostingOrigin.Form ? 201 : 200);
        state = claimed.EffectivePostingState();

        if (state is GrnPostingState.CompensationPending or GrnPostingState.CompensationBlocked)
        {
            // (vii): finish the compensation first.
            var stopped = await CompensateAsync(session, cancellationToken);
            if (stopped is not null)
            {
                return stopped;
            }

            claimed.PostingState = GrnPostingState.Compensated;
            if (!await SaveAsync(session, release: false, final: false, cancellationToken))
            {
                return LeaseLost();
            }

            // WP F-2: the attempt limit of (viii) also closes this path, for the form and for the retry endpoint alike —
            // the record stays Compensated and no call of a NEW attempt is made.
            if (AttemptsExhausted(claimed))
            {
                await SaveAsync(session, release: true, final: false, cancellationToken);
                return Fail(GrnErrorCodes.AttemptsExhausted, 409);
            }

            state = GrnPostingState.Compensated;
        }

        if (state == GrnPostingState.Compensated)
        {
            // 2a before every NEW attempt; the lease is renewed before each of the two reads.
            var location = await _locations.ValidateReceivingLocationAsync(
                claimed.WarehouseId, claimed.LocationId ?? string.Empty, ct => RenewAsync(session, ct), cancellationToken);
            if (location != LocationCheckResult.Valid)
            {
                if (location != LocationCheckResult.LeaseLost)
                {
                    await SaveAsync(session, release: true, final: false, cancellationToken);
                }

                return LocationFailure(location);
            }

            StartNextAttempt(claimed);
            if (!await SaveAsync(session, release: false, final: false, cancellationToken))
            {
                return LeaseLost();
            }
        }

        return await RunAttemptAsync(session, cancellationToken);
    }

    // ── steps 3 and 4 ───────────────────────────────────────────────────────────────────────────────────────────────

    private async Task<Response<GrnResponseDto>> RunAttemptAsync(Session session, CancellationToken cancellationToken)
    {
        var entity = session.Entity;
        var attempt = entity.PostingAttempt;
        var key = entity.IdempotencyKey!;
        entity.PostingState = GrnPostingState.InProgress;

        // Step 3 — lots (no stock effect). One createLot per distinct (sku, level, NORMALIZED lot number), in first-seen
        // order; the key does not depend on the attempt, so a later attempt gets the same lot back (replay).
        var lots = new Dictionary<(string Sku, GrnSkuLevel Level, string Lot), string>();
        for (var i = 0; i < entity.Lines.Count; i++)
        {
            var line = entity.Lines[i];
            if (string.IsNullOrWhiteSpace(line.LotNumber))
            {
                continue;
            }

            var group = (line.SkuId, line.SkuLevel, TraceLotRequest.Normalize(line.LotNumber));
            if (lots.ContainsKey(group))
            {
                continue;
            }

            var lot = await _trace.CreateOrResolveLotAsync(
                new TraceLotRequest($"{key}#lot#{lots.Count}", line.ItemId, line.SkuId, line.SkuLevel.ToString(), group.Item3),
                ct => RenewAsync(session, ct),
                cancellationToken);

            switch (lot.Kind)
            {
                case UpstreamOutcomeKind.Success when !string.IsNullOrWhiteSpace(lot.LotId):
                    lots[group] = lot.LotId!;
                    break;
                case UpstreamOutcomeKind.LeaseLost:
                    return LeaseLost();
                case UpstreamOutcomeKind.Rejected:
                    if (lot.ResolutionFailed)
                    {
                        _logger.LogError(
                            "GRN lot resolution failed. TenantId={TenantId} LegalEntityId={LegalEntityId} GrnId={GrnId} Line={Line}",
                            entity.TenantId, entity.LegalEntityId, entity.GrnId, i);
                    }

                    return await RejectAsync(session, i, MapRejection(lot.HttpStatus, lot.ErrorCode, entity), cancellationToken);
                case UpstreamOutcomeKind.Unauthorized:
                    return await StopUncertainAsync(session, GrnErrorCodes.Unauthorized, 401, cancellationToken);
                case UpstreamOutcomeKind.Unavailable:
                    return await StopUncertainAsync(session, lot.ErrorCode ?? GrnErrorCodes.PostingUncertain, 503, cancellationToken);
                default:
                    return await StopUncertainAsync(session, GrnErrorCodes.PostingUncertain, 503, cancellationToken);
            }
        }

        // Step 4 — movements, line by line; each posted line is written before the next one is sent.
        for (var i = 0; i < entity.Lines.Count; i++)
        {
            var line = entity.Lines[i];
            if (line.PostedAttempt == attempt && !string.IsNullOrEmpty(line.InventoryTransactionId))
            {
                continue;
            }

            var lotId = string.IsNullOrWhiteSpace(line.LotNumber)
                ? null
                : lots[(line.SkuId, line.SkuLevel, TraceLotRequest.Normalize(line.LotNumber))];

            if (!await RenewAsync(session, cancellationToken))
            {
                return LeaseLost();
            }

            var posted = await _inventory.PostMovementAsync(ReceiptMovement(entity, line, i, attempt, lotId), cancellationToken);
            switch (posted.Kind)
            {
                case UpstreamOutcomeKind.Success when !string.IsNullOrWhiteSpace(posted.TransactionId):
                    if (lotId is not null && posted.SnapshotLotId is not null && !string.Equals(lotId, posted.SnapshotLotId, StringComparison.Ordinal))
                    {
                        // §19.1: the lot INVENTORY reports is not the lot TRACE gave — not a posting GRN can stand behind.
                        _logger.LogError(
                            "GRN posting: INVENTORY reported another lot than TRACE. TenantId={TenantId} LegalEntityId={LegalEntityId} GrnId={GrnId} Line={Line}",
                            entity.TenantId, entity.LegalEntityId, entity.GrnId, i);
                        return await StopUncertainAsync(session, GrnErrorCodes.PostingUncertain, 503, cancellationToken);
                    }

                    line.InventoryTransactionId = posted.TransactionId!;
                    line.LotId = lotId;
                    line.PostedAttempt = attempt;
                    if (!await SaveAsync(session, release: false, final: false, cancellationToken))
                    {
                        return LeaseLost();
                    }

                    break;
                case UpstreamOutcomeKind.Rejected:
                    return await RejectAsync(session, i, MapRejection(posted.HttpStatus, posted.ErrorCode, entity), cancellationToken);
                case UpstreamOutcomeKind.Unauthorized:
                    return await StopUncertainAsync(session, GrnErrorCodes.Unauthorized, 401, cancellationToken);
                case UpstreamOutcomeKind.Unavailable:
                    return await StopUncertainAsync(session, posted.ErrorCode ?? GrnErrorCodes.PostingUncertain, 503, cancellationToken);
                default:
                    return await StopUncertainAsync(session, GrnErrorCodes.PostingUncertain, 503, cancellationToken);
            }
        }

        return await CompleteAsync(session, cancellationToken);
    }

    /// <summary>
    /// Every line is posted in this attempt → ONE Mongo transaction: <c>Posted</c> + <c>Completed</c> + the GoodsReceived
    /// records + the command's central-audit row (AC-24). The outbox failing takes the state write with it; the record is
    /// left <c>Uncertain</c> and the same key completes it.
    /// </summary>
    private async Task<Response<GrnResponseDto>> CompleteAsync(Session session, CancellationToken cancellationToken)
    {
        var entity = session.Entity;
        entity.Status = GrnStatus.Posted;
        entity.PostingState = GrnPostingState.Completed;
        entity.EmittedEvents = entity.Lines.Select(line => new GoodsReceivedEventRecord
        {
            GrnId = entity.GrnId,
            PoId = entity.PoId,
            ItemId = line.ItemId,
            SkuId = line.SkuId,
            Quantity = line.Quantity,
            InventoryTransactionId = line.InventoryTransactionId,
            ReceivedAt = entity.ReceivedAt
        }).ToList();

        bool written;
        try
        {
            // MOD-0142 DL-6 §8 (c): a receipt against a purchase order writes the order's status in this same transaction.
            if (entity.PoId is not null && _purchaseOrders is not null)
            {
                written = await SaveFinalWithPurchaseOrderAsync(session, cancellationToken);
            }
            else
            {
                written = await SaveAsync(session, release: true, final: true, cancellationToken);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(
                ex,
                "GRN posting: the final state write (with its central-audit row) failed. TenantId={TenantId} LegalEntityId={LegalEntityId} GrnId={GrnId}",
                entity.TenantId, entity.LegalEntityId, entity.GrnId);
            entity.Status = GrnStatus.Draft;
            entity.EmittedEvents = new List<GoodsReceivedEventRecord>();
            return await StopUncertainAsync(session, GrnErrorCodes.PostingUncertain, 503, cancellationToken);
        }

        return written
            ? Response<GrnResponseDto>.Success(GrnMapping.ToDto(entity), session.SuccessStatus)
            : LeaseLost();
    }

    // ── step 5: definite rejection → immediate compensation (S-2 = A) ───────────────────────────────────────────────

    private async Task<Response<GrnResponseDto>> RejectAsync(Session session, int lineIndex, Rejection rejection, CancellationToken cancellationToken)
    {
        var entity = session.Entity;
        var attempt = entity.PostingAttempt;

        // 5a — FIRST, one version + lease conditional write: CompensationPending and, for every line posted in this
        // attempt, its CompensationStartedAt — only when empty. No later write changes it (AC-20).
        var startedAt = GrnClock.NowMs(_clock);
        entity.PostingState = GrnPostingState.CompensationPending;
        foreach (var line in entity.Lines.Where(l => l.PostedAttempt == attempt && !string.IsNullOrEmpty(l.InventoryTransactionId)))
        {
            line.CompensationStartedAt ??= startedAt;
        }

        entity.ReceivingExceptions.Add(new ReceivingException
        {
            Code = rejection.UpstreamCode,
            Message = $"line {lineIndex}",
            CorrelationId = _context.CorrelationId.ToString("D")
        });

        if (!await SaveAsync(session, release: false, final: false, cancellationToken))
        {
            return LeaseLost();
        }

        var stopped = await CompensateAsync(session, cancellationToken);
        if (stopped is not null)
        {
            return stopped;
        }

        // 5f — everything this attempt posted is reversed: net stock effect zero.
        entity.PostingState = GrnPostingState.Compensated;
        if (!await SaveAsync(session, release: true, final: false, cancellationToken))
        {
            return LeaseLost();
        }

        return Fail(rejection.ResponseCode, rejection.ResponseStatus);
    }

    /// <summary>
    /// 5b–5e: a REVERSAL for every line of this attempt whose compensation is not finished, with the SAME key and the SAME
    /// dates on every try. Null = all compensated (the caller writes <c>Compensated</c>); otherwise the answer of the stop.
    /// </summary>
    private async Task<Response<GrnResponseDto>?> CompensateAsync(Session session, CancellationToken cancellationToken)
    {
        var entity = session.Entity;
        var attempt = entity.PostingAttempt;
        var key = entity.IdempotencyKey!;

        for (var i = 0; i < entity.Lines.Count; i++)
        {
            var line = entity.Lines[i];
            if (line.PostedAttempt != attempt || string.IsNullOrEmpty(line.InventoryTransactionId)
                || line.CompensationTransactionId is not null || line.CompensatedExternally)
            {
                continue;
            }

            line.CompensationStartedAt ??= GrnClock.NowMs(_clock);
            if (!await RenewAsync(session, cancellationToken))
            {
                return LeaseLost();
            }

            var reversed = await _inventory.PostMovementAsync(CompensationMovement(line, $"{key}#a{attempt}#{i}#comp"), cancellationToken);
            switch (reversed.Kind)
            {
                case UpstreamOutcomeKind.Success when !string.IsNullOrWhiteSpace(reversed.TransactionId):
                    line.CompensationTransactionId = reversed.TransactionId;
                    line.CompensationBlockedCode = null;
                    line.CompensationBlockedRecord = null;
                    break;
                case UpstreamOutcomeKind.Rejected when reversed.HttpStatus == 422
                                                      && string.Equals(reversed.ErrorCode, GrnErrorCodes.AlreadyReversed, StringComparison.Ordinal):
                    // 5c: someone already reversed it — the stock is back, there is no id to keep.
                    line.CompensatedExternally = true;
                    line.CompensationBlockedCode = null;
                    line.CompensationBlockedRecord = null;
                    break;
                case UpstreamOutcomeKind.Rejected:
                    // 5e: a definite rejection of the compensation itself — every other 422, every 400, every 403. The line
                    // is marked and the REMAINING lines are still compensated.
                    line.CompensationBlockedCode = reversed.ErrorCode ?? reversed.HttpStatus.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    line.CompensationBlockedRecord = reversed.RecordNumber;
                    break;
                case UpstreamOutcomeKind.Unauthorized:
                    // 5d: stop; the record stays as it is (CompensationPending / CompensationBlocked).
                    await SaveAsync(session, release: true, final: false, cancellationToken);
                    return Fail(GrnErrorCodes.Unauthorized, 401);
                default:
                    await SaveAsync(session, release: true, final: false, cancellationToken);
                    LogUncertain(entity);
                    return Fail(GrnErrorCodes.PostingUncertain, 503);
            }

            if (!await SaveAsync(session, release: false, final: false, cancellationToken))
            {
                return LeaseLost();
            }
        }

        var blocked = entity.Lines
            .Select((line, index) => (line, index))
            .Where(x => x.line.PostedAttempt == attempt && x.line.CompensationBlockedCode is not null)
            .ToList();
        if (blocked.Count == 0)
        {
            return null;
        }

        // 5e — the stock of the blocked lines stays in INVENTORY; the record says so and is not Posted.
        entity.PostingState = GrnPostingState.CompensationBlocked;
        entity.CompensationBlockedAt ??= GrnClock.NowMs(_clock);
        var rejection = entity.ReceivingExceptions.LastOrDefault(x => x.Code != GrnErrorCodes.CompensationBlocked);
        entity.ReceivingExceptions.RemoveAll(x => x.Code == GrnErrorCodes.CompensationBlocked);
        foreach (var (line, index) in blocked)
        {
            entity.ReceivingExceptions.Add(new ReceivingException
            {
                Code = GrnErrorCodes.CompensationBlocked,
                Message = $"line {index}: {line.CompensationBlockedCode}",
                CorrelationId = _context.CorrelationId.ToString("D")
            });

            // §8.3 "Eskalasyon": the line operations sets its alarm on (C-8). No token, no key value.
            _logger.LogError(
                "GRN compensation blocked. TenantId={TenantId} LegalEntityId={LegalEntityId} GrnId={GrnId} Line={Line} Code={Code}",
                entity.TenantId, entity.LegalEntityId, entity.GrnId, index, line.CompensationBlockedCode);
        }

        if (!await SaveAsync(session, release: true, final: false, cancellationToken))
        {
            return LeaseLost();
        }

        return Fail(GrnErrorCodes.CompensationBlocked, 409, new Dictionary<string, object?>
        {
            ["grnId"] = entity.GrnId,
            ["rejectionCode"] = rejection?.Code,
            ["rejectionLine"] = rejection?.Message,
            ["blockedLines"] = blocked.Select(x => new Dictionary<string, object?>
            {
                ["line"] = x.index,
                ["code"] = x.line.CompensationBlockedCode,
                ["recordNumber"] = x.line.CompensationBlockedRecord
            }).ToList()
        });
    }

    /// <summary>
    /// A new attempt starts: what the previous one left on each line moves to its <c>PostingHistory</c> and is cleared —
    /// a Posted GRN line only ever carries the id of the attempt that posted it (AC-8).
    /// </summary>
    private static void StartNextAttempt(GoodsReceipt entity)
    {
        foreach (var line in entity.Lines)
        {
            if (line.PostedAttempt is { } previous)
            {
                line.PostingHistory.Add(new GrnLinePostingHistory
                {
                    Attempt = previous,
                    TransactionId = line.InventoryTransactionId,
                    CompensationTransactionId = line.CompensationTransactionId,
                    CompensatedExternally = line.CompensatedExternally,
                    CompensationStartedAt = line.CompensationStartedAt,
                    CompensationBlockedCode = line.CompensationBlockedCode
                });
            }

            line.PostedAttempt = null;
            line.InventoryTransactionId = string.Empty;
            line.CompensationTransactionId = null;
            line.CompensatedExternally = false;
            line.CompensationStartedAt = null;
            line.CompensationBlockedCode = null;
            line.CompensationBlockedRecord = null;
        }

        entity.PostingAttempt += 1;
        entity.PostingState = GrnPostingState.InProgress;
    }

    // ── step 6 and helpers ──────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>Step 6: the line is not posted, or nobody knows — Draft + <c>Uncertain</c>; the same key (or the retry endpoint) continues.</summary>
    private async Task<Response<GrnResponseDto>> StopUncertainAsync(Session session, string code, int status, CancellationToken cancellationToken)
    {
        session.Entity.PostingState = GrnPostingState.Uncertain;
        if (!await SaveAsync(session, release: true, final: false, cancellationToken))
        {
            return LeaseLost();
        }

        LogUncertain(session.Entity);
        return Fail(code, status);
    }

    private void LogUncertain(GoodsReceipt entity)
        => _logger.LogWarning(
            "GRN posting uncertain. TenantId={TenantId} LegalEntityId={LegalEntityId} GrnId={GrnId} PostingState={PostingState}",
            entity.TenantId, entity.LegalEntityId, entity.GrnId, entity.PostingState);

    /// <summary>A write of the lease holder. Not final and not released → it also renews the lease.</summary>
    private async Task<bool> SaveAsync(Session session, bool release, bool final, CancellationToken cancellationToken)
    {
        var entity = session.Entity;
        if (release)
        {
            entity.ClaimToken = null;
            entity.ClaimExpiresAt = null;
        }
        else
        {
            entity.ClaimToken = session.Token;
            entity.ClaimExpiresAt = LeaseEnd();
        }

        return await _repository.SaveClaimedAsync(entity, entity.Version, session.Token, final, cancellationToken);
    }

    /// <summary>MOD-0142 DL-6 §8 (c): the final, released write together with the purchase order's status (one re-read + retry inside).</summary>
    private Task<bool> SaveFinalWithPurchaseOrderAsync(Session session, CancellationToken cancellationToken)
    {
        session.Entity.ClaimToken = null;
        session.Entity.ClaimExpiresAt = null;
        return GrnPurchaseOrderStatusWriter.SaveFinalAsync(_repository, _purchaseOrders!, session.Entity, session.Token, cancellationToken);
    }

    /// <summary>§8.2 step 2b (r4, F-6@bdea9ecf): the renewal right before every upstream call. False → the call is not made.</summary>
    private Task<bool> RenewAsync(Session session, CancellationToken cancellationToken)
        => SaveAsync(session, release: false, final: false, cancellationToken);

    private DateTimeOffset LeaseEnd() => _clock.GetUtcNow().AddSeconds(_options.PostingLeaseSeconds);

    private bool AttemptsExhausted(GoodsReceipt entity) => entity.PostingAttempt >= _options.MaxPostingAttempts;

    /// <summary>§19.1 — the GOODS_RECEIPT_PO movement of a line.</summary>
    private static InventoryMovementRequest ReceiptMovement(GoodsReceipt entity, GrnLine line, int index, int attempt, string? lotId)
        => new(
            IdempotencyKey: $"{entity.IdempotencyKey}#a{attempt}#{index}",
            MovementType: InventoryMovementTypes.GoodsReceiptPo,
            ItemId: line.ItemId,
            SkuId: line.SkuId,
            SkuLevel: line.SkuLevel.ToString(),
            Quantity: line.Quantity,
            UomId: line.UomId,
            SourceModule: GrnMovementSource.SourceModule,
            SourceType: GrnMovementSource.SourceType,
            SourceDocumentId: entity.GrnId,
            TransactionDate: entity.ReceivedAt,
            PostingDate: entity.ReceivedAt,
            DocumentGroupId: entity.GrnId,
            ToWarehouseId: entity.WarehouseId,
            ToLocationId: entity.LocationId,
            ToStockStatus: line.ToStockStatus.ToString(),
            LotId: lotId,
            SerialIds: line.SerialIds is { Count: > 0 } ? line.SerialIds : null,
            SourceLineId: line.PoLineId);

    /// <summary>§19.2 — the compensation REVERSAL of a posted line: INVENTORY's envelope, no direction, no lot, no serials.</summary>
    private static InventoryMovementRequest CompensationMovement(GrnLine line, string idempotencyKey)
        => new(
            IdempotencyKey: idempotencyKey,
            MovementType: InventoryMovementTypes.Reversal,
            ItemId: line.ItemId,
            SkuId: line.SkuId,
            SkuLevel: line.SkuLevel.ToString(),
            Quantity: line.Quantity,
            UomId: line.UomId,
            SourceModule: GrnReversalEnvelope.SourceModule,
            SourceType: GrnReversalEnvelope.SourceType,
            SourceDocumentId: line.InventoryTransactionId,
            TransactionDate: line.CompensationStartedAt!.Value,
            PostingDate: line.CompensationStartedAt!.Value);

    /// <summary>§13 — what a definite upstream rejection becomes for the GRN caller.</summary>
    private Rejection MapRejection(int httpStatus, string? code, GoodsReceipt entity)
    {
        if (httpStatus == 403)
        {
            var forbidden = string.Equals(code, GrnErrorCodes.CrossLeForbidden, StringComparison.Ordinal)
                ? GrnErrorCodes.CrossLeForbidden
                : GrnErrorCodes.InventoryForbidden;
            return new Rejection(code ?? GrnErrorCodes.InventoryForbidden, forbidden, 403);
        }

        if (httpStatus == 400 && string.Equals(code, GrnErrorCodes.IdempotencyKeyReused, StringComparison.Ordinal))
        {
            // The upstream key design is broken if this ever happens — loud.
            _logger.LogError(
                "GRN posting: an upstream refused its own idempotency key as reused. TenantId={TenantId} LegalEntityId={LegalEntityId} GrnId={GrnId}",
                entity.TenantId, entity.LegalEntityId, entity.GrnId);
            return new Rejection(GrnErrorCodes.IdempotencyKeyReused, GrnErrorCodes.IdempotencyKeyReused, 409);
        }

        var passed = string.IsNullOrWhiteSpace(code) ? GrnErrorCodes.UpstreamRejected : code!;
        return new Rejection(passed, passed, 422);
    }

    private Response<GrnResponseDto> LocationFailure(LocationCheckResult result) => result switch
    {
        LocationCheckResult.Unknown => Fail(GrnErrorCodes.UnknownLocation, 422),
        LocationCheckResult.Forbidden => Fail(GrnErrorCodes.InventoryForbidden, 403),
        LocationCheckResult.Unauthorized => Fail(GrnErrorCodes.Unauthorized, 401),
        LocationCheckResult.LeaseLost => LeaseLost(),
        _ => Fail(GrnErrorCodes.LocationMasterUnavailable, 503)
    };

    /// <summary>The lease did not hold: another request took over and continues with the same keys. No new upstream call.</summary>
    private Response<GrnResponseDto> LeaseLost() => Fail(GrnErrorCodes.PostingUncertain, 503);

    private Response<GrnResponseDto> Fail(string code, int status, IReadOnlyDictionary<string, object?>? extra = null)
        => GrnFailure.Of<GrnResponseDto>(code, status, _context.Language, extra);
}
