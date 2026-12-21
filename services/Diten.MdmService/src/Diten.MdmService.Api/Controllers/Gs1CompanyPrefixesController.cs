using Diten.MdmService.Application.Features.Gs1CompanyPrefixes;
using Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Commands;
using Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Queries;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Infrastructure.Authorization;
using Diten.Shared.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.MdmService.Api.Controllers;

/// <summary>
/// MOD-0290-FU07 DL-1 — the tenant's GS1 company prefixes (pack §14): read with mdm.product-identifiers.read (the
/// screen's list; the contract read is product-master's), written with mdm.gs1-company-prefixes.manage. Enforced, not
/// declared in DL-1.
/// </summary>
[Authorize]
[ApiController]
[Route("api/gs1-company-prefixes")]
public sealed class Gs1CompanyPrefixesController : CustomBaseController
{
    private readonly IMediator _mediator;

    public Gs1CompanyPrefixesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [HasPermission(ProductIdentifierPermissions.Read)]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        CreateActionResultInstance(await _mediator.Send(new GetGs1CompanyPrefixListQuery(), cancellationToken));

    [HttpPost]
    [HasPermission(ProductIdentifierPermissions.ManageGs1CompanyPrefixes)]
    public async Task<IActionResult> Add(
        [FromBody] AddGs1CompanyPrefixRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (request is null) return Invalid();
        if (!ProductIdentifiersController.TryParseOperationId(idempotencyKey, out var operationId)) return Invalid();
        return CreateActionResultInstance(await _mediator.Send(
            new AddGs1CompanyPrefixCommand(operationId, request.Prefix), cancellationToken));
    }

    [HttpPost("{id:guid}/retire")]
    [HasPermission(ProductIdentifierPermissions.ManageGs1CompanyPrefixes)]
    public async Task<IActionResult> Retire(
        Guid id,
        [FromBody] RetireGs1CompanyPrefixRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (request is null || request.ExpectedVersion is null) return Invalid();
        if (!ProductIdentifiersController.TryParseOperationId(idempotencyKey, out var operationId)) return Invalid();
        return CreateActionResultInstance(await _mediator.Send(
            new RetireGs1CompanyPrefixCommand(id, request.ExpectedVersion.Value, operationId), cancellationToken));
    }

    private IActionResult Invalid() => CreateActionResultInstance(
        Response<Gs1CompanyPrefixView>.Fail(ProductIdentifierCodes.Invalid, 400));
}
