using Diten.InventoryService.Api.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeScans.Commands;
using Diten.InventoryService.Application.Features.BarcodeScans.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.Barcode;

/// <summary>
/// SCAN-BUNDLE v1 (draft §4.1) — MOD-0182 scans, overrides, the scan-event reads and the supervisor's own PIN under <c>/api/warehouse</c>
/// (namespace <c>Controllers.Barcode</c>, never MOD-0178's <c>Controllers.Warehouse</c>). GET / POST only (AC-25). Every action carries its
/// <c>warehouse.barcode.*</c> key; the override endpoint is guarded by <c>scans.create</c> — the worker's token sends it and the supervisor's
/// authority is the PIN record (pack §8.5, r3 F-3). For the two device-gated writes the body is handed over as read: the handler answers the
/// device identity (403) before any shape error (400). The fixed segment <c>scan-events/dashboard</c> matches before
/// <c>scan-events/{scanId:guid}</c>. No request value is logged here.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class BarcodeScansController : BarcodeControllerBase
{
    private readonly IMediator _mediator;

    public BarcodeScansController(IMediator mediator, BarcodeSupport support) : base(support) => _mediator = mediator;

    // ── writes ───────────────────────────────────────────────────────────────────────────────────────────

    [HttpPost("barcode/scans")]
    [HasPermission(BarcodePermissions.ScansCreate)]
    public async Task<IActionResult> Scan(CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.ScanMembers, b => new ScanBody(b.Scan(), b.String("idempotencyKey")), ct);
        var error = read.Error ?? KeyError(read.Value!.Key, out _);
        KeyError(read.Value?.Key, out var key);
        return CreateActionResultInstance(await _mediator.Send(
            new RecordScanCommand(ScanDeviceHeaderReader.Read(Request), read.Value?.Scan, error, error is null ? key : null), ct));
    }

    [HttpPost("barcode/scans/{scanId:guid}/override")]
    [HasPermission(BarcodePermissions.ScansCreate)]
    public async Task<IActionResult> Override(Guid scanId, CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.OverrideMembers,
            b => new OverrideBody(b.Override(), b.String("idempotencyKey")), ct);
        var error = read.Error ?? KeyError(read.Value!.Key, out _);
        KeyError(read.Value?.Key, out var key);
        return CreateActionResultInstance(await _mediator.Send(
            new OverrideScanCommand(scanId, ScanDeviceHeaderReader.Read(Request), read.Value?.Override, error, error is null ? key : null), ct));
    }

    [HttpPost("barcode/supervisor-pin")]
    [HasPermission(BarcodePermissions.ScanOverridesApprove)]
    public async Task<IActionResult> SetSupervisorPin(CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.PinMembers, b => new PinBody(b.String("pin"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        return CreateActionResultInstance(await _mediator.Send(new SetSupervisorPinCommand(body.Pin, key), ct));
    }

    // ── reads ────────────────────────────────────────────────────────────────────────────────────────────

    [HttpGet("barcode/scan-events")]
    [HasPermission(BarcodePermissions.ScanEventsRead)]
    public async Task<IActionResult> Events([FromQuery] string? warehouseId, [FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? userId,
        [FromQuery] string? deviceId, [FromQuery] string[]? outcome, [FromQuery] string[]? contextKind, [FromQuery] string? overridden, [FromQuery] string? manual,
        [FromQuery] string? page, [FromQuery] string? pageSize, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(
            new GetScanEventListQuery(warehouseId, from, to, userId, deviceId, outcome ?? [], contextKind ?? [], overridden, manual, page, pageSize), ct));

    [HttpGet("barcode/scan-events/dashboard")]
    [HasPermission(BarcodePermissions.ScanEventsRead)]
    public async Task<IActionResult> Dashboard([FromQuery] string? warehouseId, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetScanEventDashboardQuery(warehouseId), ct));

    /// <summary>MOD-0182 DL-2 (draft §4.3): the caller's own PIN dates — no parameter names another user.</summary>
    [HttpGet("barcode/supervisor-pin")]
    [HasPermission(BarcodePermissions.ScanOverridesApprove)]
    public async Task<IActionResult> SupervisorPinStatus(CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetSupervisorPinStatusQuery(), ct));

    [HttpGet("barcode/scan-events/{scanId:guid}")]
    [HasPermission(BarcodePermissions.ScanEventsRead)]
    public async Task<IActionResult> Event(Guid scanId, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetScanEventByIdQuery(scanId), ct));

    // ── plumbing ──────────────────────────────────────────────────────────────────────────────────────────

    private sealed record ScanBody(Application.Features.BarcodeScans.RecordScanInput Scan, string? Key);

    private sealed record OverrideBody(Application.Features.BarcodeScans.OverrideScanInput Override, string? Key);

    private sealed record PinBody(string? Pin, string? Key);
}
