using System.Collections.Concurrent;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.ContentComposition.Claims;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>
/// WP-MOD-0168-FU01-FIX-a — a submission that loses its write leaves no approval round behind (AC-1…AC-5, AC-9), and the rep's
/// repeated withdrawal of an order the outcome event already took back is answered 200 with its central record (AC-6…AC-8).
/// The workflow fake answers a repeated start key like MOD-0023 (StartWorkflowInstanceHandler): the same round, open or not;
/// other candidates under the same key are refused.
/// </summary>
public sealed class PreOrderFu01FixATests : PreOrderTestBase
{
    private const string LostReason = "COMMERCIAL_PRE_ORDER_SUBMISSION_LOST";
    private const string WithdrawnReason = "COMMERCIAL_PRE_ORDER_WITHDRAWN";
    private const string OrphanWarning = "pre_order.submit.orphan_round";

    private readonly KeyedPlatform _platform;
    private readonly CapturedLog _log;

    public PreOrderFu01FixATests() : this(new KeyedPlatform(), new CapturedLog()) { }

    private PreOrderFu01FixATests(KeyedPlatform platform, CapturedLog log)
        : base(s => s.AddSingleton<IClaimWorkflowClient>(platform).AddSingleton<ILoggerProvider>(log))
    {
        (_platform, _log) = (platform, log);
        _platform.Fake = W.Workflow;
    }

    // ── AC-1: the write is lost to another change of the order ───────────────────────────────────────────────────

    [Fact]
    public async Task L1_a_submission_that_loses_to_an_edit_is_409_and_its_round_is_cancelled_once()
    {
        var draft = await SignedDraft();
        W.Orders.BeforeNextReplace = () => Edit(draft.Id);

        Assert.Equal((409, PreOrderErrors.Stale), Refusal(await Submit(draft.Id)));

        var round = Assert.Single(W.Workflow.Tasks);
        Assert.Equal((round.TaskId, PreOrderWorld.Rep.ToString("D"), LostReason, $"commercial.pre-order:{draft.Id:D}:{round.WorkflowInstanceId:D}:lost"),
            Assert.Single(W.Workflow.Cancels));
        Assert.False(round.IsOpen);
        Assert.Empty(W.Links.Store);
        var stored = W.Stored(draft.Id);
        Assert.Equal((PreOrderStatuses.Draft, 0, (Guid?)null), (stored.Status, stored.SubmissionNo, stored.Approval?.WorkflowInstanceId));
        Assert.DoesNotContain(W.Notifier.Events, e => e.Event == "approval-requested");
        Assert.Empty(Orphans());
    }

    // ── AC-2: the same version sent twice shares one round ───────────────────────────────────────────────────────

    [Fact]
    public async Task P1_two_submissions_of_one_version_have_one_winner_and_the_shared_round_stays_open()
    {
        var draft = await SignedDraft();
        Response<PreOrderDto>? peer = null;
        W.Orders.BeforeNextReplace = () => peer = Submit(draft.Id).GetAwaiter().GetResult();

        var loser = await Submit(draft.Id);

        var winner = Ok(peer!);
        Assert.Equal((409, PreOrderErrors.Stale), Refusal(loser));
        AssertOneOpenRound(draft.Id, winner.Approval!.WorkflowInstanceId!.Value);
        Assert.Equal(2, W.Workflow.Starts.Count + _platform.Replays);
        Assert.Single(W.Links.Store);
    }

    // ── AC-3: after a lost write the order is sent again ─────────────────────────────────────────────────────────

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task L2_the_next_submission_opens_a_new_round_even_with_another_approver(bool approverChanged)
    {
        var draft = await SignedDraft();
        W.Orders.BeforeNextReplace = () => Edit(draft.Id);
        Assert.Equal(409, (await Submit(draft.Id)).StatusCode);
        var lost = Assert.Single(W.Workflow.Tasks).WorkflowInstanceId;
        if (approverChanged)
        {
            W.Managers.Set(PreOrderWorld.Rep, PreOrderWorld.Manager2);
        }

        var version = W.Stored(draft.Id).Version;
        var sent = Ok(await Submit(draft.Id));

        Assert.Equal((PreOrderStatuses.PendingApproval, 1), (sent.Status, sent.SubmissionNo));
        var round = W.Stored(draft.Id).Approval!.WorkflowInstanceId!.Value;
        Assert.NotEqual(lost, round);
        Assert.Equal(round, Assert.Single(W.Workflow.Tasks, t => t.IsOpen).WorkflowInstanceId);
        Assert.Equal(new[] { version - 1, version }.Select(v => $"commercial.pre-order:{draft.Id:D}:1:v{v}"), W.Workflow.Starts.Select(s => s.IdempotencyKey));
    }

    // ── AC-4: the cancellation is best effort ────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("forbidden", 1)]
    [InlineData("not-found", 1)]
    [InlineData("rejected", 1)]
    [InlineData("unavailable", 1)]
    [InlineData("cancel-throws", 1)]
    [InlineData("cancel-times-out", 1)]
    [InlineData("tasks-unreadable", 0)]
    [InlineData("tasks-throw", 0)]
    [InlineData("task-not-listed", 0)]
    public async Task B1_a_round_that_cannot_be_cancelled_is_still_409_and_is_logged(string how, int cancels)
    {
        var draft = await SignedDraft();
        W.Orders.BeforeNextReplace = () =>
        {
            Edit(draft.Id);
            Break(how);
        };

        Assert.Equal((409, PreOrderErrors.Stale), Refusal(await Submit(draft.Id)));

        Assert.Equal(cancels, _platform.CancelCalls);
        AssertOrphanLogged(draft.Id);
        Assert.Empty(W.Links.Store);
        Assert.Equal((PreOrderStatuses.Draft, (Guid?)null), (W.Stored(draft.Id).Status, W.Stored(draft.Id).Approval?.WorkflowInstanceId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task B2_an_order_that_cannot_be_read_again_leaves_the_round_alone_and_is_logged(bool readFails)
    {
        var draft = await SignedDraft();
        W.Orders.BeforeNextReplace = () =>
        {
            Edit(draft.Id);
            if (readFails)
            {
                W.Orders.NextReadFails = new TimeoutException("the store did not answer");
            }
            else
            {
                W.Orders.Store.Single().IsDeleted = true;
            }
        };

        Assert.Equal((409, PreOrderErrors.Stale), Refusal(await Submit(draft.Id)));

        Assert.Equal((0, 0), (_platform.CancelCalls, _platform.Reads));
        Assert.True(Assert.Single(W.Workflow.Tasks).IsOpen);
        AssertOrphanLogged(draft.Id);
        Assert.Empty(W.Links.Store);
    }

    // ── AC-5: the outcome of the lost round ──────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task O1_the_cancelled_outcome_of_the_lost_round_changes_nothing(bool sentAgain)
    {
        var draft = await SignedDraft();
        W.Orders.BeforeNextReplace = () => Edit(draft.Id);
        Assert.Equal(409, (await Submit(draft.Id)).StatusCode);
        var lost = Assert.Single(W.Workflow.Tasks);
        if (sentAgain)
        {
            Ok(await Submit(draft.Id));
        }

        var (before, mails) = (W.Stored(draft.Id), W.Notifier.Events.Count);

        Assert.Equal(ClaimReviewApplyResult.NotFound, await Outcome(draft.Id, lost));

        var after = W.Stored(draft.Id);
        Assert.Equal((before.Status, before.Version, before.Events.Count, before.Signature?.BinaryRef),
            (after.Status, after.Version, after.Events.Count, after.Signature?.BinaryRef));
        Assert.Equal(sentAgain ? PreOrderStatuses.PendingApproval : PreOrderStatuses.Draft, after.Status);
        Assert.DoesNotContain(after.Events, e => e.Type == "withdrawn");
        Assert.Equal(mails, W.Notifier.Events.Count);
    }

    // ── AC-6: the Platform cancelled, the CRM write failed, the outcome took the order back, the rep repeats ─────

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task R1_the_repeated_withdrawal_is_200_with_its_one_central_record(bool signed, bool reconciledByRead)
    {
        var pending = await Pending();
        if (!signed)
        {
            W.Orders.Store.Single().Signature = null;
        }

        await TakenBackByTheOutcome(pending, reconciledByRead);
        Assert.DoesNotContain(nameof(WithdrawPreOrderCommand), W.Audit.RequestTypes);
        var (before, calls, mails) = (W.Stored(pending.Id), PlatformCalls(), W.Notifier.Events.Count);

        var again = Ok(await Withdraw(pending.Id, pending.Version));                  // the version the rep still holds

        Assert.Equal((pending.Id, PreOrderStatuses.Draft, before.Version), (again.Id, again.Status, again.Version));
        var row = Assert.Single(W.Audit.Rows, r => r.RequestType == nameof(WithdrawPreOrderCommand));
        Assert.Equal(("LifecycleTransition", "PreOrder", (Guid?)pending.Id), (row.Operation, row.EntityType, row.EntityId));
        var after = W.Stored(pending.Id);
        Assert.Equal((before.Version, before.Events.Count), (after.Version, after.Events.Count));
        Assert.Equal("outcome", Assert.Single(after.Events, e => e.Type == "withdrawn").Payload["source"]);
        Assert.Equal(calls, PlatformCalls());
        Assert.Equal(mails, W.Notifier.Events.Count);
    }

    // ── AC-7: a withdrawal that has its record is not repeated ───────────────────────────────────────────────────

    [Fact]
    public async Task R2_an_order_withdrawn_by_the_command_is_409_on_repeat_and_keeps_one_record()
    {
        var pending = await Pending();
        Ok(await Withdraw(pending.Id));

        Assert.Equal((409, PreOrderErrors.InvalidTransition), Refusal(await Withdraw(pending.Id)));

        Assert.Equal("command", Assert.Single(W.Stored(pending.Id).Events, e => e.Type == "withdrawn").Payload["source"]);
        Assert.Single(W.Audit.RequestTypes, t => t == nameof(WithdrawPreOrderCommand));
    }

    [Fact]
    public async Task R3_a_withdrawal_written_before_the_source_existed_is_409_on_repeat()
    {
        var pending = await Pending();
        await TakenBackByTheOutcome(pending);
        W.Orders.Store.Single().Events.Single(e => e.Type == "withdrawn").Payload.Remove("source");

        Assert.Equal((409, PreOrderErrors.InvalidTransition), Refusal(await Withdraw(pending.Id)));
        Assert.DoesNotContain(nameof(WithdrawPreOrderCommand), W.Audit.RequestTypes);
    }

    // ── AC-8: the repeat is the owner's, of the current submission ───────────────────────────────────────────────

    [Theory]
    [InlineData("manager", 403, PreOrderErrors.NotOwner)]
    [InlineData("read-all", 403, PreOrderErrors.NotOwner)]
    [InlineData("other-rep-who-sees-it", 403, PreOrderErrors.NotOwner)]
    [InlineData("other-rep", 404, PreOrderErrors.NotFound)]                        // today's answer: the order is not visible to them
    [InlineData("other-tenant", 404, PreOrderErrors.NotFound)]
    public async Task S1_nobody_else_gets_the_repeated_withdrawal(string who, int status, string code)
    {
        var pending = await Pending();
        await TakenBackByTheOutcome(pending);
        if (who == "other-tenant")
        {
            W.Orders.Store.Single().TenantId = PreOrderWorld.OtherTenant;
        }

        var command = new WithdrawPreOrderCommand(pending.Id, null);
        var answer = who switch
        {
            "manager" => await W.Send(command, PreOrderWorld.Manager),
            "read-all" => await W.Send(command, PreOrderWorld.Ops),
            "other-rep-who-sees-it" => await W.Send(command, PreOrderWorld.OtherRep, [.. PreOrderWorld.RepKeys, PreOrderPermissions.ReadAll]),
            "other-rep" => await W.Send(command, PreOrderWorld.OtherRep),
            _ => await W.Send(command, PreOrderWorld.Rep)
        };

        Assert.Equal((status, code), Refusal(answer));
        Assert.DoesNotContain(nameof(WithdrawPreOrderCommand), W.Audit.RequestTypes);
    }

    [Fact]
    public async Task S2_the_withdrawal_of_an_earlier_submission_does_not_count()
    {
        var first = await Pending();
        await TakenBackByTheOutcome(first);
        await Sign(first.Id);
        Assert.Equal(2, Ok(await Submit(first.Id)).SubmissionNo);
        Assert.Equal(PreOrderStatuses.Draft, Ok(await Decide(first.Id, PreOrderDecisions.RequestChanges, "adet yanlış")).Status);

        Assert.Equal((409, PreOrderErrors.InvalidTransition), Refusal(await Withdraw(first.Id)));
        Assert.DoesNotContain(nameof(WithdrawPreOrderCommand), W.Audit.RequestTypes);
    }

    // ── AC-9: the approver found late, by two reads at once ──────────────────────────────────────────────────────

    [Fact]
    public async Task P2_two_reads_that_find_the_late_approver_leave_one_open_round()
    {
        W.Managers.Down = true;
        var pending = await Pending();
        Assert.Null(pending.Approval?.WorkflowInstanceId);
        W.Managers.Down = false;
        W.Orders.BeforeNextReplace = () => Ok(W.Send(new GetPreOrderByIdQuery(pending.Id)).GetAwaiter().GetResult());

        var read = Ok(await W.Send(new GetPreOrderByIdQuery(pending.Id), PreOrderWorld.Rep));

        Assert.Equal(2, W.Workflow.Starts.Count + _platform.Replays);
        AssertOneOpenRound(pending.Id, read.Approval!.WorkflowInstanceId!.Value);
        Assert.Single(W.Links.Store);
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────────

    private async Task<PreOrderDto> SignedDraft()
    {
        var draft = await Draft();
        return await Sign(draft.Id);
    }

    /// <summary>The rep's other device saves the draft (the same lines: the signature stays).</summary>
    private void Edit(Guid id) => Ok(W.Send(new UpdatePreOrderCommand(id, Input())).GetAwaiter().GetResult());

    private Task<Response<PreOrderDto>> Withdraw(Guid id, int? version = null)
        => W.Send(new WithdrawPreOrderCommand(id, new PreOrderVersionInput(version)), PreOrderWorld.Rep);

    private static (int, string) Refusal<T>(Response<T> r) => (r.StatusCode, Code(r));

    private void Break(string how)
    {
        switch (how)
        {
            case "forbidden": W.Workflow.CancelOutcome = ClaimWorkflowCallOutcome.Forbidden; break;
            case "not-found": W.Workflow.CancelOutcome = ClaimWorkflowCallOutcome.NotFound; break;
            case "rejected": W.Workflow.CancelOutcome = ClaimWorkflowCallOutcome.Rejected; break;
            case "unavailable": W.Workflow.CancelOutcome = ClaimWorkflowCallOutcome.Unavailable; break;
            case "cancel-throws": _platform.CancelFails = new HttpRequestException("platform down"); break;
            case "cancel-times-out": _platform.CancelFails = new TaskCanceledException("the call timed out"); break;
            case "tasks-unreadable": W.Workflow.Unreachable = true; break;
            case "tasks-throw": _platform.ReadFails = new HttpRequestException("platform down"); break;
            case "task-not-listed": W.Workflow.Tasks.Clear(); break;
            default: throw new ArgumentOutOfRangeException(nameof(how), how, null);
        }
    }

    private List<string> Orphans() => _log.Warnings.Where(m => m.Contains(OrphanWarning, StringComparison.Ordinal)).ToList();

    private void AssertOrphanLogged(Guid orderId)
    {
        var warning = Assert.Single(Orphans());
        Assert.Contains(orderId.ToString("D"), warning);
        Assert.Contains(W.Workflow.LastInstanceId.ToString("D"), warning);
    }

    private void AssertOneOpenRound(Guid orderId, Guid instanceId)
    {
        var round = Assert.Single(W.Workflow.Tasks);
        Assert.Equal((true, instanceId), (round.IsOpen, round.WorkflowInstanceId));
        Assert.Equal((PreOrderStatuses.PendingApproval, (Guid?)instanceId), (W.Stored(orderId).Status, W.Stored(orderId).Approval!.WorkflowInstanceId));
        Assert.Equal(0, _platform.CancelCalls);
        Assert.Empty(Orphans());
    }

    /// <summary>MOD-0023's "cancelled" outcome of the round, with the actor and the reason its task was cancelled with.</summary>
    private Task<ClaimReviewApplyResult> Outcome(Guid orderId, ClaimWorkflowTaskState task)
        => W.Get<PreOrderApprovalService>().ApplyOutcomeAsync(PreOrderWorld.Tenant, orderId, task.WorkflowInstanceId, ClaimReviewOutcomes.Cancelled,
            task.ActionedBy, task.ActionReasonCode, W.Clock.Now, default);

    /// <summary>The rep withdraws, the Platform cancels, the CRM write fails; the outcome (event or read) makes the order a draft.</summary>
    private async Task TakenBackByTheOutcome(PreOrderDto pending, bool byRead = false)
    {
        W.Orders.BeforeNextReplace = () => throw new TimeoutException("the CRM write failed");
        await Assert.ThrowsAsync<TimeoutException>(() => Withdraw(pending.Id));
        Assert.Equal(PreOrderStatuses.PendingApproval, W.Stored(pending.Id).Status);
        var task = W.Workflow.Tasks.Single(t => t.WorkflowInstanceId == pending.Approval!.WorkflowInstanceId);
        Assert.Equal(("Cancelled", WithdrawnReason), (task.Status, task.ActionReasonCode));
        if (byRead)
        {
            W.Clock.Now = W.Clock.Now.AddMinutes(10);
            Ok(await W.Send(new GetPreOrderByIdQuery(pending.Id), PreOrderWorld.Rep));
        }
        else
        {
            Assert.Equal(ClaimReviewApplyResult.Applied, await Outcome(pending.Id, task));
        }

        Assert.Equal(PreOrderStatuses.Draft, W.Stored(pending.Id).Status);
    }

    private (int, int, int, int) PlatformCalls()
        => (W.Workflow.Starts.Count, _platform.Reads, _platform.CancelCalls, W.Workflow.ByObjectsCalls.Count);

    /// <summary>The shared workflow fake with MOD-0023's two rules this fix depends on: one start key = one round for ever (other
    /// candidates under it are refused), and a cancelled task carries its actor and reason while its round is completed.</summary>
    private sealed class KeyedPlatform : IClaimWorkflowClient
    {
        private readonly Dictionary<string, (Guid Instance, string Candidates)> _rounds = new();

        public FakeClaimWorkflowClient Fake { get; set; } = null!;
        public Exception? CancelFails { get; set; }
        public Exception? ReadFails { get; set; }
        public int Replays { get; private set; }
        public int Reads { get; private set; }
        public int CancelCalls { get; private set; }

        public async Task<ClaimWorkflowStartResult> StartAsync(ClaimWorkflowStartRequest request, CancellationToken ct)
        {
            var candidates = string.Join(',', (request.CandidatePrincipalIds ?? []).OrderBy(c => c, StringComparer.Ordinal));
            if (_rounds.TryGetValue(request.IdempotencyKey, out var known))
            {
                Replays++;
                return known.Candidates == candidates
                    ? new ClaimWorkflowStartResult(ClaimWorkflowCallOutcome.Ok, known.Instance, null)
                    : new ClaimWorkflowStartResult(ClaimWorkflowCallOutcome.Rejected, null, "The idempotency key is already bound to different workflow start facts.");
            }

            var started = await Fake.StartAsync(request, ct);
            if (started.WorkflowInstanceId is { } instance)
            {
                _rounds[request.IdempotencyKey] = (instance, candidates);
            }

            return started;
        }

        public Task<IReadOnlyDictionary<string, IReadOnlyList<ClaimWorkflowInstanceState>>?> GetInstancesByObjectsAsync(string objectType,
            IReadOnlyList<string> objectIds, CancellationToken ct) => Fake.GetInstancesByObjectsAsync(objectType, objectIds, ct);

        public Task<IReadOnlyList<ClaimWorkflowTaskState>?> GetTasksAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct)
        {
            Reads++;
            return ReadFails is { } failure ? throw failure : Fake.GetTasksAsync(ids, ct);
        }

        public async Task<ClaimWorkflowCallOutcome> CancelTaskAsync(Guid taskId, string actorId, string reasonCode, string idempotencyKey, CancellationToken ct)
        {
            CancelCalls++;
            if (CancelFails is { } failure)
            {
                throw failure;
            }

            var outcome = await Fake.CancelTaskAsync(taskId, actorId, reasonCode, idempotencyKey, ct);
            if (outcome == ClaimWorkflowCallOutcome.Ok)
            {
                var i = Fake.Tasks.FindIndex(t => t.TaskId == taskId);
                Fake.Tasks[i] = Fake.Tasks[i] with { Status = "Cancelled", ActionedBy = actorId, ActionReasonCode = reasonCode, CompletedAt = DateTimeOffset.UtcNow };
                Fake.Complete(Fake.Tasks[i].WorkflowInstanceId, ClaimReviewOutcomes.Cancelled);
            }

            return outcome;
        }
    }

    private sealed class CapturedLog : ILoggerProvider, ILogger
    {
        public ConcurrentQueue<string> Warnings { get; } = new();

        public ILogger CreateLogger(string categoryName) => this;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Dispose() { }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning)
            {
                Warnings.Enqueue(formatter(state, exception));
            }
        }
    }
}
