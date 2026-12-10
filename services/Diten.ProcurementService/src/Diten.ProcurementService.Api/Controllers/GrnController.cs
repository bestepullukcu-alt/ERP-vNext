using Diten.ProcurementService.Api.Export;
using Diten.ProcurementService.Application.Features.Grn;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Application.Features.Grn.Queries;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.ProcurementService.Infrastructure.Authorization;
using Diten.Shared.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.ProcurementService.Api.Controllers;

/// <summary>
/// GRN API (MOD-0142 Receiving). GRN-EVENT owned-frozen contract (grn-event.openapi.yaml) yüzeyini birebir uygular:
/// POST /api/grn (recordGrn, Idempotency-Key), GET /api/grn/{grnId} (getGrn). Reverse/delete/bulk-delete pack §14
/// yetki yüzeyi (additive; ASSUMPTION-GRN-02/03). Tenant + LegalEntity server-resolved (TenantResolutionMiddleware);
/// payload'da YOK. Yanıtlar Response&lt;T&gt; zarfı içinde contract alanlarını korur. Her aksiyon
/// [HasPermission("procurement.grn.&lt;action&gt;")] ile korunur (pack §14, UAS-001). recordGrn Idempotency-Key ile
/// idempotent — replay mükerrer INVENTORY hareketi üretmez. Her satır INVENTORY'ye post edilir (GOODS_RECEIPT_PO);
/// GRN shadow stock TUTMAZ (envanter SoR MOD-0173). G2A golden flow: PO → GRN → 0173 posting → invoice 3-way match.
/// </summary>
[Authorize]
[ApiController]
[Route("api/grn")]
public sealed class GrnController : CustomBaseController
{
    private const string IdempotencyKeyHeader = "Idempotency-Key";

    private readonly IMediator _mediator;

    public GrnController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>GetGrnList (pack §3). Tenant+LE filtreli; opsiyonel poId + status + cursor.</summary>
    [HttpGet]
    [HasPermission("procurement.grn.read")]
    public async Task<IActionResult> GetList(
        [FromQuery] string? poId,
        [FromQuery] GrnStatus? status,
        [FromQuery] string? cursor,
        CancellationToken cancellationToken,
        [FromQuery] string[]? statuses = null,
        [FromQuery] string? search = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDir = null,
        [FromQuery] int? start = null,
        [FromQuery] int? length = null)
    {
        // WP-PROC-COMMON-01 DL-4 (MOD-0142 DL-5, additive): start / length → server mode ({ items, total, filteredTotal });
        // cursor together with them → 400; without them today's cursor page, unchanged.
        if (start.HasValue || length.HasValue)
        {
            if (!string.IsNullOrWhiteSpace(cursor))
                return CreateActionResultInstance(Response<object>.Fail(ServerListRules.InvalidCode, 400));
            return CreateActionResultInstance(await _mediator.Send(
                new GetGrnPageQuery(poId, status, statuses, search, orderBy, orderDir, start, length), cancellationToken));
        }

        var response = await _mediator.Send(new GetGrnListQuery(poId, status, cursor), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// exportGrns — WP-PROC-COMMON-01 DL-4 (MOD-0142 DL-5, AC-C5; sahip kararı V-2; BL-452): the list's own query, every
    /// matching GRN header row up to 50 000 (no lines, lots or stock quantities), the requested columns in the caller's
    /// order, headers and statuses in the request culture. <c>start</c> / <c>length</c> are not parameters.
    /// </summary>
    [HttpGet("export")]
    [HasPermission("procurement.grn.read")]
    public Task<IActionResult> Export(
        [FromQuery] string? format,
        [FromQuery] string[]? columns,
        [FromQuery] string? poId,
        [FromQuery] GrnStatus? status,
        [FromQuery] string[]? statuses,
        [FromQuery] string? search,
        [FromQuery] string? orderBy,
        [FromQuery] string? orderDir,
        CancellationToken cancellationToken) =>
        ProcurementListExport.FileAsync(this, format, columns, GrnExportColumns.Set, GrnExportColumns.Screen,
            c => GrnExportColumns.Label("Title", c),
            cap => _mediator.Send(new GetGrnPageQuery(poId, status, statuses, search, orderBy, orderDir, null, null, cap), cancellationToken));

    /// <summary>
    /// MOD-0142 DL-6 (sahip kararları Y-1, Q-4 (a)) — the PO-line picker of the Create form: the order's own lines with ordered,
    /// received (the X-1 count) and remaining quantities. Create permission only (the picker lives on the Create form). Not in
    /// the GRN-EVENT contract (ASSUMPTION-GRN-04). 404 NOT_FOUND (no order in this tenant + company), 422 PO_NOT_RECEIVABLE.
    /// </summary>
    [HttpGet("po-lines/{poId}")]
    [HasPermission("procurement.grn.create")]
    public async Task<IActionResult> GetPoLines(string poId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetGrnPoLinesQuery(poId), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>getGrn — contract GET /api/grn/{grnId}. Cross-tenant/LE → 404 UNKNOWN_GRN.</summary>
    [HttpGet("{grnId}")]
    [HasPermission("procurement.grn.read")]
    public async Task<IActionResult> GetById(string grnId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetGrnByIdQuery(grnId), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>recordGrn — contract POST /api/grn (INVENTORY'ye post eder). Idempotency-Key ile idempotent.</summary>
    [HttpPost]
    [HasPermission("procurement.grn.create")]
    public async Task<IActionResult> Record([FromBody] GrnRequestBody body, CancellationToken cancellationToken)
    {
        var command = new RecordGrnCommand(
            body.PoId,
            body.WarehouseId,
            body.LocationId,
            body.Lines,
            body.SourceSystem,
            body.ExternalRef,
            ReadHeader(IdempotencyKeyHeader));

        var response = await _mediator.Send(command, cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>reverseGrn — INVENTORY REVERSAL ile (ASSUMPTION-GRN-02; contract-additive). Idempotency-Key ile idempotent.</summary>
    [HttpPost("{grnId}/reverse")]
    [HasPermission("procurement.grn.reverse")]
    public async Task<IActionResult> Reverse(string grnId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new ReverseGrnCommand(grnId, ReadHeader(IdempotencyKeyHeader)), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// resolveGrnCompensation (MOD-0142-FU01 r3; O-R3-2) — a <c>CompensationBlocked</c> GRN is marked "resolved manually" with a
    /// mandatory note by the holder of the reverse permission. No INVENTORY / TRACE call.
    /// </summary>
    [HttpPost("{grnId}/compensation/resolve")]
    [HasPermission("procurement.grn.reverse")]
    public async Task<IActionResult> ResolveCompensation(string grnId, [FromBody] ResolveGrnCompensationBody? body, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new ResolveGrnCompensationCommand(grnId, body?.Note), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// retryGrnPosting (MOD-0142-FU01 r4, §8.2 step 2c) — a half-way GRN is continued from the record itself (no body, no
    /// Idempotency-Key header: the key is on the record). Retrying IS recording, so it takes the create permission.
    /// </summary>
    [HttpPost("{grnId}/posting/retry")]
    [HasPermission("procurement.grn.create")]
    public async Task<IActionResult> RetryPosting(string grnId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new RetryGrnPostingCommand(grnId), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>Soft delete — pack §14 procurement.grn.delete (yalnız Draft; Posted → 409). Hard delete YOK.</summary>
    [HttpDelete("{grnId}")]
    [HasPermission("procurement.grn.delete")]
    public async Task<IActionResult> Delete(string grnId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new DeleteGrnCommand(grnId), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>Toplu soft delete — pack §14 procurement.grn.bulk-delete (yalnız Draft).</summary>
    [HttpDelete("bulk")]
    [HasPermission("procurement.grn.bulk-delete")]
    public async Task<IActionResult> BulkDelete([FromBody] List<string> grnIds, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new BulkDeleteGrnCommand(grnIds ?? new List<string>()), cancellationToken);
        return CreateActionResultInstance(response);
    }

    private string? ReadHeader(string name)
        => Request.Headers.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value.ToString()
            : null;
}
