using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Features.WorkAggregation.Handlers.QueryHandlers;
using Diten.Platform.Application.Features.WorkAggregation.Providers;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Xunit;
using static Diten.Platform.Application.Tests.WorkAggregation.WorkItemSamples;

namespace Diten.Platform.Application.Tests.WorkAggregation;

/// <summary>MOD-0024-FU01 §4.4 / AC-7, AC-8b, AC-21 — the counts, over the production collector and handlers.</summary>
public sealed class GetMyWorkItemSummaryTests
{
    private static readonly DateTimeOffset Tomorrow = new(2026, 11, 21, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Every_count_is_over_what_the_reader_has_not_snoozed()
    {
        var summary = await Summary(Board());

        AssertCounts(summary.Tabs, ("inbox", 3), ("islerim", 7), ("havuz", 1), ("baslattiklarim", 1), ("history", 1));
        AssertCounts(summary.Segments, ("aktif", 5), ("bekleyen", 1), ("planli", 1));
        AssertCounts(
            summary.NormalizedStatuses,
            ("Pending", 10), ("InProgress", 1), ("Waiting", 1), ("Done", 1), ("Cancelled", 0));
        AssertCounts(summary.SlaStates, ("overdue", 2), ("due-soon", 1), ("on-track", 2), ("no-sla", 7));
        Assert.Equal(6, summary.Snoozed);
    }

    [Fact]
    public async Task The_counts_add_up_to_each_other_and_to_the_board()
    {
        var items = Board();

        var summary = await Summary(items);

        var tabs = summary.Tabs.Values.Sum();
        Assert.Equal(summary.Tabs["islerim"], summary.Segments.Values.Sum());
        Assert.Equal(tabs, summary.NormalizedStatuses.Values.Sum());
        Assert.Equal(tabs - summary.Tabs["history"], summary.SlaStates.Values.Sum());
        Assert.Equal(items.Length, tabs + summary.Snoozed);
    }

    [Fact]
    public async Task Each_tab_counts_what_its_pages_hold_apart_from_the_snoozed_ones()
    {
        var items = Board();

        var summary = await Summary(items);

        foreach (var tab in WorkItemContract.Tabs)
        {
            var page = await new GetMyWorkItemPageHandler(Collector(new ScriptedProvider("alpha", items))).Handle(
                new GetMyWorkItemPageQuery(true, new HashSet<string>(), "corr", Tab: tab), CancellationToken.None);
            var shown = page.Data!.Items.Count(i =>
                tab is not ("inbox" or "islerim") || i.Personal?.SnoozedUntil is null);
            Assert.Null(page.Data.NextCursor);
            Assert.True(shown == summary.Tabs[tab], $"{tab}: page {shown}, summary {summary.Tabs[tab]}");
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("escalated")]
    [InlineData("Overdue")]
    public async Task An_sla_state_nobody_sent_or_nobody_knows_is_no_sla_and_adds_no_key(string? sent)
    {
        var summary = await Summary(Item("remote") with { SlaState = sent });

        AssertCounts(summary.SlaStates, ("overdue", 0), ("due-soon", 0), ("on-track", 0), ("no-sla", 1));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("OnHold")]
    public async Task A_status_nobody_knows_is_counted_as_pending_and_adds_no_key(string? sent)
    {
        // F-30 — the bridge passes a remote module's status through unchecked, so this can arrive.
        var summary = await Summary(Item("remote") with { NormalizedStatus = sent! });

        AssertCounts(
            summary.NormalizedStatuses,
            ("Pending", 1), ("InProgress", 0), ("Waiting", 0), ("Done", 0), ("Cancelled", 0));
        Assert.Equal(1, summary.Tabs["islerim"]);
    }

    [Fact]
    public async Task An_empty_board_still_names_every_key()
    {
        var summary = await Summary();

        Assert.Equal(WorkItemContract.Tabs, summary.Tabs.Keys);
        Assert.Equal(WorkItemContract.Segments, summary.Segments.Keys);
        Assert.Equal(WorkItemContract.NormalizedStatuses, summary.NormalizedStatuses.Keys);
        Assert.Equal(WorkItemContract.SlaStates, summary.SlaStates.Keys);
        Assert.Equal(0, summary.Tabs.Values.Sum() + summary.Snoozed);
    }

    [Fact]
    public async Task The_sources_that_did_not_answer_are_named_and_only_the_rest_is_counted()
    {
        var alpha = new ScriptedProvider("alpha", Item("one"), Item("two"));

        var failed = await Summary(TimeSpan.FromSeconds(30), alpha,
            new ScriptedProvider("broken", (_, _) => throw new InvalidOperationException("The source is down.")));
        var late = await Summary(TimeSpan.Zero, alpha,
            new ScriptedProvider("slow", async (_, ct) =>
            {
                await Task.Delay(Timeout.Infinite, ct);
                return [];
            }));

        Assert.Equal(
            [new WorkItemUnavailableSourceDto("broken", WorkAggregationUnavailableReasonCodes.Error)],
            failed.UnavailableSources);
        Assert.Equal(2, failed.Tabs["islerim"]);
        Assert.Equal(
            [new WorkItemUnavailableSourceDto("slow", WorkAggregationUnavailableReasonCodes.Timeout)],
            late.UnavailableSources);
        Assert.Equal(2, late.Tabs["islerim"]);
    }

    [Fact]
    public async Task One_summary_asks_each_source_exactly_once()
    {
        var alpha = new ScriptedProvider("alpha", Board());
        var beta = new ScriptedProvider("beta");

        await Summary(TimeSpan.FromSeconds(30), alpha, beta);

        Assert.Equal((1, 1), (alpha.Calls, beta.Calls));
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-7's board: every segment and every SLA state has one item the reader snoozed and at least one they did not,
    /// plus open remote items with no SLA state and with one nobody knows. 13 counted, 6 snoozed.
    /// </summary>
    private static WorkItemProjectionDto[] Board() =>
    [
        Item("active-overdue") with { NormalizedStatus = "InProgress", TaskLifecycle = "InProgress", SlaState = "overdue" },
        Item("active-soon") with { SlaState = "due-soon" },
        Item("active-none") with { SlaState = "no-sla" },
        Item("planned-track") with { TaskLifecycle = "Planned", SlaState = "on-track" },
        Item("waiting-none") with { NormalizedStatus = "Waiting", TaskLifecycle = "Waiting", SlaState = "no-sla" },
        Item("remote-silent"),
        Item("remote-unknown") with { SlaState = "escalated" },
        Item("inbox-overdue") with { AdmissionState = "pendingAcceptance", SlaState = "overdue" },
        Item("inbox-invite") with { WorkIntent = "meetingInvite", AdmissionState = "notApplicable", SlaState = "on-track" },
        Item("inbox-question") with { WorkIntent = "inquiry", AdmissionState = "notApplicable", SlaState = "no-sla" },
        // Outside the two working tabs a snooze hides nothing: these three are counted where they are.
        Snoozed(Item("pool")) with { AdmissionState = "pendingClaim", SlaState = "no-sla" },
        Snoozed(Item("sent")) with { ViewerRelation = "initiator", SlaState = "no-sla" },
        Snoozed(Item("closed")) with { NormalizedStatus = "Done", TaskLifecycle = "Done" },

        Snoozed(Item("z-active-overdue")) with { SlaState = "overdue" },
        Snoozed(Item("z-active-soon")) with { SlaState = "due-soon" },
        Snoozed(Item("z-planned-track")) with { TaskLifecycle = "Planned", SlaState = "on-track" },
        Snoozed(Item("z-waiting-none")) with { NormalizedStatus = "Waiting", TaskLifecycle = "Waiting", SlaState = "no-sla" },
        Snoozed(Item("z-inbox")) with { AdmissionState = "pendingAcceptance", SlaState = "overdue" },
        Snoozed(Item("z-invite")) with { WorkIntent = "meetingInvite", AdmissionState = "notApplicable", SlaState = "on-track" }
    ];

    private static WorkItemProjectionDto Snoozed(WorkItemProjectionDto item)
        => item with { Personal = new WorkItemPersonalDto(Tomorrow, Pinned: false, Notes: []) };

    private static Task<WorkItemSummaryDto> Summary(params WorkItemProjectionDto[] items)
        => Summary(TimeSpan.FromSeconds(30), new ScriptedProvider("alpha", items));

    private static async Task<WorkItemSummaryDto> Summary(TimeSpan budget, params IWorkItemProvider[] providers)
    {
        var response = await new GetMyWorkItemSummaryHandler(Collector(budget, providers)).Handle(
            new GetMyWorkItemSummaryQuery(true, new HashSet<string>(), "corr"), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal("corr", response.CorrelationId);
        return response.Data!;
    }

    private static void AssertCounts(
        IReadOnlyDictionary<string, int> actual, params (string Key, int Count)[] expected)
        => Assert.Equal(
            expected.OrderBy(x => x.Key, StringComparer.Ordinal),
            actual.Select(x => (x.Key, x.Value)).OrderBy(x => x.Key, StringComparer.Ordinal));
}
