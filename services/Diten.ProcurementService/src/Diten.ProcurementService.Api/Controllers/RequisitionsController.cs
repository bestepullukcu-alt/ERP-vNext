using Diten.ProcurementService.Api.Export;
using Diten.ProcurementService.Application.Features.Requisition;
using Diten.ProcurementService.Application.Features.Requisition.Commands;
using Diten.ProcurementService.Application.Features.Requisition.Queries;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.ProcurementService.Infrastructure.Authorization;
using Diten.Shared.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Diten.ProcurementService.Api.Controllers;

/// <summary>
/// Requisition (satın alma talebi) API (MOD-0141). REQUISITION-PO owned contract (requisition-po.openapi.yaml)
/// yüzeyini birebir uygular: POST/GET /requisitions, GET /requisitions/{requisitionId},
/// POST /requisitions/{requisitionId}/submit. Delete/bulk-delete pack §14 yetki yüzeyi (additive; ASSUMPTION-02).
/// Tenant + LegalEntity server-resolved (TenantResolutionMiddleware); payload'da YOK. Yanıtlar Response&lt;T&gt;
/// zarfı içinde contract alanlarını korur. Her aksiyon [HasPermission("procurement.requisitions.&lt;action&gt;")] ile
/// korunur (pack §14, UAS-001). State-değiştiren aksiyonlar (create/submit) Idempotency-Key header ile idempotent.
/// </summary>
[Authorize]
[ApiController]
[Route("api/requisitions")]
public sealed class RequisitionsController : CustomBaseController
{
    private const string IdempotencyKeyHeader = "Idempotency-Key";
    private const string IfMatchHeader = "If-Match";

    private readonly IMediator _mediator;

    public RequisitionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// listRequisitions — contract GET /requisitions. Tenant+LE filtreli; opsiyonel status + cursor.
    /// WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, additive): with <c>start</c> or <c>length</c> the list answers in server mode
    /// (<c>{ items, total, filteredTotal }</c>; <c>search</c>, <c>orderBy</c>, <c>orderDir</c>, repeated <c>statuses</c>);
    /// <c>cursor</c> together with <c>start</c> / <c>length</c> is 400. Without them: today's cursor page, unchanged.
    /// </summary>
    [HttpGet]
    [HasPermission("procurement.requisitions.read")]
    public async Task<IActionResult> GetList(
        [FromQuery] RequisitionStatus? status,
        [FromQuery] string? cursor,
        CancellationToken cancellationToken,
        [FromQuery] string[]? statuses = null,
        [FromQuery] string? search = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDir = null,
        [FromQuery] int? start = null,
        [FromQuery] int? length = null)
    {
        if (start.HasValue || length.HasValue)
        {
            if (!string.IsNullOrWhiteSpace(cursor))
                return CreateActionResultInstance(Response<object>.Fail(ServerListRules.InvalidCode, 400));
            return CreateActionResultInstance(await _mediator.Send(
                new GetRequisitionPageQuery(status, statuses, search, orderBy, orderDir, start, length), cancellationToken));
        }

        var response = await _mediator.Send(new GetRequisitionListQuery(status, cursor), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// exportRequisitions — WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, AC-C5; sahip kararı V-2; BL-452): the list's own query
    /// (same filters, search, order and 400 rules), every matching row up to 50 000, the requested columns in the caller's
    /// order, headers and statuses in the request culture. <c>start</c> / <c>length</c> are not parameters.
    /// </summary>
    [HttpGet("export")]
    [HasPermission("procurement.requisitions.read")]
    public Task<IActionResult> Export(
        [FromQuery] string? format,
        [FromQuery] string[]? columns,
        [FromQuery] RequisitionStatus? status,
        [FromQuery] string[]? statuses,
        [FromQuery] string? search,
        [FromQuery] string? orderBy,
        [FromQuery] string? orderDir,
        CancellationToken cancellationToken) =>
        ProcurementListExport.FileAsync(this, format, columns, RequisitionExportColumns.Set, RequisitionExportColumns.Screen,
            c => RequisitionExportColumns.Label("Title", c),
            cap => _mediator.Send(new GetRequisitionPageQuery(status, statuses, search, orderBy, orderDir, null, null, cap), cancellationToken));

    /// <summary>getRequisition — contract GET /requisitions/{requisitionId}.</summary>
    [HttpGet("{requisitionId}")]
    [HasPermission("procurement.requisitions.read")]
    public async Task<IActionResult> GetById(string requisitionId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetRequisitionByIdQuery(requisitionId), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>createRequisition — contract POST /requisitions (Draft). Idempotency-Key ile idempotent.</summary>
    [HttpPost]
    [HasPermission("procurement.requisitions.create")]
    public async Task<IActionResult> Create([FromBody] RequisitionUpsertRequest body, CancellationToken cancellationToken)
    {
        var command = new CreateRequisitionCommand(
            body.Lines,
            body.Justification,
            ReadHeader(IdempotencyKeyHeader));

        var response = await _mediator.Send(command, cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>submitRequisition — contract POST /requisitions/{requisitionId}/submit. Idempotency-Key ile idempotent.</summary>
    [HttpPost("{requisitionId}/submit")]
    [HasPermission("procurement.requisitions.submit")]
    public async Task<IActionResult> Submit(string requisitionId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new SubmitRequisitionCommand(requisitionId, ReadHeader(IdempotencyKeyHeader)), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// updateRequisition — contract 1.3.0 PATCH /requisitions/{requisitionId} (MOD-0141 DL-6): Draft only, full replacement of
    /// lines + justification, <c>If-Match</c> required. The header is passed raw; the handler answers 403 → 404 → 409 → 422.
    /// </summary>
    [HttpPatch("{requisitionId}")]
    [HasPermission("procurement.requisitions.update")]
    public async Task<IActionResult> Update(string requisitionId, [FromBody] RequisitionUpdateRequest body, CancellationToken cancellationToken)
    {
        var command = new UpdateRequisitionCommand(requisitionId, ReadHeader(IfMatchHeader), body.Lines, body.Justification);
        var response = await _mediator.Send(command, cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// approveRequisition — contract 1.3.0 POST /requisitions/{requisitionId}/approve (MOD-0141 DL-7). The body is optional
    /// (pack §8 Revizyon 5 / 6, F-3): a body-less request reaches the handler with a null reason (200), never 400 / 500.
    /// </summary>
    [HttpPost("{requisitionId}/approve")]
    [HasPermission("procurement.requisitions.approve")]
    public async Task<IActionResult> Approve(
        string requisitionId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RequisitionDecisionRequest? body,
        CancellationToken cancellationToken)
    {
        var command = new ApproveRequisitionCommand(requisitionId, ReadHeader(IdempotencyKeyHeader), body?.Reason);
        var response = await _mediator.Send(command, cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// rejectRequisition — contract 1.3.0 POST /requisitions/{requisitionId}/reject (MOD-0141 DL-7). A body-less request maps to
    /// a null reason and is refused by the handler with 422 (after 403 → 404 → 409), not 400.
    /// </summary>
    [HttpPost("{requisitionId}/reject")]
    [HasPermission("procurement.requisitions.approve")]
    public async Task<IActionResult> Reject(
        string requisitionId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RequisitionDecisionRequest? body,
        CancellationToken cancellationToken)
    {
        var command = new RejectRequisitionCommand(requisitionId, ReadHeader(IdempotencyKeyHeader), body?.Reason);
        var response = await _mediator.Send(command, cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>Soft delete — pack §14 procurement.requisitions.delete (yalnız Draft; contract dışı pack yetki yüzeyi).</summary>
    [HttpDelete("{requisitionId}")]
    [HasPermission("procurement.requisitions.delete")]
    public async Task<IActionResult> Delete(string requisitionId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new DeleteRequisitionCommand(requisitionId), cancellationToken);
        return CreateActionResultInstance(response);
    }

    /// <summary>Toplu soft delete — pack §14 procurement.requisitions.bulk-delete (yalnız Draft).</summary>
    [HttpDelete("bulk")]
    [HasPermission("procurement.requisitions.bulk-delete")]
    public async Task<IActionResult> BulkDelete([FromBody] List<string> requisitionIds, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new BulkDeleteRequisitionCommand(requisitionIds ?? new List<string>()), cancellationToken);
        return CreateActionResultInstance(response);
    }

    private string? ReadHeader(string name)
        => Request.Headers.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value.ToString()
            : null;
}
