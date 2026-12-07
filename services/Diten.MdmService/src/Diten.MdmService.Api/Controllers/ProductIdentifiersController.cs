using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Queries;
using Diten.MdmService.Infrastructure.Authorization;
using Diten.Shared.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.MdmService.Api.Controllers;

/// <summary>
/// MOD-0290-FU07 DL-1 — the identifier ledger (pack §10, §14): every action [Authorize] + its own key; the keys are
/// enforced here and NOT declared in the manifest in DL-1 (DL-2 declares them). Writes carry an Idempotency-Key (the
/// operation id); retire and withdraw the version they read. No bulk delete (GR-1). The Gateway route is the
/// integration agent's row after DL-1 (§16); in DL-1 only the tests call these writes.
/// </summary>
[Authorize]
[ApiController]
[Route("api/product-identifiers")]
public sealed class ProductIdentifiersController : CustomBaseController
{
    private readonly IMediator _mediator;

    public ProductIdentifiersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [HasPermission(ProductIdentifierPermissions.Read)]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? packagingLevel = null,
        [FromQuery] string? status = null,
        [FromQuery] string? origin = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default) =>
        CreateActionResultInstance(await _mediator.Send(
            new GetProductIdentifierListQuery(page, pageSize, packagingLevel, status, origin, search), cancellationToken));

    [HttpGet("{id:guid}")]
    [HasPermission(ProductIdentifierPermissions.Read)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        CreateActionResultInstance(await _mediator.Send(new GetProductIdentifierByIdQuery(id), cancellationToken));

    [HttpPost]
    [HasPermission(ProductIdentifierPermissions.Assign)]
    public async Task<IActionResult> Assign(
        [FromBody] AssignProductIdentifierRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (request is null || request.TargetId is null) return Invalid();
        if (!TryParseOperationId(idempotencyKey, out var operationId)) return Invalid();
        return CreateActionResultInstance(await _mediator.Send(new AssignProductIdentifierCommand(
            operationId, request.Gtin, request.PackagingLevel, request.TargetKind, request.TargetId.Value, request.Origin),
            cancellationToken));
    }

    [HttpPost("{id:guid}/retire")]
    [HasPermission(ProductIdentifierPermissions.Retire)]
    public async Task<IActionResult> Retire(
        Guid id,
        [FromBody] RetireProductIdentifierRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (request is null || request.ExpectedVersion is null) return Invalid();
        if (!TryParseOperationId(idempotencyKey, out var operationId)) return Invalid();
        return CreateActionResultInstance(await _mediator.Send(
            new RetireProductIdentifierCommand(id, request.ExpectedVersion.Value, operationId, request.Reason), cancellationToken));
    }

    [HttpPost("{id:guid}/withdraw")]
    [HasPermission(ProductIdentifierPermissions.Assign)]
    public async Task<IActionResult> Withdraw(
        Guid id,
        [FromBody] WithdrawProductIdentifierRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (request is null || request.ExpectedVersion is null) return Invalid();
        if (!TryParseOperationId(idempotencyKey, out var operationId)) return Invalid();
        return CreateActionResultInstance(await _mediator.Send(
            new WithdrawProductIdentifierCommand(id, request.ExpectedVersion.Value, operationId), cancellationToken));
    }

    internal static bool TryParseOperationId(string? text, out Guid operationId) =>
        Guid.TryParseExact(text?.Trim(), "D", out operationId) && operationId != Guid.Empty;

    private IActionResult Invalid() => CreateActionResultInstance(
        Response<ProductIdentifierView>.Fail(ProductIdentifierCodes.Invalid, 400));
}
