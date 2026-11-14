using Diten.AuthService.Application.Common;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Queries;

/// <summary>
/// MOD-0360-FU01 §21 — the supplier access history of one binding, oldest attempt first; an attempt without an outcome
/// row reads as <c>Unresolved</c>. Reading the history is itself recorded in the central audit log (meta-audit).
/// </summary>
public sealed record GetSupplierActorBindingHistoryQuery(Guid TenantId, Guid ActorUserId, Guid Id)
    : IRequest<Response<IReadOnlyList<SupplierActorBindingHistoryEntryDto>>>;
