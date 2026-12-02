using Diten.ProcurementService.Application.Features.Requisition.Queries;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using RequisitionEntity = Diten.ProcurementService.Domain.Entities.Requisition;

namespace Diten.ProcurementService.Application.Features.Requisition.Handlers.QueryHandlers;

public sealed class GetRequisitionListHandler
    : IRequestHandler<GetRequisitionListQuery, Response<RequisitionListResultDto>>
{
    // Cursor sayfa boyutu (contract listRequisitions cursor). Sabit; policy netleşince config'e taşınır.
    private const int PageSize = 50;

    private readonly IRequisitionRepository _repository;

    public GetRequisitionListHandler(IRequisitionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<RequisitionListResultDto>> Handle(
        GetRequisitionListQuery request,
        CancellationToken cancellationToken)
    {
        // Repository, Tenant + LegalEntity + IsDeleted=false ile filtreler (cross-LE/tenant sızıntısı yok).
        var entities = await _repository.GetAllAsync(request.Status, cancellationToken);

        // Cursor = son dönen RequisitionId (opaque). Kararlı sıralama RequisitionId.
        var ordered = entities
            .OrderBy(x => x.RequisitionId, StringComparer.Ordinal)
            .ToList();

        IEnumerable<RequisitionEntity> page = ordered;
        if (!string.IsNullOrWhiteSpace(request.Cursor))
        {
            page = ordered.Where(x => string.CompareOrdinal(x.RequisitionId, request.Cursor) > 0);
        }

        var pageList = page.Take(PageSize + 1).ToList();
        var hasMore = pageList.Count > PageSize;
        var items = pageList.Take(PageSize).Select(RequisitionMapping.ToDto).ToList();
        var nextCursor = hasMore ? pageList[PageSize - 1].RequisitionId : null;

        var result = new RequisitionListResultDto(items, nextCursor, RequisitionContract.Version);
        return Response<RequisitionListResultDto>.Success(result);
    }
}

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode list AND its export: one query, one set
/// of 400 rules (status + statuses together, an unknown status, an orderBy outside the whitelist, a bad orderDir, a length
/// outside 1…500). The export asks with <see cref="GetRequisitionPageQuery.ExportCap"/>: no page, every matching row up to
/// the cap (more → counts only; the controller answers 413).
/// </summary>
public sealed class GetRequisitionPageHandler
    : IRequestHandler<GetRequisitionPageQuery, Response<ServerListPage<RequisitionDto>>>
{
    private readonly IRequisitionRepository _repository;

    public GetRequisitionPageHandler(IRequisitionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<ServerListPage<RequisitionDto>>> Handle(GetRequisitionPageQuery request, CancellationToken cancellationToken)
    {
        if (request.Status.HasValue && request.Statuses is { Count: > 0 })
            return Response<ServerListPage<RequisitionDto>>.Fail(ServerListRules.InvalidCode, 400);
        if (!ServerListRules.TryEnums<Domain.Entities.RequisitionStatus>(request.Statuses, out var statuses, out _))
            return Response<ServerListPage<RequisitionDto>>.Fail(ServerListRules.InvalidCode, 400);
        if (!ServerListRules.TryOrder(request.OrderBy, request.OrderDir, RequisitionListKeys.OrderBy, RequisitionListKeys.Default, out var order, out _))
            return Response<ServerListPage<RequisitionDto>>.Fail(ServerListRules.InvalidCode, 400);

        ServerListWindow window;
        if (request.ExportCap is { } cap)
            window = new ServerListWindow(0, null, cap);
        else if (!ServerListRules.TryPage(request.Start, request.Length, out window, out _))
            return Response<ServerListPage<RequisitionDto>>.Fail(ServerListRules.InvalidCode, 400);

        IReadOnlyCollection<Domain.Entities.RequisitionStatus> filterStatuses = request.Status.HasValue ? [request.Status.Value] : statuses;
        var page = await _repository.ListPageAsync(new RequisitionListCriteria(filterStatuses, request.Search), order, window, cancellationToken);
        return Response<ServerListPage<RequisitionDto>>.Success(
            new ServerListPage<RequisitionDto>(page.Items.Select(RequisitionMapping.ToDto).ToList(), page.Total, page.FilteredTotal));
    }
}
