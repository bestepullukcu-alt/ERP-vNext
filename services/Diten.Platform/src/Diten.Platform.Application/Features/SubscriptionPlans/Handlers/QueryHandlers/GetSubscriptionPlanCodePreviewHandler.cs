using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes;
using Diten.Platform.Application.Features.SubscriptionPlans.Queries;
using MediatR;

namespace Diten.Platform.Application.Features.SubscriptionPlans.Handlers.QueryHandlers;

/// <summary>
/// MOD-0040-FU02 DL-4 — the record-code engine's read for the tenant-less <c>PLN</c> type: the platform counter + 1, not
/// reserved. No counter moves and nothing is audited.
/// </summary>
public sealed class GetSubscriptionPlanCodePreviewHandler
    : IRequestHandler<GetSubscriptionPlanCodePreviewQuery, Response<RecordCodePreviewResult>>
{
    private readonly IInProcessRecordCodeAssignments _recordCodes;

    public GetSubscriptionPlanCodePreviewHandler(IInProcessRecordCodeAssignments recordCodes) => _recordCodes = recordCodes;

    public Task<Response<RecordCodePreviewResult>> Handle(GetSubscriptionPlanCodePreviewQuery request, CancellationToken ct) =>
        _recordCodes.PreviewAsync(SubscriptionPlanRecordCodes.RecordType, ct);
}
