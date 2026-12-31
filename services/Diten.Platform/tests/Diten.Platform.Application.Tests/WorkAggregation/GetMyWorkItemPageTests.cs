using System.Text;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Behaviors;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Features.WorkAggregation.Handlers.QueryHandlers;
using Diten.Platform.Application.Features.WorkAggregation.Providers;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using Diten.Platform.Application.Features.WorkAggregation.Validators;
using FluentValidation;
using Xunit;
using static Diten.Platform.Application.Tests.WorkAggregation.WorkItemSamples;

namespace Diten.Platform.Application.Tests.WorkAggregation;

/// <summary>
/// MOD-0024-FU01 §3.2 / §4.3 — the page, through the production validation behaviour, validator, handler and collector.
/// Only the providers are scripted.
/// </summary>
public sealed class GetMyWorkItemPageTests
{
    private static readonly DateTimeOffset Day = new(2026, 11, 20, 9, 0, 0, TimeSpan.Zero);

    // ── AC-3 — the page size ─────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(null, 25)]
    [InlineData("1", 1)]
    [InlineData("25", 25)]
    public async Task A_page_holds_the_number_of_items_asked_for_and_25_when_none_is(string? asked, int expected)
    {
        var page = await Page(Query() with { PageSize = asked }, new ScriptedProvider("alpha", Many(30)));

        Assert.Equal(expected, page.PageSize);
        Assert.Equal(expected, page.Items.Count);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("26")]
    [InlineData("-1")]
    [InlineData("+5")]
    [InlineData("2.5")]
    [InlineData("many")]
    [InlineData("")]
    [InlineData("99999999999")]
    public async Task Any_other_page_size_is_refused_before_a_provider_is_asked(string asked)
        => await AssertRefused(Query() with { PageSize = asked }, WorkAggregationReasonCodes.PageSizeInvalid);

    // ── AC-4 — walking the pages ─────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Sixty_items_arrive_as_25_25_10_whole_and_once_in_the_contracts_order()
    {
        // Two sources in the "wrong" order, seven items due at one instant across both, and some with no due date.
        var beta = Enumerable.Range(0, 30)
            .Select(i => Item($"b{29 - i:D2}", "beta", i < 4 ? Day : i % 6 == 0 ? null : Day.AddHours(i))).ToArray();
        var alpha = Enumerable.Range(0, 30)
            .Select(i => Item($"a{29 - i:D2}", "alpha", i < 3 ? Day : i % 7 == 0 ? null : Day.AddHours(i))).ToArray();
        var expected = beta.Concat(alpha)
            .OrderBy(x => x.DueAt is null).ThenBy(x => x.DueAt)
            .ThenBy(x => x.Source.ProviderCode, StringComparer.Ordinal).ThenBy(x => x.Id, StringComparer.Ordinal)
            .Select(x => x.Id).ToList();

        var pages = await Walk(Query(), new ScriptedProvider("beta", beta), new ScriptedProvider("alpha", alpha));

        Assert.Equal([25, 25, 10], pages.Select(p => p.Items.Count));
        Assert.Equal(expected, pages.SelectMany(p => p.Items).Select(x => x.Id));
        Assert.Equal([true, true, false], pages.Select(p => p.NextCursor is not null));
    }

    [Fact]
    public async Task Items_due_at_the_same_instant_keep_one_order_even_when_the_source_answers_in_another()
    {
        // The tie-break is what keeps this true: each request, the source hands the same items over in a new order.
        var items = Enumerable.Range(0, 9).Select(i => Item($"i{i}", dueAt: Day)).ToArray();
        var provider = new ScriptedProvider("alpha", (call, _) =>
            Task.FromResult<IReadOnlyList<WorkItemProjectionDto>>(items.Skip(call).Concat(items.Take(call)).Reverse().ToList()));

        var pages = await Walk(Query() with { PageSize = "2" }, provider);

        Assert.Equal(items.Select(x => x.Id), pages.SelectMany(p => p.Items).Select(x => x.Id));
    }

    [Fact]
    public async Task A_full_last_page_offers_no_further_page()
    {
        var pages = await Walk(Query() with { PageSize = "5" }, new ScriptedProvider("alpha", Many(10)));

        Assert.Equal([5, 5], pages.Select(p => p.Items.Count));
    }

    [Fact]
    public async Task An_item_that_leaves_between_two_pages_hides_none_of_the_others()
    {
        // Why the cursor is a position and not an offset: with an offset, "i3" would slide into the page already read.
        var items = Many(6);
        var provider = new ScriptedProvider("alpha", (call, _) =>
            Task.FromResult<IReadOnlyList<WorkItemProjectionDto>>(call == 1 ? items : items.Skip(1).ToArray()));

        var pages = await Walk(Query() with { PageSize = "3" }, provider);

        Assert.Equal(items.Select(x => x.Id), pages.SelectMany(p => p.Items).Select(x => x.Id));
    }

    // ── AC-5 — the filters ───────────────────────────────────────────────────────────────────────────────────

    public static TheoryData<string, string?, string?, string?, string?, string?, string> FilterCases() => new()
    {
        // name, tab, status, segment, slaRiskOnly, dueBefore → ids
        { "nothing", null, null, null, null, null, "active,done,invite,late,parked,planned,pool" },
        { "tab", "islerim", null, null, null, null, "active,late,parked,planned" },
        { "tab, any letter case", "HAVUZ", null, null, null, null, "pool" },
        { "history tab", "history", null, null, null, null, "done" },
        { "status", null, "Pending", null, null, null, "invite,late,planned,pool" },
        { "status, any letter case", null, "inprogress", null, null, null, "active" },
        { "segment", "islerim", null, "planli", null, null, "planned" },
        { "waiting segment", "islerim", null, "Bekleyen", null, null, "parked" },
        { "at risk", null, null, null, "true", null, "active,late" },
        { "at risk = false filters nothing", null, null, null, "false", null, "active,done,invite,late,parked,planned,pool" },
        { "due before", null, null, null, null, "2026-11-20T09:00:00Z", "late" },
        { "due before, one tick later takes the item due exactly then", null, null, null, null, "2026-11-20T09:00:00.0000001Z", "active,late" },
        { "due before, stated in another offset", null, null, null, null, "2026-11-20T12:00:00+03:00", "late" },
        { "tab + status", "islerim", "Pending", null, null, null, "late,planned" },
        { "tab + at risk", "islerim", null, null, "true", null, "active,late" },
        { "tab + due before", "islerim", null, null, null, "2026-11-21T09:00:00Z", "active,late" },
        { "status + segment", "islerim", "Pending", "aktif", null, null, "late" },
        { "status + at risk", null, "Pending", null, "true", null, "late" },
        { "status + due before", null, "InProgress", null, null, "2026-11-21T09:00:00Z", "active" },
        { "segment + at risk", "islerim", null, "aktif", "true", null, "active,late" },
        { "segment + due before", "islerim", null, "aktif", null, "2026-11-20T09:00:00Z", "late" },
        { "at risk + due before", null, null, null, "true", "2026-11-20T09:00:00Z", "late" }
    };

    [Theory]
    [MemberData(nameof(FilterCases))]
    public async Task Each_filter_alone_and_in_pairs_returns_exactly_what_satisfies_it(
        string name, string? tab, string? status, string? segment, string? slaRiskOnly, string? dueBefore, string expected)
    {
        var page = await Page(
            Query() with { Tab = tab, Status = status, Segment = segment, SlaRiskOnly = slaRiskOnly, DueBefore = dueBefore },
            FilterBoard());

        Assert.True(
            expected == string.Join(',', page.Items.Select(x => x.Id).Order(StringComparer.Ordinal)),
            $"{name}: {string.Join(',', page.Items.Select(x => x.Id))}");
    }

    public static TheoryData<string, GetMyWorkItemPageQuery> RefusedFilters() => new()
    {
        { "unknown tab", Query() with { Tab = "outbox" } },
        { "empty tab", Query() with { Tab = "" } },
        { "two tabs", Query() with { Tab = "inbox,havuz" } },
        { "unknown status", Query() with { Status = "Open" } },
        { "unknown segment", Query() with { Tab = "islerim", Segment = "later" } },
        { "segment of another tab", Query() with { Tab = "inbox", Segment = "aktif" } },
        { "segment without a tab", Query() with { Segment = "aktif" } },
        { "at risk is not a flag", Query() with { SlaRiskOnly = "1" } },
        { "due before is a date without a time", Query() with { DueBefore = "2026-11-20" } },
        { "due before has no offset", Query() with { DueBefore = "2026-11-20T09:00:00" } },
        { "due before is not a date", Query() with { DueBefore = "2026-13-40T09:00:00Z" } },
        { "due before in a local format", Query() with { DueBefore = "20.11.2026 09:00 +03:00" } }
    };

    [Theory]
    [MemberData(nameof(RefusedFilters))]
    public async Task A_filter_that_cannot_be_read_is_refused_before_a_provider_is_asked(
        string name, GetMyWorkItemPageQuery query)
    {
        Assert.NotEmpty(name);
        await AssertRefused(query, WorkAggregationReasonCodes.FilterInvalid);
    }

    // ── AC-6 — the cursor ────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("")]
    [InlineData("not a cursor")]
    [InlineData("%%%")]
    [InlineData("e30")]                          // {}
    [InlineData("bnVsbA")]                       // null
    [InlineData("W10")]                          // []
    public async Task A_cursor_that_cannot_be_read_is_refused(string cursor)
        => await AssertRefused(Query() with { Cursor = cursor }, WorkAggregationReasonCodes.CursorInvalid);

    [Theory]
    [InlineData("\"v\":1", "\"v\":2")]
    [InlineData("\"p\":\"alpha\"", "\"p\":null")]
    [InlineData("\"d\":", "\"d\":-")]
    public async Task A_cursor_of_another_generation_or_with_an_impossible_position_is_refused(string from, string to)
    {
        var cursor = Rewrite(await FirstCursor(Query()), from, to);

        await AssertRefused(Query() with { PageSize = "2", Cursor = cursor }, WorkAggregationReasonCodes.CursorInvalid);
    }

    public static TheoryData<string, GetMyWorkItemPageQuery> OtherQuestions() => new()
    {
        { "tab", Query() with { Tab = "islerim" } },
        { "status", Query() with { Status = "Pending" } },
        { "segment", Query() with { Tab = "islerim", Segment = "aktif" } },
        { "at risk", Query() with { SlaRiskOnly = "true" } },
        { "due before", Query() with { DueBefore = "2030-01-01T00:00:00Z" } },
        { "scope", Query() with { Scope = WorkItemScope.Team } }
    };

    [Theory]
    [MemberData(nameof(OtherQuestions))]
    public async Task A_cursor_from_another_question_is_refused_rather_than_answered_with_a_wrong_page(
        string name, GetMyWorkItemPageQuery query)
    {
        Assert.NotEmpty(name);
        var cursor = await FirstCursor(Query());

        await AssertRefused(query with { Cursor = cursor }, WorkAggregationReasonCodes.CursorInvalid);
    }

    [Fact]
    public async Task A_cursor_may_be_continued_with_another_page_size_and_an_equivalent_spelling()
    {
        var items = Many(6);
        var cursor = await FirstCursor(
            Query() with { Tab = "islerim", DueBefore = "2030-01-01T03:00:00+03:00" }, items);

        var rest = await Page(
            Query() with { Tab = "ISLERIM", DueBefore = "2030-01-01T00:00:00Z", PageSize = "25", Cursor = cursor },
            new ScriptedProvider("alpha", items));

        Assert.Equal(items.Skip(2).Select(x => x.Id), rest.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task A_cursor_whose_position_was_edited_is_answered_with_the_callers_own_items_from_there()
    {
        // §4.3 — not signed on purpose: it is a valid question about another place in the caller's own list.
        var items = Many(6);
        var cursor = Rewrite(await FirstCursor(Query(), items), "\"i\":\"i001\"", "\"i\":\"i0010\"");

        var page = await Page(Query() with { Cursor = cursor }, new ScriptedProvider("alpha", items));

        Assert.NotEmpty(page.Items);
        Assert.Empty(page.Items.Select(x => x.Id).Except(items.Select(x => x.Id)));
    }

    // ── AC-8a — a source that does not answer ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_page_names_the_source_that_failed_and_the_one_that_ran_out_of_time()
    {
        var failed = await Page(Query(), Broken("broken"), new ScriptedProvider("alpha", Many(1)));
        var late = await Page(
            Query(), TimeSpan.Zero,
            new ScriptedProvider("slow", async (_, ct) =>
            {
                await Task.Delay(Timeout.Infinite, ct);
                return [];
            }),
            new ScriptedProvider("alpha", Many(1)));

        Assert.Equal(
            ("broken", WorkAggregationUnavailableReasonCodes.Error),
            Named(Assert.Single(failed.UnavailableSources)));
        Assert.Single(failed.Items);
        Assert.Equal(
            ("slow", WorkAggregationUnavailableReasonCodes.Timeout),
            Named(Assert.Single(late.UnavailableSources)));
        Assert.Single(late.Items);
    }

    [Fact]
    public async Task A_source_down_only_for_page_1_is_named_there_and_a_fresh_walk_returns_everything()
    {
        // The recovered source's items sort BEFORE the cursor, so this walk cannot show them: page 1 has to say so.
        var recovered = new ScriptedProvider("alpha", (call, _) => call == 1
            ? throw new InvalidOperationException("The source is down.")
            : Task.FromResult<IReadOnlyList<WorkItemProjectionDto>>([Item("early", "alpha", Day.AddDays(-9))]));
        var steady = new ScriptedProvider("beta", Many(4, "beta"));

        var first = await Walk(Query() with { PageSize = "3" }, recovered, steady);
        var again = await Walk(Query() with { PageSize = "3" }, recovered, steady);

        Assert.Equal(2, first.Count);
        Assert.Equal("alpha", Assert.Single(first[0].UnavailableSources).ProviderCode);
        Assert.Empty(first[1].UnavailableSources);
        Assert.DoesNotContain(first.SelectMany(p => p.Items), x => x.Id == "early");
        Assert.All(again, p => Assert.Empty(p.UnavailableSources));
        Assert.Equal(5, again.SelectMany(p => p.Items).Select(x => x.Id).Distinct().Count());
    }

    // ── AC-21 — one round of calls ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task One_page_asks_each_source_exactly_once()
    {
        var alpha = new ScriptedProvider("alpha", Many(40));
        var beta = new ScriptedProvider("beta", Many(3, "beta"));

        await Page(Query(), alpha, beta);

        Assert.Equal((1, 1), (alpha.Calls, beta.Calls));
    }

    // ── the page does not hide what the reader snoozed ───────────────────────────────────────────────────────

    [Fact]
    public async Task A_snoozed_item_is_on_the_page_carrying_its_snooze_as_it_is_on_the_board()
    {
        var snoozed = Item("snoozed", dueAt: Day) with { Personal = new WorkItemPersonalDto(Day.AddDays(3), Pinned: false, Notes: []) };

        var page = await Page(Query(), new ScriptedProvider("alpha", snoozed));

        Assert.Equal(Day.AddDays(3), Assert.Single(page.Items).Personal!.SnoozedUntil);
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────

    private static GetMyWorkItemPageQuery Query() => new(IsPlatformActor: true, new HashSet<string>(), "corr");

    private static WorkItemProjectionDto[] Many(int count, string provider = "alpha")
        => Enumerable.Range(0, count).Select(i => Item($"i{i:D3}", provider, Day.AddHours(i))).ToArray();

    private static ScriptedProvider Broken(string code)
        => new(code, (_, _) => throw new InvalidOperationException("The source is down."));

    /// <summary>One item of every kind the filters tell apart; "active" is due exactly at <see cref="Day"/>.</summary>
    private static ScriptedProvider FilterBoard() => new("alpha",
        Item("late", dueAt: Day.AddDays(-2)) with { SlaState = "overdue" },
        Item("active", dueAt: Day) with { NormalizedStatus = "InProgress", TaskLifecycle = "InProgress", SlaState = "due-soon" },
        Item("planned", dueAt: Day.AddDays(5)) with { TaskLifecycle = "Planned", SlaState = "on-track" },
        Item("parked") with { NormalizedStatus = "Waiting", TaskLifecycle = "Waiting", SlaState = "no-sla" },
        Item("pool", dueAt: Day.AddDays(9)) with { AdmissionState = "pendingClaim" },
        Item("invite", dueAt: Day.AddDays(9)) with
        {
            WorkIntent = "meetingInvite", AdmissionState = "notApplicable", TaskLifecycle = "notApplicable", SlaState = "on-track"
        },
        Item("done", dueAt: Day.AddDays(9)) with { NormalizedStatus = "Done", TaskLifecycle = "Done" });

    private static (string, string) Named(WorkItemUnavailableSourceDto source) => (source.ProviderCode, source.ReasonCode);

    private static Task<WorkItemPageDto> Page(GetMyWorkItemPageQuery query, params IWorkItemProvider[] providers)
        => Page(query, TimeSpan.FromSeconds(30), providers);

    private static async Task<WorkItemPageDto> Page(
        GetMyWorkItemPageQuery query, TimeSpan budget, params IWorkItemProvider[] providers)
    {
        var handler = new GetMyWorkItemPageHandler(Collector(budget, providers));
        var response = await new ValidationBehavior<GetMyWorkItemPageQuery, Response<WorkItemPageDto>>(
                [new GetMyWorkItemPageValidator()])
            .Handle(query, () => handler.Handle(query, CancellationToken.None), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal("corr", response.CorrelationId);
        return response.Data!;
    }

    private static async Task<List<WorkItemPageDto>> Walk(
        GetMyWorkItemPageQuery query, params IWorkItemProvider[] providers)
    {
        var pages = new List<WorkItemPageDto>();
        do
        {
            pages.Add(await Page(query with { Cursor = pages.LastOrDefault()?.NextCursor }, providers));
            Assert.True(pages.Count <= 100, "The walk does not end.");
        }
        while (pages[^1].NextCursor is not null);

        return pages;
    }

    /// <summary>The cursor after the first two items of the question.</summary>
    private static async Task<string> FirstCursor(GetMyWorkItemPageQuery query, WorkItemProjectionDto[]? items = null)
    {
        var page = await Page(query with { PageSize = "2" }, new ScriptedProvider("alpha", items ?? Many(6)));
        Assert.NotNull(page.NextCursor);
        return page.NextCursor!;
    }

    private static string Rewrite(string cursor, string from, string to)
    {
        var base64 = cursor.Replace('-', '+').Replace('_', '/');
        var json = Encoding.UTF8.GetString(
            Convert.FromBase64String(base64.PadRight((base64.Length + 3) / 4 * 4, '=')));
        Assert.Contains(from, json);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(json.Replace(from, to)))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    private static async Task AssertRefused(GetMyWorkItemPageQuery query, string reasonCode)
    {
        var provider = new ScriptedProvider("alpha", Many(6));

        var refusal = await Assert.ThrowsAsync<ValidationException>(() => Page(query, provider));

        Assert.Equal([reasonCode], refusal.Errors.Select(e => e.ErrorCode).Distinct());
        Assert.Equal(0, provider.Calls);
    }
}
