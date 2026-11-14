using Diten.AuthService.Api.Controllers.Common;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Features.SupplierActorBindings;
using Diten.AuthService.Application.Features.SupplierActorBindings.Commands;
using Diten.AuthService.Application.Features.SupplierActorBindings.Queries;
using Diten.AuthService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Diten.AuthService.Api.Controllers;

/// <summary>
/// MOD-0360-FU01 DL-1 — supplier actor bindings of the caller's tenant (through the Gateway's existing
/// <c>/api/users/{everything}</c> route; UsersController's id routes are <c>{id:guid}</c>-constrained, so the literal
/// segment <c>supplier-bindings</c> never collides).
///
/// <para>Every action: <c>[Authorize]</c> + <c>[HasPermission]</c> (three commands
/// <see cref="ManagePermission"/>, four queries <see cref="ReadPermission"/>), AND the actor must be a
/// <c>tenant_user</c> — a <c>supplier_user</c> or platform token is refused 403 even if it carried the key. The tenant
/// and the actor come from the token (<c>tenant_id</c>, <c>sub</c>) — never from the body or the query.</para>
/// </summary>
[Route("api/users/supplier-bindings")]
[Authorize]
public sealed class SupplierActorBindingsController : CustomBaseController
{
    public const string ManagePermission = "auth.supplier-bindings.manage";
    public const string ReadPermission = "auth.supplier-bindings.read";

    private const string TenantUserActorType = "tenant_user";

    private readonly IMediator _mediator;

    public SupplierActorBindingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public sealed record CreateSupplierBindingRequest(string? Email, string? FirstName, string? LastName, Guid LegalEntityId, string? SupplierCode);

    public sealed record RevokeSupplierBindingRequest(int ExpectedRevision, string? Reason);

    public sealed record CorrectSupplierBindingCodeRequest(int ExpectedRevision, string? SupplierCode, string? Reason);

    [HttpGet]
    [HasPermission(ReadPermission)]
    public async Task<IActionResult> GetList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? legalEntityId = null,
        [FromQuery] string? supplierCode = null,
        [FromQuery] string? email = null,
        [FromQuery] string? status = null,
        CancellationToken ct = default)
    {
        if (TenantActor(out var tenantId, out _) is { } refusal) return refusal;
        return CreateActionResultInstance(await _mediator.Send(
            new GetSupplierActorBindingListQuery(tenantId, page, pageSize, legalEntityId, supplierCode, email, status), ct));
    }

    // "drift" as a literal segment never collides with {id:guid}.
    [HttpGet("drift")]
    [HasPermission(ReadPermission)]
    public async Task<IActionResult> GetDrift(CancellationToken ct)
    {
        if (TenantActor(out var tenantId, out _) is { } refusal) return refusal;
        return CreateActionResultInstance(await _mediator.Send(new GetSupplierActorBindingDriftQuery(tenantId), ct));
    }

    [HttpGet("{id:guid}")]
    [HasPermission(ReadPermission)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        if (TenantActor(out var tenantId, out _) is { } refusal) return refusal;
        return CreateActionResultInstance(await _mediator.Send(new GetSupplierActorBindingByIdQuery(tenantId, id), ct));
    }

    [HttpGet("{id:guid}/history")]
    [HasPermission(ReadPermission)]
    public async Task<IActionResult> GetHistory(Guid id, CancellationToken ct)
    {
        if (TenantActor(out var tenantId, out var actorId) is { } refusal) return refusal;
        return CreateActionResultInstance(await _mediator.Send(new GetSupplierActorBindingHistoryQuery(tenantId, actorId, id), ct));
    }

    [HttpPost]
    [HasPermission(ManagePermission)]
    public async Task<IActionResult> Create([FromBody] CreateSupplierBindingRequest request, CancellationToken ct)
    {
        if (TenantActor(out var tenantId, out var actorId) is { } refusal) return refusal;
        return CreateActionResultInstance(await _mediator.Send(new CreateSupplierActorBindingCommand(
            tenantId, actorId, request.Email ?? string.Empty, request.FirstName, request.LastName,
            request.LegalEntityId, request.SupplierCode ?? string.Empty), ct));
    }

    [HttpPost("{id:guid}/revoke")]
    [HasPermission(ManagePermission)]
    public async Task<IActionResult> Revoke(Guid id, [FromBody] RevokeSupplierBindingRequest request, CancellationToken ct)
    {
        if (TenantActor(out var tenantId, out var actorId) is { } refusal) return refusal;
        return CreateActionResultInstance(await _mediator.Send(new RevokeSupplierActorBindingCommand(
            tenantId, actorId, id, request.ExpectedRevision, request.Reason ?? string.Empty), ct));
    }

    [HttpPost("{id:guid}/correct-code")]
    [HasPermission(ManagePermission)]
    public async Task<IActionResult> CorrectCode(Guid id, [FromBody] CorrectSupplierBindingCodeRequest request, CancellationToken ct)
    {
        if (TenantActor(out var tenantId, out var actorId) is { } refusal) return refusal;
        return CreateActionResultInstance(await _mediator.Send(new CorrectSupplierActorBindingCodeCommand(
            tenantId, actorId, id, request.ExpectedRevision, request.SupplierCode ?? string.Empty, request.Reason ?? string.Empty), ct));
    }

    /// <summary>
    /// The caller as these endpoints accept it: a tenant user, with the tenant and the user id its token states. Null =
    /// accepted; otherwise the refusal to return. Any other actor type is refused whatever permissions the token carries.
    /// </summary>
    private IActionResult? TenantActor(out Guid tenantId, out Guid actorId)
    {
        tenantId = Guid.Empty;
        actorId = Guid.Empty;

        if (!string.Equals(User.FindFirst("actor_type")?.Value, TenantUserActorType, StringComparison.Ordinal))
        {
            return CreateActionResultInstance(SupplierBindingErrorCodes.Refuse<NoContent>(
                SupplierBindingErrorCodes.ActorNotTenantUser, "Only a tenant user can manage supplier bindings.", 403));
        }

        var subject = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        if (!Guid.TryParse(subject, out actorId) || !Guid.TryParse(User.FindFirst("tenant_id")?.Value, out tenantId)
            || actorId == Guid.Empty || tenantId == Guid.Empty)
        {
            return CreateActionResultInstance(Response<NoContent>.Fail("Unauthorized.", 401));
        }

        return null;
    }
}
