using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using MediatR;

namespace Diten.Platform.Application.Features.WorkAggregation.Handlers.QueryHandlers;

/// <summary>
/// MOD-0024-FU01 §3.2 — one page of the caller's board. The board is collected once, whole, exactly as
/// <see cref="GetMyWorkItemsHandler"/> collects it; the page is cut from it in memory (K-FU01-3), so paging bounds the
/// answer's size, not the providers' cost.
/// </summary>
public sealed class GetMyWorkItemPageHandler
    : IRequestHandler<GetMyWorkItemPageQuery, Response<WorkItemPageDto>>
{
    private readonly WorkItemBoardCollector _collector;

    public GetMyWorkItemPageHandler(WorkItemBoardCollector collector)
    {
        _collector = collector;
    }

    public async Task<Response<WorkItemPageDto>> Handle(GetMyWorkItemPageQuery request, CancellationToken ct)
    {
        // GetMyWorkItemPageValidator refuses these before this handler is reached; a request that skipped it must not
        // be answered as if it had asked for something else.
        WorkItemPageCursor? cursor = null;
        if (!WorkItemPageFilter.TryRead(request, out var filter)
            || (request.Cursor is not null && !WorkItemPageCursor.TryRead(request.Cursor, filter, out cursor)))
        {
            throw new InvalidOperationException("The page request was not validated.");
        }

        var board = await _collector.CollectAsync(
            request.IsPlatformActor, request.GrantedPermissions, request.Scope, ct);

        // One more than the page holds: whether it arrives is what decides that there is a next page.
        var window = board.Items
            .Where(filter.Admits)
            .Select(item => (Key: WorkItemPageCursor.SortKey.Of(item), Item: item))
            .Where(row => cursor is null || row.Key.CompareTo(cursor.Position) > 0)
            .OrderBy(row => row.Key)
            .Select(row => row.Item)
            .Take(filter.PageSize + 1)
            .ToList();

        var items = window.Take(filter.PageSize).ToList();
        var next = window.Count > items.Count ? WorkItemPageCursor.After(items[^1], filter).Encode() : null;

        return Response<WorkItemPageDto>.Success(
            new WorkItemPageDto(items, next, filter.PageSize, board.UnavailableSources),
            correlationId: request.CorrelationId);
    }
}
