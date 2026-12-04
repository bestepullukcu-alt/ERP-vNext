using Diten.InventoryService.Api.Barcode;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelPrints;
using Diten.InventoryService.Application.Features.LabelPrints.Commands;
using Diten.InventoryService.Application.Features.LabelPrints.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.Barcode;

/// <summary>
/// SCAN-BUNDLE v1 (draft §4.4, DL-4) — MOD-0182 label previews and print jobs under <c>/api/warehouse</c>. The preview is a POST that writes
/// nothing (its body may carry a GS character in DL-5) and needs <c>label-prints.create</c>; a print job is insert-only; its PDF is served as
/// stored with its SHA-256 (<c>X-Content-SHA256</c>) — the browser prints it, the server never reaches a printer (Q-5 = A). GET / POST only.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class LabelPrintsController : BarcodeControllerBase
{
    private readonly IMediator _mediator;

    public LabelPrintsController(IMediator mediator, BarcodeSupport support) : base(support) => _mediator = mediator;

    [HttpPost("barcode/label-previews")]
    [HasPermission(BarcodePermissions.LabelPrintsCreate)]
    public async Task<IActionResult> Preview(CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.LabelPreviewMembers, b => b.LabelPreview(), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        return CreateActionResultInstance(await _mediator.Send(new PreviewLabelQuery(body), ct));
    }

    [HttpGet("barcode/label-prints")]
    [HasPermission(BarcodePermissions.LabelPrintsRead)]
    public async Task<IActionResult> List([FromQuery] string[]? labelType, [FromQuery] string? reprint, [FromQuery] string? q, [FromQuery] string? page,
        [FromQuery] string? pageSize, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetLabelPrintJobListQuery(labelType ?? [], reprint, q, page, pageSize), ct));

    [HttpPost("barcode/label-prints")]
    [HasPermission(BarcodePermissions.LabelPrintsCreate)]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.LabelPrintMembers,
            b => new PrintBody(b.LabelPrint(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        return CreateActionResultInstance(await _mediator.Send(new CreateLabelPrintJobCommand(body.Print, key), ct));
    }

    [HttpGet("barcode/label-prints/{jobId:guid}")]
    [HasPermission(BarcodePermissions.LabelPrintsRead)]
    public async Task<IActionResult> Get(Guid jobId, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetLabelPrintJobByIdQuery(jobId), ct));

    [HttpGet("barcode/label-prints/{jobId:guid}/file")]
    [HasPermission(BarcodePermissions.LabelPrintsRead)]
    public async Task<IActionResult> File(Guid jobId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetLabelPrintJobFileQuery(jobId), ct);
        if (!result.IsSuccessful || result.Data is not { } file) return CreateActionResultInstance(result);
        Response.Headers["X-Content-SHA256"] = file.Sha256;
        Response.Headers["X-Content-Type-Options"] = "nosniff"; // WP-0182-DL4-FIX-01 (KK-12 (2)): the browser takes the PDF as a PDF
        return File(file.Content, BarcodeContract.PdfContentType, file.FileName);
    }

    private sealed record PrintBody(LabelPrintInput Print, string? Key);
}
