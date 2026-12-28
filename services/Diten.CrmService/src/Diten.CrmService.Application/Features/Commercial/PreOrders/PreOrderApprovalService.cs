using System.Security.Cryptography;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.ContentComposition.Claims;
using Diten.CrmService.Application.Features.Knowledge.Path.Review;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Diten.CrmService.Application.Features.Commercial.PreOrders;

/// <summary>
/// WP-VW-W6 W6-BE-a — MOD-0168 §4.4 / §4.5 (D1, D3, D4, D10, D16, K-W9): the approver (Platform's line managers of the
/// rep), the MOD-0023 task with the approvers as runtime candidates, the one-time signed-in link, and the ONE place a
/// decision lands (<see cref="ApplyDecisionAsync"/>) — the screen / link decision, the Work Center completion event and
/// the reconcile-on-read all go through it. The first decision wins; a later one finds the order no longer pending.
/// </summary>
public sealed class PreOrderApprovalService
{
    public const string ChangesRequestedReason = PreOrderApprovalDefaults.ReasonPrefix + "_CHANGES_REQUESTED";

    /// <summary>MOD-0168-FU01 — the reason the rep's withdrawal cancels the workflow task with (its outcome comes back with it).</summary>
    public const string WithdrawnReason = PreOrderApprovalDefaults.ReasonPrefix + "_WITHDRAWN";

    /// <summary>WP-MOD-0168-FU01-FIX-a — the reason the round of a submission that lost its write is cancelled with. Never
    /// <see cref="WithdrawnReason"/>: its outcome must not read as a withdrawal.</summary>
    public const string SubmissionLostReason = PreOrderApprovalDefaults.ReasonPrefix + "_SUBMISSION_LOST";

    /// <summary>FIX-a addendum 1 (K-2) — all a submission may spend on its compensation or its clean-up, whatever became of the request.</summary>
    private static readonly TimeSpan CompensationBudget = TimeSpan.FromSeconds(5);

    // who wrote the "withdrawn" event: the rep's command, or the outcome of the cancellation (event / reconcile-on-read)
    private const string WithdrawnSource = "source";
    private const string WithdrawnByCommand = "command";
    private const string WithdrawnByOutcome = "outcome";

    private readonly PreOrderContext _c;
    private readonly IPreOrderApprovalLinkRepository _links;
    private readonly IPreOrderLineManagerReader _managers;
    private readonly IClaimWorkflowClient _workflow;
    private readonly IWorkflowDecisionClient _decisions;
    private readonly IPreOrderNotifier _notifier;
    private readonly PreOrderTransmissionService _transmission;
    private readonly IPreOrderApprovalSettings? _settings;
    private readonly ILogger<PreOrderApprovalService> _logger;

    public PreOrderApprovalService(PreOrderContext context, IPreOrderApprovalLinkRepository links, IPreOrderLineManagerReader managers,
        IClaimWorkflowClient workflow, IWorkflowDecisionClient decisions, IPreOrderNotifier notifier, PreOrderTransmissionService transmission,
        IPreOrderApprovalSettings? settings = null, ILogger<PreOrderApprovalService>? logger = null)
    {
        _c = context;
        _links = links;
        _managers = managers;
        _workflow = workflow;
        _decisions = decisions;
        _notifier = notifier;
        _transmission = transmission;
        _settings = settings;
        _logger = logger ?? NullLogger<PreOrderApprovalService>.Instance;
    }

    public static bool Handles(string? objectType) => objectType == PreOrderApprovalDefaults.ObjectType;

    public static string HashToken(string token)
        => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token.Trim()))).ToLowerInvariant();

    public Task<PreOrderLineManagers> ApproversOfAsync(Guid repUserId, CancellationToken ct) => _managers.GetAsync(repUserId, ct);

    public static PreOrderApprovalRequirement Requirement(IReadOnlyList<string> reasons, PreOrderLineManagers managers)
        => new()
        {
            Required = true, Reasons = reasons.ToList(), ApproverPositionId = managers.Managers.FirstOrDefault()?.PositionId,
            ApproverPositionCode = managers.Managers.FirstOrDefault()?.PositionCode,
            // W6-FIX-d (V-10) — the seat's name with the approvers (Platform's positionName is the seat the managers hold)
            ApproverPositionName = managers.Managers.Count > 0 ? managers.PositionName : null,
            ApproverUserIds = managers.Managers.Select(m => m.UserId).Distinct().ToList(),
            ApproverNames = managers.Managers.Where(m => !string.IsNullOrWhiteSpace(m.DisplayName))
                .GroupBy(m => m.UserId).ToDictionary(g => g.Key.ToString("D"), g => g.First().DisplayName!),
            FallbackLevel = managers.Available ? managers.Resolution : "unresolved"
        };

    /// <summary>
    /// The approval round of a submission whose approvers ARE resolved: MOD-0023 first (nothing written when it refuses),
    /// then the link (inert until the order points at its submission), then the order (the link is removed again when the
    /// order write loses — the compensation of the two-root write, §8). The e-mail event goes after the writes (K-N8); the rounds
    /// earlier submissions left open are closed last, so that a slow Platform never holds the e-mail back.
    /// <para>The start key carries the version the submission was read at (WP-MOD-0168-FU01-FIX-a): two sends of one version
    /// share a round, a send of a later version never gets the closed round of a lost one back.</para>
    /// </summary>
    public async Task<Response<PreOrderDto>?> RequestAsync(PreOrder order, int expectedVersion, PreOrderSettings settings,
        PreOrderVisibility visibility, CancellationToken ct)
    {
        var requirement = order.ApprovalRequirement!;
        var start = await _workflow.StartAsync(new ClaimWorkflowStartRequest(
            _settings?.TemplateCode ?? PreOrderApprovalDefaults.TemplateCode, PreOrderApprovalDefaults.ObjectType, order.Id.ToString("D"),
            $"{PreOrderApprovalDefaults.ObjectType}:{order.Id:D}",
            $"{PreOrderApprovalDefaults.ObjectType}:{order.Id:D}:{order.SubmissionNo}:v{expectedVersion}",
            new ClaimWorkflowDisplayContext($"{order.Code} · {order.Pharmacy.Name}", order.Rep.DisplayName, PreOrderAudit.SourceModule,
                PreOrderApprovalDefaults.Link(order.Id), new[] { order.Seller.Prefix, order.CountryCode }.Where(c => !string.IsNullOrEmpty(c)).ToList()),
            PreOrderApprovalDefaults.ReasonPrefix + "_SUBMITTED",
            requirement.ApproverUserIds.Select(id => id.ToString("D")).ToList()), ct);
        if (start.Outcome != ClaimWorkflowCallOutcome.Ok || start.WorkflowInstanceId is not { } instanceId)
        {
            return start.Outcome switch
            {
                ClaimWorkflowCallOutcome.TemplateMissing => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WorkflowTemplateMissing,
                    "The approval workflow template is not available (not created or not published).", 409),
                ClaimWorkflowCallOutcome.Forbidden => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WorkflowUnavailable,
                    "You are not allowed to start the approval workflow.", 403),
                _ => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WorkflowUnavailable, "The approval workflow could not be reached.", 503)
            };
        }

        var token = NewToken();
        var now = _c.Now;
        var link = new PreOrderApprovalLink
        {
            TenantId = order.TenantId, PreOrderId = order.Id, SubmissionNo = order.SubmissionNo, TokenHash = HashToken(token),
            ApproverUserIds = requirement.ApproverUserIds.ToList(), ExpiresAt = now.AddHours(settings.ApprovalLinkTtlHours), CreatedAt = now
        };
        try
        {
            await _links.InsertAsync(link, ct);
        }
        catch (Exception ex) // K-5: the round stays open — the next send of this version gets it back
        {
            LogOrphan(order, instanceId, "link_not_written", ex);
            throw;
        }

        order.Approval = new PreOrderApproval { WorkflowInstanceId = instanceId, SubmissionNo = order.SubmissionNo };
        var payload = new Dictionary<string, string?> { ["approvers"] = requirement.ApproverUserIds.Count.ToString(), ["resolution"] = requirement.FallbackLevel };
        if (order.Status == PreOrderStatuses.PendingApproval)
        {
            // the approvers of a waiting order were resolved late (Platform was down at submission): the round starts now
            PreOrderStateMachine.Append(order, PreOrderEventTypes.ApprovalRequested, _c.CallerText, now, payload);
        }
        else
        {
            PreOrderStateMachine.TryApply(order, PreOrderStateMachine.Actions.RequestApproval, PreOrderEventTypes.ApprovalRequested, _c.CallerText, now, payload);
        }
        bool saved;
        try
        {
            saved = await _c.SaveAsync(order, expectedVersion, ct);
        }
        catch
        {
            await CompensateAsync(order, link.Id, instanceId, expectedVersion, writeThrew: true);
            throw;
        }

        if (!saved)
        {
            _logger.LogWarning("pre_order.submit.lost_race PreOrderId={Id} WorkflowInstanceId={Instance}", order.Id, instanceId);
            await CompensateAsync(order, link.Id, instanceId, expectedVersion, writeThrew: false);
            return PreOrderResults.Stale<PreOrderDto>();
        }

        try
        {
            await _notifier.ApprovalRequestedAsync(order, token, link.ExpiresAt, ct);
        }
        finally
        {
            await CloseEarlierRoundsAsync(order, instanceId);
        }

        return null;
    }

    /// <summary>
    /// WP-MOD-0168-FU01-FIX-a — the submission's order write lost or threw: its link is removed and its round cancelled. The round
    /// is left alone when the stored order carries it (a twin send of the same version won, or the write that threw was stored
    /// after all — then the link stays too) and when the order cannot be read, or reads back no newer than the version the
    /// write started from: a stale read decides nothing (K-3), and after a write that threw the next send of that version, or a
    /// twin that has not written yet, gets this very round back (K-4 — the link stays too). Runs on its own time, not on the
    /// request's (K-2). Best effort: never throws, the answer of the submission never depends on it.
    /// </summary>
    private async Task CompensateAsync(PreOrder order, Guid linkId, Guid instanceId, int expectedVersion, bool writeThrew)
    {
        using var budget = new CancellationTokenSource(CompensationBudget);
        var ct = budget.Token;
        if (!writeThrew)
        {
            await RemoveLinkAsync(order, linkId, ct); // surely not stored: the link is nobody's
        }

        await OrLogOrphanAsync(order, instanceId, async () =>
        {
            var stored = await _c.Orders.GetByIdAsync(order.TenantId, order.Id, ct);
            if (stored?.Approval?.WorkflowInstanceId == instanceId)
            {
                return null;
            }

            if (stored is not null && stored.Version <= expectedVersion)
            {
                return "order_stale";
            }

            if (writeThrew)
            {
                await RemoveLinkAsync(order, linkId, ct);
            }

            if (stored is null)
            {
                return "order_not_found";
            }

            return await CancelOpenTaskAsync(order, instanceId, await _workflow.GetTasksAsync([instanceId], ct), ct);
        });
    }

    /// <summary>
    /// K-1 — the order now waits on <paramref name="instanceId"/>: the open task of every round the Platform lists AFTER it (newest
    /// first, so: started before it) is a leftover of a submission that never reached the order. A newer round is never touched,
    /// and nothing is when the list does not have this round. Only after the order write: before it, the round of a twin that
    /// has not written yet could be closed. Best effort, on its own time.
    /// </summary>
    private async Task CloseEarlierRoundsAsync(PreOrder order, Guid instanceId)
    {
        using var budget = new CancellationTokenSource(CompensationBudget);
        var ct = budget.Token;
        IReadOnlyList<Guid> earlier = [];
        await OrLogOrphanAsync(order, instanceId, async () =>
        {
            var objectId = order.Id.ToString("D");
            if (await _workflow.GetInstancesByObjectsAsync(PreOrderApprovalDefaults.ObjectType, [objectId], ct) is not { } byObject
                || !byObject.TryGetValue(objectId, out var rounds))
            {
                return "rounds_unreadable";
            }

            var newestFirst = rounds.Select(r => r.WorkflowInstanceId).ToList();
            var current = newestFirst.IndexOf(instanceId);
            if (current < 0)
            {
                return "round_not_listed";
            }

            earlier = newestFirst.Skip(current + 1).ToList();
            return null;
        });

        IReadOnlyList<ClaimWorkflowTaskState>? tasks = null;
        foreach (var round in earlier)
        {
            await OrLogOrphanAsync(order, round, async () =>
                await CancelOpenTaskAsync(order, round, tasks ??= await _workflow.GetTasksAsync(earlier, ct), ct));
        }
    }

    /// <summary>Runs a best-effort step on a round; a round that may still be open (a reason, or an exception) is logged.</summary>
    private async Task OrLogOrphanAsync(PreOrder order, Guid instanceId, Func<Task<string?>> step)
    {
        string? leftOpen;
        Exception? failure = null;
        try
        {
            leftOpen = await step();
        }
        catch (Exception ex)
        {
            (leftOpen, failure) = (ex.GetType().Name, ex);
        }

        if (leftOpen is not null)
        {
            LogOrphan(order, instanceId, leftOpen, failure);
        }
    }

    private void LogOrphan(PreOrder order, Guid instanceId, string result, Exception? failure)
        => _logger.LogWarning(failure, "pre_order.submit.orphan_round PreOrderId={Id} WorkflowInstanceId={Instance} Result={Result}", order.Id, instanceId, result);

    private async Task RemoveLinkAsync(PreOrder order, Guid linkId, CancellationToken ct)
    {
        try
        {
            await _links.DeleteAsync(order.TenantId, linkId, ct);
        }
        catch (Exception ex) // inert: the order does not point at its submission, and its token was never sent
        {
            _logger.LogWarning(ex, "pre_order.submit.link_left PreOrderId={Id} LinkId={Link}", order.Id, linkId);
        }
    }

    /// <summary>Null = the round has no open task (any more); else why it may still be open.</summary>
    private async Task<string?> CancelOpenTaskAsync(PreOrder order, Guid instanceId, IReadOnlyList<ClaimWorkflowTaskState>? all, CancellationToken ct)
    {
        if (all is null)
        {
            return "tasks_unreadable";
        }

        var tasks = all.Where(t => t.WorkflowInstanceId == instanceId).ToList();
        if (tasks.FirstOrDefault(t => t.IsOpen) is not { } open)
        {
            return tasks.Count == 0 ? "task_not_found" : null; // already closed (a twin that lost too, or a finished round)
        }

        var outcome = await _workflow.CancelTaskAsync(open.TaskId, _c.CallerText!, SubmissionLostReason,
            $"{PreOrderApprovalDefaults.ObjectType}:{order.Id:D}:{instanceId:D}:lost", ct);
        return outcome == ClaimWorkflowCallOutcome.Ok ? null : outcome.ToString();
    }

    /// <summary>The decision on MOD-0023's task (the caller's token): the task the Work Center shows. Null = done.</summary>
    public async Task<Response<PreOrderDto>?> DecideOnWorkflowAsync(PreOrder order, string decision, string? reason, CancellationToken ct)
    {
        if (order.Approval?.WorkflowInstanceId is not { } instanceId)
        {
            return null; // no workflow round (it never started) — the CRM decision stands alone
        }

        var mine = await _decisions.GetMyTasksAsync(ct);
        if (mine is null)
        {
            return PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WorkflowUnavailable, "The approval workflow could not be reached.", 503);
        }

        var task = mine.FirstOrDefault(t => t.WorkflowInstanceId == instanceId && t.IsOpen);
        if (task is null)
        {
            var all = await _workflow.GetTasksAsync([instanceId], ct);
            if (all is null)
            {
                return PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WorkflowUnavailable, "The approval workflow could not be reached.", 503);
            }

            task = all.FirstOrDefault(t => t.WorkflowInstanceId == instanceId && t.IsOpen);
            if (task is null)
            {
                return PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.AlreadyDecided, "The approval was already decided.", 409);
            }
        }

        var approve = decision == PreOrderDecisions.Approve;
        var reasonCode = decision switch
        {
            PreOrderDecisions.Approve => PreOrderApprovalDefaults.ReasonPrefix + "_APPROVED",
            PreOrderDecisions.Reject => PreOrderApprovalDefaults.ReasonPrefix + "_REJECTED",
            _ => ChangesRequestedReason
        };
        var result = await _decisions.DecideTaskAsync(task.TaskId, approve, _c.CallerText!, reasonCode,
            $"{PreOrderApprovalDefaults.ObjectType}:{order.Id:D}:{order.SubmissionNo}:{task.TaskId:D}:{decision}", reason, ct);
        return result.Outcome switch
        {
            ClaimWorkflowCallOutcome.Ok => null,
            ClaimWorkflowCallOutcome.Forbidden => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.NotApprover,
                result.Detail ?? "You are not an approver of this step.", 403),
            ClaimWorkflowCallOutcome.NotFound => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.AlreadyDecided, "The approval was already decided.", 409),
            _ => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WorkflowUnavailable, "The approval workflow could not be reached.", 503)
        };
    }

    /// <summary>
    /// The ONE place a decision changes the order (§4.5): approve → approved → the system transmission; reject → rejected
    /// (final, copyable); request-changes → draft with the signature cleared (D2) and the event log kept. Every live link of
    /// the submission dies. False = the order was no longer pending (another decision won) — nothing changed.
    /// </summary>
    public async Task<bool> ApplyDecisionAsync(PreOrder order, string decision, Guid? decidedBy, string? reason, string channel,
        DateTimeOffset at, CancellationToken ct)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (order.Status != PreOrderStatuses.PendingApproval)
            {
                return false;
            }

            var expected = order.Version;
            var by = decidedBy?.ToString("D");
            var payload = new Dictionary<string, string?> { ["channel"] = channel, ["reason"] = reason };
            var moved = decision switch
            {
                PreOrderDecisions.Approve => PreOrderStateMachine.TryApply(order, PreOrderStateMachine.Actions.Approve, PreOrderEventTypes.Approved, by, at, payload),
                PreOrderDecisions.Reject => PreOrderStateMachine.TryApply(order, PreOrderStateMachine.Actions.Reject, PreOrderEventTypes.Rejected, by, at, payload),
                _ => PreOrderStateMachine.TryApply(order, PreOrderStateMachine.Actions.RequestChanges, PreOrderEventTypes.ChangesRequested, by, at, payload)
            };
            if (!moved)
            {
                return false;
            }

            order.Approval ??= new PreOrderApproval { SubmissionNo = order.SubmissionNo };
            order.Approval.Decision = decision;
            order.Approval.DecidedByUserId = decidedBy;
            order.Approval.DecidedAt = at;
            order.Approval.Reason = reason;
            order.Approval.Channel = channel;
            if (decision == PreOrderDecisions.RequestChanges)
            {
                ClearSignature(order, by, at);
            }

            if (await _c.SaveAsync(order, expected, ct))
            {
                await _links.SupersedeAsync(order.TenantId, order.Id, at, ct);
                switch (decision)
                {
                    case PreOrderDecisions.Approve:
                        await _transmission.TransmitAsync(order, by, ct);
                        break;
                    case PreOrderDecisions.Reject:
                        await _notifier.RejectedAsync(order, reason ?? string.Empty, ct);
                        break;
                    default:
                        await _notifier.ChangesRequestedAsync(order, reason ?? string.Empty, ct);
                        break;
                }

                return true;
            }

            // lost a race: read again — a decision that already landed ends the loop above
            if (await _c.Orders.GetByIdAsync(order.TenantId, order.Id, ct) is not { } fresh)
            {
                return false;
            }

            order = fresh;
        }

        return false;
    }

    /// <summary>What <see cref="ApplyWithdrawalAsync"/> found.</summary>
    private enum Withdrawal
    {
        Applied,

        /// <summary>The submission no longer waits (decided, or withdrawn by the outcome event first): nothing was written.</summary>
        NotPending,

        /// <summary>Another approval round started meanwhile: its workflow task is still open, nothing was written.</summary>
        NewRound,

        /// <summary>The order kept changing: nothing was written.</summary>
        Stale
    }

    /// <summary>
    /// MOD-0168-FU01 §4.4 6–7a: the caller (the owner, checked by the handler) takes the waiting submission back — the workflow
    /// task is cancelled first (nothing is written when that is refused), then the order becomes a draft. A round that started
    /// in between is cancelled too (two turns at most).
    /// </summary>
    public async Task<(PreOrder? Order, Response<PreOrderDto>? Refusal)> WithdrawAsync(PreOrder order, CancellationToken ct)
    {
        for (var turn = 0; turn < 2; turn++)
        {
            if (order.Approval?.WorkflowInstanceId is { } instanceId && await CancelRoundAsync(order, instanceId, ct) is { } refusal)
            {
                return (null, refusal);
            }

            var (result, latest) = await ApplyWithdrawalAsync(order, WithdrawnByCommand, _c.Now, ct);
            switch (result)
            {
                case Withdrawal.Applied:
                    return (latest, null);
                case Withdrawal.NotPending:
                    // the outcome of our own cancellation may have landed first (event / reconcile): that is this withdrawal
                    var now = await _c.Orders.GetByIdAsync(order.TenantId, order.Id, ct);
                    return now is { Status: PreOrderStatuses.Draft } && now.Events.Any(e => IsWithdrawalOf(e, order.SubmissionNo))
                        ? (now, null)
                        : (null, AlreadyDecided());
                case Withdrawal.NewRound:
                    order = latest!;
                    continue;
                default:
                    return (null, PreOrderResults.Stale<PreOrderDto>());
            }
        }

        return (null, PreOrderResults.Stale<PreOrderDto>());
    }

    /// <summary>The Platform step: null = the round's task is cancelled (now, or by an earlier call that did not reach the
    /// order); else the refusal, with the order untouched.</summary>
    private async Task<Response<PreOrderDto>?> CancelRoundAsync(PreOrder order, Guid instanceId, CancellationToken ct)
    {
        if (await _workflow.GetTasksAsync([instanceId], ct) is not { } all)
        {
            return PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WorkflowUnavailable, "The approval workflow could not be reached.", 503);
        }

        var tasks = all.Where(t => t.WorkflowInstanceId == instanceId).ToList();
        if (tasks.FirstOrDefault(t => t.IsOpen) is not { } open)
        {
            var last = tasks.Where(t => !string.IsNullOrWhiteSpace(t.ActionedBy)).OrderByDescending(t => t.CompletedAt ?? DateTimeOffset.MinValue).FirstOrDefault();
            return last is { Status: "Cancelled" } && IsWithdrawal(order, last.ActionedBy, last.ActionReasonCode) ? null : AlreadyDecided();
        }

        if (open.Status == "Escalated")
        {
            return NotPossible(); // Platform's cancel refuses an escalated task
        }

        var outcome = await _workflow.CancelTaskAsync(open.TaskId, _c.CallerText!, WithdrawnReason,
            $"{PreOrderApprovalDefaults.ObjectType}:{order.Id:D}:{order.SubmissionNo}:withdraw", ct);
        return outcome switch
        {
            ClaimWorkflowCallOutcome.Ok => null,
            ClaimWorkflowCallOutcome.Forbidden => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WithdrawForbidden,
                "You are not allowed to cancel the approval task.", 403),
            ClaimWorkflowCallOutcome.NotFound => AlreadyDecided(),
            ClaimWorkflowCallOutcome.Rejected => NotPossible(),
            _ => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WorkflowUnavailable, "The approval workflow could not be reached.", 503)
        };
    }

    /// <summary>
    /// The ONE place a withdrawal changes the order: pending → draft, the signature cleared like a change request (K-FC-11),
    /// every live link dead. The approval block stays as it is (a withdrawal is no decision) and nobody is mailed (K-PO-3).
    /// </summary>
    private async Task<(Withdrawal Result, PreOrder? Order)> ApplyWithdrawalAsync(PreOrder order, string source, DateTimeOffset at, CancellationToken ct)
    {
        var (submissionNo, round) = (order.SubmissionNo, order.Approval?.WorkflowInstanceId);
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (order.SubmissionNo != submissionNo)
            {
                return (Withdrawal.NotPending, null);
            }

            var expected = order.Version;
            var by = order.Rep.UserId.ToString("D");
            if (order.Status == PreOrderStatuses.PendingApproval && order.Approval?.WorkflowInstanceId != round)
            {
                return (Withdrawal.NewRound, order);
            }

            if (!PreOrderStateMachine.TryApply(order, PreOrderStateMachine.Actions.Withdraw, PreOrderEventTypes.Withdrawn, by, at,
                    new Dictionary<string, string?>
                    {
                        ["channel"] = PreOrderApprovalChannels.Rep, ["submissionNo"] = submissionNo.ToString(), [WithdrawnSource] = source
                    }))
            {
                return (Withdrawal.NotPending, null);
            }

            ClearSignature(order, by, at);
            if (await _c.SaveAsync(order, expected, ct))
            {
                await _links.SupersedeAsync(order.TenantId, order.Id, at, ct);
                return (Withdrawal.Applied, order);
            }

            if (await _c.Orders.GetByIdAsync(order.TenantId, order.Id, ct) is not { } fresh)
            {
                return (Withdrawal.NotPending, null);
            }

            order = fresh;
        }

        return (Withdrawal.Stale, null);
    }

    /// <summary>The order goes back to the rep: the pharmacist signs it again (D2). B0a (MOD-0168 §21): which signature was
    /// removed (content id + the signer's name, never the image).</summary>
    private static void ClearSignature(PreOrder order, string? by, DateTimeOffset at)
    {
        if (order.Signature is null)
        {
            return;
        }

        var cleared = PreOrderChanges.SignatureClearedPayload(order.Signature);
        order.Signature = null;
        PreOrderStateMachine.Append(order, PreOrderEventTypes.SignatureCleared, by, at, cleared);
    }

    /// <summary>The rep's own cancellation with the withdrawal reason — someone else's cancel is not one (K-PO-6 c).</summary>
    private static bool IsWithdrawal(PreOrder order, string? actionedBy, string? reasonCode)
        => reasonCode == WithdrawnReason && Guid.TryParse(actionedBy, out var by) && by == order.Rep.UserId;

    private static bool IsWithdrawalOf(PreOrderEvent e, int submissionNo)
        => e.Type == PreOrderEventTypes.Withdrawn && e.Payload.GetValueOrDefault("submissionNo") == submissionNo.ToString();

    /// <summary>
    /// WP-MOD-0168-FU01-FIX-a — the outcome of the rep's cancellation made the current submission a draft (the CRM write of the
    /// command itself failed): the rep's repeat has nothing left to do, but its success leaves the central record. An event
    /// the command wrote, or one from before the source existed, is no such case.
    /// </summary>
    public static bool IsWithdrawnByOutcome(PreOrder order)
        => order.Status == PreOrderStatuses.Draft
           && order.Events.Any(e => IsWithdrawalOf(e, order.SubmissionNo) && e.Payload.GetValueOrDefault(WithdrawnSource) == WithdrawnByOutcome);

    private static Response<PreOrderDto> AlreadyDecided()
        => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.AlreadyDecided, "The approval was already decided.", 409);

    private static Response<PreOrderDto> NotPossible()
        => PreOrderResults.Fail<PreOrderDto>(PreOrderErrors.WithdrawNotPossible, "The approval task cannot be cancelled now.", 409);

    /// <summary>
    /// MOD-0023's completion (event or reconcile): bound to the order's CURRENT submission by the instance id; an approval
    /// is applied only with a known approver who is not the rep (the SoD is never skipped); a rejection whose reason is
    /// the change-request code is a change request; the rep's own cancellation with the withdrawal reason is the withdrawal
    /// (MOD-0168-FU01); any other cancelled / timed-out round sends the order back to draft as a change request.
    /// </summary>
    public async Task<ClaimReviewApplyResult> ApplyOutcomeAsync(Guid tenantId, Guid preOrderId, Guid workflowInstanceId, string outcome,
        string? completedBy, string? reasonCode, DateTimeOffset completedAt, CancellationToken ct)
    {
        var order = await _c.Orders.GetByIdAsync(tenantId, preOrderId, ct);
        if (order is null || order.TenantId != tenantId || order.Approval?.WorkflowInstanceId != workflowInstanceId)
        {
            return ClaimReviewApplyResult.NotFound;
        }

        if (order.Status != PreOrderStatuses.PendingApproval)
        {
            return ClaimReviewApplyResult.NoMatchingOpenRound;
        }

        if (outcome == ClaimReviewOutcomes.Cancelled && IsWithdrawal(order, completedBy, reasonCode))
        {
            return (await ApplyWithdrawalAsync(order, WithdrawnByOutcome, completedAt, ct)).Result == Withdrawal.Applied
                ? ClaimReviewApplyResult.Applied
                : ClaimReviewApplyResult.NoMatchingOpenRound;
        }

        Guid? by = Guid.TryParse(completedBy, out var parsed) ? parsed : null;
        string decision;
        if (outcome == ClaimReviewOutcomes.Approved)
        {
            if (by is null || by == order.Rep.UserId)
            {
                _logger.LogWarning("pre_order.outcome.approval_skipped PreOrderId={Id} reason={Reason}", order.Id, by is null ? "approver_unknown" : "sod");
                return ClaimReviewApplyResult.NoMatchingOpenRound;
            }

            decision = PreOrderDecisions.Approve;
        }
        else if (outcome == ClaimReviewOutcomes.Rejected)
        {
            decision = reasonCode == ChangesRequestedReason ? PreOrderDecisions.RequestChanges : PreOrderDecisions.Reject;
        }
        else
        {
            decision = PreOrderDecisions.RequestChanges; // cancelled / timed out: back to the rep
        }

        return await ApplyDecisionAsync(order, decision, by, reasonCode, PreOrderApprovalChannels.WorkCenter, completedAt, ct)
            ? ClaimReviewApplyResult.Applied
            : ClaimReviewApplyResult.NoMatchingOpenRound;
    }

    /// <summary>
    /// Reconcile-on-read (the event bus may be off): a pending order with an old enough round asks MOD-0023 for its
    /// outcome; a pending order whose approvers Platform could not resolve at submission is resolved again and, once they
    /// are known, its round is started. Fail-open — a read never breaks.
    /// </summary>
    public async Task<PreOrder> ReconcileAsync(PreOrder order, PreOrderVisibility visibility, CancellationToken ct)
    {
        if (order.Status != PreOrderStatuses.PendingApproval)
        {
            return order;
        }

        try
        {
            if (order.ApprovalRequirement is { FallbackLevel: "unresolved" } && visibility.IsOwner(order))
            {
                var managers = await _managers.GetAsync(order.Rep.UserId, ct);
                if (managers.Available && managers.Managers.Count > 0)
                {
                    var settings = await _c.SettingsAsync(order.TenantId, ct);
                    var expected = order.Version;
                    order.ApprovalRequirement = Requirement(order.ApprovalRequirement.Reasons, managers);
                    if (await RequestAsync(order, expected, settings, visibility, ct) is not null)
                    {
                        return await _c.Orders.GetByIdAsync(order.TenantId, order.Id, ct) ?? order;
                    }
                }

                return order;
            }

            if (order.Approval?.WorkflowInstanceId is not { } instanceId
                || order.Events.LastOrDefault(e => e.Type == PreOrderEventTypes.ApprovalRequested)?.At
                    > _c.Now.AddSeconds(-(_settings?.ReconcileAfterSeconds ?? PreOrderApprovalDefaults.ReconcileAfterSeconds)))
            {
                return order;
            }

            var states = await _workflow.GetInstancesByObjectsAsync(PreOrderApprovalDefaults.ObjectType, [order.Id.ToString("D")], ct);
            var state = states is not null && states.TryGetValue(order.Id.ToString("D"), out var instances)
                ? instances.FirstOrDefault(i => i.WorkflowInstanceId == instanceId)
                : null;
            if (state?.Outcome is not { } outcome || !ClaimReviewOutcomes.IsValid(outcome))
            {
                return order;
            }

            string? actionedBy = null;
            string? reasonCode = null;
            var tasks = await _workflow.GetTasksAsync([instanceId], ct);
            var last = tasks?.Where(t => t.WorkflowInstanceId == instanceId && !string.IsNullOrWhiteSpace(t.ActionedBy))
                .OrderByDescending(t => t.CompletedAt ?? DateTimeOffset.MinValue).FirstOrDefault();
            actionedBy = last?.ActionedBy;
            reasonCode = last?.ActionReasonCode;
            await ApplyOutcomeAsync(order.TenantId, order.Id, instanceId, outcome, actionedBy, reasonCode, state.CompletedAt ?? _c.Now, ct);
            return await _c.Orders.GetByIdAsync(order.TenantId, order.Id, ct) ?? order;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "pre_order.reconcile_failed PreOrderId={Id}", order.Id);
            return order;
        }
    }

    /// <summary>The link state for a token: valid | expired | consumed | superseded — or null (unknown token).</summary>
    public async Task<(PreOrderApprovalLink? Link, string State)> LinkStateAsync(Guid tenantId, string? token, PreOrder? order, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return (null, PreOrderApprovalLinkStates.Superseded);
        }

        var link = await _links.GetByHashAsync(tenantId, HashToken(token), ct);
        if (link is null)
        {
            return (null, PreOrderApprovalLinkStates.Superseded);
        }

        order ??= await _c.Orders.GetByIdAsync(tenantId, link.PreOrderId, ct);
        var state = link.ConsumedAt is not null ? PreOrderApprovalLinkStates.Consumed
            : link.SupersededAt is not null || order is null || order.Status != PreOrderStatuses.PendingApproval || order.SubmissionNo != link.SubmissionNo
                ? PreOrderApprovalLinkStates.Superseded
            : link.ExpiresAt <= _c.Now ? PreOrderApprovalLinkStates.Expired
            : PreOrderApprovalLinkStates.Valid;
        return (link, state);
    }

    public Task<bool> ConsumeAsync(PreOrderApprovalLink link, Guid userId, CancellationToken ct)
        => _links.TryConsumeAsync(link.TenantId, link.Id, userId, _c.Now, ct);

    private static string NewToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
