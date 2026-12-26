using System.Reflection;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.Approvals;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Queries;
using Diten.CrmService.Application.Features.ContentComposition.Claims;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories;
using Xunit;

namespace Diten.CrmService.Application.Tests;

/// <summary>
/// The shared approval flow on the four kinds that use it. Two people (or one double click) send the same draft at the same
/// moment: MOD-0023 answers both with the SAME instance (same idempotency key), one write wins. The loser must not add a
/// second round — it would stay open after the first one closes, and the old "approved" would then land on an edited draft.
/// </summary>
public sealed class WorkflowApprovalDoubleSubmitTests
{
    private const string Author = "author-1", First = "first-1", Second = "second-1", Approver = "approver-9";
    private const string InReview = "in_review", Draft = "draft";
    private static readonly Guid Tenant = PricingWorld.Tenant;

    public static TheoryData<string> Kinds => new() { "price-list", "pricing-rule", "objection", "exception" };

    // ── submit ───────────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(Kinds))]
    public Task The_second_of_two_submits_adds_no_round_and_is_409(string kind) => OnKind(kind,
        async race => await race.Loses(winner: (record, instance) =>
        {
            record.Status = InReview;
            record.ReviewRounds.Add(Round(instance));
        }, expectedStatus: InReview, expectedRounds: 1));

    /// <summary>The first submit's round has already closed and the record is a draft again: the status alone looks submittable.</summary>
    [Theory]
    [MemberData(nameof(Kinds))]
    public Task The_second_submit_adds_no_round_when_the_first_one_was_already_sent_back(string kind) => OnKind(kind,
        async race => await race.Loses(winner: (record, instance) =>
        {
            var round = Round(instance);
            round.Outcome = ClaimReviewOutcomes.Rejected;
            round.ClosedAt = DateTimeOffset.UtcNow;
            record.ReviewRounds.Add(round);
        }, expectedStatus: Draft, expectedRounds: 1));

    [Theory]
    [MemberData(nameof(Kinds))]
    public Task A_record_that_left_draft_meanwhile_is_not_pulled_into_review(string kind) => OnKind(kind,
        async race => await race.Loses(winner: (record, _) => record.Status = "closed-elsewhere", expectedStatus: "closed-elsewhere", expectedRounds: 0));

    /// <summary>What the retry is for: a concurrent EDIT of the draft still ends in one round.</summary>
    [Theory]
    [MemberData(nameof(Kinds))]
    public Task A_concurrent_edit_of_the_draft_still_submits_once(string kind) => OnKind(kind, async race => await race.WinsAfterAnEdit());

    // ── outcome ──────────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>A record left with a second open round by the old code: the approval is not applied again to the draft.</summary>
    [Theory]
    [MemberData(nameof(Kinds))]
    public async Task An_old_approval_never_lands_on_a_record_that_is_a_draft_again(string kind)
    {
        foreach (var (status, expected) in new[] { (Draft, ClaimReviewApplyResult.NoMatchingOpenRound), (InReview, ClaimReviewApplyResult.Applied) })
        {
            using var w = new PricingWorld();
            var instance = Guid.NewGuid();
            IWorkflowApprovable record;
            Func<string, Guid, Task<ClaimReviewApplyResult>> approve;
            if (kind is "price-list" or "pricing-rule")
            {
                var applier = w.Get<PricingApprovalOutcomeApplier>();
                approve = (type, id) => applier.ApplyAsync(Tenant, type, id, instance, ClaimReviewOutcomes.Approved, Approver, null, DateTimeOffset.UtcNow, default);
                record = kind == "price-list" ? DraftList(w) : New<PricingRule>();
                if (record is PricingRule rule)
                {
                    w.Rules.Store.Add(rule);
                }
            }
            else
            {
                record = kind == "objection" ? New<ObjectionResponse>() : New<VisitEvidenceException>();
                var applier = new WorkflowApprovalOutcomeApplier(OneRecord<IObjectionResponseRepository>.Of(record),
                    OneRecord<IVisitEvidenceExceptionRepository>.Of(record), OneRecord<IClaimRepository>.Of(record));
                approve = (type, id) => applier.ApplyAsync(Tenant, type, id, instance, ClaimReviewOutcomes.Approved, Approver, null, DateTimeOffset.UtcNow, default);
            }

            record.Status = status;
            record.ReviewRounds.Add(Round(instance));

            Assert.Equal(expected, await approve(KindOf(kind).ObjectType, record.Id));
            Assert.Equal(status == Draft, record.Status == Draft);
            Assert.Equal(status == Draft, record.ReviewRounds.Single().IsOpen()); // nothing written on the refused one
        }
    }

    /// <summary>The same through the read that used to publish it: the list stays a draft, whatever MOD-0023 reports.</summary>
    [Fact]
    public async Task Reading_an_edited_draft_with_a_leftover_round_does_not_publish_it()
    {
        using var w = new PricingWorld();
        var instance = Guid.NewGuid();
        var list = DraftList(w);
        var started = await w.Workflow.StartAsync(new ClaimWorkflowStartRequest("T", PricingApprovalKinds.PriceList.ObjectType, list.Id.ToString("D"),
            "ref", "key", new ClaimWorkflowDisplayContext("t", null, "crm", "/x", [])), default);
        instance = started.WorkflowInstanceId!.Value;
        w.Workflow.Complete(instance, ClaimReviewOutcomes.Approved);
        w.Workflow.Tasks.Clear();
        w.Workflow.Tasks.Add(new ClaimWorkflowTaskState(Guid.NewGuid(), instance, "stage-1", "step-1", "Approved", Approver, null, Approver, DateTimeOffset.UtcNow, null));
        var leftover = Round(instance);
        leftover.SubmittedAt = w.Clock.GetUtcNow().AddDays(-1);
        list.ReviewRounds.Add(leftover);

        var read = await w.Send(new GetPriceListByIdQuery(list.Id), First);

        Assert.True(read.IsSuccessful);
        Assert.NotEmpty(w.Workflow.ByObjectsCalls); // the reconcile did ask
        Assert.Equal(PriceListStatuses.Draft, w.Lists.Store.Single().Status);
        Assert.Null(w.Lists.Store.Single().PublishedAt);
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────────

    private static Task OnKind(string kind, Func<IRace, Task> run) => run(kind switch
    {
        "price-list" => new Race<PriceList>(KindOf(kind)),
        "pricing-rule" => new Race<PricingRule>(KindOf(kind)),
        "objection" => new Race<ObjectionResponse>(KindOf(kind)),
        _ => new Race<VisitEvidenceException>(KindOf(kind))
    });

    private static WorkflowApprovalKind KindOf(string kind) => kind switch
    {
        "price-list" => PricingApprovalKinds.PriceList,
        "pricing-rule" => PricingApprovalKinds.PricingRule,
        "objection" => WorkflowApprovalKind.ObjectionResponse,
        _ => WorkflowApprovalKind.VisitEvidenceException
    };

    private static ClaimReviewRound Round(Guid instance)
        => new() { WorkflowInstanceId = instance, RoundNo = 1, SubmittedAt = DateTimeOffset.UtcNow, SubmittedBy = First };

    private static T New<T>(Guid? id = null) where T : EntityBase, IWorkflowApprovable, new()
    {
        var record = new T { TenantId = Tenant, Status = Draft };
        if (id is { } same)
        {
            record.Id = same;
        }

        typeof(T).GetProperty("CreatedBy")!.SetValue(record, Author);
        return record;
    }

    private static PriceList DraftList(PricingWorld w)
    {
        var list = w.SeedPublishedList(PricingWorld.LeTr, "TR", "TRY", w.Today.AddDays(5), PricingWorld.TrPrices, 10m);
        list.Status = PriceListStatuses.Draft;
        list.PublishedBy = null;
        return list;
    }

    private interface IRace
    {
        Task Loses(Action<IWorkflowApprovable, Guid> winner, string expectedStatus, int expectedRounds);
        Task WinsAfterAnEdit();
    }

    /// <summary>Our first write always loses; what the store then holds is what the other writer stored.</summary>
    private sealed class Race<T>(WorkflowApprovalKind kind) : IRace, IWorkflowApprovalStore<T> where T : EntityBase, IWorkflowApprovable, new()
    {
        private readonly FakeClaimWorkflowClient _workflow = new();
        private readonly T _ours = New<T>();
        private T _stored = null!;
        private Action<T> _other = _ => { };
        private int _writes;

        public Task<T?> GetAsync(Guid tenantId, Guid id, CancellationToken ct) => Task.FromResult<T?>(_stored);

        public Task<bool> ReplaceAsync(T record, int expectedVersion, CancellationToken ct)
        {
            if (_writes++ > 0)
            {
                _stored = record;
                return Task.FromResult(true);
            }

            _stored = New<T>(_ours.Id);
            _other(_stored);
            return Task.FromResult(false);
        }

        private Task<Common.Models.Response<string>?> Submit()
            => new WorkflowApprovalFlow(_workflow, new FakeDecisionClient(_workflow), new SwitchActor(Second), null!)
                .SubmitAsync<T, string>(this, _ours, kind, "TEMPLATE", new ClaimWorkflowDisplayContext("t", null, "crm", "/x", []), InReview, default);

        public async Task Loses(Action<IWorkflowApprovable, Guid> winner, string expectedStatus, int expectedRounds)
        {
            _other = r => winner(r, _workflow.LastInstanceId);

            var result = await Submit();

            Assert.Equal(409, result?.StatusCode);
            Assert.Equal((1, expectedStatus, expectedRounds), (_writes, _stored.Status, _stored.ReviewRounds.Count));
        }

        public async Task WinsAfterAnEdit()
        {
            Assert.Null(await Submit());
            Assert.Equal((2, InReview, _workflow.LastInstanceId), (_writes, _stored.Status, _stored.ReviewRounds.Single().WorkflowInstanceId));
        }
    }

    /// <summary>A repository that holds one record: reads return it, a replace is accepted, a list is empty.</summary>
    public class OneRecord<TRepository> : DispatchProxy where TRepository : class
    {
        private object _record = null!;

        internal static TRepository Of(object record)
        {
            var proxy = Create<TRepository, OneRecord<TRepository>>();
            ((OneRecord<TRepository>)(object)proxy)._record = record;
            return proxy;
        }

        protected override object? Invoke(MethodInfo? method, object?[]? args) => method!.Name switch
        {
            "GetByIdAsync" => typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(method.ReturnType.GenericTypeArguments[0]).Invoke(null, [_record]),
            "ReplaceAsync" => Task.FromResult(true),
            "ListByResourceAsync" => Task.FromResult<IReadOnlyList<VisitEvidenceException>>([]),
            _ => throw new NotSupportedException(method.Name)
        };
    }
}
