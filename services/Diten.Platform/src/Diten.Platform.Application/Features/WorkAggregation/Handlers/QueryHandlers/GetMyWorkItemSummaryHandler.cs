using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using MediatR;

namespace Diten.Platform.Application.Features.WorkAggregation.Handlers.QueryHandlers;

/// <summary>
/// MOD-0024-FU01 §4.4 — the numbers the unfiltered screen shows, over the same board the list and the page read.
///
/// <para><b>One universe.</b> Every count is over the items the reader has NOT snoozed; what they snoozed is counted once,
/// in <c>Snoozed</c>, and nowhere else. So the counts add up, whoever adds them:
/// Σ Segments = Tabs[islerim]; Σ NormalizedStatuses = Σ Tabs; Σ SlaStates = Σ Tabs − Tabs[history];
/// Σ Tabs + Snoozed = the board.</para>
///
/// <para><b>A value outside its vocabulary is counted under an existing key</b>, never skipped and never given a key of
/// its own — a consumer sees the keys the contract names and no others, and the sums above still hold. An SLA state that
/// is missing or unknown is <c>no-sla</c>; a normalized status that is missing or unknown is <c>Pending</c>, because an
/// item whose status says nothing is work not known to have started. Only a remote module can send one: the bridge passes
/// its values through, and the screen drops such an item whole as breaking the contract — there, and only there, these
/// numbers are one higher than the screen's.</para>
/// </summary>
public sealed class GetMyWorkItemSummaryHandler
    : IRequestHandler<GetMyWorkItemSummaryQuery, Response<WorkItemSummaryDto>>
{
    private readonly WorkItemBoardCollector _collector;

    public GetMyWorkItemSummaryHandler(WorkItemBoardCollector collector)
    {
        _collector = collector;
    }

    public async Task<Response<WorkItemSummaryDto>> Handle(GetMyWorkItemSummaryQuery request, CancellationToken ct)
    {
        var board = await _collector.CollectAsync(
            request.IsPlatformActor, request.GrantedPermissions, request.Scope, ct);

        var counted = board.Items.Where(item => !IsSnoozed(item)).ToList();

        return Response<WorkItemSummaryDto>.Success(
            new WorkItemSummaryDto(
                Tabs: Count(WorkItemContract.Tabs, counted.Select(item => item.Tab)),
                Segments: Count(
                    WorkItemContract.Segments,
                    counted.Where(item => item.Tab == WorkItemContract.TabMine).Select(item => item.Segment)),
                NormalizedStatuses: Count(
                    WorkItemContract.NormalizedStatuses,
                    counted.Select(item => item.NormalizedStatus),
                    otherwise: WorkItemContract.StatusPending),
                SlaStates: Count(
                    WorkItemContract.SlaStates,
                    counted.Where(item => item.Tab != WorkItemContract.TabHistory).Select(item => item.SlaState),
                    otherwise: WorkItemContract.SlaNoSla),
                Snoozed: board.Items.Count - counted.Count,
                UnavailableSources: board.UnavailableSources),
            correlationId: request.CorrelationId);
    }

    // A snooze takes work off the two tabs the reader works from. In the other three it hides nothing, so the item is
    // counted there. A snooze that ran out is not sent by its provider: a value is a live snooze.
    private static bool IsSnoozed(WorkItemProjectionDto item)
        => item.Tab is WorkItemContract.TabInbox or WorkItemContract.TabMine && item.Personal?.SnoozedUntil is not null;

    /// <summary>How many of each key, zero included. A value that is none of them counts as <paramref name="otherwise"/>.</summary>
    private static IReadOnlyDictionary<string, int> Count(
        IReadOnlyList<string> keys, IEnumerable<string?> values, string? otherwise = null)
    {
        var counts = keys.ToDictionary(key => key, _ => 0, StringComparer.Ordinal);
        foreach (var value in values)
        {
            var key = value is not null && counts.ContainsKey(value) ? value : otherwise;
            counts[key ?? throw new InvalidOperationException($"'{value}' is not one of the server's own codes.")]++;
        }

        return counts;
    }
}
