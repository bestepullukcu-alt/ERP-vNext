using System.Reflection;
using System.Text.Json;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Commands;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Application.Features.ContentComposition.Claims;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Infrastructure.Eventing;
using Diten.Platform.Application.Contracts.Eventing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Driver;
using Xunit;
using static Diten.CrmService.Application.Tests.Commercial.Pricing.SellerWorld;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU04 DL-1 — four eyes on every price list: whoever touched a price never decides, one list per owner and day, the
/// owner's distributor and the items are the ones that were sent; and what happens to the list when one of them is not (§4.6.2).
/// The real pipeline on the real Mongo stores; the moments between two requests are injected at the store / the workflow.
/// </summary>
[Collection("pricing-mongo")]
public sealed class PriceListSellerApprovalTests(PricingMongo mongo) : IDisposable
{
    private const string Second = "user-second";
    private const string Third = "user-third";
    private readonly SellerWorld _w = new(mongo);

    public void Dispose() => _w.Dispose();

    /// <summary>§4.6.2, first two rows: the list stays in review with its round open.</summary>
    private async Task StillInReview(Guid id, int decisionCalls = 0)
    {
        var list = await _w.Stored(id);
        Assert.Equal(PriceListStatuses.InReview, list.Status);
        Assert.NotNull(list.OpenRound());
        Assert.Equal(decisionCalls, _w.P.Decisions.Calls.Count);
    }

    /// <summary>§4.6.2, last row: a draft again, the round closed with the reason.</summary>
    private async Task ReturnedToDraft(Guid id, string reason)
    {
        var list = await _w.Stored(id);
        Assert.Equal(PriceListStatuses.Draft, list.Status);
        Assert.Null(list.OpenRound());
        Assert.Equal(reason, list.ReviewRounds[^1].ReasonCode);
    }

    // ── one list per owner, distributor and first day ────────────────────────────────────────────────────

    [Fact]
    public async Task AC7_a_second_list_of_the_same_owner_and_day_is_refused_when_sent_and_when_approved()
    {
        var distributor = await _w.Account();
        var day = _w.Today.AddDays(5);
        var sent = await _w.InReview(distributor, day);
        var draft = await _w.Draft(distributor, day);
        await _w.Seed(distributor, distributor, day);

        Assert.Equal((PricingErrors.PriceListOverlap, 409), Answer(await _w.Submit(draft.Id)));
        Assert.Equal((PricingErrors.PriceListOverlap, 409), Answer(await _w.Decide(sent.Id)));
        await StillInReview(sent.Id);
    }

    [Fact]
    public async Task AC7_other_owners_and_the_earlier_distributor_of_the_same_depot_do_not_overlap()
    {
        var before = await _w.Account();
        var now = await _w.Account();
        var depot = await _w.Account("wholesaler", now);
        var day = _w.Today.AddDays(5);
        await _w.Seed(null, null, day);
        await _w.Seed(before, before, day);
        await _w.Seed(depot, before, day);

        foreach (var owner in new[] { depot, now })
        {
            var list = await _w.InReview(owner, day);
            Assert.Equal(PriceListStatuses.Published, Ok(await _w.Decide(list.Id)).Status);
        }

        var own = await _w.Draft(null, day);
        Assert.Equal((PricingErrors.PriceListOverlap, 409), Answer(await _w.Submit(own.Id)));
    }

    /// <summary>Two approvals at the same moment: the other list is published after this one's own overlap check.</summary>
    private async Task<(Guid Refused, Guid Winner)> TwoAtOnce(DateOnly day)
    {
        var distributor = await _w.Account();
        var winner = await _w.InReview(distributor, day);
        var refused = await _w.InReview(distributor, day);
        _w.Lists.BeforeReplace = async list =>
        {
            if (list.Id != refused.Id || list.Status != PriceListStatuses.Published)
            {
                return false;
            }

            Assert.Equal(ClaimReviewApplyResult.Applied, await _w.ApproveByEvent(winner.Id));
            return true;
        };
        return (refused.Id, winner.Id);
    }

    [Fact]
    public async Task AC7_AC40_two_approvals_at_the_same_moment_leave_one_published_list_and_a_409()
    {
        var day = _w.Today.AddDays(5);
        var (refused, winner) = await TwoAtOnce(day);

        var response = await _w.Decide(refused);

        Assert.Equal((PricingErrors.PriceListOverlap, 409), Answer(response));
        await ReturnedToDraft(refused, PricingErrors.PriceListOverlap);
        Assert.Equal(PriceListStatuses.Published, (await _w.Stored(winner)).Status);
        Assert.Single(await mongo.Db.GetCollection<PriceList>("commercial_price_lists").Find(l => l.Status == PriceListStatuses.Published).ToListAsync());
    }

    [Fact]
    public async Task AC40_an_event_approval_the_index_refuses_does_not_leave_the_list_in_review()
    {
        var (refused, _) = await TwoAtOnce(_w.Today.AddDays(5));

        Assert.Equal(ClaimReviewApplyResult.Applied, await _w.ApproveByEvent(refused));

        await ReturnedToDraft(refused, PricingErrors.PriceListOverlap);
    }

    /// <summary>Another write first takes one of the two attempts; then the unique index refuses: the list is still answered.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC40_a_version_conflict_before_the_index_refuses_does_not_leave_the_list_in_review(bool byEvent)
    {
        var (refused, winner) = await TwoAtOnce(_w.Today.AddDays(5));
        var publishTheOther = _w.Lists.BeforeReplace!;
        var conflicts = 0;
        _w.Lists.BeforeReplace = async list =>
        {
            if (list.Id == refused && list.Status == PriceListStatuses.Published && conflicts++ == 0)
            {
                await _w.Lists.Touch(refused);
                return false;
            }

            return await publishTheOther(list);
        };

        if (byEvent)
        {
            Assert.Equal(ClaimReviewApplyResult.Applied, await _w.ApproveByEvent(refused));
        }
        else
        {
            Assert.Equal((PricingErrors.PriceListOverlap, 409), Answer(await _w.Decide(refused)));
        }

        Assert.Equal(2, conflicts);
        await ReturnedToDraft(refused, PricingErrors.PriceListOverlap);
        Assert.Equal(PriceListStatuses.Published, (await _w.Stored(winner)).Status);
    }

    // ── whoever touched a price never decides ──────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC13_somebody_who_changed_a_price_in_between_cannot_decide(bool ofDistributor)
    {
        Guid? owner = ofDistributor ? await _w.Account() : null;
        var draft = await _w.Draft(owner, _w.Today.AddDays(5));
        var tut = (await _w.StoredItems(draft.Id)).Single(i => i.SkuCode == "LS-TUT");
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit([Item("TUT", 90m, tut.Id)])), Second));
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "Last word")), PricingWorld.Marketing));

        var sent = Ok(await _w.Submit(draft.Id));
        Assert.Equal(PriceListStatuses.InReview, sent.Status);       // our team's list waits for the second person too

        Assert.Equal((PricingErrors.PriceListSod, 403), Answer(await _w.Decide(draft.Id, actor: Second)));
        await StillInReview(draft.Id);
        Assert.Equal(ClaimReviewApplyResult.Applied, await _w.ApproveByEvent(draft.Id, Second));
        await ReturnedToDraft(draft.Id, PricingErrors.PriceListSod);

        Ok(await _w.Submit(draft.Id));
        Assert.Equal(PriceListStatuses.Published, Ok(await _w.Decide(draft.Id)).Status);
    }

    /// <summary>The people stay on the list when it comes back to draft: returned by the approver, or refused when the approval is
    /// applied. Sent again unchanged, the one who changed a price still cannot decide.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC13_somebody_who_changed_a_price_cannot_decide_after_the_list_came_back_either(bool returned)
    {
        var draft = await _w.Draft(await _w.Account(), _w.Today.AddDays(5));
        var tut = (await _w.StoredItems(draft.Id)).Single(i => i.SkuCode == "LS-TUT");
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit([Item("TUT", 90m, tut.Id)])), Second));
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "Last word")), PricingWorld.Marketing));
        Ok(await _w.Submit(draft.Id));
        if (returned)
        {
            Assert.Equal(PriceListStatuses.Draft, Ok(await _w.Decide(draft.Id, "return")).Status);
        }
        else
        {
            await ChangeItems(draft.Id, "changed");
            await _w.ApproveByEvent(draft.Id);
            await ReturnedToDraft(draft.Id, PricingErrors.PriceListItemsChanged);
        }

        var callsBefore = _w.P.Decisions.Calls.Count;
        Ok(await _w.Submit(draft.Id));

        Assert.Equal((PricingErrors.PriceListSod, 403), Answer(await _w.Decide(draft.Id, actor: Second)));
        await StillInReview(draft.Id, callsBefore);
        Assert.Equal(ClaimReviewApplyResult.Applied, await _w.ApproveByEvent(draft.Id, Second));
        await ReturnedToDraft(draft.Id, PricingErrors.PriceListSod);
    }

    private Task Legacy(Guid id, UpdateDefinition<PriceList>? more = null)
    {
        var strip = Builders<PriceList>.Update.Unset(l => l.ContributorIds);
        return mongo.Db.GetCollection<PriceList>("commercial_price_lists")
            .UpdateOneAsync(l => l.Id == id, more is null ? strip : Builders<PriceList>.Update.Combine(strip, more));
    }

    /// <summary>A draft from before the field existed: the next save would overwrite its last editor, so that person is kept.</summary>
    [Theory]
    [InlineData("form")]
    [InlineData("add")]
    [InlineData("change")]
    [InlineData("remove")]
    public async Task AC13_the_last_editor_of_an_earlier_draft_is_kept_by_the_next_save(string save)
    {
        var draft = await _w.Draft(await _w.Account(), _w.Today.AddDays(5));
        var tut = (await _w.StoredItems(draft.Id)).Single(i => i.SkuCode == "LS-TUT");
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit([Item("TUT", 90m, tut.Id)])), Second));
        await Legacy(draft.Id);
        Assert.Null((await _w.Stored(draft.Id)).ContributorIds);

        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, save switch
        {
            "add" => Edit([Item("URO", 5m)]),
            "change" => Edit([Item("TUT", 80m, tut.Id)]),
            "remove" => Edit(remove: [tut.Id]),
            _ => Edit(name: "Renamed")
        }), PricingWorld.Marketing));

        Assert.Equal([Second, PricingWorld.Marketing], (await _w.Stored(draft.Id)).ContributorIds);
        Ok(await _w.Submit(draft.Id));
        Assert.Equal((PricingErrors.PriceListSod, 403), Answer(await _w.Decide(draft.Id, actor: Second)));
        await StillInReview(draft.Id);
    }

    [Theory]
    [InlineData(null, PricingWorld.Marketing, new[] { PricingWorld.Marketing, Second })]                    // never edited: its author
    [InlineData(" ", PricingWorld.Marketing, new[] { PricingWorld.Marketing, Second })]
    [InlineData(null, null, new[] { Second })]
    [InlineData("script:mod0156-fu04-distributor-recompute", PricingWorld.Marketing, new[] { Second })]    // a script is not a person
    public async Task AC13_an_earlier_draft_without_a_last_editor_keeps_its_author_and_never_a_script(string? updatedBy, string? createdBy, string[] expected)
    {
        var draft = await _w.Draft(await _w.Account(), _w.Today.AddDays(5));
        await Legacy(draft.Id, Builders<PriceList>.Update.Set(l => l.UpdatedBy, updatedBy).Set(l => l.CreatedBy, createdBy));

        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "Renamed")), Second));

        Assert.Equal(expected, (await _w.Stored(draft.Id)).ContributorIds);
    }

    [Fact]
    public async Task AC13_somebody_who_only_removed_an_item_cannot_decide()
    {
        var draft = await _w.Draft(await _w.Account(), _w.Today.AddDays(5));
        var alm = (await _w.StoredItems(draft.Id)).Single(i => i.SkuCode == "LS-ALM");
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(remove: [alm.Id])), Second));
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "Last word")), PricingWorld.Marketing));
        Ok(await _w.Submit(draft.Id));

        Assert.Equal((PricingErrors.PriceListSod, 403), Answer(await _w.Decide(draft.Id, actor: Second)));
        Assert.Equal([PricingWorld.Marketing, Second], (await _w.Stored(draft.Id)).ContributorIds);
    }

    [Fact]
    public async Task AC13_the_person_is_recorded_even_when_the_write_after_the_items_is_refused()
    {
        var draft = await _w.Draft(await _w.Account(), _w.Today.AddDays(5));
        var writes = 0;
        _w.Lists.BeforeReplace = async list =>
        {
            if (++writes < 2)
            {
                return false;
            }

            await _w.Lists.Touch(list.Id);       // between the items and the write of the item count
            return true;
        };

        var response = await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit([Item("URO", 5m)])), Second);

        Assert.Equal(409, response.StatusCode);
        Assert.Contains(await _w.StoredItems(draft.Id), i => i.SkuCode == "LS-URO");
        Assert.Contains(Second, (await _w.Stored(draft.Id)).ContributorIds!);
    }

    [Fact]
    public async Task AC13_no_item_changes_when_the_person_cannot_be_recorded()
    {
        var draft = await _w.Draft(await _w.Account(), _w.Today.AddDays(5));
        var before = (await _w.StoredItems(draft.Id)).Select(i => (i.Id, i.Version, i.PharmacistPurchasePrice)).Order().ToList();
        _w.Lists.BeforeReplace = async list =>
        {
            await _w.Lists.Touch(list.Id);
            return true;
        };
        var tut = (await _w.StoredItems(draft.Id)).Single(i => i.SkuCode == "LS-TUT");

        var response = await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit([Item("URO", 5m), Item("TUT", 1m, tut.Id)])), Second);

        Assert.Equal(409, response.StatusCode);
        Assert.Equal(before, (await _w.StoredItems(draft.Id)).Select(i => (i.Id, i.Version, i.PharmacistPurchasePrice)).Order());
    }

    [Fact]
    public async Task AC13_a_new_version_starts_with_its_own_author_only()
    {
        var distributor = await _w.Account();
        var source = await _w.Seed(distributor, distributor, _w.Today.AddDays(-9));
        source.ContributorIds = [Third];
        Assert.True(await _w.Lists.Inner.ReplaceAsync(source, source.Version, default));

        var version = Ok(await _w.P.Send(new CreatePriceListVersionCommand(source.Id, new PriceListVersionInput(null, _w.Today.AddDays(9), null)), Second));

        Assert.Equal([Second], (await _w.Stored(version.Id)).ContributorIds);
    }

    // ── the owner's distributor changed (§4.1, §4.6.2) ───────────────────────────────────────────────────

    private async Task<(Guid Depot, Func<Task> Change)> Changing(bool gone)
    {
        var before = await _w.Account();
        var after = await _w.Account();
        var depot = await _w.Account("wholesaler", before);
        return (depot, gone ? () => _w.DeleteAccount(depot) : () => _w.MoveTo(depot, after));
    }

    private static string Reason(bool gone) => gone ? PricingErrors.PriceListSellerInvalid : PricingErrors.PriceListSellerChanged;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC39_a_changed_distributor_stops_the_submission(bool gone)
    {
        var (depot, change) = await Changing(gone);
        var draft = await _w.Draft(depot, _w.Today.AddDays(5));
        await change();

        Assert.Equal((Reason(gone), 409), Answer(await _w.Submit(draft.Id)));

        var list = await _w.Stored(draft.Id);
        Assert.Equal((PriceListStatuses.Draft, 0, 0), (list.Status, list.ReviewRounds.Count, _w.P.Workflow.Starts.Count));
        if (!gone)
        {
            Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "Saved again")), PricingWorld.Marketing));
            Ok(await _w.Submit(draft.Id));
            Assert.Equal(PriceListStatuses.Published, Ok(await _w.Decide(draft.Id)).Status);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC39_the_decision_endpoint_refuses_before_the_workflow_and_a_return_makes_it_a_draft(bool gone)
    {
        var (depot, change) = await Changing(gone);
        var list = await _w.InReview(depot, _w.Today.AddDays(5));
        await change();

        Assert.Equal((Reason(gone), 409), Answer(await _w.Decide(list.Id)));
        await StillInReview(list.Id);

        Assert.Equal(PriceListStatuses.Draft, Ok(await _w.Decide(list.Id, "return")).Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC39_an_approval_from_the_workflow_returns_the_list_to_draft(bool gone)
    {
        var (depot, change) = await Changing(gone);
        var list = await _w.InReview(depot, _w.Today.AddDays(5));
        await change();

        Assert.Equal(ClaimReviewApplyResult.Applied, await _w.ApproveByEvent(list.Id));

        await ReturnedToDraft(list.Id, Reason(gone));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC39_a_change_after_the_first_check_is_still_a_409(bool gone)
    {
        var (depot, change) = await Changing(gone);
        var list = await _w.InReview(depot, _w.Today.AddDays(5));
        _w.P.Decisions.OnDecide = change;

        Assert.Equal((Reason(gone), 409), Answer(await _w.Decide(list.Id)));

        await ReturnedToDraft(list.Id, Reason(gone));
    }

    /// <summary>The depot starts to sell in its own name while its list is in review: its parent is emptied, or it is linked as a
    /// sub-distributor. It is another distributor than the one the list was sent for.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC39_a_depot_that_became_its_own_distributor_stops_the_approval_on_every_way(bool parentEmptied)
    {
        async Task<(Guid List, Func<Task> Change)> Sent()
        {
            var distributor = await _w.Account();
            var depot = await _w.Account("wholesaler", distributor);
            var list = await _w.InReview(depot, _w.Today.AddDays(5));
            Assert.Equal(distributor, list.DistributorAccountId);
            return (list.Id, async () =>
            {
                await (parentEmptied ? _w.MoveTo(depot, null) : _w.Link(depot, distributor));
                Assert.Equal(depot, (await _w.P.Get<SellerResolver>().ResolveAsync(Tenant, depot, default)).DistributorAccountId);
            });
        }

        var first = await Sent();
        await first.Change();
        Assert.Equal((PricingErrors.PriceListSellerChanged, 409), Answer(await _w.Decide(first.List)));
        await StillInReview(first.List);
        Assert.Equal(ClaimReviewApplyResult.Applied, await _w.ApproveByEvent(first.List));
        await ReturnedToDraft(first.List, PricingErrors.PriceListSellerChanged);

        var second = await Sent();
        _w.P.Decisions.OnDecide = second.Change;
        Assert.Equal((PricingErrors.PriceListSellerChanged, 409), Answer(await _w.Decide(second.List)));
        await ReturnedToDraft(second.List, PricingErrors.PriceListSellerChanged);
    }

    [Fact]
    public async Task AC39_an_owner_in_a_cycle_is_an_invalid_owner()
    {
        var parent = await _w.Account();
        var depot = await _w.Account("wholesaler", parent);
        var draft = await _w.Draft(depot, _w.Today.AddDays(5));
        var sent = await _w.InReview(depot, _w.Today.AddDays(6));
        await _w.MoveTo(parent, depot);

        Assert.Equal((PricingErrors.PriceListSellerInvalid, 409), Answer(await _w.Submit(draft.Id)));
        Assert.Equal((PricingErrors.PriceListSellerInvalid, 409), Answer(await _w.Decide(sent.Id)));
        await _w.ApproveByEvent(sent.Id);
        await ReturnedToDraft(sent.Id, PricingErrors.PriceListSellerInvalid);
    }

    [Fact]
    public async Task AC39_a_new_version_finds_the_distributor_again()
    {
        var before = await _w.Account();
        var after = await _w.Account();
        var depot = await _w.Account("wholesaler", before);
        var source = await _w.Seed(depot, before, _w.Today.AddDays(-9));
        await _w.MoveTo(depot, after);

        var version = Ok(await _w.P.Send(new CreatePriceListVersionCommand(source.Id, new PriceListVersionInput(null, _w.Today.AddDays(9), null)), PricingWorld.Marketing));

        Assert.Equal(after, version.DistributorAccountId);
    }

    [Fact]
    public async Task AC39_an_approval_is_neither_applied_nor_refused_while_the_accounts_cannot_be_read()
    {
        var distributor = await _w.Account();
        var list = await _w.InReview(distributor, _w.Today.AddDays(5));
        _w.Accounts.Down = true;
        Assert.Equal((PricingErrors.AccountDataUnavailable, 503), Answer(await _w.Decide(list.Id)));
        await StillInReview(list.Id);

        _w.Accounts.Down = false;
        _w.P.Decisions.OnDecide = () =>
        {
            _w.Accounts.Down = true;
            return Task.CompletedTask;
        };
        Assert.Equal((PricingErrors.PriceListApprovalPending, 409), Answer(await _w.Decide(list.Id)));   // MOD-0023 has it: not "nothing changed"
        await StillInReview(list.Id, decisionCalls: 1);

        _w.Accounts.Down = false;
        Assert.Equal(ClaimReviewApplyResult.Applied, await _w.ApproveByEvent(list.Id));
        Assert.Equal(PriceListStatuses.Published, (await _w.Stored(list.Id)).Status);
    }

    [Fact]
    public async Task F2_an_approval_that_keeps_losing_to_other_writes_is_recorded_and_waiting()
    {
        var list = await _w.InReview(await _w.Account(), _w.Today.AddDays(5));
        _w.P.Decisions.OnDecide = () =>
        {
            _w.Lists.BeforeReplace = async record =>
            {
                if (record.Status != PriceListStatuses.InReview)
                {
                    await _w.Lists.Touch(record.Id);                       // before every write that would publish the list
                }

                return false;
            };
            return Task.CompletedTask;
        };

        Assert.Equal((PricingErrors.PriceListApprovalPending, 409), Answer(await _w.Decide(list.Id)));

        await StillInReview(list.Id, decisionCalls: 1);
    }

    /// <summary>The approval waits because the accounts could not be read; whoever opens the list next publishes it.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task F5_an_approval_that_waited_for_the_accounts_is_published_by_the_next_read(bool byDecision)
    {
        var list = await _w.InReview(await _w.Account(), _w.Today.AddDays(5));
        var instance = (await _w.Stored(list.Id)).ReviewRounds[^1].WorkflowInstanceId;
        if (byDecision)
        {
            _w.P.Decisions.OnDecide = () =>
            {
                _w.Accounts.Down = true;
                return Task.CompletedTask;
            };
            await _w.Decide(list.Id);
        }
        else
        {
            _w.Accounts.Down = true;
            await Consume(list.Id, instance);
            _w.P.Workflow.Complete(instance, ClaimReviewOutcomes.Approved);
        }

        await StillInReview(list.Id, byDecision ? 1 : 0);
        _w.P.Workflow.Tasks.Clear();
        _w.P.Workflow.Tasks.Add(new ClaimWorkflowTaskState(Guid.NewGuid(), instance, "stage-1", "step-1", "Approved", null, PricingWorld.SalesOps, null, null, null));
        _w.P.Clock.Now = DateTimeOffset.UtcNow.AddMinutes(5);               // the round carries the machine's time
        await _w.Read(list.Id);
        await StillInReview(list.Id, byDecision ? 1 : 0);                   // still unreadable: a read changes nothing

        _w.Accounts.Down = false;
        Assert.Equal(PriceListStatuses.Published, Ok(await _w.Read(list.Id)).Status);

        var stored = await _w.Stored(list.Id);
        Assert.Equal((PriceListStatuses.Published, PricingWorld.SalesOps), (stored.Status, stored.PublishedBy));
        Assert.Null(stored.OpenRound());
    }

    // ── the refusals through the real event consumer (§4.6.2, last row) ──────────────────────────────────

    /// <summary>MOD-0023's completion event as it arrives from the broker, twice.</summary>
    private async Task Consume(Guid id, Guid instance)
    {
        var consumer = new ClaimWorkflowOutcomeConsumer(
            new ClaimReviewOutcomeApplier(DispatchProxy.Create<IClaimRepository, ThrowingProxy>(), new EmptyCountryVersionRepo()),
            _inbox, NullLogger<ClaimWorkflowOutcomeConsumer>.Instance, pricingApplier: _w.P.Get<PricingApprovalOutcomeApplier>());
        var payload = JsonSerializer.Serialize(new
        {
            tenantId = Tenant, workflowInstanceId = instance, objectType = PricingApprovalKinds.PriceList.ObjectType, objectId = id.ToString("D"),
            outcome = ClaimReviewOutcomes.Approved, completedAt = _w.P.Clock.GetUtcNow(), completedBy = PricingWorld.SalesOps
        });
        var message = new EventTransportMessage(Guid.NewGuid(), ClaimWorkflowOutcomeConsumer.CompletedEventName, 1, Guid.NewGuid(), null, Tenant,
            "Diten.Platform", _w.P.Clock.GetUtcNow(), payload);
        await consumer.ConsumeAsync(message);
        await consumer.ConsumeAsync(message);
    }

    private readonly Inbox _inbox = new();

    private sealed class Inbox : ICrmEventInboxRepository
    {
        private readonly HashSet<Guid> _seen = new();
        public Task<bool> TryInsertAsync(Guid eventId, string eventName, Guid tenantId, CancellationToken ct = default) => Task.FromResult(_seen.Add(eventId));
    }

    [Theory]
    [InlineData(PricingErrors.PriceListSellerChanged)]
    [InlineData(PricingErrors.PriceListSellerInvalid)]
    [InlineData(PricingErrors.PriceListItemsChanged)]
    [InlineData(PricingErrors.PriceListOverlap)]
    [InlineData(PricingErrors.PriceListSod)]
    public async Task F5_the_completion_event_returns_the_list_to_draft_with_the_reason(string reason)
    {
        var (depot, change) = await Changing(reason == PricingErrors.PriceListSellerInvalid);
        var list = await _w.InReview(depot, _w.Today.AddDays(5));
        switch (reason)
        {
            case PricingErrors.PriceListItemsChanged:
                await ChangeItems(list.Id, "changed");
                break;
            case PricingErrors.PriceListOverlap:
                await _w.Seed(depot, (await _w.Stored(list.Id)).DistributorAccountId, _w.Today.AddDays(5));
                break;
            case PricingErrors.PriceListSod:
                var touched = await _w.Stored(list.Id);
                touched.AddContributor(PricingWorld.SalesOps);
                Assert.True(await _w.Lists.Inner.ReplaceAsync(touched, touched.Version, default));
                break;
            default:
                await change();
                break;
        }

        await Consume(list.Id, (await _w.Stored(list.Id)).ReviewRounds[^1].WorkflowInstanceId);

        await ReturnedToDraft(list.Id, reason);
        Assert.Single(_w.P.Log.Store, e => e.EntityId == list.Id && e.Action == PricingChangeActions.Refused);
    }

    // ── the items changed after the list was sent (§4.1, §4.6.2) ─────────────────────────────────────────

    /// <summary>A write that reaches the items of a list in review (its writer checked the list while it was a draft).</summary>
    private async Task ChangeItems(Guid listId, string change)
    {
        var item = (await _w.StoredItems(listId)).First();
        switch (change)
        {
            case "added":
                await _w.Items.InsertAsync(new PriceListItem
                {
                    TenantId = Tenant, PriceListId = listId, SkuId = PricingWorld.Sku("URO"), SkuCode = "LS-URO", PharmacistPurchasePrice = 1m, VatRate = 10m
                }, default);
                return;
            case "removed":
                item.IsDeleted = true;
                break;
            default:
                item.PharmacistPurchasePrice = 1m;
                break;
        }

        Assert.True(await _w.Items.ReplaceAsync(item, item.Version, default));
    }

    [Theory]
    [InlineData("added", true)]
    [InlineData("changed", true)]
    [InlineData("removed", true)]
    [InlineData("added", false)]
    [InlineData("changed", false)]
    [InlineData("removed", false)]
    public async Task AC42_a_changed_item_stops_the_approval_on_every_way(string change, bool ofDistributor)
    {
        Guid? distributor = ofDistributor ? await _w.Account() : null;      // our company's list is judged the same way
        var first = await _w.InReview(distributor, _w.Today.AddDays(5));
        await ChangeItems(first.Id, change);
        Assert.Equal((PricingErrors.PriceListItemsChanged, 409), Answer(await _w.Decide(first.Id)));
        await StillInReview(first.Id);
        await _w.ApproveByEvent(first.Id);
        await ReturnedToDraft(first.Id, PricingErrors.PriceListItemsChanged);

        var second = await _w.InReview(distributor, _w.Today.AddDays(6));
        _w.P.Decisions.OnDecide = () => ChangeItems(second.Id, change);
        Assert.Equal((PricingErrors.PriceListItemsChanged, 409), Answer(await _w.Decide(second.Id)));
        await ReturnedToDraft(second.Id, PricingErrors.PriceListItemsChanged);

        Ok(await _w.Submit(second.Id));                                // sent again as it is now: a new digest
        Assert.Equal(PriceListStatuses.Published, Ok(await _w.Decide(second.Id)).Status);
    }

    [Fact]
    public async Task AC42_a_list_sent_before_the_digest_existed_is_not_compared()
    {
        var list = await _w.InReview(null, _w.Today.AddDays(5));
        await mongo.Db.GetCollection<PriceList>("commercial_price_lists")
            .UpdateOneAsync(l => l.Id == list.Id, Builders<PriceList>.Update.Unset(l => l.SubmittedItems).Unset(l => l.ContributorIds));
        await ChangeItems(list.Id, "changed");

        Assert.Equal(PriceListStatuses.Published, Ok(await _w.Decide(list.Id)).Status);
        Assert.Null((await _w.Stored(list.Id)).SubmittedItems);
    }

    [Fact]
    public async Task AC42_the_digest_is_written_when_the_submission_is_retried()
    {
        var draft = await _w.Draft(await _w.Account(), _w.Today.AddDays(5));
        _w.Lists.BeforeReplace = async list =>
        {
            await _w.Lists.Touch(list.Id);
            return true;
        };

        Ok(await _w.Submit(draft.Id));

        var stored = await _w.Stored(draft.Id);
        Assert.Equal((1, PriceListItemsDigest.Of(await _w.StoredItems(draft.Id))), (stored.SubmittedItems?.RoundNo, stored.SubmittedItems?.Hash));
        await ChangeItems(draft.Id, "changed");
        Assert.Equal((PricingErrors.PriceListItemsChanged, 409), Answer(await _w.Decide(draft.Id)));
    }

    [Fact]
    public async Task AC42_no_item_is_written_when_the_list_is_sent_while_MDM_is_read()
    {
        var draft = await _w.Draft(await _w.Account(), _w.Today.AddDays(5));
        var before = (await _w.StoredItems(draft.Id)).Select(i => (i.Id, i.Version)).Order().ToList();
        _w.P.Skus.OnRead = async () =>
        {
            Ok(await _w.Submit(draft.Id));
            _w.P.Actor.ActorName = Second;
        };

        var response = await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit([Item("URO", 5m)])), Second);

        Assert.Equal(409, response.StatusCode);
        Assert.Equal(before, (await _w.StoredItems(draft.Id)).Select(i => (i.Id, i.Version)).Order());
        Assert.Equal(PriceListStatuses.Published, Ok(await _w.Decide(draft.Id)).Status);
    }

    [Fact]
    public async Task AC42_a_list_emptied_after_the_first_check_answers_with_the_reason_of_its_round()
    {
        var list = await _w.InReview(null, _w.Today.AddDays(5));
        _w.P.Decisions.OnDecide = async () =>
        {
            foreach (var item in await _w.StoredItems(list.Id))
            {
                item.IsDeleted = true;
                Assert.True(await _w.Items.ReplaceAsync(item, item.Version, default));
            }
        };

        Assert.Equal((PricingErrors.PriceListEmpty, 409), Answer(await _w.Decide(list.Id)));

        await ReturnedToDraft(list.Id, PricingErrors.PriceListEmpty);
    }

    [Fact]
    public async Task AC42_two_submissions_at_the_same_moment_leave_one_round_one_line_and_a_409()
    {
        var workflow = new SameInstanceWorkflow();
        using var w = new SellerWorld(mongo, services => services.AddSingleton<IClaimWorkflowClient>(workflow));
        var draft = await w.Draft(await w.Account(), w.Today.AddDays(5));
        Response<PriceListDto>? other = null;
        w.Lists.BeforeReplace = async list =>
        {
            if (list.Status != PriceListStatuses.InReview)
            {
                return false;
            }

            w.Lists.BeforeReplace = null;
            other = await w.Submit(draft.Id, Second);
            return true;
        };

        var response = await w.Submit(draft.Id);

        Ok(other!);
        Assert.Equal(409, response.StatusCode);
        Assert.Single((await w.Stored(draft.Id)).ReviewRounds);
        Assert.Single(w.P.Log.Store, e => e.EntityId == draft.Id && e.Action == PricingChangeActions.Submitted);
    }

    [Fact]
    public async Task AC42_a_refused_and_saved_draft_is_never_published_by_a_read()
    {
        var draft = await _w.InReview(await _w.Account(), _w.Today.AddDays(5));
        await ChangeItems(draft.Id, "changed");
        await _w.ApproveByEvent(draft.Id);
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "Saved")), PricingWorld.Marketing));

        // even with a round left open by hand (what two submissions left behind before the shared fix)
        var list = await _w.Stored(draft.Id);
        list.SubmittedItems = null;                                    // the status alone must stop it, not the digest
        var instance = list.ReviewRounds[0].WorkflowInstanceId;
        list.ReviewRounds.Add(new ClaimReviewRound { WorkflowInstanceId = instance, RoundNo = 2, SubmittedBy = PricingWorld.Marketing, SubmittedAt = _w.P.Clock.GetUtcNow().AddHours(-1) });
        Assert.True(await _w.Lists.Inner.ReplaceAsync(list, list.Version, default));
        _w.P.Workflow.Complete(instance, ClaimReviewOutcomes.Approved);
        _w.P.Workflow.Tasks.Clear();
        _w.P.Workflow.Tasks.Add(new ClaimWorkflowTaskState(Guid.NewGuid(), instance, "stage-1", "step-1", "Approved", null, PricingWorld.SalesOps, null, null, null));

        Assert.Equal(PriceListStatuses.Draft, Ok(await _w.Read(draft.Id)).Status);
        Assert.Equal(PriceListStatuses.Draft, Assert.Single(Ok(await _w.Page()).Items).Status);
        Assert.Equal(ClaimReviewApplyResult.NoMatchingOpenRound, await _w.ApproveByEvent(draft.Id));
        Assert.Equal(PriceListStatuses.Draft, (await _w.Stored(draft.Id)).Status);
    }

    /// <summary>MOD-0023's idempotency: the same key starts the same instance.</summary>
    private sealed class SameInstanceWorkflow : IClaimWorkflowClient
    {
        private readonly FakeClaimWorkflowClient _inner = new();
        private readonly Dictionary<string, ClaimWorkflowStartResult> _started = new();

        public async Task<ClaimWorkflowStartResult> StartAsync(ClaimWorkflowStartRequest request, CancellationToken ct)
            => _started.TryGetValue(request.IdempotencyKey, out var known) ? known : _started[request.IdempotencyKey] = await _inner.StartAsync(request, ct);

        public Task<IReadOnlyDictionary<string, IReadOnlyList<ClaimWorkflowInstanceState>>?> GetInstancesByObjectsAsync(string objectType, IReadOnlyList<string> objectIds, CancellationToken ct)
            => _inner.GetInstancesByObjectsAsync(objectType, objectIds, ct);

        public Task<IReadOnlyList<ClaimWorkflowTaskState>?> GetTasksAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct) => _inner.GetTasksAsync(ids, ct);

        public Task<ClaimWorkflowCallOutcome> CancelTaskAsync(Guid taskId, string actorId, string reasonCode, string idempotencyKey, CancellationToken ct)
            => _inner.CancelTaskAsync(taskId, actorId, reasonCode, idempotencyKey, ct);
    }
}
