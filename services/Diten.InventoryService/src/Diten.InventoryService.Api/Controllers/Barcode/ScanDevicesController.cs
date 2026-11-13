using Diten.InventoryService.Api.Barcode;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Application.Features.ScanDevices.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.Barcode;

/// <summary>
/// SCAN-BUNDLE v1 (draft §4.1) — MOD-0182 device registrations under <c>/api/warehouse</c> (pack §3: the base is the controller's, the
/// template names the whole path segment; the namespace is <c>Controllers.Barcode</c>, never MOD-0178's <c>Controllers.Warehouse</c>).
/// GET / POST only: update, activate and deactivate are POST commands — no PUT, no DELETE (AC-25); a device is never deleted. Every action
/// carries its <c>warehouse.barcode.*</c> key; the scope is the token's tenant + the selected company. No business rule here. The fixed
/// segment <c>devices/pair</c> matches before <c>devices/{deviceId:guid}</c>.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class ScanDevicesController : BarcodeControllerBase
{
    private readonly IMediator _mediator;

    public ScanDevicesController(IMediator mediator, BarcodeSupport support) : base(support) => _mediator = mediator;

    // ── reads ────────────────────────────────────────────────────────────────────────────────────────────

    [HttpGet("barcode/devices")]
    [HasPermission(BarcodePermissions.DevicesRead)]
    public async Task<IActionResult> List([FromQuery] string[]? status, [FromQuery] string[]? deviceType, [FromQuery] string? warehouseId, [FromQuery] string? q,
        [FromQuery] string? page, [FromQuery] string? pageSize, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetScanDeviceListQuery(status ?? [], deviceType ?? [], warehouseId, q, page, pageSize), ct));

    [HttpGet("barcode/devices/{deviceId:guid}")]
    [HasPermission(BarcodePermissions.DevicesRead)]
    public async Task<IActionResult> Get(Guid deviceId, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetScanDeviceByIdQuery(deviceId), ct);
        if (response.IsSuccessful && response.Data is not null) Response.Headers.ETag = $"W/\"{response.Data.Version}\"";
        return CreateActionResultInstance(response);
    }

    // ── writes ───────────────────────────────────────────────────────────────────────────────────────────

    [HttpPost("barcode/devices")]
    [HasPermission(BarcodePermissions.DevicesCreate)]
    public async Task<IActionResult> Register(CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.RegisterMembers,
            b => new RegisterBody(b.Registration(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        return WithETag(await _mediator.Send(new RegisterScanDeviceCommand(body.Device, key), ct));
    }

    [HttpPost("barcode/devices/pair")]
    [HasPermission(BarcodePermissions.DevicesCreate)]
    public async Task<IActionResult> Pair(CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.PairMembers,
            b => new PairBody(b.String("pairingCode"), b.String("installationId"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        return WithETag(await _mediator.Send(new PairScanDeviceCommand(body.PairingCode, body.InstallationId, key), ct));
    }

    [HttpPost("barcode/devices/{deviceId:guid}/update")]
    [HasPermission(BarcodePermissions.DevicesUpdate)]
    public async Task<IActionResult> Update(Guid deviceId, CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.UpdateMembers,
            b => new UpdateBody(b.Update(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new UpdateScanDeviceCommand(deviceId, body.Device, key, version), ct));
    }

    [HttpPost("barcode/devices/{deviceId:guid}/activate")]
    [HasPermission(BarcodePermissions.DevicesActivate)]
    public async Task<IActionResult> Activate(Guid deviceId, CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.ReasonMembers,
            b => new ReasonBody(b.String("reason"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new ActivateScanDeviceCommand(deviceId, body.Reason, key, version), ct));
    }

    [HttpPost("barcode/devices/{deviceId:guid}/deactivate")]
    [HasPermission(BarcodePermissions.DevicesDeactivate)]
    public async Task<IActionResult> Deactivate(Guid deviceId, CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.ReasonMembers,
            b => new ReasonBody(b.String("reason"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new DeactivateScanDeviceCommand(deviceId, body.Reason, key, version), ct));
    }

    /// <summary>
    /// The heartbeat (pack §8.2): the device headers, no Idempotency-Key, no If-Match (either is ignored when it arrives). The body is handed
    /// over as read — the handler answers the device identity (403) before any shape error (400).
    /// </summary>
    [HttpPost("barcode/devices/{deviceId:guid}/heartbeat")]
    [HasPermission(BarcodePermissions.ScansCreate)]
    public async Task<IActionResult> Heartbeat(Guid deviceId, CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.HeartbeatMembers, b => b.Heartbeat(), ct);
        return CreateActionResultInstance(await _mediator.Send(
            new RecordDeviceHeartbeatCommand(deviceId, ScanDeviceHeaderReader.Read(Request), read.Value, read.Error), ct));
    }

    // ── plumbing ──────────────────────────────────────────────────────────────────────────────────────────

    private sealed record RegisterBody(ScanDeviceRegistrationInput Device, string? Key);

    private sealed record UpdateBody(ScanDeviceUpdateInput Device, string? Key);

    private sealed record ReasonBody(string? Reason, string? Key);

    private sealed record PairBody(string? PairingCode, string? InstallationId, string? Key);

    private IActionResult WithETag(Response<ScanDeviceResultDto> response)
    {
        if (response.IsSuccessful && response.Data is not null) Response.Headers.ETag = $"W/\"{response.Data.Device.Version}\"";
        // an answer that carries the device key or the pairing code / QR is never stored by a cache or a proxy (CT FIX-01 D-1)
        if (response.Data is { DeviceKey: not null } or { Pairing: not null }) Response.Headers.CacheControl = "no-store";
        return CreateActionResultInstance(response);
    }
}
