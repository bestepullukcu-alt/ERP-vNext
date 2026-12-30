using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.WorkAggregation.Queries;

/// <summary>
/// MOD-0024-FU01 §3.3 — how many of the caller's own work items are where. The unfiltered board, counted; as with
/// <see cref="GetMyWorkItemsQuery"/>, the caller is not named here — the handler resolves them server-side.
/// </summary>
public sealed record GetMyWorkItemSummaryQuery(
    bool IsPlatformActor,
    IReadOnlySet<string> GrantedPermissions,
    string CorrelationId,
    WorkItemScope Scope = WorkItemScope.Self)
    : IRequest<Response<WorkItemSummaryDto>>;
