using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using Xunit;
using static Diten.InventoryService.Domain.WavePlanning.Rules.WaveReconcileRules;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-3 — the pure rules of the progress, the risk and the reconcile round (pack §8.3, §8.8, §8.10, §8.11) with the numbers of the
/// pack's acceptance criteria. The same rules are measured again on the real host with real MOD-0178 tasks (WaveReconcileTests).
/// </summary>
public sealed class WaveReconcileRulesTests
{
    private static readonly Guid Wave = Guid.NewGuid();
    private static readonly DateTimeOffset T0 = new(2026, 11, 14, 8, 0, 0, TimeSpan.Zero);
    private static readonly IReadOnlySet<string> None = new HashSet<string>();

    private static WaveOrderFact Order(Guid id, WaveOrderState state = WaveOrderState.Issued, string status = "Allocated", int issuedMinutesAgo = 0)
        => new(id, "OB-" + id.ToString("N")[..4], state, status, T0.AddMinutes(-issuedMinutesAgo));

    private static WaveTaskFact Task(Guid outbound, string status = TaskOpen, decimal planned = 10, decimal confirmed = 0, bool closedShort = false,
        DateTimeOffset? end = null, params WaveTaskConfirmationFact[] confirmations)
        => new(Guid.NewGuid(), "TSK", outbound, status, planned, confirmed, confirmations, closedShort, end, 1);

    private static WaveReconcilePlan Plan(WaveStatus status, IReadOnlyCollection<WaveOrderFact> orders, IReadOnlyCollection<WaveTaskFact> tasks,
        DateTimeOffset? cutoff = null, int pendingMinutes = 30, IReadOnlySet<string>? known = null, IReadOnlySet<string>? waiting = null)
        => WaveReconcileRules.Plan(Wave, status, cutoff ?? T0.AddHours(8), T0, pendingMinutes, orders, tasks, known ?? None, waiting ?? None);

    /// <summary>AC-29: 3 orders, 6 tasks, 4 terminal; one outbound Packed and one Shipped → 67 / 67 / 33.</summary>
    [Fact]
    public void AC29_progress_counts_tasks_and_orders_not_quantities()
    {
        var (a, b, c) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var orders = new[] { Order(a, status: "Packed"), Order(b, status: "Shipped"), Order(c) };
        var tasks = new[]
        {
            Task(a, TaskCompleted, 500, 500), Task(a, TaskCompleted, 1, 1), Task(b, TaskCompleted), Task(b, TaskCancelled), Task(c), Task(c, TaskInProgress)
        };

        Assert.Equal(new WaveProgress(67, 67, 33, 0, 4, 6), Progress(orders, tasks));
        Assert.Equal(1, Progress([Order(a, status: "ReadyToShip")], []).ReadyToShipCount);
        Assert.Equal(WaveProgress.Empty, Progress([], []));
    }

    [Fact]
    public void AC29_the_tasks_of_a_withdrawn_order_are_not_counted()
    {
        var (a, b) = (Guid.NewGuid(), Guid.NewGuid());
        var progress = Progress([Order(a), Order(b, WaveOrderState.Withdrawn)], [Task(a, TaskCompleted), Task(a), Task(b, TaskCancelled), Task(b, TaskCancelled)]);

        Assert.Equal((50, 1, 2), (progress.PickPercent, progress.CompletedTaskCount, progress.TotalTaskCount));
    }

    /// <summary>AC-33: 60 min / 50 % risky; 60 / 80 not; 120 / 50 not; with the warehouse at 150 min, 120 / 50 is risky.</summary>
    [Theory]
    [InlineData(60, 50, 90, 70, true)]
    [InlineData(60, 80, 90, 70, false)]
    [InlineData(120, 50, 90, 70, false)]
    [InlineData(120, 50, 150, 70, true)]
    [InlineData(60, 70, 90, 70, false)]       // AT the percentage is not below it
    [InlineData(90, 50, 90, 70, false)]       // AT the minutes is not closer than them
    [InlineData(-1, 100, 90, 70, true)]       // the cutoff passed: at risk whatever the progress
    public void AC33_risk_is_the_two_warehouse_thresholds_together(int minutesToCutoff, int pickPercent, int riskMinutes, int riskPercent, bool expected)
    {
        Assert.Equal(expected, AtRisk(WaveStatus.Picking, T0.AddMinutes(minutesToCutoff), T0, pickPercent, riskMinutes, riskPercent));
        Assert.Equal(expected, AtRisk(WaveStatus.Released, T0.AddMinutes(minutesToCutoff), T0, pickPercent, riskMinutes, riskPercent));
    }

    [Theory]
    [InlineData(WaveStatus.Draft)]
    [InlineData(WaveStatus.Releasing)]
    [InlineData(WaveStatus.Completed)]
    [InlineData(WaveStatus.PartiallyCompleted)]
    [InlineData(WaveStatus.Cancelled)]
    public void AC33_only_an_open_wave_is_at_risk_and_only_an_open_wave_is_reconciled(WaveStatus status)
    {
        var order = Guid.NewGuid();
        Assert.False(AtRisk(status, T0.AddMinutes(-5), T0, 0, 90, 70));
        Assert.True(Plan(status, [Order(order, issuedMinutesAgo: 600)], [Task(order)], cutoff: T0.AddMinutes(-5)).Empty);
    }

    [Fact]
    public void AC30_the_first_confirmation_makes_the_wave_Picking_and_untouched_tasks_write_nothing()
    {
        var order = Guid.NewGuid();
        Assert.True(Plan(WaveStatus.Released, [Order(order)], [Task(order), Task(order)]).Empty);

        var refusedOnly = Plan(WaveStatus.Released, [Order(order)], [Task(order, confirmations: new WaveTaskConfirmationFact(1, "Refused", "OTHER")), Task(order)]);
        Assert.Equal(WaveStatus.Picking, refusedOnly.NewStatus);
        Assert.Equal(WaveStatus.Picking, Plan(WaveStatus.Released, [Order(order)], [Task(order, TaskInProgress), Task(order)]).NewStatus);
        Assert.Equal(WaveStatus.Picking, Plan(WaveStatus.Released, [Order(order)], [Task(order, TaskCompleted, end: T0), Task(order)]).NewStatus);
        Assert.True(Plan(WaveStatus.Picking, [Order(order)], [Task(order, TaskInProgress), Task(order)]).Empty);     // already Picking: nothing to write
    }

    [Fact]
    public void AC30_all_tasks_terminal_is_Completed_at_the_last_terminal_event_not_at_the_round()
    {
        var order = Guid.NewGuid();
        var last = T0.AddMinutes(-17);
        var plan = Plan(WaveStatus.Picking, [Order(order)], [Task(order, TaskCompleted, 10, 10, end: T0.AddMinutes(-40)), Task(order, TaskCompleted, 10, 10, end: last)]);

        Assert.Equal((WaveStatus.Completed, last), (plan.NewStatus, plan.CompletedAt));
        Assert.Empty(plan.Raise);
    }

    /// <summary>Y-2: a membership Excluded by the release, Withdrawn or OrderCancelled makes the finished wave PartiallyCompleted.</summary>
    [Theory]
    [InlineData(WaveOrderState.Excluded)]
    [InlineData(WaveOrderState.Withdrawn)]
    [InlineData(WaveOrderState.OrderCancelled)]
    public void AC30_Y2_a_member_that_left_makes_the_finished_wave_PartiallyCompleted(WaveOrderState left)
    {
        var (a, b) = (Guid.NewGuid(), Guid.NewGuid());
        var plan = Plan(WaveStatus.Picking, [Order(a), Order(b, left)], [Task(a, TaskCompleted, 10, 10, end: T0)]);

        Assert.Equal(WaveStatus.PartiallyCompleted, plan.NewStatus);
    }

    /// <summary>F-7: a member Removed by an aborted release attempt does not count — the wave is Completed.</summary>
    [Fact]
    public void AC30_F7_a_Removed_member_of_an_aborted_attempt_does_not_make_the_wave_partial()
    {
        var (a, b) = (Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(WaveStatus.Completed, Plan(WaveStatus.Picking, [Order(a), Order(b, WaveOrderState.Removed)], [Task(a, TaskCompleted, 10, 10, end: T0)]).NewStatus);
    }

    [Fact]
    public void AC31_a_wave_whose_every_order_was_withdrawn_is_PartiallyCompleted()
    {
        var a = Guid.NewGuid();
        var plan = Plan(WaveStatus.Released, [Order(a, WaveOrderState.Withdrawn)], [Task(a, TaskCancelled, end: T0.AddMinutes(-3))]);

        Assert.Equal((WaveStatus.PartiallyCompleted, T0.AddMinutes(-3)), (plan.NewStatus, plan.CompletedAt));
    }

    /// <summary>AC-38 / Q-10: a short pick is terminal — the wave is Completed — and opens one ShortPick.</summary>
    [Fact]
    public void AC38_a_short_close_is_terminal_and_opens_a_ShortPick()
    {
        var order = Guid.NewGuid();
        var closedShort = Task(order, TaskCompleted, 10, 6, closedShort: true, end: T0);
        var plan = Plan(WaveStatus.Picking, [Order(order)], [closedShort]);

        Assert.Equal(WaveStatus.Completed, plan.NewStatus);
        var raised = Assert.Single(plan.Raise);
        Assert.Equal((WaveExceptionKind.ShortPick, Key(WaveExceptionKind.ShortPick, Wave, order, closedShort.TaskId), closedShort.TaskId),
            (raised.Kind, raised.SubjectKey, raised.TaskId));
        // completed below the plan without a ClosedShort row is a short pick too
        Assert.Equal(WaveExceptionKind.ShortPick, Assert.Single(Plan(WaveStatus.Picking, [Order(order)], [Task(order, TaskCompleted, 10, 9, end: T0)]).Raise).Kind);
        Assert.Empty(Plan(WaveStatus.Picking, [Order(order)], [Task(order, TaskCompleted, 10, 10, end: T0)]).Raise);
    }

    /// <summary>AC-32: past the cutoff the wave stays what it is and gets ONE CutoffMissed; a known key is never raised again.</summary>
    [Fact]
    public void AC32_a_missed_cutoff_opens_one_exception_and_never_closes_the_wave()
    {
        var order = Guid.NewGuid();
        var first = Plan(WaveStatus.Picking, [Order(order)], [Task(order, TaskInProgress)], cutoff: T0.AddMinutes(-1));

        Assert.Null(first.NewStatus);
        var raised = Assert.Single(first.Raise);
        Assert.Equal((WaveExceptionKind.CutoffMissed, $"CutoffMissed:{Wave:D}", (Guid?)null), (raised.Kind, raised.SubjectKey, raised.OutboundId));
        var second = Plan(WaveStatus.Picking, [Order(order)], [Task(order, TaskInProgress)], cutoff: T0.AddMinutes(-1), known: new HashSet<string> { raised.SubjectKey });
        Assert.True(second.Empty);
        // a wave this round finishes is not "unfinished after the cutoff"
        Assert.Empty(Plan(WaveStatus.Picking, [Order(order)], [Task(order, TaskCompleted, 10, 10, end: T0)], cutoff: T0.AddMinutes(-1)).Raise);
        Assert.True(Plan(WaveStatus.Picking, [Order(order)], [Task(order, TaskInProgress)], cutoff: T0).Empty);          // AT the cutoff is not past it
    }

    /// <summary>AC-34: Open and unconfirmed for 31 min (limit 30) → TaskWaitingLong; with the warehouse at 45 min, none; it clears by itself.</summary>
    [Fact]
    public void AC34_a_task_waiting_longer_than_the_warehouse_limit_opens_and_clears_by_itself()
    {
        var order = Guid.NewGuid();
        var task = Task(order);
        var key = Key(WaveExceptionKind.TaskWaitingLong, Wave, order, task.TaskId);

        var raised = Assert.Single(Plan(WaveStatus.Released, [Order(order, issuedMinutesAgo: 31)], [task]).Raise);
        Assert.Equal((WaveExceptionKind.TaskWaitingLong, key), (raised.Kind, raised.SubjectKey));
        Assert.Single(Plan(WaveStatus.Released, [Order(order, issuedMinutesAgo: 30)], [task]).Raise);                    // AT the limit
        Assert.True(Plan(WaveStatus.Released, [Order(order, issuedMinutesAgo: 29)], [task]).Empty);
        Assert.True(Plan(WaveStatus.Released, [Order(order, issuedMinutesAgo: 31)], [task], pendingMinutes: 45).Empty);

        var known = new HashSet<string> { key };
        Assert.True(Plan(WaveStatus.Released, [Order(order, issuedMinutesAgo: 60)], [task], known: known, waiting: known).Empty);   // still waiting: stays Open
        var started = Plan(WaveStatus.Released, [Order(order, issuedMinutesAgo: 60)], [task with { Status = TaskInProgress }], known: known, waiting: known);
        Assert.Equal([key], started.ClearSubjectKeys);
        Assert.Empty(started.Raise);
        var withdrawn = Plan(WaveStatus.Released, [Order(order, WaveOrderState.Withdrawn), Order(Guid.NewGuid())], [task with { Status = TaskCancelled }], known: known,
            waiting: known);
        Assert.Equal([key], withdrawn.ClearSubjectKeys);
    }

    /// <summary>AC-35 / D-10: a LOT_UNDER_RECALL refusal opens LotUnderRecall and changes NOTHING else — no withdrawal is planned.</summary>
    [Fact]
    public void AC35_a_recall_refusal_opens_LotUnderRecall_and_plans_no_other_write()
    {
        var order = Guid.NewGuid();
        var task = Task(order, confirmations: new WaveTaskConfirmationFact(2, "Refused", RefusalLotUnderRecall));
        var plan = Plan(WaveStatus.Picking, [Order(order)], [task]);

        var raised = Assert.Single(plan.Raise);
        Assert.Equal((WaveExceptionKind.LotUnderRecall, Key(WaveExceptionKind.LotUnderRecall, Wave, order, task.TaskId, 2)), (raised.Kind, raised.SubjectKey));
        Assert.Equal((null, 0, 0), ((WaveStatus?)plan.NewStatus, plan.CancelledOutboundIds.Count, plan.ClearSubjectKeys.Count));

        var stock = Task(order, confirmations: [new WaveTaskConfirmationFact(1, "Refused", RefusalInsufficientStock), new WaveTaskConfirmationFact(2, "Posted", null)]);
        Assert.Equal(WaveExceptionKind.StockMissing, Assert.Single(Plan(WaveStatus.Picking, [Order(order)], [stock]).Raise).Kind);
        Assert.Empty(Plan(WaveStatus.Picking, [Order(order)], [Task(order, confirmations: new WaveTaskConfirmationFact(1, "Refused", "LOCATION_BLOCKED"))]).Raise);
    }

    /// <summary>AC-37: an Issued order whose outbound MOD-0178 cancelled → OrderCancelled + OrderCancelledInWave; the wave ends partial.</summary>
    [Fact]
    public void AC37_an_outbound_cancelled_upstream_leaves_the_wave_and_opens_OrderCancelledInWave()
    {
        var (a, b) = (Guid.NewGuid(), Guid.NewGuid());
        var plan = Plan(WaveStatus.Picking, [Order(a), Order(b, status: OutboundCancelled)],
            [Task(a, TaskCompleted, 10, 10, end: T0.AddMinutes(-9)), Task(b, TaskCancelled, end: T0.AddMinutes(-2))]);

        Assert.Equal([b], plan.CancelledOutboundIds);
        Assert.Equal((WaveExceptionKind.OrderCancelledInWave, $"OrderCancelledInWave:{Wave:D}:{b:D}"), (plan.Raise.Single().Kind, plan.Raise.Single().SubjectKey));
        Assert.Equal((WaveStatus.PartiallyCompleted, T0.AddMinutes(-2)), (plan.NewStatus, plan.CompletedAt));

        var stillPicking = Plan(WaveStatus.Picking, [Order(a), Order(b, status: OutboundCancelled)], [Task(a, TaskInProgress), Task(b, TaskCancelled, end: T0)]);
        Assert.Equal([b], stillPicking.CancelledOutboundIds);
        Assert.Null(stillPicking.NewStatus);
    }

    [Fact]
    public void The_action_table_of_the_pack()
    {
        foreach (var kind in Enum.GetValues<WaveExceptionKind>()) Assert.True(Allows(kind, WaveExceptionAction.Ignore));
        Assert.Equal([WaveExceptionKind.StockMissing, WaveExceptionKind.LotUnderRecall, WaveExceptionKind.TaskWaitingLong],
            Enum.GetValues<WaveExceptionKind>().Where(k => Allows(k, WaveExceptionAction.RemoveOrder)));
        Assert.Equal([WaveExceptionKind.StockMissing, WaveExceptionKind.LotUnderRecall, WaveExceptionKind.TaskWaitingLong, WaveExceptionKind.OrderNotIssuable],
            Enum.GetValues<WaveExceptionKind>().Where(k => Allows(k, WaveExceptionAction.MoveToNextWave)));
        Assert.All(Enum.GetValues<WaveExceptionKind>(), k => Assert.False(Allows(k, WaveExceptionAction.SystemCleared)));
    }

    [Theory]
    [InlineData(4, 6, 67)]
    [InlineData(2, 3, 67)]
    [InlineData(1, 3, 33)]
    [InlineData(1, 8, 13)]
    [InlineData(0, 0, 0)]
    [InlineData(3, 3, 100)]
    public void A_percentage_is_whole_and_rounds_halves_up(int part, int whole, int expected) => Assert.Equal(expected, Percent(part, whole));
}
