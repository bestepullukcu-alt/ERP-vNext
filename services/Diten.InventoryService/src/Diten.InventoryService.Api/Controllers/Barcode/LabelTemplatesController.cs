using Diten.InventoryService.Api.Barcode;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelTemplates;
using Diten.InventoryService.Application.Features.LabelTemplates.Commands;
using Diten.InventoryService.Application.Features.LabelTemplates.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.Barcode;

/// <summary>
/// SCAN-BUNDLE v1 (draft §4.4, DL-4) — MOD-0182 label templates under <c>/api/warehouse</c>. GET / POST only: update, activate and deactivate
/// are POST commands with If-Match; a template is never deleted (AC-25). Every action carries its <c>warehouse.barcode.label-templates.*</c>
/// key; the scope is the token's tenant + the selected company. No business rule here.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class LabelTemplatesController : BarcodeControllerBase
{
    private readonly IMediator _mediator;

    public LabelTemplatesController(IMediator mediator, BarcodeSupport support) : base(support) => _mediator = mediator;

    [HttpGet("barcode/label-templates")]
    [HasPermission(BarcodePermissions.LabelTemplatesRead)]
    public async Task<IActionResult> List([FromQuery] string[]? labelType, [FromQuery] string[]? status, [FromQuery] string? q, [FromQuery] string? page,
        [FromQuery] string? pageSize, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetLabelTemplateListQuery(labelType ?? [], status ?? [], q, page, pageSize), ct));

    [HttpGet("barcode/label-templates/{templateId:guid}")]
    [HasPermission(BarcodePermissions.LabelTemplatesRead)]
    public async Task<IActionResult> Get(Guid templateId, CancellationToken ct) => WithETag(await _mediator.Send(new GetLabelTemplateByIdQuery(templateId), ct));

    [HttpPost("barcode/label-templates")]
    [HasPermission(BarcodePermissions.LabelTemplatesCreate)]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.LabelTemplateMembers,
            b => new CreateBody(b.LabelTemplate(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        return WithETag(await _mediator.Send(new CreateLabelTemplateCommand(body.Template, key), ct));
    }

    [HttpPost("barcode/label-templates/{templateId:guid}/update")]
    [HasPermission(BarcodePermissions.LabelTemplatesUpdate)]
    public async Task<IActionResult> Update(Guid templateId, CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.LabelTemplateUpdateMembers,
            b => new UpdateBody(b.LabelTemplateUpdate(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new UpdateLabelTemplateCommand(templateId, body.Template, key, version), ct));
    }

    [HttpPost("barcode/label-templates/{templateId:guid}/activate")]
    [HasPermission(BarcodePermissions.LabelTemplatesActivate)]
    public async Task<IActionResult> Activate(Guid templateId, CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.KeyOnlyMembers, b => new KeyBody(b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new ActivateLabelTemplateCommand(templateId, key, version), ct));
    }

    [HttpPost("barcode/label-templates/{templateId:guid}/deactivate")]
    [HasPermission(BarcodePermissions.LabelTemplatesDeactivate)]
    public async Task<IActionResult> Deactivate(Guid templateId, CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.KeyOnlyMembers, b => new KeyBody(b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new DeactivateLabelTemplateCommand(templateId, key, version), ct));
    }

    private sealed record CreateBody(LabelTemplateInput Template, string? Key);

    private sealed record UpdateBody(LabelTemplateUpdateInput Template, string? Key);

    private sealed record KeyBody(string? Key);

    private IActionResult WithETag(Response<LabelTemplateDto> response)
    {
        if (response.IsSuccessful && response.Data is not null) Response.Headers.ETag = $"W/\"{response.Data.Version}\"";
        return CreateActionResultInstance(response);
    }
}
