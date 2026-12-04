using Diten.AuthService.Application.Common;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Commands;

/// <summary>
/// MOD-0360-FU01 (D6) — binds a person to a supplier in one legal entity of the caller's tenant; opens the person's
/// supplier account (and sends the invitation) when the tenant has no account with that e-mail.
/// </summary>
/// <param name="TenantId">From the caller's token (<c>tenant_id</c>), set by the controller. Never from the body.</param>
/// <param name="ActorUserId">From the caller's token (<c>sub</c>), set by the controller.</param>
/// <param name="Email">The person's e-mail (trimmed and lower-cased by the handler).</param>
/// <param name="FirstName">Required when the account is opened by this command.</param>
/// <param name="LastName">Required when the account is opened by this command.</param>
/// <param name="LegalEntityId">The legal entity of the tenant the binding is for.</param>
/// <param name="SupplierCode">What the administrator typed: canonical code, legacy code or supplier master id. The
/// binding stores the eligibility answer's canonical code, not this value (M2).</param>
public sealed record CreateSupplierActorBindingCommand(
    Guid TenantId,
    Guid ActorUserId,
    string Email,
    string? FirstName,
    string? LastName,
    Guid LegalEntityId,
    string SupplierCode
) : IRequest<Response<CreateSupplierActorBindingResult>>;
