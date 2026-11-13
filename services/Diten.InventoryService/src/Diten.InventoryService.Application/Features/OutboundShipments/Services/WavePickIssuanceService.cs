using Diten.InventoryService.Application.Features.OutboundShipments.Handlers.CommandHandlers;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.Warehouse.Services;
using Diten.InventoryService.Domain.Warehouse.Entities;
using Diten.InventoryService.Domain.Warehouse.Enums;
using Diten.InventoryService.Domain.Warehouse.Repositories;
using Diten.InventoryService.Domain.Warehouse.Rules;

namespace Diten.InventoryService.Application.Features.OutboundShipments.Services;

/// <summary>
/// MOD-0178's side of the MOD-0180 seam (pack §5.1 X-4, §8.6, §8.19) — opening a DEFERRED outbound's pick tasks after the allocation, and
/// taking them back:
/// <list type="bullet">
/// <item><see cref="IssueAsync"/> — for a wave: the request's items must equal the outbound's persisted plan; every task carries the wave
/// reference and its route sequence;</item>
/// <item><see cref="IssueImmediateAsync"/> — without a wave (wave management switched off): the tasks of the outbound's own plan, in the
/// allocation's order, no wave reference;</item>
/// <item><see cref="WithdrawAsync"/> — the wave recall: the wave's untouched tasks are cancelled and the outbound is deferred again.</item>
/// </list>
/// The tasks and their <c>Created</c> rows come from <see cref="OutboundPickTaskFactory"/> — the construction the allocation uses. Each call
/// is one outbound and ONE transaction (the outbound's compare-and-set on the version it was read at, its timeline row, the tasks and their
/// rows): all or nothing. A lost compare-and-set re-reads the outbound and answers what it is now — the winner's tasks (replay) or the
/// refusal. The task numbers come from the counter outside the transaction (a number taken by a write that fails is skipped — Q-07 B).
/// </summary>
public sealed class WavePickIssuanceService : IWavePickIssuance
{
    public const string ReasonWaveManagementDisabled = "WaveManagementDisabled";

    private const int MaxWriteAttempts = 3;

    private readonly IOutboundShipmentRepository _outbounds;
    private readonly IWarehouseRecordCodeAllocator _numbers;
    private readonly OutboundShipmentReads _reads;
    private readonly WarehouseSupport _support;

    public WavePickIssuanceService(IOutboundShipmentRepository outbounds, IWarehouseRecordCodeAllocator numbers, OutboundShipmentReads reads, WarehouseSupport support)
    {
        _outbounds = outbounds;
        _numbers = numbers;
        _reads = reads;
        _support = support;
    }

    public Task<WaveIssueResult> IssueAsync(WaveIssueRequest request, CancellationToken cancellationToken = default)
        => IssueCoreAsync(request.OutboundId, request.WaveId, request.WaveNumber, request.Items, null, cancellationToken);

    public Task<WaveIssueResult> IssueImmediateAsync(WaveImmediateIssueRequest request, CancellationToken cancellationToken = default)
        => IssueCoreAsync(request.OutboundId, null, null, null, request.Reason, cancellationToken);

    private async Task<WaveIssueResult> IssueCoreAsync(Guid outboundId, Guid? waveId, string? waveNumber, IReadOnlyList<WaveIssueItem>? items, string? reason,
        CancellationToken ct)
    {
        Dictionary<(int AllocSeq, Guid Bin), string>? numbers = null;
        for (var attempt = 0; attempt < MaxWriteAttempts; attempt++)
        {
            var current = await _outbounds.FindAsync(outboundId, ct);
            if (current is null) return WaveIssueResult.Ineligible(WaveIssueIneligibleCode.NotAllocated);

            if (current.PickIssuance is { State: PickIssuanceState.Issued } issued)
            {
                // the same wave (or, without a wave, an earlier wave-less issuance) again: the tasks it opened, nothing written
                if (issued.WaveId != waveId) return WaveIssueResult.Ineligible(WaveIssueIneligibleCode.IssuedToOtherWave);
                var opened = (await _outbounds.PickTasksAsync(outboundId, ct)).Where(t => t.WaveRef?.WaveId == waveId)
                    .OrderBy(t => t.AllocSeq).ThenBy(t => t.Number, StringComparer.Ordinal).ToList();
                return WaveIssueResult.Done(opened.Select(t => t.Id).ToList(), opened.Select(t => t.Number).ToList(), replay: true);
            }

            if (current.Status == OutboundStatus.Cancelled) return WaveIssueResult.Ineligible(WaveIssueIneligibleCode.OutboundCancelled);
            if (current.Status != OutboundStatus.Allocated) return WaveIssueResult.Ineligible(WaveIssueIneligibleCode.NotAllocated);
            if (current.PickIssuance is null) return WaveIssueResult.Ineligible(WaveIssueIneligibleCode.NotDeferred); // its tasks were opened at allocation

            var plan = current.AllAllocations().SelectMany(a => a.PlannedBins.Select(b => (a.AllocSeq, b.LocationId))).ToList();
            Dictionary<(int AllocSeq, Guid Bin), int>? sequences = null;
            if (items is not null)
            {
                // the wave's items must be exactly the outbound's persisted plan: an order enters a wave whole (D-8)
                if (items.Count != plan.Count || items.Select(i => (i.AllocSeq, i.LocationId)).Distinct().Count() != items.Count
                    || !items.Select(i => (i.AllocSeq, i.LocationId)).ToHashSet().SetEquals(plan))
                    return WaveIssueResult.Ineligible(WaveIssueIneligibleCode.PlanMismatch);
                sequences = items.ToDictionary(i => (i.AllocSeq, i.LocationId), i => i.Sequence);
            }

            if (numbers is null)
            {
                numbers = [];
                foreach (var key in plan) numbers[key] = await _numbers.NextAsync(current.CompanyCodePrefix, WarehouseRecordCodeRules.PickTask, ct);
            }

            var now = _support.Now();
            var copy = current.Copy();
            copy.PickIssuance = new OutboundPickIssuance { State = PickIssuanceState.Issued, WaveId = waveId, WaveNumber = waveNumber, IssuedAtUtc = now };
            copy.Version = current.Version + 1;
            copy.UpdatedAt = now;

            var tasks = new List<WarehouseTask>();
            var taskEvents = new List<WarehouseTaskEvent>();
            foreach (var line in copy.Lines)
            {
                foreach (var a in line.Allocations)
                {
                    foreach (var bin in a.PlannedBins)
                    {
                        var task = OutboundPickTaskFactory.PickTask(copy, line, a, bin, numbers[(a.AllocSeq, bin.LocationId)], now);
                        if (sequences is not null && waveId is { } wave)
                            task.WaveRef = new WarehouseTaskWaveRef { WaveId = wave, WaveNumber = waveNumber!, Sequence = sequences[(a.AllocSeq, bin.LocationId)] };
                        tasks.Add(task);
                        taskEvents.Add(OutboundPickTaskFactory.TaskCreated(task, now, _support));
                    }
                }
            }

            var data = new Dictionary<string, string?>(StringComparer.Ordinal) { ["pickTasks"] = string.Join(",", tasks.Select(t => t.Number)) };
            if (waveId is { } id)
            {
                data["waveId"] = id.ToString("D");
                data["waveNumber"] = waveNumber;
            }
            else
            {
                data["reason"] = reason;
            }

            var events = new List<OutboundShipmentEvent> { _reads.NewEvent(copy, OutboundEventKind.PickTasksIssued, now, data) };
            try
            {
                var outcome = await _outbounds.InTransactionAsync(async (session, tx) =>
                {
                    if (!await session.ReplaceOutboundAsync(copy, current.Version, tx)) return WarehouseWriteOutcome.None;
                    await session.InsertEventsAsync(events, tx);
                    await session.InsertPickTasksAsync(tasks, taskEvents, tx);
                    return new WarehouseWriteOutcome(1, copy.Id);
                }, ct);
                if (outcome.Affected > 0) return WaveIssueResult.Done(tasks.Select(t => t.Id).ToList(), tasks.Select(t => t.Number).ToList());
            }
            catch (OutboundDuplicateException ex) when (ex.Index == OutboundUniqueIndex.Event)
            {
                // a concurrent issuance of this outbound wrote the same timeline seq: it won — read again
            }
        }

        throw new InvalidOperationException("The outbound kept changing while its pick tasks were opened.");
    }

    public async Task<WaveWithdrawResult> WithdrawAsync(WaveWithdrawRequest request, CancellationToken cancellationToken = default)
    {
        for (var attempt = 0; attempt < MaxWriteAttempts; attempt++)
        {
            var current = await _outbounds.FindAsync(request.OutboundId, cancellationToken);
            if (current is null) return new WaveWithdrawResult(WaveWithdrawOutcome.NotIssuedByWave, []);
            var tasks = (await _outbounds.PickTasksAsync(request.OutboundId, cancellationToken)).Where(t => t.WaveRef?.WaveId == request.WaveId).ToList();
            if (current.PickIssuance is not { State: PickIssuanceState.Issued } issued || issued.WaveId != request.WaveId)
            {
                // already withdrawn from this wave (its tasks are all cancelled): the replay
                return tasks.Count > 0 && tasks.All(t => t.Status == WarehouseTaskStatus.Cancelled)
                    ? new WaveWithdrawResult(WaveWithdrawOutcome.Withdrawn, tasks.Select(t => t.Number).ToList())
                    : new WaveWithdrawResult(WaveWithdrawOutcome.NotIssuedByWave, []);
            }

            var now = _support.Now();
            if (current.Status != OutboundStatus.Allocated || tasks.Any(t => !Untouched(t, now))) return new WaveWithdrawResult(WaveWithdrawOutcome.Started, []);

            var copy = current.Copy();
            copy.PickIssuance = new OutboundPickIssuance { State = PickIssuanceState.Deferred };
            copy.Version = current.Version + 1;
            copy.UpdatedAt = now;
            var taskWrites = new List<(WarehouseTask Copy, int Expected)>();
            var taskEvents = new List<WarehouseTaskEvent>();
            foreach (var task in tasks)
            {
                var t = task.Copy();
                t.Status = WarehouseTaskStatus.Cancelled;
                t.CancelReason = request.Reason;
                t.OpenSerialSlot = null;
                t.Version = task.Version + 1;
                t.UpdatedAt = now;
                t.UpdatedBy = _support.UserId;
                t.UpdatedByName = _support.ActorName;
                taskEvents.Add(new WarehouseTaskEvent
                {
                    Id = Guid.NewGuid(), CreatedAt = now, TaskId = t.Id, Seq = ++t.EventSeq, Kind = WarehouseTaskEventKind.Cancelled, ActorUserId = _support.UserId,
                    ActorName = _support.ActorName, AtUtc = now, CorrelationId = _support.CorrelationId,
                    Data = new Dictionary<string, string?>(StringComparer.Ordinal)
                    {
                        ["cancelReason"] = request.Reason, ["outboundId"] = current.Id.ToString("D"), ["waveRecalled"] = "true"
                    }
                });
                taskWrites.Add((t, task.Version));
            }

            var events = new List<OutboundShipmentEvent>
            {
                _reads.NewEvent(copy, OutboundEventKind.PickTasksWithdrawn, now, new Dictionary<string, string?>(StringComparer.Ordinal)
                {
                    ["waveId"] = request.WaveId.ToString("D"), ["waveNumber"] = issued.WaveNumber, ["reason"] = request.Reason,
                    ["cancelledPickTasks"] = string.Join(",", taskWrites.Select(t => t.Copy.Number))
                })
            };
            try
            {
                var outcome = await _outbounds.InTransactionAsync(async (session, tx) =>
                {
                    if (!await session.ReplaceOutboundAsync(copy, current.Version, tx)) return WarehouseWriteOutcome.None;
                    foreach (var (t, expected) in taskWrites)
                    {
                        if (!await session.ReplaceTaskAsync(t, expected, tx)) throw new OutboundWriteLostException();
                    }

                    await session.InsertEventsAsync(events, tx);
                    // OPEN (reported to CT, WP-0180-DL2): MOD-0178's InsertTasksAsync writes timeline rows only together with a new task, so
                    // these Cancelled rows are not stored yet — the store is not in this slice's XMC-001 table. Withdraw has no caller before DL-3.
                    await session.InsertTasksAsync([], taskEvents, tx);
                    return new WarehouseWriteOutcome(1, copy.Id);
                }, cancellationToken);
                if (outcome.Affected > 0) return new WaveWithdrawResult(WaveWithdrawOutcome.Withdrawn, taskWrites.Select(t => t.Copy.Number).ToList());
            }
            catch (Exception ex) when (ex is OutboundWriteLostException || ex is OutboundDuplicateException { Index: OutboundUniqueIndex.Event or OutboundUniqueIndex.Task })
            {
                // a task or the outbound changed under the write (a picker started, a twin withdrew): read again
            }
        }

        throw new InvalidOperationException("The outbound kept changing while its pick tasks were withdrawn.");
    }

    /// <summary>
    /// A task the recall may still take back: Open, with no posted or pending confirmation and no in-flight attempt. A refused confirmation
    /// moved no stock and does not count as started.
    /// </summary>
    private static bool Untouched(WarehouseTask task, DateTimeOffset now)
        => task.Status == WarehouseTaskStatus.Open
           && task.Confirmations.All(c => c.Status is not (ConfirmationStatus.Posted or ConfirmationStatus.Pending)
                                          && !(c.InFlightUntilUtc is { } until && until > now));
}
