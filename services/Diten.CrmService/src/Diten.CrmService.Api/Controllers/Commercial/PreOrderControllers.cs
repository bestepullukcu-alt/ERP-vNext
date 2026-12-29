using System.Globalization;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.CrmService.Api.Controllers.Commercial;

// WP-VW-W6 W6-BE-a — MOD-0168 §15: /api/commercial/pre-orders/** (its own boundary, K-O1; the Gateway routes it). TenantId
// is server resolved; every endpoint carries one commercial.* key (§14); the read scope (own / team / approver / read-all)
// and the per-order rules (owner, approver, rep's manager) are the handlers' (404 outside the scope).

[Authorize]
public sealed class PreOrdersController : CustomBaseController
{
    private const string Base = "api/commercial/pre-orders";
    private const string IdempotencyKeyHeader = "Idempotency-Key";
    private const string IdempotencyReplayedHeader = "Idempotency-Replayed";
    private readonly IMediator _mediator;
    private readonly PreOrderIdempotencyGate _idempotency;

    public PreOrdersController(IMediator mediator)
    {
        _mediator = mediator;
        _idempotency = new PreOrderIdempotencyGate(mediator);
    }

    [HttpGet(Base)]
    [HasPermission(PreOrderPermissions.Read)]
    public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? repUserId,
        [FromQuery] Guid? pharmacyAccountId, [FromQuery] Guid? depotAccountId, [FromQuery] Guid? skuId, [FromQuery] Guid? legalEntityId,
        [FromQuery] string? countryCode, [FromQuery] bool awaitingMe, [FromQuery] string? search, [FromQuery] int? page, [FromQuery] int? pageSize,
        CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetPreOrderListQuery(status, from, to, repUserId, pharmacyAccountId, depotAccountId, skuId,
            legalEntityId, countryCode, awaitingMe, search, page, pageSize), ct));

    /// <summary>MOD-0168-FU01 — an optional <c>Idempotency-Key</c> header makes a retry safe: the same key and body answer the
    /// first order (201 + <c>Idempotency-Replayed: true</c>).</summary>
    [HttpPost(Base)]
    [HasPermission(PreOrderPermissions.Create)]
    public async Task<IActionResult> Create([FromBody] PreOrderInput input, CancellationToken ct)
        => Idempotent(await _idempotency.CreateAsync(IdempotencyKey(), input, ct));

    /// <summary>MOD-0168-FU02 — with <paramref name="depotAccountId"/> also the distributor that sells through that depot.</summary>
    [HttpGet(Base + "/context")]
    [HasPermission(PreOrderPermissions.Create)]
    public async Task<IActionResult> Context([FromQuery] string? depotAccountId, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetPreOrderContextQuery(
            string.IsNullOrWhiteSpace(depotAccountId) ? null : Guid.TryParse(depotAccountId, out var depot) ? depot : Guid.Empty), ct));

    /// <summary>MOD-0168-FU01 — the caller's pharmacies (their territory; <c>unassigned</c> = every pharmacy of their country).</summary>
    [HttpGet(Base + "/pickers/pharmacies")]
    [HasPermission(PreOrderPermissions.Create)]
    public async Task<IActionResult> PharmacyPicker([FromQuery] string? search, [FromQuery] string? page, [FromQuery] string? pageSize, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetPreOrderPharmacyPickerQuery(search, PickerNumber(page), PickerNumber(pageSize)), ct));

    /// <summary>MOD-0168-FU01 — the pharmacy's linked depots (<c>linked</c>), else every depot (<c>type</c>);
    /// MOD-0168-FU02 — of the caller's countries, <c>scope=all</c> = all of them with <c>linked</c> per row.</summary>
    [HttpGet(Base + "/pickers/depots")]
    [HasPermission(PreOrderPermissions.Create)]
    public async Task<IActionResult> DepotPicker([FromQuery] string? pharmacyAccountId, [FromQuery] string? search, [FromQuery] string? page,
        [FromQuery] string? pageSize, [FromQuery] string? scope, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetPreOrderDepotPickerQuery(
            string.IsNullOrWhiteSpace(pharmacyAccountId) ? null : Guid.TryParse(pharmacyAccountId, out var pharmacy) ? pharmacy : Guid.Empty,
            search, PickerNumber(page), PickerNumber(pageSize), scope), ct));

    /// <summary>A value that is not a number reaches the handler as 0, so it is refused with the picker's own code (not the
    /// framework's 400).</summary>
    private static int? PickerNumber(string? value)
        => string.IsNullOrWhiteSpace(value) ? null
            : int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : 0;

    [HttpPost(Base + "/preview")]
    [HasPermission(PreOrderPermissions.Create)]
    public async Task<IActionResult> Preview([FromBody] PreOrderPreviewInput input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new PreviewPreOrderQuery(input), ct));

    [HttpGet(Base + "/export")]
    [HasPermission(PreOrderPermissions.Export)]
    public async Task<IActionResult> Export([FromQuery] string? status, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? repUserId,
        [FromQuery] Guid? pharmacyAccountId, [FromQuery] Guid? depotAccountId, [FromQuery] Guid? skuId, [FromQuery] Guid? legalEntityId,
        [FromQuery] string? countryCode, [FromQuery] bool awaitingMe, [FromQuery] string? search, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetPreOrderExportQuery(new GetPreOrderListQuery(status, from, to, repUserId, pharmacyAccountId, depotAccountId,
            skuId, legalEntityId, countryCode, awaitingMe, search, null, null)), ct);
        return response.IsSuccessful && response.Data is { } file
            ? File(file.Content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName)
            : CreateActionResultInstance(response);
    }

    [HttpGet(Base + "/{id:guid}")]
    [HasPermission(PreOrderPermissions.Read)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetPreOrderByIdQuery(id), ct));

    [HttpPut(Base + "/{id:guid}")]
    [HasPermission(PreOrderPermissions.Create)]
    public async Task<IActionResult> Update(Guid id, [FromBody] PreOrderInput input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new UpdatePreOrderCommand(id, input), ct));

    [HttpPost(Base + "/{id:guid}/discard")]
    [HasPermission(PreOrderPermissions.Create)]
    public async Task<IActionResult> Discard(Guid id, [FromBody] PreOrderVersionInput? input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new DiscardPreOrderCommand(id, input ?? new PreOrderVersionInput()), ct));

    [HttpPost(Base + "/{id:guid}/signature")]
    [HasPermission(PreOrderPermissions.Create)]
    [RequestSizeLimit(15 * 1024 * 1024)]
    public async Task<IActionResult> Signature(Guid id, [FromBody] PreOrderSignatureInput input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new CapturePreOrderSignatureCommand(id, input), ct));

    [HttpPost(Base + "/{id:guid}/submit")]
    [HasPermission(PreOrderPermissions.Submit)]
    public async Task<IActionResult> Submit(Guid id, [FromBody] PreOrderVersionInput? input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new SubmitPreOrderCommand(id, input ?? new PreOrderVersionInput()), ct));

    /// <summary>MOD-0168-FU01 — the rep takes the own waiting order back to draft (the key of the submission, K-FC-11).</summary>
    [HttpPost(Base + "/{id:guid}/withdraw")]
    [HasPermission(PreOrderPermissions.Submit)]
    public async Task<IActionResult> Withdraw(Guid id, [FromBody] PreOrderVersionInput? input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new WithdrawPreOrderCommand(id, input), ct));

    [HttpPost(Base + "/{id:guid}/decision")]
    [HasPermission(PreOrderPermissions.Approve)]
    public async Task<IActionResult> Decide(Guid id, [FromBody] PreOrderDecisionInput input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new DecidePreOrderCommand(id, input), ct));

    [HttpPost(Base + "/{id:guid}/cancel")]
    [HasPermission(PreOrderPermissions.Cancel)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] PreOrderCancelInput input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new CancelPreOrderCommand(id, input), ct));

    [HttpPost(Base + "/{id:guid}/copy")]
    [HasPermission(PreOrderPermissions.Create)]
    public async Task<IActionResult> Copy(Guid id, CancellationToken ct)
        => Idempotent(await _idempotency.CopyAsync(IdempotencyKey(), id, ct));

    /// <summary>Null = the header was not sent; an empty header is a (malformed) key.</summary>
    private string? IdempotencyKey() => Request.Headers.TryGetValue(IdempotencyKeyHeader, out var value) ? value.ToString() : null;

    private IActionResult Idempotent(PreOrderIdempotentResult result)
    {
        if (result.Replayed)
        {
            Response.Headers[IdempotencyReplayedHeader] = "true";
        }

        return CreateActionResultInstance(result.Response);
    }

    [HttpPost(Base + "/{id:guid}/retry-transmission")]
    [HasPermission(PreOrderPermissions.RetryTransmission)]
    public async Task<IActionResult> RetryTransmission(Guid id, [FromBody] PreOrderVersionInput? input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new TransmitPreOrderCommand(id, input ?? new PreOrderVersionInput()), ct));

    [HttpPost(Base + "/{id:guid}/depot-response")]
    [HasPermission(PreOrderPermissions.RecordDepotResponse)]
    public async Task<IActionResult> DepotResponse(Guid id, [FromBody] PreOrderDepotResponseInput input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new RecordPreOrderDepotResponseCommand(id, input), ct));

    /// <summary>W6-BE-c2 — the depot document (depot copy / pharmacy copy) as a PDF, from the one template; the order's
    /// visibility decides (404 outside it).</summary>
    [HttpGet(Base + "/{id:guid}/document")]
    [HasPermission(PreOrderPermissions.Read)]
    public async Task<IActionResult> Document(Guid id, [FromQuery] string? copy, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetPreOrderDocumentQuery(id, copy), ct);
        return response.IsSuccessful && response.Data is { } file
            ? File(file.Content, "application/pdf", file.FileName)
            : CreateActionResultInstance(response);
    }

    /// <summary>Screen C: the pharmacy's last six months — whoever sees the order (404 otherwise); a caller who is
    /// neither its approver nor read-all gets the rows of their own order list (the handler filters).</summary>
    [HttpGet(Base + "/{id:guid}/pharmacy-history")]
    [HasPermission(PreOrderPermissions.Read)]
    public async Task<IActionResult> PharmacyHistory(Guid id, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetPharmacyOrderHistoryQuery(id), ct));
}

[Authorize]
public sealed class PreOrderSettingsController : CustomBaseController
{
    private const string Base = "api/commercial/pre-order-settings";
    private readonly IMediator _mediator;

    public PreOrderSettingsController(IMediator mediator) => _mediator = mediator;

    [HttpGet(Base)]
    [HasPermission(PreOrderPermissions.SettingsRead)]
    public async Task<IActionResult> Get(CancellationToken ct) => CreateActionResultInstance(await _mediator.Send(new GetPreOrderSettingsQuery(), ct));

    [HttpPut(Base)]
    [HasPermission(PreOrderPermissions.SettingsUpdate)]
    public async Task<IActionResult> Update([FromBody] PreOrderSettingsInput input, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new UpdatePreOrderSettingsCommand(input), ct));
}

/// <summary>The e-mail link lands here AFTER sign-in (D4: no decision without a session); the decision itself goes to
/// <c>POST pre-orders/{id}/decision</c> with the link token.</summary>
[Authorize]
public sealed class PreOrderApprovalLinksController : CustomBaseController
{
    private const string Base = "api/commercial/pre-order-approval-links";
    private readonly IMediator _mediator;

    public PreOrderApprovalLinksController(IMediator mediator) => _mediator = mediator;

    [HttpGet(Base + "/{token}")]
    [HasPermission(PreOrderPermissions.Approve)]
    public async Task<IActionResult> Resolve(string token, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new ResolvePreOrderApprovalLinkQuery(token), ct));
}
