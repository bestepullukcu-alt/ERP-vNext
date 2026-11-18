using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes;
using Diten.Platform.Application.Features.SubscriptionPlans.Queries;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.SubscriptionPlans.Handlers.QueryHandlers;

/// <summary>
/// MOD-0040-FU02 DL-4 — the codes one subscription plan held. An unknown plan is 404. A plan whose code was given before the
/// engine (the seeded plans included) and never changed since has no ownership row: the engine's 404
/// <c>RECORD_CODE_NOT_ASSIGNED</c> passes through, and the screen shows its legacy-code note instead of a table.
/// </summary>
public sealed class GetSubscriptionPlanCodeHistoryHandler
    : IRequestHandler<GetSubscriptionPlanCodeHistoryQuery, Response<IReadOnlyList<RecordCodeHistoryEntry>>>
{
    private readonly ISubscriptionPlanRepository _repository;
    private readonly IInProcessRecordCodeAssignments _recordCodes;

    public GetSubscriptionPlanCodeHistoryHandler(ISubscriptionPlanRepository repository, IInProcessRecordCodeAssignments recordCodes)
    {
        _repository = repository;
        _recordCodes = recordCodes;
    }

    public async Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> Handle(GetSubscriptionPlanCodeHistoryQuery request, CancellationToken ct)
    {
        var plan = await _repository.GetByIdAsync(request.Id, ct);
        return plan is null
            ? Response<IReadOnlyList<RecordCodeHistoryEntry>>.Fail("Subscription plan not found.", 404)
            : await _recordCodes.GetHistoryAsync(SubscriptionPlanRecordCodes.RecordType, plan.Id, ct);
    }
}

/// <summary>MOD-0040-FU02 DL-4 — the record type subscription-plan codes are issued under (RCS-001 §5.3: <c>PLN-000001</c>, no prefix).</summary>
internal static class SubscriptionPlanRecordCodes
{
    public const string RecordType = "PLN";
}
