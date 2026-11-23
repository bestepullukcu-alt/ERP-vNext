using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.RecordCodes;
using MediatR;

namespace Diten.Platform.Application.Features.SubscriptionPlans.Queries;

/// <summary>
/// MOD-0040-FU02 DL-4 — the system code a new subscription plan would get if none is typed (<c>PLN-000001</c>): a
/// suggestion, never reserved. A read: nothing is written or audited.
/// </summary>
public sealed record GetSubscriptionPlanCodePreviewQuery : IRequest<Response<RecordCodePreviewResult>>;
