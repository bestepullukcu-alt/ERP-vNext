using Diten.ProcurementService.Application.Features.Grn.Queries;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using GoodsReceiptEntity = Diten.ProcurementService.Domain.Entities.GoodsReceipt;

namespace Diten.ProcurementService.Application.Features.Grn.Handlers.QueryHandlers;

/// <summary>GetGrnList (pack §3). Repository Tenant + LegalEntity + IsDeleted=false ile filtreler (sızıntı yok).</summary>
public sealed class GetGrnListHandler : IRequestHandler<GetGrnListQuery, Response<GrnListResultDto>>
{
    private const int PageSize = 50;

    private readonly IGrnRepository _repository;

    public GetGrnListHandler(IGrnRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<GrnListResultDto>> Handle(GetGrnListQuery request, CancellationToken cancellationToken)
    {
        var entities = await _repository.GetAllAsync(request.PoId, request.Status, cancellationToken);

        var ordered = entities
            .OrderBy(x => x.GrnId, StringComparer.Ordinal)
            .ToList();

        IEnumerable<GoodsReceiptEntity> page = ordered;
        if (!string.IsNullOrWhiteSpace(request.Cursor))
        {
            page = ordered.Where(x => string.CompareOrdinal(x.GrnId, request.Cursor) > 0);
        }

        var pageList = page.Take(PageSize + 1).ToList();
        var hasMore = pageList.Count > PageSize;
        var items = pageList.Take(PageSize).Select(GrnMapping.ToDto).ToList();
        var nextCursor = hasMore ? pageList[PageSize - 1].GrnId : null;

        var result = new GrnListResultDto(items, nextCursor, GrnContract.Version);
        return Response<GrnListResultDto>.Success(result);
    }
}

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0142 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode list AND its export: one query, one
/// set of 400 rules (single + repeated filter together, an unknown value, an orderBy outside the whitelist, a bad
/// orderDir, a length outside 1…500). The export asks with <c>ExportCap</c>: no page, every matching row up to the cap
/// (more → counts only; the controller answers 413).
/// </summary>
public sealed class GetGrnPageHandler : IRequestHandler<GetGrnPageQuery, Response<ServerListPage<GrnResponseDto>>>
{
    private readonly IGrnRepository _repository;

    public GetGrnPageHandler(IGrnRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<ServerListPage<GrnResponseDto>>> Handle(GetGrnPageQuery request, CancellationToken cancellationToken)
    {
        if (request.Status.HasValue && request.Statuses is { Count: > 0 })
            return Fail();
        if (!ServerListRules.TryEnums<Domain.Entities.GrnStatus>(request.Statuses, out var statuses, out _))
            return Fail();
        IReadOnlyCollection<Domain.Entities.GrnStatus> filterStatuses = request.Status.HasValue ? [request.Status.Value] : statuses;
        if (!ServerListRules.TryOrder(request.OrderBy, request.OrderDir, GrnListKeys.OrderBy, GrnListKeys.Default, out var order, out _))
            return Fail();

        ServerListWindow window;
        if (request.ExportCap is { } cap)
            window = new ServerListWindow(0, null, cap);
        else if (!ServerListRules.TryPage(request.Start, request.Length, out window, out _))
            return Fail();

        var page = await _repository.ListPageAsync(new GrnListCriteria(request.PoId, filterStatuses, request.Search), order, window, cancellationToken);
        return Response<ServerListPage<GrnResponseDto>>.Success(new ServerListPage<GrnResponseDto>(page.Items.Select(GrnMapping.ToDto).ToList(), page.Total, page.FilteredTotal));
    }

    private static Response<ServerListPage<GrnResponseDto>> Fail() => Response<ServerListPage<GrnResponseDto>>.Fail(ServerListRules.InvalidCode, 400);
}
