using Diten.InventoryService.Api.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyChannels;
using Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;
using Diten.InventoryService.Application.Features.ThirdPartyChannels.Queries;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.ThirdPartyLogistics;

/// <summary>
/// 3PL-BUNDLE v1 (draft §4.1) — MOD-0179 channels under <c>/api/warehouse</c>. GET / POST only: update, close and open are POST commands —
/// no PUT, no DELETE (AC-23); a channel is never deleted. Every action carries its key at ACTION level (AC-7). No answer of this controller
/// carries a secret value or a reference, and no body may send one (pack §8.5, AC-9): the reader accepts only the secret-free members.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class ThirdPartyChannelsController : ThirdPartyControllerBase
{
    private readonly IMediator _mediator;

    public ThirdPartyChannelsController(IMediator mediator, ThirdPartySupport support) : base(support) => _mediator = mediator;

    // ── reads ────────────────────────────────────────────────────────────────────────────────────────────

    [HttpGet("third-party-logistics/channels")]
    [HasPermission(ThirdPartyLogisticsPermissions.ChannelsRead)]
    public async Task<IActionResult> List([FromQuery] string? partnerId, [FromQuery] string[]? status, [FromQuery] string? page, [FromQuery] string? pageSize,
        CancellationToken ct)
        => Result(await _mediator.Send(new GetThirdPartyChannelListQuery(partnerId, status ?? [], page, pageSize), ct));

    [HttpGet("third-party-logistics/channels/{channelId:guid}")]
    [HasPermission(ThirdPartyLogisticsPermissions.ChannelsRead)]
    public async Task<IActionResult> Get(Guid channelId, CancellationToken ct)
        => WithETag(await _mediator.Send(new GetThirdPartyChannelByIdQuery(channelId), ct), c => c.Version);

    // ── writes ───────────────────────────────────────────────────────────────────────────────────────────

    [HttpPost("third-party-logistics/channels")]
    [HasPermission(ThirdPartyLogisticsPermissions.ChannelsConfigure)]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.ChannelCreateMembers, b => new FormBody(b.Channel(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        return WithETag(await _mediator.Send(new CreateThirdPartyChannelCommand(body.Form, key), ct), c => c.Version);
    }

    [HttpPost("third-party-logistics/channels/{channelId:guid}/update")]
    [HasPermission(ThirdPartyLogisticsPermissions.ChannelsConfigure)]
    public async Task<IActionResult> Update(Guid channelId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.ChannelUpdateMembers, b => new FormBody(b.Channel(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new UpdateThirdPartyChannelCommand(channelId, body.Form, key, version), ct), c => c.Version);
    }

    [HttpPost("third-party-logistics/channels/{channelId:guid}/close")]
    [HasPermission(ThirdPartyLogisticsPermissions.ChannelsConfigure)]
    public async Task<IActionResult> Close(Guid channelId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.ReasonMembers, b => new ReasonBody(b.String("reason"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new CloseThirdPartyChannelCommand(channelId, body.Reason, key, version), ct), c => c.Version);
    }

    [HttpPost("third-party-logistics/channels/{channelId:guid}/open")]
    [HasPermission(ThirdPartyLogisticsPermissions.ChannelsConfigure)]
    public async Task<IActionResult> Open(Guid channelId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.ReasonMembers, b => new ReasonBody(b.String("reason"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new OpenThirdPartyChannelCommand(channelId, body.Reason, key, version), ct), c => c.Version);
    }

    // ── plumbing ──────────────────────────────────────────────────────────────────────────────────────────

    private sealed record FormBody(ThirdPartyChannelFormInput Form, string? Key);

    private sealed record ReasonBody(string? Reason, string? Key);
}
