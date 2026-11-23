using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.InventoryService.Application.Features.Waves.Handlers.CommandHandlers;

/// <summary>
/// <see cref="ResolveWaveExceptionCommand"/> (pack §8.10, §8.12).
/// <list type="bullet">
/// <item><b>Ignore</b> — the exception is <c>Ignored</c>; the wave and the order do not change.</item>
/// <item><b>RemoveOrder</b> — an Issued order is withdrawn through MOD-0178's port (started → 409 <c>WAVE_ORDER_STARTED</c>), its membership
/// becomes <c>Withdrawn</c> and the exception <c>Resolved</c>.</item>
/// <item><b>MoveToNextWave</b> (D-13) — the same withdrawal, then the order is added to the target Draft wave by the add rule: the given
/// wave, or the Draft wave of the same warehouse whose cutoff is the nearest in the future. The warehouse must be wave managed BEFORE
/// anything is written (422 <c>WAVE_SETTINGS_REQUIRED</c>) and the add is ordered against the switch-off by the gate write inside its
/// transaction. When the withdrawal succeeded and the add did not, the order is free (eligible again), the exception stays Open and the
/// answer says so (<c>details.orderWithdrawn</c>).</item>
/// </list>
/// The source membership is closed BEFORE the target membership is inserted (an order is active in one wave — D-8). Every write is a
/// compare-and-set; the key is stored with the action's last write (<c>ExceptionResolved</c> / <c>ExceptionIgnored</c>).
/// </summary>
public sealed class ResolveWaveExceptionHandler : WaveCommandHandler, IRequestHandler<ResolveWaveExceptionCommand, Response<WaveResolveResultDto>>
{
    private const int WriteAttempts = 3;

    private readonly IWavePickIssuance _issuance;
    private readonly IWaveInventoryReader _inventory;
    private readonly WaveChecks _checks;
    private readonly ILogger<ResolveWaveExceptionHandler> _logger;

    public ResolveWaveExceptionHandler(IWaveRepository repository, WaveSupport support, IWavePickIssuance issuance, IWaveInventoryReader inventory, WaveChecks checks,
        ILogger<ResolveWaveExceptionHandler> logger) : base(repository, support)
    {
        _issuance = issuance;
        _inventory = inventory;
        _checks = checks;
        _logger = logger;
    }

    public async Task<Response<WaveResolveResultDto>> Handle(ResolveWaveExceptionCommand request, CancellationToken ct)
    {
        const string op = WaveContract.OpResolveWaveException;
        if (!Enum.TryParse<WaveExceptionAction>(request.Action, false, out var action) || !Enum.IsDefined(action) || request.Action != action.ToString()
            || action == WaveExceptionAction.SystemCleared)
            return WaveSupport.Invalid<WaveResolveResultDto>("action must be one of RemoveOrder, MoveToNextWave, Ignore.");
        Guid? targetId = null;
        if (request.TargetWaveId is not null)
        {
            if (action != WaveExceptionAction.MoveToNextWave || !WaveSupport.TryParseId(request.TargetWaveId, out var parsed))
                return WaveSupport.Invalid<WaveResolveResultDto>("targetWaveId is a canonical UUID and belongs to MoveToNextWave only.");
            targetId = parsed;
        }

        if (WaveRules.Reason(request.Reason) is not { } reason) return WaveSupport.ReasonRequired<WaveResolveResultDto>();

        var exception = await Repository.FindExceptionAsync(request.ExceptionId, ct);
        if (exception is null) return ExceptionNotFound();
        var fingerprint = WaveSupport.Fingerprint(("op", op), ("exceptionId", request.ExceptionId.ToString("D")), ("action", action.ToString()),
            ("targetWaveId", targetId?.ToString("D")), ("reason", reason));
        if (await ReplayAsync(exception, op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

        if (exception.Version != request.ExpectedVersion) return WaveSupport.Conflict<WaveResolveResultDto>();
        if (exception.Status != WaveExceptionStatus.Open)
            return WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.InvalidState, $"The exception is {exception.Status}; it accepts no action.", 409);
        if (!WaveReconcileRules.Allows(exception.Kind, action))
            return WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.InvalidState, $"{action} is not an action of a {exception.Kind} exception.", 409);

        var wave = await Repository.FindAsync(exception.WaveId, ct);
        if (wave is null) return WaveSupport.NotFound<WaveResolveResultDto>();

        if (action == WaveExceptionAction.Ignore)
        {
            return await FinishAsync(exception, action, null, reason, null, null, request.IdempotencyKey, op, fingerprint, ct);
        }

        var outboundId = exception.OutboundId!.Value;       // the kinds that allow RemoveOrder / MoveToNextWave all name an order
        var member = (await Repository.MembershipsAsync(wave.Id, [outboundId], ct)).OrderByDescending(m => m.AddedAt).FirstOrDefault();
        if (member is null) return WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.InvalidState, "The order is not a member of the wave.", 409);

        // MoveToNextWave: everything that can refuse the move is checked BEFORE the order is withdrawn
        Wave? target = null;
        WaveWarehouseSettings? settings = null;
        if (action == WaveExceptionAction.MoveToNextWave)
        {
            var (managed, refusal) = await _checks.ManagedSettingsAsync<WaveResolveResultDto>(wave.WarehouseId, ct);
            if (managed is null) return refusal!;
            settings = managed;
            target = await TargetAsync(wave, targetId, ct);
            if (target is null) return TargetInvalid();
        }

        if (member.State == WaveOrderState.Issued)
        {
            if (wave.Status is not (WaveStatus.Released or WaveStatus.Picking)) return WaveSupport.InvalidState<WaveResolveResultDto>(wave.Status);
            WaveWithdrawResult result;
            try
            {
                result = await _issuance.WithdrawAsync(new WaveWithdrawRequest(wave.Id, outboundId, Support.UserId, reason), ct);
            }
            catch (Exception ex) when (!(ex is OperationCanceledException && ct.IsCancellationRequested))
            {
                _logger.LogWarning(ex, "wms.wave.exception_withdraw_failed {WaveId} {OutboundId} {ExceptionId}", wave.Id, outboundId, exception.Id);
                return WaveSupport.InventoryUnavailable<WaveResolveResultDto>();
            }

            if (result.Outcome == WaveWithdrawOutcome.Started)
                return WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.OrderStarted, "Picking of the order has started; it cannot leave the wave.", 409);
            if (result.Outcome != WaveWithdrawOutcome.Withdrawn)
                return WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.InvalidState, "MOD-0178 does not hold the order as issued by this wave.", 409);

            // the source membership is closed first — the order must not be active in two waves (D-8)
            if (!await WithdrawnAsync(wave.Id, member, reason, result.CancelledTaskNumbers, ct)) return WaveSupport.Conflict<WaveResolveResultDto>();
        }

        if (action == WaveExceptionAction.RemoveOrder)
            return await FinishAsync(exception, action, null, reason, null, null, request.IdempotencyKey, op, fingerprint, ct);

        var added = await AddToTargetAsync(wave, target!, settings!, member, reason, ct);
        if (added.Refusal is { } notAdded)
        {
            // the order left the wave and is eligible again; the exception stays Open (pack §8.10)
            var details = new Dictionary<string, object?>(notAdded.ErrorDetails ?? new Dictionary<string, object?>()) { ["orderWithdrawn"] = member.State == WaveOrderState.Issued };
            return WaveSupport.Fail<WaveResolveResultDto>(notAdded.ErrorCode ?? WaveErrorCodes.Conflict, notAdded.Errors.FirstOrDefault() ?? "The order was not added to the target wave.",
                notAdded.StatusCode, details);
        }

        return await FinishAsync(exception, action, added.Target, reason, member, added.TargetDto, request.IdempotencyKey, op, fingerprint, ct);
    }

    // ── the target of a move (D-13) ─────────────────────────────────────────────────────────────────────────

    /// <summary>The given Draft wave of the same warehouse, or the Draft wave whose cutoff is the nearest in the future; null → 422.</summary>
    private async Task<Wave?> TargetAsync(Wave source, Guid? targetId, CancellationToken ct)
    {
        if (targetId is { } id)
        {
            var given = await Repository.FindAsync(id, ct);
            return given is not null && given.Id != source.Id && given.Status == WaveStatus.Draft && given.WarehouseId == source.WarehouseId ? given : null;
        }

        var now = Support.Now();
        return (await Repository.WavesInStatusesAsync(source.WarehouseId, [WaveStatus.Draft], null, ct))
            .Where(w => w.Id != source.Id && w.CutoffAtUtc > now)
            .OrderBy(w => w.CutoffAtUtc).ThenBy(w => w.Number, StringComparer.Ordinal).FirstOrDefault();
    }

    // ── the writes ──────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>The source wave's write after MOD-0178 withdrew the order: the membership <c>Withdrawn</c> + an <c>OrderWithdrawn</c> row.</summary>
    private async Task<bool> WithdrawnAsync(Guid waveId, WaveOrder member, string reason, IReadOnlyList<string> taskNumbers, CancellationToken ct)
    {
        for (var attempt = 0; attempt < WriteAttempts; attempt++)
        {
            var wave = await Repository.FindAsync(waveId, ct);
            if (wave is null) return false;
            var now = Support.Now();
            var copy = Copy(wave);
            copy.Version = wave.Version + 1;
            copy.UpdatedAt = now;
            var row = Support.Event(copy, WaveEventKind.OrderWithdrawn, now, new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["outboundId"] = member.OutboundId.ToString("D"), ["outboundNumber"] = member.OutboundNumber, ["reason"] = reason,
                ["cancelledTaskNumbers"] = WaveSupport.List(taskNumbers.Order(StringComparer.Ordinal))
            });
            try
            {
                var outcome = await Repository.InTransactionAsync(async (session, tx) =>
                {
                    if (!await session.ReplaceWaveAsync(copy, wave.Version, tx)) return new WaveWriteOutcome(0, wave.Id);
                    if (!await session.CloseOrderAsync(member.Id, member.Version, WaveOrderState.Issued, WaveOrderState.Withdrawn, reason, Support.UserId, now, tx))
                        throw new WaveMembershipChangedException();
                    await session.InsertEventsAsync([row], tx);
                    return new WaveWriteOutcome(1, wave.Id);
                }, ct);
                if (outcome.Affected == 1) return true;
            }
            catch (WaveMembershipChangedException)
            {
                // another writer closed it (the reconcile round, a recall): Withdrawn is what this action wanted
                var latest = (await Repository.MembershipsAsync(waveId, [member.OutboundId], ct)).FirstOrDefault(m => m.Id == member.Id);
                return latest?.State == WaveOrderState.Withdrawn;
            }
            catch (WaveDuplicateException ex) when (ex.Index == WaveUniqueIndex.Event)
            {
                // the wave's timeline moved under the write: read again
            }
        }

        return false;
    }

    private sealed record AddOutcome(Wave? Target, WaveDto? TargetDto, Response<WaveResolveResultDto>? Refusal);

    /// <summary>The add step of a move, by the add rule (pack §8.2): eligible outbound, no active membership, the technical limit, the gate.</summary>
    private async Task<AddOutcome> AddToTargetAsync(Wave source, Wave target, WaveWarehouseSettings settings, WaveOrder member, string reason, CancellationToken ct)
    {
        WaveOutbound? outbound;
        try
        {
            outbound = (await _inventory.OutboundsAsync([member.OutboundId], ct)).FirstOrDefault();
        }
        catch (WaveInventoryUnavailableException)
        {
            return new AddOutcome(null, null, WaveSupport.InventoryUnavailable<WaveResolveResultDto>());
        }

        if (outbound is null || !WaveReads.IsEligible(outbound) || outbound.WarehouseId != target.WarehouseId)
        {
            return new AddOutcome(null, null, WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.OrderNotEligible,
                "The order cannot enter the target wave: its outbound is not allocated with deferred pick tasks.", 422));
        }

        for (var attempt = 0; attempt < WriteAttempts; attempt++)
        {
            var current = attempt == 0 ? target : await Repository.FindAsync(target.Id, ct);
            if (current is null || current.Status != WaveStatus.Draft) return new AddOutcome(null, null, TargetInvalid());
            var now = Support.Now();
            var order = new WaveOrder
            {
                Id = Guid.NewGuid(), CreatedAt = now, Version = 1, WaveId = current.Id, WarehouseId = current.WarehouseId, OutboundId = outbound.Id,
                OutboundNumber = outbound.Number, LineCount = outbound.LineCount, AllocationCount = outbound.AllocationCount,
                PlannedTaskCount = outbound.PlannedTaskCount, State = WaveOrderState.Planned, Active = true, AddedBy = Support.UserId, AddedAt = now,
                AddedVia = WaveOrderAddedVia.Manual
            };
            var before = await TotalsAsync(current.Id, ct);
            var totals = new WaveTotals(before.OrderCount + 1, before.LineCount + order.LineCount, before.PlannedTaskCount + order.PlannedTaskCount);
            if (WaveRules.ExceedsTechnicalLimit(totals))
            {
                return new AddOutcome(null, null, WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.TooLarge,
                    $"A wave holds at most {WaveRules.TechnicalMaxOrders} orders and {WaveRules.TechnicalMaxPlannedTasks} planned pick tasks.", 422));
            }

            var copy = Copy(current);
            copy.Version = current.Version + 1;
            copy.UpdatedAt = now;
            var row = Support.Event(copy, WaveEventKind.OrdersAdded, now, new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["outboundIds"] = WaveSupport.List([order.OutboundId.ToString("D")]), ["outboundNumbers"] = WaveSupport.List([order.OutboundNumber]),
                ["addedVia"] = WaveOrderAddedVia.Manual.ToString(), ["orderCount"] = WaveSupport.Int(totals.OrderCount), ["lineCount"] = WaveSupport.Int(totals.LineCount),
                ["movedFromWaveId"] = source.Id.ToString("D"), ["movedFromWaveNumber"] = source.Number, ["reason"] = reason
            });
            try
            {
                var outcome = await Repository.InTransactionAsync(async (session, tx) =>
                {
                    if (!await session.ReplaceWaveAsync(copy, current.Version, tx)) return new WaveWriteOutcome(0, copy.Id);
                    // pack §8.19 "Sıralama": the warehouse must STILL be wave managed inside this transaction (the gate write)
                    await session.PassGateAsync(current.WarehouseId, settings.Version, tx);
                    await session.InsertOrdersAsync([order], tx);
                    await session.InsertEventsAsync([row], tx);
                    return new WaveWriteOutcome(1, copy.Id);
                }, ct);
                if (outcome.Affected == 1) return new AddOutcome(copy, WaveReads.Dto(copy, totals), null);
            }
            catch (WaveGateClosedException)
            {
                var (still, _) = await _checks.ManagedSettingsAsync<WaveResolveResultDto>(current.WarehouseId, ct);
                if (still is null) return new AddOutcome(null, null, WaveSupport.SettingsRequired<WaveResolveResultDto>());
                settings = still;       // only a threshold changed: once more with the setting as it is now
            }
            catch (WaveDuplicateException ex) when (ex.Index == WaveUniqueIndex.ActiveOrder)
            {
                return new AddOutcome(null, null, WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.OrderInOtherWave,
                    "The order was added to another wave meanwhile.", 409));
            }
            catch (WaveDuplicateException ex) when (ex.Index == WaveUniqueIndex.Event)
            {
                // the target's timeline moved under the write: read again
            }
        }

        return new AddOutcome(null, null, WaveSupport.Conflict<WaveResolveResultDto>());
    }

    /// <summary>The action's last write: the exception closed (conditional on its version) and the keyed timeline row on its wave.</summary>
    private async Task<Response<WaveResolveResultDto>> FinishAsync(WaveException exception, WaveExceptionAction action, Wave? target, string reason, WaveOrder? moved,
        WaveDto? targetDto, string key, string op, string fingerprint, CancellationToken ct)
    {
        for (var attempt = 0; attempt < WriteAttempts; attempt++)
        {
            var wave = await Repository.FindAsync(exception.WaveId, ct);
            if (wave is null) return WaveSupport.NotFound<WaveResolveResultDto>();
            var now = Support.Now();
            var copy = Copy(wave);
            copy.Version = wave.Version + 1;
            copy.UpdatedAt = now;
            var resolution = new WaveExceptionResolution { Action = action, TargetWaveId = target?.Id, By = Support.UserId, At = now, Reason = reason };
            var data = WaveExceptions.Data(exception);
            data["action"] = action.ToString();
            data["reason"] = reason;
            data["targetWaveId"] = target?.Id.ToString("D");
            data["targetWaveNumber"] = target?.Number;
            var events = new List<WaveEvent>();
            if (target is not null)
            {
                events.Add(Support.Event(copy, WaveEventKind.OrderMoved, now, new Dictionary<string, string?>(StringComparer.Ordinal)
                {
                    ["outboundId"] = exception.OutboundId?.ToString("D"), ["outboundNumber"] = exception.OutboundNumber,
                    ["targetWaveId"] = target.Id.ToString("D"), ["targetWaveNumber"] = target.Number, ["reason"] = reason
                }));
            }

            events.Add(Support.Event(copy, action == WaveExceptionAction.Ignore ? WaveEventKind.ExceptionIgnored : WaveEventKind.ExceptionResolved, now, data, key, op,
                fingerprint));
            var status = action == WaveExceptionAction.Ignore ? WaveExceptionStatus.Ignored : WaveExceptionStatus.Resolved;
            try
            {
                var outcome = await Repository.InTransactionAsync(async (session, tx) =>
                {
                    if (!await session.ReplaceWaveAsync(copy, wave.Version, tx)) return new WaveWriteOutcome(0, exception.Id);
                    if (!await session.CloseExceptionAsync(exception.Id, exception.Version, status, resolution, tx)) throw new WaveMembershipChangedException();

                    if (target is not null && moved is not null) await session.MarkOrderMovedAsync(moved.Id, target.Id, now, tx);
                    await session.InsertEventsAsync(events, tx);
                    return new WaveWriteOutcome(1, exception.Id);
                }, ct);
                if (outcome.Affected == 1)
                {
                    var stored = await Repository.FindExceptionAsync(exception.Id, ct);
                    return Response<WaveResolveResultDto>.Success(new WaveResolveResultDto
                    {
                        Exception = WaveReads.Exception(stored ?? exception),
                        Wave = action == WaveExceptionAction.Ignore ? null : WaveReads.Dto(copy, await TotalsAsync(copy.Id, ct)),
                        TargetWave = targetDto
                    });
                }
            }
            catch (WaveMembershipChangedException)
            {
                // the exception changed under the write (another user's action, the round's own clear)
                return await ReplayAsync(exception, op, key, fingerprint, ct) ?? WaveSupport.Conflict<WaveResolveResultDto>();
            }
            catch (WaveDuplicateException ex) when (ex.Index == WaveUniqueIndex.Event)
            {
                if (await ReplayAsync(exception, op, key, fingerprint, ct) is { } twin) return twin;
            }
        }

        return await ReplayAsync(exception, op, key, fingerprint, ct) ?? WaveSupport.Conflict<WaveResolveResultDto>();
    }

    private async Task<Response<WaveResolveResultDto>?> ReplayAsync(WaveException exception, string op, string key, string fingerprint, CancellationToken ct)
    {
        var earlier = await Repository.FindKeyEventAsync(exception.WaveId, Support.UserId, op, key, ct);
        if (earlier is null) return null;
        if (earlier.RequestFingerprint != fingerprint) return WaveSupport.KeyReused<WaveResolveResultDto>();
        var current = await Repository.FindExceptionAsync(exception.Id, ct);
        return current is null
            ? ExceptionNotFound()
            : Response<WaveResolveResultDto>.Success(new WaveResolveResultDto { Exception = WaveReads.Exception(current), Wave = await CurrentAsync(current.WaveId, ct) });
    }

    private static Response<WaveResolveResultDto> ExceptionNotFound()
        => WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.ExceptionNotFound, "Wave exception not found.", 404);

    private static Response<WaveResolveResultDto> TargetInvalid()
        => WaveSupport.Fail<WaveResolveResultDto>(WaveErrorCodes.TargetInvalid,
            "There is no Draft wave of the same warehouse to move the order to; create one first or name a Draft wave of this warehouse.", 422);
}
