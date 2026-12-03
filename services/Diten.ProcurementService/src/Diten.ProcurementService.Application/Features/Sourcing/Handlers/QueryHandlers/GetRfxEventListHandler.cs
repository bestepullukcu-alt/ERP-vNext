using Diten.ProcurementService.Application.Features.Sourcing.Queries;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Sourcing.Handlers.QueryHandlers;

public sealed class GetRfxEventListHandler
    : IRequestHandler<GetRfxEventListQuery, Response<RfxEventListResultDto>>
{
    // Cursor sayfa boyutu (contract listRfxEvents cursor). Sabit; policy netleşince config'e taşınır.
    private const int PageSize = 50;

    private readonly IRfxRepository _repository;

    public GetRfxEventListHandler(IRfxRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<RfxEventListResultDto>> Handle(
        GetRfxEventListQuery request,
        CancellationToken cancellationToken)
    {
        // Repository, Tenant + LegalEntity + IsDeleted=false ile filtreler (cross-LE/tenant sızıntısı yok).
        var entities = await _repository.GetAllAsync(request.Status, cancellationToken);

        // Cursor = son dönen RfxId (opaque). Kararlı sıralama RfxId.
        var ordered = entities
            .OrderBy(x => x.RfxId, StringComparer.Ordinal)
            .ToList();

        IEnumerable<Domain.Entities.RfxEvent> page = ordered;
        if (!string.IsNullOrWhiteSpace(request.Cursor))
        {
            page = ordered.Where(x => string.CompareOrdinal(x.RfxId, request.Cursor) > 0);
        }

        var pageList = page.Take(PageSize + 1).ToList();
        var hasMore = pageList.Count > PageSize;
        var items = pageList.Take(PageSize).Select(SourcingMapping.ToRfxDto).ToList();
        var nextCursor = hasMore ? pageList[PageSize - 1].RfxId : null;

        var result = new RfxEventListResultDto(items, nextCursor, SourcingContract.Version);
        return Response<RfxEventListResultDto>.Success(result);
    }
}

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0145 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode list AND its export: one query, one
/// set of 400 rules (single + repeated filter together, an unknown value, an orderBy outside the whitelist, a bad
/// orderDir, a length outside 1…500). The export asks with <c>ExportCap</c>: no page, every matching row up to the cap
/// (more → counts only; the controller answers 413).
/// </summary>
public sealed class GetRfxEventPageHandler : IRequestHandler<GetRfxEventPageQuery, Response<ServerListPage<RfxEventDto>>>
{
    private readonly IRfxRepository _repository;

    public GetRfxEventPageHandler(IRfxRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<ServerListPage<RfxEventDto>>> Handle(GetRfxEventPageQuery request, CancellationToken cancellationToken)
    {
        if (request.Status.HasValue && request.Statuses is { Count: > 0 })
            return Fail();
        if (!ServerListRules.TryEnums<Domain.Entities.RfxStatus>(request.Statuses, out var statuses, out _))
            return Fail();
        if (!ServerListRules.TryEnums<Domain.Entities.RfxType>(request.Types, out var types, out _))
            return Fail();
        IReadOnlyCollection<Domain.Entities.RfxStatus> filterStatuses = request.Status.HasValue ? [request.Status.Value] : statuses;
        if (!ServerListRules.TryOrder(request.OrderBy, request.OrderDir, RfxEventListKeys.OrderBy, RfxEventListKeys.Default, out var order, out _))
            return Fail();

        ServerListWindow window;
        if (request.ExportCap is { } cap)
            window = new ServerListWindow(0, null, cap);
        else if (!ServerListRules.TryPage(request.Start, request.Length, out window, out _))
            return Fail();

        var page = await _repository.ListPageAsync(new RfxEventListCriteria(filterStatuses, types, request.Search), order, window, cancellationToken);
        return Response<ServerListPage<RfxEventDto>>.Success(new ServerListPage<RfxEventDto>(page.Items.Select(SourcingMapping.ToRfxDto).ToList(), page.Total, page.FilteredTotal));
    }

    private static Response<ServerListPage<RfxEventDto>> Fail() => Response<ServerListPage<RfxEventDto>>.Fail(ServerListRules.InvalidCode, 400);
}
