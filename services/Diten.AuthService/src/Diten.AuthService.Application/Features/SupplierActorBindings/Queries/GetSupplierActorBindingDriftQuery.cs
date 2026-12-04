using Diten.AuthService.Application.Common;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Queries;

/// <summary>
/// MOD-0360-FU01 (AC-10) — the active bindings whose stored canonical code differs from what MOD-0140 answers today.
/// When the eligibility read is not available the answer is 503, never an empty list.
/// </summary>
public sealed record GetSupplierActorBindingDriftQuery(Guid TenantId) : IRequest<Response<IReadOnlyList<SupplierActorBindingDriftDto>>>;
