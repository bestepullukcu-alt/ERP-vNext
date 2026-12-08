using Diten.AuthService.Application.Common;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Queries;

/// <summary>MOD-0360-FU01 — one binding of the caller's tenant (active or revoked); another tenant's binding is 404.</summary>
public sealed record GetSupplierActorBindingByIdQuery(Guid TenantId, Guid Id) : IRequest<Response<SupplierActorBindingDto>>;
