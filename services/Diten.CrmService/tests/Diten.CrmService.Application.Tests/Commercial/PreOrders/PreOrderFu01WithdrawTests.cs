using System.Reflection;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.ContentComposition.Claims;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU01 DL-4 (K-FC-11, K-PO-3, K-PO-6) — the rep takes the waiting order back: AC-24…AC-32, AC-34…AC-37, AC-44.</summary>
public sealed class PreOrderFu01WithdrawTests : PreOrderTestBase
{
    private const string Reason = "COMMERCIAL_PRE_ORDER_WITHDRAWN";
    private readonly PlatformTasks _platform;

    public PreOrderFu01WithdrawTests() : this(new PlatformTasks()) { }

    private PreOrderFu01WithdrawTests(PlatformTasks platform) : base(s => s.AddSingleton<IClaimWorkflowClient>(platform))
    {
        _platform = platform;
        _platform.Fake = W.Workflow;
    }

    // ── AC-24 ────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task W1_the_rep_withdraws_the_task_is_cancelled_the_signature_and_the_link_are_gone_and_nobody_is_mailed()
    {
        var pending = await Pending();
        var task = Assert.Single(W.Workflow.Tasks);
        var signature = pending.Signature!;
        var token = W.Notifier.LastToken!;
        var mails = W.Notifier.Events.Count;

        var back = Ok(await Withdraw(pending.Id, pending.Version));

        Assert.Equal((PreOrderStatuses.Draft, (PreOrderSignature?)null), (back.Status, back.Signature));
        var stored = W.Stored(pending.Id);
        Assert.Equal((PreOrderStatuses.Draft, (PreOrderSignature?)null), (stored.Status, stored.Signature));
        var last = stored.Events.TakeLast(2).ToList();
        Assert.Equal(new[] { "withdrawn", "signature-cleared" }, last.Select(e => e.Type));
        Assert.All(last, e => Assert.Equal(PreOrderWorld.Rep.ToString("D"), e.ByUserId));
        Assert.Equal(("rep", "1", 3), (last[0].Payload["channel"], last[0].Payload["submissionNo"], last[0].Payload.Count));
        Assert.Contains(signature.BinaryRef.ToString("D"), last[1].Payload.Values);

        Assert.Equal((task.TaskId, PreOrderWorld.Rep.ToString("D"), Reason, $"{PreOrderApprovalDefaults.ObjectType}:{pending.Id:D}:1:withdraw"),
            Assert.Single(W.Workflow.Cancels));
        Assert.NotNull(Assert.Single(W.Links.Store).SupersededAt);
        Assert.Equal(PreOrderApprovalLinkStates.Superseded, Ok(await W.Send(new ResolvePreOrderApprovalLinkQuery(token), PreOrderWorld.Manager)).State);
        Assert.Equal(mails, W.Notifier.Events.Count);                                 // K-PO-3
        Assert.Equal((null, null, null, null), (stored.Approval!.Decision, stored.Approval.DecidedByUserId, stored.Approval.Reason, stored.Approval.Channel));

        // the rep signs and sends it again: a new round
        await Sign(pending.Id);
        var again = Ok(await Submit(pending.Id));
        Assert.Equal((PreOrderStatuses.PendingApproval, 2), (again.Status, again.SubmissionNo));
        Assert.NotEqual(pending.Approval!.WorkflowInstanceId, again.Approval!.WorkflowInstanceId);
    }

    // ── AC-25: only the owner ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public Task W2_the_approver_cannot_withdraw() => NotTheOwner(PreOrderWorld.Manager2);

    [Fact]
    public Task W3_the_team_lead_cannot_withdraw()
    {
        var lead = Guid.Parse("b2000000-0000-4000-8000-000000000009");
        W.Team.Reps[lead] = [PreOrderWorld.Rep.ToString("D")];
        return NotTheOwner(lead);
    }

    [Fact]
    public Task W4_read_all_cannot_withdraw() => NotTheOwner(PreOrderWorld.Ops);

    private async Task NotTheOwner(Guid user)
    {
        var pending = await Pending();

        var refused = await Withdraw(pending.Id, by: user);

        Assert.Equal((403, PreOrderErrors.NotOwner), Refusal(refused));
        AssertUntouched(pending);
        Assert.Equal(0, _platform.Reads);
        Assert.Empty(W.Workflow.Cancels);
    }

    // ── AC-26: the state and the version ─────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(PreOrderStatuses.Draft)]
    [InlineData(PreOrderStatuses.Approved)]
    [InlineData(PreOrderStatuses.Rejected)]
    [InlineData(PreOrderStatuses.Transmitted)]
    [InlineData(PreOrderStatuses.TransmissionFailed)]
    [InlineData(PreOrderStatuses.Cancelled)]
    public async Task W5_only_a_waiting_order_is_withdrawn(string status)
    {
        var pending = await Pending();
        W.Orders.Store.Single().Status = status;

        Assert.Equal((409, PreOrderErrors.InvalidTransition), Refusal(await Withdraw(pending.Id)));
        Assert.Empty(W.Workflow.Cancels);
        Assert.Equal(status, W.Stored(pending.Id).Status);
    }

    [Fact]
    public async Task W6_a_stale_version_is_refused_before_the_platform_is_asked_and_the_version_is_optional()
    {
        var pending = await Pending();

        Assert.Equal((409, PreOrderErrors.Stale), Refusal(await Withdraw(pending.Id, pending.Version - 1)));
        Assert.Empty(W.Workflow.Cancels);
        AssertUntouched(pending);
        Assert.Equal(PreOrderStatuses.Draft, Ok(await W.Send(new WithdrawPreOrderCommand(pending.Id, null), PreOrderWorld.Rep)).Status);
    }

    // ── AC-27 / AC-35 / AC-32: a refusal of the Platform changes nothing and leaves no audit row ─────────────────

    [Theory]
    [InlineData(ClaimWorkflowCallOutcome.Forbidden, 403, "pre_order_withdraw_forbidden")]
    [InlineData(ClaimWorkflowCallOutcome.Unavailable, 503, "pre_order_workflow_unavailable")]
    [InlineData(ClaimWorkflowCallOutcome.NotFound, 409, "pre_order_already_decided")]
    [InlineData(ClaimWorkflowCallOutcome.Rejected, 409, "pre_order_withdraw_not_possible")]
    public async Task W7_a_refused_cancellation_leaves_the_order_the_signature_and_the_link(ClaimWorkflowCallOutcome outcome, int status, string code)
    {
        var pending = await Pending();
        W.Workflow.CancelOutcome = outcome;

        Assert.Equal((status, code), Refusal(await Withdraw(pending.Id)));

        AssertUntouched(pending);
        Assert.DoesNotContain(nameof(WithdrawPreOrderCommand), W.Audit.RequestTypes);
    }

    [Fact]
    public async Task W8_a_closed_task_is_already_decided_and_unreadable_tasks_are_503()
    {
        var pending = await Pending();
        _platform.Close("Approved", PreOrderWorld.Manager, "COMMERCIAL_PRE_ORDER_APPROVED");
        Assert.Equal((409, PreOrderErrors.AlreadyDecided), Refusal(await Withdraw(pending.Id)));

        W.Workflow.Unreachable = true;
        Assert.Equal((503, PreOrderErrors.WorkflowUnavailable), Refusal(await Withdraw(pending.Id)));
        Assert.Empty(W.Workflow.Cancels);
        AssertUntouched(pending);
    }

    [Fact]
    public async Task W9_an_escalated_task_is_not_cancelled()
    {
        var pending = await Pending();
        W.Workflow.Tasks[0] = W.Workflow.Tasks[0] with { Status = "Escalated" };

        Assert.Equal((409, PreOrderErrors.WithdrawNotPossible), Refusal(await Withdraw(pending.Id)));
        Assert.Empty(W.Workflow.Cancels);
        AssertUntouched(pending);
    }

    // ── AC-28: the outcome of the cancellation (event / reconcile) ───────────────────────────────────────────────

    [Fact]
    public async Task O1_the_rep_s_own_cancellation_outcome_is_the_withdrawal_and_sends_no_change_request_mail()
    {
        var pending = await Pending();

        Assert.Equal(ClaimReviewApplyResult.Applied, await Outcome(pending, PreOrderWorld.Rep, Reason));

        var stored = W.Stored(pending.Id);
        Assert.Equal((PreOrderStatuses.Draft, (PreOrderSignature?)null, (string?)null), (stored.Status, stored.Signature, stored.Approval!.Decision));
        Assert.Contains(stored.Events, e => e.Type == "withdrawn");
        Assert.NotNull(W.Links.Store.Single().SupersededAt);
        Assert.DoesNotContain(W.Notifier.Events, e => e.Event == "changes-requested");
    }

    [Fact]
    public async Task O2_the_outcome_after_the_withdrawal_writes_nothing()
    {
        var pending = await Pending();
        Ok(await Withdraw(pending.Id));
        var (version, events) = (W.Stored(pending.Id).Version, W.Stored(pending.Id).Events.Count);

        Assert.Equal(ClaimReviewApplyResult.NoMatchingOpenRound, await Outcome(pending, PreOrderWorld.Rep, Reason));

        Assert.Equal((version, events), (W.Stored(pending.Id).Version, W.Stored(pending.Id).Events.Count));
    }

    [Theory]
    [InlineData("SOMETHING_ELSE", true)]
    [InlineData(null, true)]
    [InlineData(Reason, false)]   // someone else's cancel with the rep's reason (K-PO-6 c)
    public async Task O3_any_other_cancellation_is_still_a_change_request(string? reason, bool byRep)
    {
        var pending = await Pending();

        Assert.Equal(ClaimReviewApplyResult.Applied, await Outcome(pending, byRep ? PreOrderWorld.Rep : PreOrderWorld.Manager, reason));

        var stored = W.Stored(pending.Id);
        Assert.Equal((PreOrderStatuses.Draft, PreOrderDecisions.RequestChanges), (stored.Status, stored.Approval!.Decision));
        Assert.DoesNotContain(stored.Events, e => e.Type == "withdrawn");
        Assert.Single(W.Notifier.Events, e => e.Event == "changes-requested");
    }

    [Fact]
    public async Task O4_the_reconcile_on_read_maps_the_same_cancellation_to_the_withdrawal()
    {
        var pending = await Pending();
        W.Workflow.Complete(pending.Approval!.WorkflowInstanceId!.Value, ClaimReviewOutcomes.Cancelled);
        _platform.Close("Cancelled", PreOrderWorld.Rep, Reason);
        W.Clock.Now = W.Clock.Now.AddMinutes(10);

        var read = Ok(await W.Send(new GetPreOrderByIdQuery(pending.Id), PreOrderWorld.Rep));

        Assert.Equal(PreOrderStatuses.Draft, read.Status);
        Assert.Contains(read.Events, e => e.Type == "withdrawn");
        Assert.DoesNotContain(W.Notifier.Events, e => e.Event == "changes-requested");
    }

    // ── AC-29 / AC-30 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task T1_another_tenant_s_order_is_404_and_the_platform_is_not_asked()
    {
        var pending = await Pending();
        W.Orders.Store.Single().TenantId = PreOrderWorld.OtherTenant;

        Assert.Equal((404, PreOrderErrors.NotFound), Refusal(await Withdraw(pending.Id)));
        Assert.Equal(0, _platform.Reads);
        Assert.Empty(W.Workflow.Cancels);
        Assert.Equal(PreOrderStatuses.PendingApproval, W.Stored(pending.Id).Status);
    }

    [Fact]
    public async Task T2_an_order_whose_approver_was_never_resolved_is_withdrawn_without_the_platform()
    {
        var pending = await Unresolved();

        Assert.Equal(PreOrderStatuses.Draft, Ok(await Withdraw(pending.Id)).Status);
        Assert.Equal(0, _platform.Reads);
        Assert.Empty(W.Workflow.Cancels);
    }

    // ── AC-31: can.withdraw ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A1_can_withdraw_is_the_owner_s_with_the_submit_key_and_only_while_the_order_waits()
    {
        var pending = await Pending();
        async Task<bool> Can(Guid user, params string[] keys) => Ok(await W.Send(new GetPreOrderByIdQuery(pending.Id), user, keys)).Can.Withdraw;

        Assert.True(pending.Can.Withdraw);
        Assert.True(await Can(PreOrderWorld.Rep));
        Assert.False(await Can(PreOrderWorld.Rep, PreOrderPermissions.Read, PreOrderPermissions.Create));
        Assert.False(await Can(PreOrderWorld.Manager, PreOrderPermissions.Read, PreOrderPermissions.Submit));
        Assert.False(await Can(PreOrderWorld.Ops, PreOrderPermissions.Read, PreOrderPermissions.ReadAll, PreOrderPermissions.Submit));
        foreach (var status in PreOrderStatuses.All.Where(s => s != PreOrderStatuses.PendingApproval))
        {
            W.Orders.Store.Single().Status = status;
            Assert.False(await Can(PreOrderWorld.Rep), status);
        }
    }

    // ── AC-32: the central record ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task C1_a_withdrawal_leaves_one_lifecycle_record_of_the_order()
    {
        var pending = await Pending();
        Ok(await Withdraw(pending.Id));

        var row = Assert.Single(W.Audit.Rows, r => r.RequestType == nameof(WithdrawPreOrderCommand));
        Assert.Equal(("LifecycleTransition", "PreOrder", (Guid?)pending.Id), (row.Operation, row.EntityType, row.EntityId));
    }

    // ── AC-36: the outcome event lands between the cancellation and our own write ────────────────────────────────

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task R1_the_event_that_lands_first_is_this_withdrawal_200_with_one_audit_row(bool signed)
    {
        var pending = await Pending();
        if (!signed)
        {
            W.Orders.Store.Single().Signature = null;
        }

        _platform.AfterCancel = () => Outcome(pending, PreOrderWorld.Rep, Reason);

        var back = Ok(await Withdraw(pending.Id));

        Assert.Equal(PreOrderStatuses.Draft, back.Status);
        Assert.Equal(signed ? "signature-cleared" : "withdrawn", back.Events[^1].Type);
        Assert.Single(back.Events, e => e.Type == "withdrawn");
        Assert.Single(W.Audit.RequestTypes, t => t == nameof(WithdrawPreOrderCommand));
    }

    [Fact]
    public async Task R2_a_change_request_that_lands_first_is_already_decided()
    {
        var pending = await Pending();
        _platform.AfterCancel = () => Outcome(pending, PreOrderWorld.Manager, "SOMETHING_ELSE");

        Assert.Equal((409, PreOrderErrors.AlreadyDecided), Refusal(await Withdraw(pending.Id)));
        Assert.DoesNotContain(nameof(WithdrawPreOrderCommand), W.Audit.RequestTypes);
    }

    [Fact]
    public async Task R3_the_withdrawal_of_an_earlier_submission_does_not_count()
    {
        var first = await Pending();
        Ok(await Withdraw(first.Id));
        await Sign(first.Id);
        var second = Ok(await Submit(first.Id));
        _platform.AfterCancel = () => Outcome(second, PreOrderWorld.Manager, "SOMETHING_ELSE");

        Assert.Equal((409, PreOrderErrors.AlreadyDecided), Refusal(await Withdraw(first.Id)));
        Assert.Equal("1", Assert.Single(W.Stored(first.Id).Events, e => e.Type == "withdrawn").Payload["submissionNo"]);
    }

    // ── AC-37: a round that starts in between ────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task N1_the_round_of_a_late_resolved_approver_is_cancelled_too()
    {
        var pending = await Unresolved();
        W.Managers.Down = false;
        // the rep's other device reads the order right before our save: the approver is known now and the round starts
        W.Orders.BeforeNextReplace = () => W.Send(new GetPreOrderByIdQuery(pending.Id)).GetAwaiter().GetResult();

        Assert.Equal(PreOrderStatuses.Draft, Ok(await Withdraw(pending.Id)).Status);

        Assert.Equal(Assert.Single(W.Workflow.Tasks).TaskId, Assert.Single(W.Workflow.Cancels).TaskId);
        Assert.DoesNotContain(W.Workflow.Tasks, t => t.IsOpen);
        Assert.All(W.Links.Store, l => Assert.NotNull(l.SupersededAt));
    }

    [Fact]
    public async Task N2_a_second_round_is_cancelled_with_its_own_task_and_none_stays_open()
    {
        var pending = await Pending();
        W.Orders.BeforeNextReplace = () => NewRound(pending.Id);

        Assert.Equal(PreOrderStatuses.Draft, Ok(await Withdraw(pending.Id)).Status);

        Assert.Equal(2, W.Workflow.Tasks.Count);
        Assert.Equal(W.Workflow.Tasks.Select(t => t.TaskId), W.Workflow.Cancels.Select(c => c.TaskId));
        Assert.DoesNotContain(W.Workflow.Tasks, t => t.IsOpen);
    }

    [Fact]
    public async Task N3_after_two_turns_it_gives_up_with_a_stale_version()
    {
        var pending = await Pending();
        W.Orders.BeforeNextReplace = () =>
        {
            NewRound(pending.Id);
            W.Orders.BeforeNextReplace = () => NewRound(pending.Id);
        };

        Assert.Equal((409, PreOrderErrors.Stale), Refusal(await Withdraw(pending.Id)));
        Assert.Equal(2, W.Workflow.Cancels.Count);
        Assert.Equal(PreOrderStatuses.PendingApproval, W.Stored(pending.Id).Status);
    }

    [Fact]
    public async Task N4_a_harmless_change_in_between_does_not_stop_the_withdrawal()
    {
        var pending = await Pending();
        W.Orders.BeforeNextReplace = () => W.Orders.Store.Single().Version++;

        Assert.Equal(PreOrderStatuses.Draft, Ok(await Withdraw(pending.Id)).Status);
        Assert.Single(W.Workflow.Cancels);
        Assert.Single(W.Stored(pending.Id).Events, e => e.Type == "withdrawn");
    }

    // ── AC-44: the retry of a half-done withdrawal ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task H1_a_retry_finds_the_rep_s_own_cancelled_task_and_finishes_without_a_second_cancellation()
    {
        var pending = await Pending();
        _platform.AfterCancel = () => throw new TimeoutException("the CRM write never happened");
        await Assert.ThrowsAsync<TimeoutException>(() => Withdraw(pending.Id));
        AssertUntouched(pending);

        Assert.Equal(PreOrderStatuses.Draft, Ok(await Withdraw(pending.Id)).Status);
        Assert.Single(W.Workflow.Cancels);
    }

    [Theory]
    [InlineData("Cancelled", false, Reason)]                                          // someone else's cancellation
    [InlineData("Cancelled", true, "SOMETHING_ELSE")]                                 // another reason
    [InlineData("Approved", false, "COMMERCIAL_PRE_ORDER_APPROVED")]                  // a decision
    public async Task H2_a_task_closed_any_other_way_is_already_decided(string status, bool byRep, string reason)
    {
        var pending = await Pending();
        _platform.Close(status, byRep ? PreOrderWorld.Rep : PreOrderWorld.Manager, reason);

        Assert.Equal((409, PreOrderErrors.AlreadyDecided), Refusal(await Withdraw(pending.Id)));
        AssertUntouched(pending);
    }

    // ── AC-34: the closed contract (§4.5) ────────────────────────────────────────────────────────────────────────

    [Fact]
    public void D1_the_dto_the_states_the_events_and_the_codes_change_by_the_closed_table_only()
    {
        Assert.Equal(Words("""
            Id Code Status Fulfilment PriceMode Seller CountryCode LocalCurrencyCode Currency Pharmacy Depot Rep VisitId RequestedDeliveryDate Note Lines
            Totals Fx Price Evaluation ApprovalRequirement Signature Approval Transmission Cancellation DepotResponse CopiedFromPreOrderId SubmissionNo
            Events CreatedBy CreatedAt UpdatedAt Version Can Distributor DestinationCountryCode PriceSource
            """), Properties(typeof(PreOrderDto)));                                    // MOD-0168-FU02: + Distributor, PriceSource; MOD-0156-FU03: + DestinationCountryCode
        Assert.Equal(Words("Edit Submit Decide Cancel Copy RecordDepotResponse RetryTransmission Withdraw"), Properties(typeof(PreOrderAbilities)));
        Assert.Equal(Words("draft pending_approval approved rejected transmitted transmission_failed cancelled"), Constants(typeof(PreOrderStatuses)));
        Assert.Equal(Words("""
            created updated discarded signature-captured signature-cleared submitted auto-approved approval-requested approver-unresolved approved rejected
            changes-requested withdrawn transmission-attempted transmitted transmission-failed cancelled depot-response-recorded copied-from
            """), Constants(typeof(PreOrderEventTypes)));
        Assert.Equal(Words("work-center email-link auto rep"), Constants(typeof(PreOrderApprovalChannels)));
        var before = Words("""
            request_invalid not_found stale_version pharmacy_invalid depot_invalid depot_required depot_no_email lines_invalid sku_retired
            sku_not_found mf_invalid discount_invalid discount_not_allowed delivery_date_invalid note_too_long signature_required
            signature_invalid hard_limit no_seat context_unavailable no_company_prefix no_approver not_editable not_owner already_decided
            invalid_transition sod not_approver reason_required decision_invalid link_unusable depot_response_invalid cancel_forbidden
            settings_invalid prefix_locked workflow_unavailable workflow_template_missing store_unavailable
            """).Select(c => "pre_order_" + c);
        var added = Words("""
            pre_order_picker_query_invalid pre_order_idempotency_key_invalid pre_order_idempotency_key_reused pre_order_idempotency_in_progress
            pre_order_withdraw_forbidden pre_order_withdraw_not_possible pre_order_price_source_not_enabled
            """);                                                                     // M-5; MOD-0168-FU02 (F-32): the last one
        Assert.Equal(before.Concat(added).OrderBy(c => c, StringComparer.Ordinal), Constants(typeof(PreOrderErrors)));
    }

    private static List<string> Words(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).OrderBy(w => w, StringComparer.Ordinal).ToList();

    private static List<string> Properties(Type type) => type.GetProperties().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToList();

    private static List<string> Constants(Type type) => type.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral)
        .Select(f => (string)f.GetRawConstantValue()!).OrderBy(n => n, StringComparer.Ordinal).ToList();

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────────

    private Task<Response<PreOrderDto>> Withdraw(Guid id, int? version = null, Guid? by = null)
        => W.Send(new WithdrawPreOrderCommand(id, new PreOrderVersionInput(version)), by ?? PreOrderWorld.Rep);

    private static (int, string) Refusal<T>(Response<T> r) => (r.StatusCode, Code(r));

    /// <summary>The order, its signature, its events and its live link are as they were.</summary>
    private void AssertUntouched(PreOrderDto before)
    {
        var now = W.Stored(before.Id);
        Assert.Equal((before.Status, before.Version, before.Events.Count, before.Signature!.BinaryRef),
            (now.Status, now.Version, now.Events.Count, now.Signature!.BinaryRef));
        Assert.Null(W.Links.Store.Single(l => l.PreOrderId == before.Id).SupersededAt);
    }

    /// <summary>MOD-0023's "cancelled" outcome as the event consumer passes it on.</summary>
    private Task<ClaimReviewApplyResult> Outcome(PreOrderDto order, Guid by, string? reason)
        => W.Get<PreOrderApprovalService>().ApplyOutcomeAsync(PreOrderWorld.Tenant, order.Id, order.Approval!.WorkflowInstanceId!.Value,
            ClaimReviewOutcomes.Cancelled, by.ToString("D"), reason, W.Clock.Now, default);

    /// <summary>A pending order whose approvers Platform could not name: no workflow round.</summary>
    private async Task<PreOrderDto> Unresolved()
    {
        W.Managers.Down = true;
        var pending = await Pending();
        Assert.Null(pending.Approval?.WorkflowInstanceId);
        return pending;
    }

    private void NewRound(Guid orderId)
    {
        var (order, instance) = (W.Orders.Store.Single(o => o.Id == orderId), Guid.NewGuid());
        order.Approval = new PreOrderApproval { WorkflowInstanceId = instance, SubmissionNo = order.SubmissionNo };
        order.Version++;
        W.Workflow.Tasks.Add(W.Workflow.Tasks[0] with
        {
            TaskId = Guid.NewGuid(), WorkflowInstanceId = instance, Status = "WaitingApproval", ActionedBy = null, ActionReasonCode = null, CompletedAt = null
        });
    }

    /// <summary>The shared workflow fake, with what the real Platform does to a cancelled task (WorkflowTaskTransitionSupport: status,
    /// actor, reason, time) and a step that runs right after a successful cancellation.</summary>
    private sealed class PlatformTasks : IClaimWorkflowClient
    {
        public FakeClaimWorkflowClient Fake { get; set; } = null!;
        public Func<Task>? AfterCancel { get; set; }
        public int Reads { get; private set; }

        public void Close(string status, Guid by, string reason, Guid? taskId = null)
        {
            var i = taskId is { } id ? Fake.Tasks.FindIndex(t => t.TaskId == id) : Fake.Tasks.Count - 1;
            Fake.Tasks[i] = Fake.Tasks[i] with { Status = status, ActionedBy = by.ToString("D"), ActionReasonCode = reason, CompletedAt = DateTimeOffset.UtcNow };
        }

        public Task<ClaimWorkflowStartResult> StartAsync(ClaimWorkflowStartRequest request, CancellationToken ct) => Fake.StartAsync(request, ct);

        public Task<IReadOnlyDictionary<string, IReadOnlyList<ClaimWorkflowInstanceState>>?> GetInstancesByObjectsAsync(string objectType,
            IReadOnlyList<string> objectIds, CancellationToken ct) => Fake.GetInstancesByObjectsAsync(objectType, objectIds, ct);

        public Task<IReadOnlyList<ClaimWorkflowTaskState>?> GetTasksAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct)
        {
            Reads++;
            return Fake.GetTasksAsync(ids, ct);
        }

        public async Task<ClaimWorkflowCallOutcome> CancelTaskAsync(Guid taskId, string actorId, string reasonCode, string idempotencyKey, CancellationToken ct)
        {
            var outcome = await Fake.CancelTaskAsync(taskId, actorId, reasonCode, idempotencyKey, ct);
            if (outcome == ClaimWorkflowCallOutcome.Ok)
            {
                Close("Cancelled", Guid.Parse(actorId), reasonCode, taskId);
                if (AfterCancel is { } step)
                {
                    AfterCancel = null;
                    await step();
                }
            }

            return outcome;
        }
    }
}
