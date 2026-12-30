using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.WorkAggregation.Providers;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Diten.Platform.Application.Features.WorkAggregation.Handlers.QueryHandlers;

// WC-1 (DCP-004) — every bound provider's work items for the current user, in one canonical list, soonest due first.
// How the providers are asked, and what happens when one does not answer (WC-D3), is WorkItemBoardCollector's; this
// handler only orders the result. READ-ONLY.
public sealed class GetMyWorkItemsHandler
    : IRequestHandler<GetMyWorkItemsQuery, Response<WorkItemBoardDto>>
{
    private readonly WorkItemBoardCollector _collector;

    public GetMyWorkItemsHandler(
        IEnumerable<IWorkItemProvider> providers,
        ICurrentUserContext currentUser,
        IOptions<WorkAggregationResilienceOptions> resilience,
        ILogger<GetMyWorkItemsHandler> logger)
    {
        _collector = new WorkItemBoardCollector(providers, currentUser, resilience, logger);
    }

    public async Task<Response<WorkItemBoardDto>> Handle(
        GetMyWorkItemsQuery request,
        CancellationToken ct)
    {
        var board = await _collector.CollectAsync(
            request.IsPlatformActor, request.GrantedPermissions, request.Scope, ct);

        IReadOnlyList<WorkItemProjectionDto> ordered = board.Items
            .OrderBy(i => i.DueAt ?? DateTimeOffset.MaxValue)
            .ToList();

        return Response<WorkItemBoardDto>.Success(
            board with { Items = ordered }, correlationId: request.CorrelationId);
    }
}
