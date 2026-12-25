using Diten.AuthService.Application.Common;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Commands;

/// <summary>
/// MOD-0360-FU01 — removes a binding: soft delete, status Revoked, one revision up. A reason is required and
/// <paramref name="ExpectedRevision"/> must be the stored revision (409 otherwise — no silent overwrite).
/// </summary>
/// <param name="TenantId">From the caller's token, set by the controller.</param>
/// <param name="ActorUserId">From the caller's token, set by the controller.</param>
/// <param name="Id">The binding.</param>
/// <param name="ExpectedRevision">The revision the caller last read.</param>
/// <param name="Reason">Why the binding is removed (3-500 characters).</param>
public sealed record RevokeSupplierActorBindingCommand(
    Guid TenantId,
    Guid ActorUserId,
    Guid Id,
    int ExpectedRevision,
    string Reason
) : IRequest<Response<SupplierActorBindingDto>>;
