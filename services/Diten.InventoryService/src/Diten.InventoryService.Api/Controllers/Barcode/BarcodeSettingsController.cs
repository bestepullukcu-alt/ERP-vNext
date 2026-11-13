using Diten.InventoryService.Api.Barcode;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeSettings;
using Diten.InventoryService.Application.Features.BarcodeSettings.Commands;
using Diten.InventoryService.Application.Features.BarcodeSettings.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.Barcode;

/// <summary>
/// SCAN-BUNDLE v1 (draft §4.1) — the company's MOD-0182 setting under <c>/api/warehouse</c> (namespace <c>Controllers.Barcode</c>). Reading
/// needs <c>settings.read</c>; writing needs its own Tier-3 key <c>settings.configure</c> (a user with <c>read</c> and every <c>devices.*</c>
/// key still gets 403 — AC-22). The write is a POST command with If-Match (no PUT — AC-25).
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class BarcodeSettingsController : BarcodeControllerBase
{
    private readonly IMediator _mediator;

    public BarcodeSettingsController(IMediator mediator, BarcodeSupport support) : base(support) => _mediator = mediator;

    [HttpGet("barcode/settings")]
    [HasPermission(BarcodePermissions.SettingsRead)]
    public async Task<IActionResult> Get(CancellationToken ct) => WithETag(await _mediator.Send(new GetBarcodeSettingsQuery(), ct));

    [HttpPost("barcode/settings/update")]
    [HasPermission(BarcodePermissions.SettingsConfigure)]
    public async Task<IActionResult> Update(CancellationToken ct)
    {
        var read = await BarcodeRequestReader.ReadAsync(Request.Body, BarcodeRequestReader.SettingsMembers,
            b => new SettingsBody(b.Settings(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new UpdateBarcodeSettingsCommand(body.Settings, key, version), ct));
    }

    private sealed record SettingsBody(BarcodeSettingsInput Settings, string? Key);

    private IActionResult WithETag(Response<BarcodeSettingsDto> response)
    {
        if (response.IsSuccessful && response.Data is not null) Response.Headers.ETag = $"W/\"{response.Data.Version}\"";
        return CreateActionResultInstance(response);
    }
}
