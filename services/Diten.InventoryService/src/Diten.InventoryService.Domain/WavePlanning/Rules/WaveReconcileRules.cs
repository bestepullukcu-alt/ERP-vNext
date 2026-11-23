using System.Globalization;
using Diten.InventoryService.Domain.WavePlanning.Enums;

namespace Diten.InventoryService.Domain.WavePlanning.Rules;

/// <summary>One confirmation of a wave pick task as MOD-0178 stores it (read only): its sequence, status name and refusal code.</summary>
public sealed record WaveTaskConfirmationFact(int Seq, string Status, string? ErrorCode);

/// <summary>
/// A pick task of the wave as MOD-0178 stores it NOW (read with <c>Find</c>, never written by MOD-0180) plus what its timeline says about
/// its end: <see cref="ClosedShort"/> (a <c>ClosedShort</c> row exists) and <see cref="TerminalAtUtc"/> (the latest of its
/// <c>Completed</c> / <c>ClosedShort</c> / <c>Cancelled</c> rows).
/// </summary>
public sealed record WaveTaskFact(Guid TaskId, string Number, Guid OutboundId, string Status, decimal PlannedQuantity, decimal ConfirmedQuantity,
    IReadOnlyList<WaveTaskConfirmationFact> Confirmations, bool ClosedShort, DateTimeOffset? TerminalAtUtc, int? LineSeq)
{
    public bool Terminal => Status is WaveReconcileRules.TaskCompleted or WaveReconcileRules.TaskCancelled;
}

/// <summary>A membership of the wave with the status of its outbound in MOD-0178 (null when the outbound could not be read).</summary>
public sealed record WaveOrderFact(Guid OutboundId, string OutboundNumber, WaveOrderState State, string? OutboundStatus, DateTimeOffset? IssuedAtUtc)
{
    /// <summary>
    /// The membership says Issued but MOD-0178 no longer holds the outbound as issued by THIS wave (and did not cancel it): the port
    /// withdrew it and the 0180 write that follows the port call did not happen (a stopped request). The round closes it as Withdrawn.
    /// </summary>
    public bool Detached { get; init; }
}

/// <summary>The three percentages of pack §8.8 — counts, never quantities — and the orders that are ready to ship.</summary>
public sealed record WaveProgress(int PickPercent, int PackPercent, int ShipPercent, int ReadyToShipCount, int CompletedTaskCount, int TotalTaskCount)
{
    public static readonly WaveProgress Empty = new(0, 0, 0, 0, 0, 0);
}

/// <summary>An exception the round found and that is not in the queue yet.</summary>
public sealed record WaveExceptionFinding(WaveExceptionKind Kind, string SubjectKey, Guid? OutboundId, string? OutboundNumber, Guid? TaskId, string? TaskNumber,
    int? LineSeq);

/// <summary>
/// What one reconcile round writes for a wave (pack §8.3, §8.8, §8.10) — nothing at all when <see cref="Empty"/> is true.
/// </summary>
public sealed record WaveReconcilePlan(WaveStatus? NewStatus, DateTimeOffset? CompletedAt, IReadOnlyList<Guid> CancelledOutboundIds,
    IReadOnlyList<WaveExceptionFinding> Raise, IReadOnlyList<string> ClearSubjectKeys)
{
    /// <summary>Issued memberships whose outbound MOD-0178 already withdrew from this wave: closed as Withdrawn by the round.</summary>
    public IReadOnlyList<Guid> DetachedOutboundIds { get; init; } = [];

    public bool Empty => NewStatus is null && CancelledOutboundIds.Count == 0 && Raise.Count == 0 && ClearSubjectKeys.Count == 0 && DetachedOutboundIds.Count == 0;
}

/// <summary>
/// MOD-0180 DL-3 — the pure rules of the progress, of the risk and of the reconcile round (pack §8.3, §8.8, §8.10, §8.11). No I/O and no
/// clock of their own: the caller hands in what MOD-0178 stores and the time. Counts only — a wave never adds quantities of different SKUs.
/// </summary>
public static class WaveReconcileRules
{
    public const string TaskOpen = "Open";
    public const string TaskInProgress = "InProgress";
    public const string TaskCompleted = "Completed";
    public const string TaskCancelled = "Cancelled";

    public const string ConfirmationRefused = "Refused";

    public const string RefusalInsufficientStock = "INSUFFICIENT_STOCK";
    public const string RefusalLotUnderRecall = "LOT_UNDER_RECALL";

    public const string OutboundPacked = "Packed";
    public const string OutboundReadyToShip = "ReadyToShip";
    public const string OutboundShipped = "Shipped";
    public const string OutboundCancelled = "Cancelled";

    /// <summary>MOD-0178 <c>PickIssuance.State</c> of an outbound whose pick tasks are open.</summary>
    public const string PickIssued = "Issued";

    /// <summary>The <c>CloseReason</c> of a membership the round closed because MOD-0178 had already withdrawn its outbound.</summary>
    public const string CloseReasonWithdrawnInWarehouse = "WithdrawnInWarehouse";

    public const string OrderPickNotStarted = "NotStarted";
    public const string OrderPickInProgress = "InProgress";
    public const string OrderPickDone = "Done";
    public const string OrderPending = "Pending";

    /// <summary>
    /// DL-4 (owner decision K-5): an order's picking in a wave from its pick tasks of that wave — Done when every task is terminal
    /// (Completed / closed short / Cancelled), NotStarted when no task was started (all Open, no confirmation), else InProgress. An order
    /// without a readable task has not started.
    /// </summary>
    public static string OrderPickStatus(IReadOnlyCollection<(string Status, int ConfirmationCount)> tasks)
    {
        if (tasks.Count == 0) return OrderPickNotStarted;
        if (tasks.All(t => t.Status is TaskCompleted or TaskCancelled)) return OrderPickDone;
        return tasks.All(t => t.Status == TaskOpen && t.ConfirmationCount == 0) ? OrderPickNotStarted : OrderPickInProgress;
    }

    /// <summary>DL-4 (K-5): the order level of the wave's packing percentage — Packed, ReadyToShip and Shipped outbounds are packed.</summary>
    public static string OrderPackStatus(string? outboundStatus)
        => outboundStatus is OutboundPacked or OutboundReadyToShip or OutboundShipped ? OutboundPacked : OrderPending;

    /// <summary>DL-4 (K-5): Shipped, ReadyToShip, or Pending for every other outbound status.</summary>
    public static string OrderShipStatus(string? outboundStatus)
        => outboundStatus is OutboundShipped or OutboundReadyToShip ? outboundStatus : OrderPending;

    /// <summary>A whole percentage, halves away from zero (4 of 6 is 67); nothing of nothing is 0.</summary>
    public static int Percent(int part, int whole) => whole <= 0 ? 0 : (int)Math.Round(part * 100m / whole, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Progress (pack §8.8): picking = terminal tasks / the tasks the wave opened, the tasks of withdrawn orders left out; packing = Issued
    /// orders whose outbound is Packed, ReadyToShip or Shipped / Issued orders; shipping = Issued orders whose outbound is Shipped / Issued
    /// orders.
    /// </summary>
    public static WaveProgress Progress(IReadOnlyCollection<WaveOrderFact> orders, IReadOnlyCollection<WaveTaskFact> tasks)
    {
        var withdrawn = orders.Where(o => o.State == WaveOrderState.Withdrawn).Select(o => o.OutboundId).ToHashSet();
        var counted = tasks.Where(t => !withdrawn.Contains(t.OutboundId)).ToList();
        var issued = orders.Where(o => o.State == WaveOrderState.Issued).ToList();
        var packed = issued.Count(o => o.OutboundStatus is OutboundPacked or OutboundReadyToShip or OutboundShipped);
        var shipped = issued.Count(o => o.OutboundStatus == OutboundShipped);
        var done = counted.Count(t => t.Terminal);
        return new WaveProgress(Percent(done, counted.Count), Percent(packed, issued.Count), Percent(shipped, issued.Count),
            issued.Count(o => o.OutboundStatus == OutboundReadyToShip), done, counted.Count);
    }

    /// <summary>
    /// At risk (pack §8.11): an open wave (Released / Picking) whose cutoff is closer than the warehouse's minutes AND whose picking is below
    /// the warehouse's percentage — or whose cutoff has passed. Never stored.
    /// </summary>
    public static bool AtRisk(WaveStatus status, DateTimeOffset cutoffAtUtc, DateTimeOffset now, int pickPercent, int riskMinutesBeforeCutoff, int riskProgressPercent)
    {
        if (status is not (WaveStatus.Released or WaveStatus.Picking)) return false;
        if (now > cutoffAtUtc) return true;
        return cutoffAtUtc - now < TimeSpan.FromMinutes(riskMinutesBeforeCutoff) && pickPercent < riskProgressPercent;
    }

    public static string Key(WaveExceptionKind kind, Guid waveId, Guid? outboundId = null, Guid? taskId = null, int? seq = null)
    {
        var key = $"{kind}:{waveId:D}";
        if (outboundId is { } o) key += $":{o:D}";
        if (taskId is { } t) key += $":{t:D}";
        if (seq is { } s) key += ":" + s.ToString(CultureInfo.InvariantCulture);
        return key;
    }

    /// <summary>A task nobody touched: Open and without any confirmation (the <c>TaskWaitingLong</c> subject, pack §8.10).</summary>
    public static bool Waiting(WaveTaskFact task) => task.Status == TaskOpen && task.Confirmations.Count == 0;

    /// <summary>
    /// One reconcile round of an OPEN wave (Released / Picking; any other status plans nothing — detection stops on a terminal wave).
    /// <paramref name="knownSubjectKeys"/> are the detection keys the queue already holds for the wave in ANY status (an Ignored or Resolved
    /// exception is never opened again); <paramref name="openWaitingKeys"/> are its Open <c>TaskWaitingLong</c> keys.
    /// </summary>
    public static WaveReconcilePlan Plan(Guid waveId, WaveStatus status, DateTimeOffset cutoffAtUtc, DateTimeOffset now, int pendingTaskMinutes,
        IReadOnlyCollection<WaveOrderFact> orders, IReadOnlyCollection<WaveTaskFact> tasks, IReadOnlySet<string> knownSubjectKeys,
        IReadOnlySet<string> openWaitingKeys)
    {
        if (status is not (WaveStatus.Released or WaveStatus.Picking)) return new WaveReconcilePlan(null, null, [], [], []);

        var raise = new List<WaveExceptionFinding>();
        void Raise(WaveExceptionKind kind, string key, WaveOrderFact? order, WaveTaskFact? task)
        {
            if (knownSubjectKeys.Contains(key) || raise.Any(r => r.SubjectKey == key)) return;
            raise.Add(new WaveExceptionFinding(kind, key, order?.OutboundId, order?.OutboundNumber, task?.TaskId, task?.Number, task?.LineSeq));
        }

        // an Issued order whose outbound MOD-0178 cancelled leaves the wave as OrderCancelled (its tasks were closed by MOD-0178)
        var cancelled = orders.Where(o => o.State == WaveOrderState.Issued && o.OutboundStatus == OutboundCancelled).ToList();
        foreach (var order in cancelled) Raise(WaveExceptionKind.OrderCancelledInWave, Key(WaveExceptionKind.OrderCancelledInWave, waveId, order.OutboundId), order, null);

        var cancelledIds = cancelled.Select(o => o.OutboundId).ToHashSet();
        var detached = orders.Where(o => o.State == WaveOrderState.Issued && o.Detached && !cancelledIds.Contains(o.OutboundId)).Select(o => o.OutboundId).ToList();
        cancelledIds.UnionWith(detached);       // neither group is an Issued order of the wave any more
        var issued = orders.Where(o => o.State == WaveOrderState.Issued && !cancelledIds.Contains(o.OutboundId)).ToDictionary(o => o.OutboundId);
        var issuedTasks = tasks.Where(t => issued.ContainsKey(t.OutboundId)).ToList();
        var stillWaiting = new HashSet<string>(StringComparer.Ordinal);
        foreach (var task in issuedTasks)
        {
            var order = issued[task.OutboundId];
            if (task.ClosedShort || (task.Status == TaskCompleted && task.ConfirmedQuantity < task.PlannedQuantity))
                Raise(WaveExceptionKind.ShortPick, Key(WaveExceptionKind.ShortPick, waveId, order.OutboundId, task.TaskId), order, task);
            foreach (var refused in task.Confirmations.Where(c => c.Status == ConfirmationRefused))
            {
                if (refused.ErrorCode == RefusalInsufficientStock)
                    Raise(WaveExceptionKind.StockMissing, Key(WaveExceptionKind.StockMissing, waveId, order.OutboundId, task.TaskId, refused.Seq), order, task);
                else if (refused.ErrorCode == RefusalLotUnderRecall)
                    Raise(WaveExceptionKind.LotUnderRecall, Key(WaveExceptionKind.LotUnderRecall, waveId, order.OutboundId, task.TaskId, refused.Seq), order, task);
            }

            if (!Waiting(task)) continue;
            var key = Key(WaveExceptionKind.TaskWaitingLong, waveId, order.OutboundId, task.TaskId);
            stillWaiting.Add(key);
            if (order.IssuedAtUtc is { } since && now - since >= TimeSpan.FromMinutes(pendingTaskMinutes)) Raise(WaveExceptionKind.TaskWaitingLong, key, order, task);
        }

        // a waiting-long exception closes by itself once its task started, ended or left the wave
        var clear = openWaitingKeys.Where(k => !stillWaiting.Contains(k)).Order(StringComparer.Ordinal).ToList();

        // the status (pack §8.3): every task of the remaining Issued orders terminal → Completed, or PartiallyCompleted when a membership
        // was withdrawn, excluded by the release or cancelled upstream (Y-2); a short pick does not prevent Completed (Q-10)
        WaveStatus? next = null;
        DateTimeOffset? completedAt = null;
        if (issuedTasks.All(t => t.Terminal))
        {
            var partial = cancelled.Count > 0 || detached.Count > 0
                          || orders.Any(o => o.State is WaveOrderState.Withdrawn or WaveOrderState.Excluded or WaveOrderState.OrderCancelled);
            next = partial ? WaveStatus.PartiallyCompleted : WaveStatus.Completed;
            var ends = tasks.Where(t => t.TerminalAtUtc is not null).Select(t => t.TerminalAtUtc!.Value).ToList();
            completedAt = ends.Count > 0 ? ends.Max() : now;
        }
        else if (status == WaveStatus.Released && issuedTasks.Any(t => t.Status is TaskInProgress or TaskCompleted || t.Confirmations.Count > 0))
        {
            next = WaveStatus.Picking;
        }

        // the cutoff passed and the wave is not finished by this round: one CutoffMissed, never an automatic close (D-9)
        if (now > cutoffAtUtc && next is not (WaveStatus.Completed or WaveStatus.PartiallyCompleted))
            Raise(WaveExceptionKind.CutoffMissed, Key(WaveExceptionKind.CutoffMissed, waveId), null, null);

        return new WaveReconcilePlan(next, completedAt, cancelled.Select(o => o.OutboundId).ToList(), raise, clear) { DetachedOutboundIds = detached };
    }

    /// <summary>The actions an Open exception of a kind accepts (pack §8.10 table).</summary>
    public static bool Allows(WaveExceptionKind kind, WaveExceptionAction action) => action switch
    {
        WaveExceptionAction.Ignore => true,
        WaveExceptionAction.RemoveOrder => kind is WaveExceptionKind.StockMissing or WaveExceptionKind.LotUnderRecall or WaveExceptionKind.TaskWaitingLong,
        WaveExceptionAction.MoveToNextWave => kind is WaveExceptionKind.StockMissing or WaveExceptionKind.LotUnderRecall or WaveExceptionKind.TaskWaitingLong
            or WaveExceptionKind.OrderNotIssuable,
        _ => false
    };
}
