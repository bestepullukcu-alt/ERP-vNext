using Diten.ProcurementService.Application.Features.PurchaseOrder.Queries;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using PurchaseOrderEntity = Diten.ProcurementService.Domain.Entities.PurchaseOrder;

namespace Diten.ProcurementService.Application.Features.PurchaseOrder.Handlers.QueryHandlers;

public sealed class GetPurchaseOrderListHandler
    : IRequestHandler<GetPurchaseOrderListQuery, Response<PurchaseOrderListResultDto>>
{
    // Cursor sayfa boyutu (contract listPurchaseOrders cursor). Sabit; policy netleşince config'e taşınır.
    private const int PageSize = 50;

    private readonly IPurchaseOrderRepository _repository;

    public GetPurchaseOrderListHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<PurchaseOrderListResultDto>> Handle(
        GetPurchaseOrderListQuery request,
        CancellationToken cancellationToken)
    {
        // Repository, Tenant + LegalEntity + IsDeleted=false ile filtreler (cross-LE/tenant sızıntısı yok).
        var entities = await _repository.GetAllAsync(request.SupplierId, request.Status, cancellationToken);

        // Cursor = son dönen PoId (opaque). Kararlı sıralama PoId.
        var ordered = entities
            .OrderBy(x => x.PoId, StringComparer.Ordinal)
            .ToList();

        IEnumerable<PurchaseOrderEntity> page = ordered;
        if (!string.IsNullOrWhiteSpace(request.Cursor))
        {
            page = ordered.Where(x => string.CompareOrdinal(x.PoId, request.Cursor) > 0);
        }

        var pageList = page.Take(PageSize + 1).ToList();
        var hasMore = pageList.Count > PageSize;
        var items = pageList.Take(PageSize).Select(PurchaseOrderMapping.ToDto).ToList();
        var nextCursor = hasMore ? pageList[PageSize - 1].PoId : null;

        var result = new PurchaseOrderListResultDto(items, nextCursor, PurchaseOrderContract.Version);
        return Response<PurchaseOrderListResultDto>.Success(result);
    }
}

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode list AND its export: one query, one
/// set of 400 rules (single + repeated filter together, an unknown value, an orderBy outside the whitelist, a bad
/// orderDir, a length outside 1…500). The export asks with <c>ExportCap</c>: no page, every matching row up to the cap
/// (more → counts only; the controller answers 413).
/// </summary>
public sealed class GetPurchaseOrderPageHandler : IRequestHandler<GetPurchaseOrderPageQuery, Response<ServerListPage<PurchaseOrderDto>>>
{
    private readonly IPurchaseOrderRepository _repository;

    public GetPurchaseOrderPageHandler(IPurchaseOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<ServerListPage<PurchaseOrderDto>>> Handle(GetPurchaseOrderPageQuery request, CancellationToken cancellationToken)
    {
        if (request.Status.HasValue && request.Statuses is { Count: > 0 })
            return Fail();
        if (!ServerListRules.TryEnums<Domain.Entities.PoStatus>(request.Statuses, out var statuses, out _))
            return Fail();
        IReadOnlyCollection<Domain.Entities.PoStatus> filterStatuses = request.Status.HasValue ? [request.Status.Value] : statuses;
        if (!ServerListRules.TryOrder(request.OrderBy, request.OrderDir, PurchaseOrderListKeys.OrderBy, PurchaseOrderListKeys.Default, out var order, out _))
            return Fail();

        ServerListWindow window;
        if (request.ExportCap is { } cap)
            window = new ServerListWindow(0, null, cap);
        else if (!ServerListRules.TryPage(request.Start, request.Length, out window, out _))
            return Fail();

        var page = await _repository.ListPageAsync(new PurchaseOrderListCriteria(request.SupplierId, filterStatuses, request.Search), order, window, cancellationToken);
        return Response<ServerListPage<PurchaseOrderDto>>.Success(new ServerListPage<PurchaseOrderDto>(page.Items.Select(PurchaseOrderMapping.ToDto).ToList(), page.Total, page.FilteredTotal));
    }

    private static Response<ServerListPage<PurchaseOrderDto>> Fail() => Response<ServerListPage<PurchaseOrderDto>>.Fail(ServerListRules.InvalidCode, 400);
}
