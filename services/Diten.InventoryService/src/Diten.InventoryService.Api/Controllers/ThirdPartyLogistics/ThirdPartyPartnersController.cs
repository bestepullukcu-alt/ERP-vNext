using Diten.InventoryService.Api.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.ThirdPartyLogistics;

/// <summary>
/// 3PL-BUNDLE v1 (draft §4.1) — MOD-0179 partner links under <c>/api/warehouse</c> (pack §3: the base is the controller's, the template
/// names the whole path segment; the namespace is <c>Controllers.ThirdPartyLogistics</c>, never MOD-0178's <c>Controllers.Warehouse</c>).
/// GET / POST only: update, suspend, activate and the thresholds are POST commands — no PUT, no DELETE (AC-23); a partner is never deleted.
/// Every action carries its own <c>warehouse.third-party-logistics.*</c> key at ACTION level — the class carries none (AC-7); the scope is
/// the token's tenant + the selected company. No business rule here.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class ThirdPartyPartnersController : ThirdPartyControllerBase
{
    private readonly IMediator _mediator;

    public ThirdPartyPartnersController(IMediator mediator, ThirdPartySupport support) : base(support) => _mediator = mediator;

    // ── reads ────────────────────────────────────────────────────────────────────────────────────────────

    [HttpGet("third-party-logistics/partners")]
    [HasPermission(ThirdPartyLogisticsPermissions.PartnersRead)]
    public async Task<IActionResult> List([FromQuery] string[]? status, [FromQuery] string? q, [FromQuery] string? page, [FromQuery] string? pageSize,
        CancellationToken ct)
        => Result(await _mediator.Send(new GetThirdPartyPartnerListQuery(status ?? [], q, page, pageSize), ct));

    [HttpGet("third-party-logistics/partners/{partnerId:guid}")]
    [HasPermission(ThirdPartyLogisticsPermissions.PartnersRead)]
    public async Task<IActionResult> Get(Guid partnerId, CancellationToken ct)
        => WithETag(await _mediator.Send(new GetThirdPartyPartnerByIdQuery(partnerId), ct), p => p.Version);

    // ── writes ───────────────────────────────────────────────────────────────────────────────────────────

    [HttpPost("third-party-logistics/partners")]
    [HasPermission(ThirdPartyLogisticsPermissions.PartnersCreate)]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.PartnerCreateMembers, b => new FormBody(b.Partner(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        return WithETag(await _mediator.Send(new CreateThirdPartyPartnerCommand(body.Form, key), ct), p => p.Version);
    }

    [HttpPost("third-party-logistics/partners/{partnerId:guid}/update")]
    [HasPermission(ThirdPartyLogisticsPermissions.PartnersUpdate)]
    public async Task<IActionResult> Update(Guid partnerId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.PartnerUpdateMembers, b => new FormBody(b.Partner(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new UpdateThirdPartyPartnerCommand(partnerId, body.Form, key, version), ct), p => p.Version);
    }

    /// <summary>"Suspend" is the UI label; the key is <c>partners.deactivate</c> (pack §14 — no new verb).</summary>
    [HttpPost("third-party-logistics/partners/{partnerId:guid}/suspend")]
    [HasPermission(ThirdPartyLogisticsPermissions.PartnersDeactivate)]
    public async Task<IActionResult> Suspend(Guid partnerId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.ReasonMembers, b => new ReasonBody(b.String("reason"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new SuspendThirdPartyPartnerCommand(partnerId, body.Reason, key, version), ct), p => p.Version);
    }

    [HttpPost("third-party-logistics/partners/{partnerId:guid}/activate")]
    [HasPermission(ThirdPartyLogisticsPermissions.PartnersActivate)]
    public async Task<IActionResult> Activate(Guid partnerId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.ReasonMembers, b => new ReasonBody(b.String("reason"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new ActivateThirdPartyPartnerCommand(partnerId, body.Reason, key, version), ct), p => p.Version);
    }

    /// <summary>The partner's thresholds are a setting: <c>settings.configure</c>, not <c>partners.update</c> (pack §8.11, M-2; AC-19).</summary>
    [HttpPost("third-party-logistics/partners/{partnerId:guid}/thresholds")]
    [HasPermission(ThirdPartyLogisticsPermissions.SettingsConfigure)]
    public async Task<IActionResult> Thresholds(Guid partnerId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.ThresholdMembers, b => new ThresholdBody(b.Thresholds(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new UpdateThirdPartyThresholdsCommand(partnerId, body.Thresholds, key, version), ct), p => p.Version);
    }

    // ── plumbing ──────────────────────────────────────────────────────────────────────────────────────────

    private sealed record FormBody(ThirdPartyPartnerFormInput Form, string? Key);

    private sealed record ReasonBody(string? Reason, string? Key);

    private sealed record ThresholdBody(ThirdPartyThresholdsInput Thresholds, string? Key);
}
