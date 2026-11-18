using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.RecordCodes;
using MediatR;

namespace Diten.Platform.Application.Features.SubscriptionPlans.Queries;

/// <summary>MOD-0040-FU02 DL-4 — every code one subscription plan held, oldest first. A read: nothing is written or audited.</summary>
public sealed record GetSubscriptionPlanCodeHistoryQuery(Guid Id) : IRequest<Response<IReadOnlyList<RecordCodeHistoryEntry>>>;
