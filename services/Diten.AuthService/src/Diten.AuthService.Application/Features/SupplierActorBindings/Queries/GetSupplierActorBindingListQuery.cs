using Diten.AuthService.Application.Common;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Queries;

/// <summary>
/// MOD-0360-FU01 — the caller's tenant's bindings, server-paged. Active bindings only unless <paramref name="Status"/>
/// says otherwise (<c>Active</c>, <c>Revoked</c> or <c>All</c>).
/// </summary>
public sealed record GetSupplierActorBindingListQuery(
    Guid TenantId,
    int Page = 1,
    int PageSize = 20,
    Guid? LegalEntityId = null,
    string? SupplierCode = null,
    string? Email = null,
    string? Status = null
) : IRequest<Response<SupplierActorBindingListResult>>;
