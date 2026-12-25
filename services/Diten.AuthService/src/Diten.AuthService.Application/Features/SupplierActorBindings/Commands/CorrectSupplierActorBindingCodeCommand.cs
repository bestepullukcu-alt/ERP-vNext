using Diten.AuthService.Application.Common;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Commands;

/// <summary>
/// MOD-0360-FU01 (M2) — the supplier's canonical code changed: read the eligibility again, check the three binding
/// conditions again, store the answer's canonical code, one revision up. A reason is required.
/// </summary>
/// <param name="TenantId">From the caller's token, set by the controller.</param>
/// <param name="ActorUserId">From the caller's token, set by the controller.</param>
/// <param name="Id">The binding.</param>
/// <param name="ExpectedRevision">The revision the caller last read.</param>
/// <param name="SupplierCode">The code to look the supplier up with (canonical, legacy or supplier master id).</param>
/// <param name="Reason">Why the code is corrected (3-500 characters).</param>
public sealed record CorrectSupplierActorBindingCodeCommand(
    Guid TenantId,
    Guid ActorUserId,
    Guid Id,
    int ExpectedRevision,
    string SupplierCode,
    string Reason
) : IRequest<Response<SupplierActorBindingDto>>;
