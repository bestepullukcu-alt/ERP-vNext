using Diten.ProcurementService.Application.Features.InvoiceMatch.Queries;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using MatchExceptionEntity = Diten.ProcurementService.Domain.Entities.MatchException;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch.Handlers.QueryHandlers;

/// <summary>listMatchExceptions (contract GET /api/invoice-match/exceptions). Repository Tenant + LegalEntity +
/// IsDeleted=false ile filtreler (sızıntı yok); opsiyonel reasonCode + cursor sayfalama (ExceptionId sıralı).</summary>
public sealed class ListMatchExceptionsHandler : IRequestHandler<ListMatchExceptionsQuery, Response<MatchExceptionListResultDto>>
{
    private const int PageSize = 50;

    private readonly IInvoiceMatchRepository _repository;

    public ListMatchExceptionsHandler(IInvoiceMatchRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<MatchExceptionListResultDto>> Handle(ListMatchExceptionsQuery request, CancellationToken cancellationToken)
    {
        var entities = await _repository.ListExceptionsAsync(request.ReasonCode, cancellationToken);

        var ordered = entities
            .OrderBy(x => x.ExceptionId, StringComparer.Ordinal)
            .ToList();

        IEnumerable<MatchExceptionEntity> page = ordered;
        if (!string.IsNullOrWhiteSpace(request.Cursor))
        {
            page = ordered.Where(x => string.CompareOrdinal(x.ExceptionId, request.Cursor) > 0);
        }

        var pageList = page.Take(PageSize + 1).ToList();
        var hasMore = pageList.Count > PageSize;
        var items = pageList.Take(PageSize).Select(InvoiceMatchMapping.ToExceptionDto).ToList();
        var nextCursor = hasMore ? pageList[PageSize - 1].ExceptionId : null;

        var result = new MatchExceptionListResultDto(items, nextCursor, InvoiceMatchContract.Version);
        return Response<MatchExceptionListResultDto>.Success(result);
    }
}

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0143 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode list AND its export: one query, one
/// set of 400 rules (single + repeated filter together, an unknown value, an orderBy outside the whitelist, a bad
/// orderDir, a length outside 1…500). The export asks with <c>ExportCap</c>: no page, every matching row up to the cap
/// (more → counts only; the controller answers 413).
/// </summary>
public sealed class ListMatchExceptionPageHandler : IRequestHandler<ListMatchExceptionPageQuery, Response<ServerListPage<MatchExceptionDto>>>
{
    private readonly IInvoiceMatchRepository _repository;

    public ListMatchExceptionPageHandler(IInvoiceMatchRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<ServerListPage<MatchExceptionDto>>> Handle(ListMatchExceptionPageQuery request, CancellationToken cancellationToken)
    {
        if (request.ReasonCode.HasValue && request.ReasonCodes is { Count: > 0 })
            return Fail();
        if (!ServerListRules.TryEnums<Domain.Entities.MatchExceptionReason>(request.ReasonCodes, out var reasonCodes, out _))
            return Fail();
        if (!ServerListRules.TryEnums<Domain.Entities.MatchExceptionStatus>(request.Statuses, out var statuses, out _))
            return Fail();
        IReadOnlyCollection<Domain.Entities.MatchExceptionReason> reasons = request.ReasonCode.HasValue ? [request.ReasonCode.Value] : reasonCodes;
        if (!ServerListRules.TryOrder(request.OrderBy, request.OrderDir, MatchExceptionListKeys.OrderBy, MatchExceptionListKeys.Default, out var order, out _))
            return Fail();

        ServerListWindow window;
        if (request.ExportCap is { } cap)
            window = new ServerListWindow(0, null, cap);
        else if (!ServerListRules.TryPage(request.Start, request.Length, out window, out _))
            return Fail();

        var page = await _repository.ListPageAsync(new MatchExceptionListCriteria(reasons, statuses, request.Search), order, window, cancellationToken);
        return Response<ServerListPage<MatchExceptionDto>>.Success(new ServerListPage<MatchExceptionDto>(page.Items.Select(InvoiceMatchMapping.ToExceptionDto).ToList(), page.Total, page.FilteredTotal));
    }

    private static Response<ServerListPage<MatchExceptionDto>> Fail() => Response<ServerListPage<MatchExceptionDto>>.Fail(ServerListRules.InvalidCode, 400);
}
