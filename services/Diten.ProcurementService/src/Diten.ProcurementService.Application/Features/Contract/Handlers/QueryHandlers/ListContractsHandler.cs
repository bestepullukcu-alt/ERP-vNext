using Diten.ProcurementService.Application.Features.Contract.Queries;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using ContractEntity = Diten.ProcurementService.Domain.Entities.Contract;

namespace Diten.ProcurementService.Application.Features.Contract.Handlers.QueryHandlers;

/// <summary>listContracts (contract GET /api/contracts). Repository Tenant + LegalEntity + IsDeleted=false ile
/// filtreler (sızıntı yok); opsiyonel supplierId + status + cursor sayfalama (ContractId sıralı). MOD-0144 DL-6 (W-4):
/// status süzgeci ve yanıttaki durum görünen durumdur — Active / Expired UTC günüyle türetilir (süzgeç Mongo'da).</summary>
public sealed class ListContractsHandler : IRequestHandler<ListContractsQuery, Response<ContractListResultDto>>
{
    private const int PageSize = 50;

    private readonly IContractingRepository _repository;
    private readonly TimeProvider _clock;

    public ListContractsHandler(IContractingRepository repository, TimeProvider? clock = null)
    {
        _repository = repository;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<ContractListResultDto>> Handle(ListContractsQuery request, CancellationToken cancellationToken)
    {
        var today = ContractEffectiveStatus.Today(_clock);
        var entities = await _repository.GetAllAsync(today, request.SupplierId, request.Status, cancellationToken);

        var ordered = entities
            .OrderBy(x => x.ContractId, StringComparer.Ordinal)
            .ToList();

        IEnumerable<ContractEntity> page = ordered;
        if (!string.IsNullOrWhiteSpace(request.Cursor))
        {
            page = ordered.Where(x => string.CompareOrdinal(x.ContractId, request.Cursor) > 0);
        }

        var pageList = page.Take(PageSize + 1).ToList();
        var hasMore = pageList.Count > PageSize;
        var items = pageList.Take(PageSize).Select(e => ContractMapping.ToDto(e, today)).ToList();
        var nextCursor = hasMore ? pageList[PageSize - 1].ContractId : null;

        var result = new ContractListResultDto(items, nextCursor, ContractingContract.Version);
        return Response<ContractListResultDto>.Success(result);
    }
}

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0144 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode list AND its export: one query, one
/// set of 400 rules (single + repeated filter together, an unknown value, an orderBy outside the whitelist, a bad
/// orderDir, a length outside 1…500). The export asks with <c>ExportCap</c>: no page, every matching row up to the cap
/// (more → counts only; the controller answers 413). MOD-0144 DL-6 (W-4): the status filters and the row status are the
/// statuses a reader sees (Active / Expired derived against the UTC day; the filter runs in Mongo).
/// </summary>
public sealed class ListContractPageHandler : IRequestHandler<ListContractPageQuery, Response<ServerListPage<ContractDto>>>
{
    private readonly IContractingRepository _repository;
    private readonly TimeProvider _clock;

    public ListContractPageHandler(IContractingRepository repository, TimeProvider? clock = null)
    {
        _repository = repository;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<ServerListPage<ContractDto>>> Handle(ListContractPageQuery request, CancellationToken cancellationToken)
    {
        if (request.Status.HasValue && request.Statuses is { Count: > 0 })
            return Fail();
        if (!ServerListRules.TryEnums<Domain.Entities.ContractStatus>(request.Statuses, out var statuses, out _))
            return Fail();
        IReadOnlyCollection<Domain.Entities.ContractStatus> filterStatuses = request.Status.HasValue ? [request.Status.Value] : statuses;
        if (!ServerListRules.TryOrder(request.OrderBy, request.OrderDir, ContractListKeys.OrderBy, ContractListKeys.Default, out var order, out _))
            return Fail();

        ServerListWindow window;
        if (request.ExportCap is { } cap)
            window = new ServerListWindow(0, null, cap);
        else if (!ServerListRules.TryPage(request.Start, request.Length, out window, out _))
            return Fail();

        var today = ContractEffectiveStatus.Today(_clock);
        var page = await _repository.ListPageAsync(new ContractListCriteria(request.SupplierId, filterStatuses, request.Search, today), order, window, cancellationToken);
        return Response<ServerListPage<ContractDto>>.Success(new ServerListPage<ContractDto>(page.Items.Select(e => ContractMapping.ToDto(e, today)).ToList(), page.Total, page.FilteredTotal));
    }

    private static Response<ServerListPage<ContractDto>> Fail() => Response<ServerListPage<ContractDto>>.Fail(ServerListRules.InvalidCode, 400);
}
