using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.OutboundShipments.Services;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Application.Features.Waves;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Diten.InventoryService.Application.Features.WavePlanning.Services;

/// <summary>
/// Pack §8.19 — opening the PENDING orders (MOD-0178 outbound <c>Allocated</c> + pick issuance <c>Deferred</c>) of a warehouse whose wave
/// management is switched off, as if there were no wave. One call = ONE batch for ONE warehouse: the first round inside the switch-off
/// request is one batch; the maintenance round sends one batch per warehouse per pass.
/// <para>Order of a batch: the orders that are neither stuck nor suspect, oldest first (circular from the cursor while the stuck list is
/// full); then the stuck ones (retry budget per round, least recently tried first); the suspects last. An outbound is tried at most once
/// per round; members of a Releasing wave are left to their release.</para>
/// <para>Per order: (i) the setting is read again — opened again → the round stops; (ii) a Planned membership in a Draft wave is closed
/// FIRST, in its own transaction with the closed-gate write (a process death between the two writes leaves a pending order without a
/// membership — exactly what the next round opens — never an orphan membership); (iii) MOD-0178's port opens the tasks.</para>
/// <para>Failures: a connection-class failure stops the round for the warehouse (the order turns suspect; with an earlier answered call in
/// the same round its counter rises, and at the threshold it is treated as stuck); a failure of the order itself skips the order, lists it
/// as stuck (category of its FIRST failure) and goes on — three in a row, ten new ones in a batch, or 200 skipped while the list is full
/// stop the round. A batch that changed nothing writes nothing: no event, no central record — a log line and a metric only.</para>
/// </summary>
public sealed class PendingOrderReleaseEngine
{
    private readonly IWaveRepository _waves;
    private readonly IWaveInventoryReader _inventory;
    private readonly IWavePickIssuance _issuance;
    private readonly WaveSupport _support;
    private readonly ITenantContext _tenant;
    private readonly WaveOptions _options;
    private readonly WavePendingReleaseMemory _memory;
    private readonly ILogger<PendingOrderReleaseEngine> _logger;

    public PendingOrderReleaseEngine(IWaveRepository waves, IWaveInventoryReader inventory, IWavePickIssuance issuance, WaveSupport support, ITenantContext tenant,
        IOptions<WaveOptions> options, WavePendingReleaseMemory memory, ILogger<PendingOrderReleaseEngine> logger)
    {
        _waves = waves;
        _inventory = inventory;
        _issuance = issuance;
        _support = support;
        _tenant = tenant;
        _options = options.Value;
        _memory = memory;
        _logger = logger;
    }

    private enum Kind
    {
        Fresh,
        Stuck,
        Suspect
    }

    public WavePendingWarehouseKey Key(Guid warehouseId) => new(_tenant.TenantId, _tenant.LegalEntityId, warehouseId);

    private static bool IsPending(WaveOutbound? o, Guid warehouseId)
        => o is not null && o.WarehouseId == warehouseId && o.Status == WaveRules.EligibleOutboundStatus && o.PickIssuanceState == WaveRules.DeferredPickIssuance;

    /// <summary>Pack §8.19 step 3 <c>remainingCount</c>: the pending orders a maintenance round will open — the deferred ones minus the members of Releasing waves.</summary>
    public async Task<long> RemainingAsync(Guid warehouseId, CancellationToken ct)
        => Math.Max(0, await _inventory.DeferredCountAsync(warehouseId, ct) - await _waves.ReleasingOrderCountAsync(warehouseId, ct));

    /// <summary>
    /// Pack §8.19 "Depolar arası sıra": has the warehouse something to try in this pass — a pending order this round has not tried (members
    /// of Releasing waves aside), a stuck list not yet reconciled in this round, or a stuck order with retry budget left?
    /// </summary>
    public async Task<bool> HasWorkAsync(Guid warehouseId, WavePendingTour tour, CancellationToken ct)
    {
        var settings = await _waves.FindSettingsAsync(warehouseId, ct);
        if (settings is null || settings.WaveManaged) return false;
        var w = tour.For(Key(warehouseId));
        if (settings.PendingReleaseStuck.Count > 0 && !w.Reconciled) return true;
        var releasing = await _waves.ReleasingOutboundIdsAsync(warehouseId, ct);
        var stuck = settings.PendingReleaseStuck.Select(s => s.OutboundId).ToHashSet();
        if (w.StuckRetries < _options.PendingReleaseStuckRetryPerTour && stuck.Any(id => !w.Tried.Contains(id) && !releasing.Contains(id))) return true;
        return (await _inventory.PendingAsync(warehouseId, [.. w.Tried, .. releasing, .. stuck], 1, cancellationToken: ct)).Count > 0;
    }

    public async Task<WavePendingBatchDto> RunBatchAsync(Guid warehouseId, WavePendingTour tour, CancellationToken ct)
    {
        var key = Key(warehouseId);
        var w = tour.For(key);
        var memory = _memory.Warehouse(key);
        var settings = await _waves.FindSettingsAsync(warehouseId, ct);
        if (settings is null) return new WavePendingBatchDto(Guid.Empty.ToString("D"), 0, [], WaveRules.StopReopened, false);
        if (settings.WaveManaged) return Stopped(settings, WaveRules.StopReopened);
        w.Batches++;

        // (0) once per round: a stuck order that is no longer pending leaves the list
        var stuck = settings.PendingReleaseStuck.ToList();
        var known = (await _inventory.OutboundsAsync(stuck.Select(s => s.OutboundId).Concat(SuspectIds(memory)).Distinct().ToList(), ct)).ToDictionary(o => o.Id);
        var leaving = new Dictionary<Guid, string>();
        if (!w.Reconciled)
        {
            foreach (var s in stuck.Where(s => !IsPending(known.GetValueOrDefault(s.OutboundId), warehouseId))) leaving[s.OutboundId] = WaveRules.StuckLeftNoLongerPending;
            w.Reconciled = true;
        }

        foreach (var gone in memory.Orders.Keys.Where(id => known.ContainsKey(id) && !IsPending(known[id], warehouseId)).ToList()) memory.Orders.TryRemove(gone, out _);
        var releasing = (await _waves.ReleasingOutboundIdsAsync(warehouseId, ct)).ToHashSet();
        var suspects = SuspectIds(memory).Where(id => !stuck.Any(s => s.OutboundId == id)).ToHashSet();
        var entering = new List<WaveStuckOrder>();
        bool ListFull() => stuck.Count - leaving.Count + entering.Count >= _options.PendingReleaseStuckMax;

        // the batch: fresh orders, then stuck retries, then suspects
        var fullAtStart = ListFull();
        if (!fullAtStart) memory.Cursor = null;
        var excluded = w.Tried.Concat(releasing).Concat(stuck.Select(s => s.OutboundId)).Concat(suspects).Distinct().ToList();
        var batch = new List<(WaveOutbound Order, Kind Kind)>();
        var fresh = (await _inventory.PendingAsync(warehouseId, excluded, _options.PendingReleaseBatch, after: fullAtStart ? memory.Cursor : null, cancellationToken: ct)).ToList();
        if (fullAtStart && memory.Cursor is { } cursor && fresh.Count < _options.PendingReleaseBatch)
            fresh.AddRange(await _inventory.PendingAsync(warehouseId, excluded, _options.PendingReleaseBatch - fresh.Count, upTo: cursor, cancellationToken: ct));
        batch.AddRange(fresh.Select(o => (o, Kind.Fresh)));
        var retryRoom = Math.Min(_options.PendingReleaseBatch - batch.Count, _options.PendingReleaseStuckRetryPerTour - w.StuckRetries);
        batch.AddRange(stuck.Where(s => !leaving.ContainsKey(s.OutboundId) && !w.Tried.Contains(s.OutboundId) && !releasing.Contains(s.OutboundId) && known.ContainsKey(s.OutboundId))
            .OrderBy(s => memory.Orders.TryGetValue(s.OutboundId, out var m) && m.LastAttemptUtc is { } at ? at : s.FirstFailedAtUtc)
            .Take(Math.Max(0, retryRoom)).Select(s => (known[s.OutboundId], Kind.Stuck)));
        batch.AddRange(suspects.Where(id => !w.Tried.Contains(id) && !releasing.Contains(id) && IsPending(known.GetValueOrDefault(id), warehouseId))
            .OrderBy(id => memory.Orders[id].LastAttemptUtc ?? DateTimeOffset.MinValue)
            .Take(Math.Max(0, _options.PendingReleaseBatch - batch.Count)).Select(id => (known[id], Kind.Suspect)));

        var issued = new List<(WaveOutbound Order, WaveIssueResult Result)>();
        var closed = new List<(WaveOrder Membership, string WaveNumber)>();
        var failed = new List<WavePendingFailureDto>();
        var skippedFull = new List<(Guid Id, string Category)>();
        string? stop = null;
        var tasks = 0;
        var tried = 0;
        var consecutiveErrors = 0;
        foreach (var (order, kind) in batch)
        {
            if (tried > 0 && tasks + order.PlannedTaskCount > _options.PendingReleaseTaskBudget) break; // the task budget; the first order always goes
            // (i) opened again meanwhile → the round stops; the rest can enter a wave again
            if (await _waves.FindSettingsAsync(warehouseId, ct) is not { WaveManaged: false })
            {
                stop = WaveRules.StopReopened;
                break;
            }

            w.Tried.Add(order.Id);
            tried++;
            tasks += order.PlannedTaskCount;
            if (kind == Kind.Stuck) w.StuckRetries++;
            if (kind == Kind.Fresh && ListFull()) memory.Cursor = new WavePendingPosition(order.CreatedAt, order.Id);
            var state = memory.Orders.GetOrAdd(order.Id, _ => new WavePendingOrderState());
            var now = _support.Now();
            try
            {
                // (ii) the Draft membership is closed BEFORE the tasks are opened
                var membership = await CloseMembershipAsync(order, warehouseId, now, ct);
                if (membership.Outcome == MembershipOutcome.Reopened)
                {
                    w.Tried.Remove(order.Id);
                    stop = WaveRules.StopReopened;
                    break;
                }

                if (membership.Outcome == MembershipOutcome.NotNow) continue; // a release took the order, or its wave changed under the close
                if (membership.Closed is { } closedMembership) closed.Add(closedMembership);

                // (iii)
                var result = await _issuance.IssueImmediateAsync(new WaveImmediateIssueRequest(order.Id, _support.UserId, WavePickIssuanceService.ReasonWaveManagementDisabled), ct);
                w.HadResult = true;
                memory.Orders.TryRemove(order.Id, out _);
                consecutiveErrors = 0;
                if (result.Issued && !result.Replay) issued.Add((order, result)); // a replay: another writer opened it — nothing of this batch
                else if (!result.Issued) failed.Add(new WavePendingFailureDto(order.Id.ToString("D"), order.Number, result.Code?.ToString() ?? string.Empty));
                if (kind == Kind.Stuck) leaving[order.Id] = result.Issued ? WaveRules.StuckLeftIssued : WaveRules.StuckLeftNoLongerPending;
            }
            catch (Exception ex) when (ex is OperationCanceledException && ct.IsCancellationRequested && tour.Maintenance)
            {
                // the service is stopping: the round is cancelled — not an attempt, no counter moves
                w.Tried.Remove(order.Id);
                stop = WaveRules.StopConnectionError;
                break;
            }
            catch (Exception ex) when (PendingReleaseFailures.IsConnectionClass(ex))
            {
                state.LastAttemptUtc = now;
                var listedOrAtThreshold = kind == Kind.Stuck || state.ConnectionStops >= _options.PendingReleaseConnectionStopsBeforeStuck;
                if (!listedOrAtThreshold)
                {
                    state.Suspect = true;
                    if (w.HadResult) state.ConnectionStops++; // only with proof that MOD-0178 answered in this round — otherwise it may be an outage
                    _logger.LogWarning("wms.wave.pending_release_connection_stop {warehouseId} {outboundId} {exceptionType} {priorSuccessInTour} {connectionStops}",
                        warehouseId, order.Id, ex.GetType().Name, w.HadResult, state.ConnectionStops);
                }

                if (state.ConnectionStops >= _options.PendingReleaseConnectionStopsBeforeStuck || kind == Kind.Stuck)
                {
                    if (!w.HadResult)
                    {
                        failed.Add(new WavePendingFailureDto(order.Id.ToString("D"), order.Number, WaveErrorCodes.InventoryUnavailable));
                        stop = WaveRules.StopConnectionError; // nothing answered in this round: it may be an outage
                        break;
                    }

                    // treated as a failure of the order itself: skipped, the round goes on
                    failed.Add(new WavePendingFailureDto(order.Id.ToString("D"), order.Number, WaveErrorCodes.PendingOrderError));
                    if (kind == Kind.Stuck) continue;
                    if (ListFull())
                    {
                        if (SkipWhileFull(order.Id, WaveRules.StuckRepeatedConnectionError, warehouseId, memory, w, skippedFull))
                        {
                            stop = WaveRules.StopListFullSkipLimit;
                            break;
                        }

                        continue;
                    }

                    state.Suspect = false;
                    entering.Add(new WaveStuckOrder { OutboundId = order.Id, OutboundNumber = order.Number, Code = WaveRules.StuckRepeatedConnectionError, FirstFailedAtUtc = now });
                    _logger.LogError("wms.wave.pending_release_order_stuck {warehouseId} {outboundId} {code}", warehouseId, order.Id, WaveRules.StuckRepeatedConnectionError);
                    continue;
                }

                failed.Add(new WavePendingFailureDto(order.Id.ToString("D"), order.Number, WaveErrorCodes.InventoryUnavailable));
                stop = WaveRules.StopConnectionError;
                break;
            }
            catch (Exception ex)
            {
                // a failure of the order itself: skipped, the round goes on
                var category = PendingReleaseFailures.Category(ex);
                state.ConsecutiveFailures++;
                state.LastAttemptUtc = now;
                _memory.CountOrderError(category);
                failed.Add(new WavePendingFailureDto(order.Id.ToString("D"), order.Number, WaveErrorCodes.PendingOrderError));
                if (kind != Kind.Stuck && ListFull())
                {
                    if (SkipWhileFull(order.Id, category, warehouseId, memory, w, skippedFull))
                    {
                        stop = WaveRules.StopListFullSkipLimit;
                        break;
                    }

                    continue;
                }

                _logger.LogWarning("wms.wave.pending_release_order_error {warehouseId} {outboundId} {code} {exceptionType} {consecutiveFailures}",
                    warehouseId, order.Id, category, ex.GetType().Name, state.ConsecutiveFailures);
                if (state.ConsecutiveFailures >= _options.PendingReleaseAlertAfter && !state.AlertLogged)
                {
                    state.AlertLogged = true;
                    _logger.LogError("wms.wave.pending_release_order_keeps_failing {warehouseId} {outboundId} {code} {consecutiveFailures}",
                        warehouseId, order.Id, category, state.ConsecutiveFailures);
                }

                if (kind == Kind.Stuck) continue; // a known failure: the list does not change (not even for another category), nothing is counted

                entering.Add(new WaveStuckOrder { OutboundId = order.Id, OutboundNumber = order.Number, Code = category, FirstFailedAtUtc = now });
                consecutiveErrors++;
                if (consecutiveErrors >= _options.PendingReleaseMaxConsecutiveErrors)
                {
                    stop = WaveRules.StopRepeatedOrderErrors;
                    break;
                }

                if (entering.Count >= _options.PendingReleaseMaxNewStuckPerBatch)
                {
                    stop = WaveRules.StopNewStuckLimit;
                    break;
                }
            }
        }

        if (skippedFull.Count > 0)
        {
            _logger.LogWarning("wms.wave.pending_release_list_full_skipped {warehouseId} {skipped} {byCategory} {firstOutboundId} {lastOutboundId}", warehouseId,
                skippedFull.Count, string.Join(",", skippedFull.GroupBy(s => s.Category).Select(g => $"{g.Key}:{g.Count()}")), skippedFull[0].Id, skippedFull[^1].Id);
        }

        // the batch's ONE write — only when something changed
        var changed = false;
        if (issued.Count > 0 || closed.Count > 0 || entering.Count > 0 || leaving.Count > 0)
        {
            var at = _support.Now();
            var c1 = await _waves.LastSettingsUpdateAsync(settings.Id, ct);
            var outcome = await _waves.InTransactionAsync(async (session, tx) =>
            {
                var write = await session.ApplyStuckDeltaAsync(settings.Id, entering, leaving.Keys.ToList(), _options.PendingReleaseStuckMax, tx);
                var events = new List<WaveEvent>();
                if (issued.Count > 0 || closed.Count > 0)
                {
                    events.Add(_support.SettingsEvent(settings.Id, WaveEventKind.PendingOrdersIssued, at, new Dictionary<string, string?>(StringComparer.Ordinal)
                    {
                        ["warehouseId"] = warehouseId.ToString("D"),
                        ["issuedOutboundNumbers"] = WaveSupport.List(issued.Select(i => i.Order.Number)),
                        ["taskNumbers"] = WaveSupport.List(issued.SelectMany(i => i.Result.TaskNumbers)),
                        ["closedMemberships"] = closed.Count == 0 ? null : WaveSupport.List(closed.Select(c => $"{c.WaveNumber}:{c.Membership.OutboundNumber}")),
                        ["skipped"] = failed.Count == 0 ? null : WaveSupport.List(failed.Select(f => $"{f.OutboundNumber}:{f.Code}")),
                        ["stopReason"] = stop,
                        ["settingsUpdatedSeq"] = c1 is null ? null : WaveSupport.Int(c1.Seq)
                    }, system: tour.Maintenance));
                }

                if (write.Applied && (write.Entered.Count > 0 || write.Left.Count > 0))
                {
                    events.Add(_support.SettingsEvent(settings.Id, WaveEventKind.PendingOrdersStuckChanged, at, new Dictionary<string, string?>(StringComparer.Ordinal)
                    {
                        ["warehouseId"] = warehouseId.ToString("D"),
                        ["entered"] = write.Entered.Count == 0 ? null : WaveSupport.List(write.Entered.Select(s => $"{s.OutboundNumber}:{s.Code}")),
                        ["left"] = write.Left.Count == 0 ? null : WaveSupport.List(write.Left.Select(s => $"{s.OutboundNumber}:{leaving.GetValueOrDefault(s.OutboundId)}"))
                    }, system: tour.Maintenance));
                }

                if (events.Count == 0)
                {
                    if (!write.Applied) stop = WaveRules.StopReopened;
                    return new WaveWriteOutcome(0, settings.Id);
                }

                var last = await session.TakeSettingsEventSeqAsync(settings.Id, events.Count, tx);
                for (var i = 0; i < events.Count; i++) events[i].Seq = last - events.Count + 1 + i;
                await session.InsertEventsAsync(events, tx);
                if (write.Applied) memory.StuckOrders = write.Count;
                else if (entering.Count > 0 || leaving.Count > 0) stop = WaveRules.StopReopened;
                return new WaveWriteOutcome(1, settings.Id);
            }, ct);
            changed = outcome.Affected > 0;
        }

        // the "list is full" state: one Info line when it is left
        if (memory.ListFull && stuck.Count - leaving.Count + entering.Count < _options.PendingReleaseStuckMax)
        {
            memory.ListFull = false;
            _logger.LogInformation("wms.wave.pending_release_list_full_left {warehouseId}", warehouseId);
        }

        if (stop == WaveRules.StopConnectionError && !w.ConnectionStopped)
        {
            w.ConnectionStopped = true;
            memory.ConnectionStoppedTours++;
        }

        if (stop is not null)
        {
            w.Stopped = stop;
            _logger.LogInformation("wms.wave.pending_release_stopped {warehouseId} {stopReason}", warehouseId, stop);
        }

        return new WavePendingBatchDto(settings.Id.ToString("D"), issued.Count, failed, stop, changed);
    }

    private static List<Guid> SuspectIds(WavePendingWarehouseState memory) => memory.Orders.Where(o => o.Value.Suspect).Select(o => o.Key).ToList();

    private static WavePendingBatchDto Stopped(WaveWarehouseSettings settings, string reason) => new(settings.Id.ToString("D"), 0, [], reason, false);

    /// <summary>
    /// A failure of the order itself while the stuck list is full: the order is skipped WITHOUT being listed and without a line of its own
    /// (the batch logs one summary); one Error line when the state is entered. True = the warehouse reached its skip ceiling for this round.
    /// </summary>
    private bool SkipWhileFull(Guid outboundId, string category, Guid warehouseId, WavePendingWarehouseState memory, WavePendingTourWarehouse w, List<(Guid, string)> skipped)
    {
        skipped.Add((outboundId, category));
        w.ListFullSkips++;
        if (!memory.ListFull)
        {
            memory.ListFull = true;
            _logger.LogError("wms.wave.pending_release_list_full {warehouseId} {max}", warehouseId, _options.PendingReleaseStuckMax);
        }

        return w.ListFullSkips >= _options.PendingReleaseListFullSkipsPerTour;
    }

    private enum MembershipOutcome
    {
        None,
        Closed,
        NotNow,
        Reopened
    }

    /// <summary>
    /// Step (ii): the order's Planned membership in a Draft wave is closed as Removed (<c>WaveManagementDisabled</c>, a system close) with a
    /// system <c>OrdersRemoved</c> row on the wave — the wave stays Draft — and the closed-gate write, ONE transaction. No membership → no
    /// write at all (and no gate write).
    /// </summary>
    private async Task<(MembershipOutcome Outcome, (WaveOrder, string)? Closed)> CloseMembershipAsync(WaveOutbound order, Guid warehouseId, DateTimeOffset now, CancellationToken ct)
    {
        var membership = (await _waves.ActiveMembershipsAsync([order.Id], ct)).FirstOrDefault();
        if (membership is null) return (MembershipOutcome.None, null);
        var wave = await _waves.FindAsync(membership.WaveId, ct);
        if (wave is null || wave.Status != WaveStatus.Draft || membership.State != WaveOrderState.Planned) return (MembershipOutcome.NotNow, null);
        var copy = WaveSupport.Copy(wave);
        copy.Version = wave.Version + 1;
        copy.UpdatedAt = now;
        var removed = _support.SystemEvent(copy, WaveEventKind.OrdersRemoved, now, new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["outboundIds"] = WaveSupport.List([order.Id.ToString("D")]), ["outboundNumbers"] = WaveSupport.List([membership.OutboundNumber]),
            ["closeReason"] = WaveRules.CloseReasonWaveManagementDisabled
        });
        try
        {
            var outcome = await _waves.InTransactionAsync(async (session, tx) =>
            {
                if (!await session.CloseOrderAsync(membership.Id, membership.Version, WaveOrderState.Planned, WaveOrderState.Removed,
                        WaveRules.CloseReasonWaveManagementDisabled, null, now, tx)) return new WaveWriteOutcome(0, wave.Id);
                if (!await session.ReplaceWaveAsync(copy, wave.Version, tx)) throw new MembershipCloseLostException();
                if (!await session.PassClosedGateAsync(warehouseId, tx)) throw new WaveGateClosedException();
                await session.InsertEventsAsync([removed], tx);
                return new WaveWriteOutcome(1, wave.Id);
            }, ct);
            return outcome.Affected == 1 ? (MembershipOutcome.Closed, (membership, wave.Number)) : (MembershipOutcome.NotNow, null);
        }
        catch (WaveGateClosedException)
        {
            return (MembershipOutcome.Reopened, null); // opened again between (i) and (ii): the membership stays Planned, nothing is opened
        }
        catch (Exception ex) when (ex is MembershipCloseLostException || ex is WaveDuplicateException { Index: WaveUniqueIndex.Event })
        {
            return (MembershipOutcome.NotNow, null);
        }
    }

    private sealed class MembershipCloseLostException() : Exception("The wave changed inside a membership close.");
}

/// <summary>
/// The ONE table that sorts a failure of a pending order's task opening (pack §8.19 "Hata sınıflandırması", §4.5 e). Connection class: the
/// data store or the record counter could not be reached, a timeout, a cancelled request, a transient transaction error whose retries ran
/// out. Everything else is a failure of the order itself, with a stable category — the exception type's name goes to the log only.
/// </summary>
public static class PendingReleaseFailures
{
    private static readonly string[] ConnectionTypes =
    [
        "MongoConnectionException", "MongoConnectionClosedException", "MongoConnectionPoolPausedException", "MongoExecutionTimeoutException",
        "MongoNotPrimaryException", "MongoNodeIsRecoveringException", "MongoWaitQueueFullException", "MongoIncompatibleDriverException"
    ];

    public static bool IsConnectionClass(Exception exception)
    {
        for (var ex = exception; ex is not null; ex = ex.InnerException)
        {
            if (ex is OperationCanceledException or TimeoutException or WarehouseRecordCodeUnavailableException or System.Net.Sockets.SocketException or IOException)
                return true;
            var type = ex.GetType();
            if (ConnectionTypes.Contains(type.Name, StringComparer.Ordinal)) return true;
            // a Mongo error the driver labels transient (its own retries ran out)
            if (type.GetMethod("HasErrorLabel", [typeof(string)]) is { } hasLabel && hasLabel.Invoke(ex, ["TransientTransactionError"]) is true) return true;
        }

        return false;
    }

    public static string Category(Exception exception)
    {
        for (var ex = exception; ex is not null; ex = ex.InnerException)
        {
            if (ex is FormatException or System.Text.Json.JsonException || ex.GetType().Name is "BsonSerializationException" or "BsonException")
                return WaveRules.StuckOutboundUnreadable;
            if (ex is KeyNotFoundException or InvalidDataException) return WaveRules.StuckPlanInconsistent;
        }

        return WaveRules.StuckUnexpected;
    }
}
