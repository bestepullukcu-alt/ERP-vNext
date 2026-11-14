using Diten.InventoryService.Api.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyMappings;
using Diten.InventoryService.Application.Features.ThirdPartyMappings.Commands;
using Diten.InventoryService.Application.Features.ThirdPartyMappings.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.ThirdPartyLogistics;

/// <summary>
/// 3PL-BUNDLE v1 (draft §4.1) — MOD-0179 mappings under <c>/api/warehouse</c>. GET / POST only: update and deactivate are POST commands —
/// no PUT, no DELETE (AC-23); a mapping is never deleted. Every action carries its key at ACTION level (AC-7); the three writes share
/// <c>mappings.update</c> (pack §14 has no <c>create</c> verb for a mapping).
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class ThirdPartyMappingsController : ThirdPartyControllerBase
{
    private readonly IMediator _mediator;

    public ThirdPartyMappingsController(IMediator mediator, ThirdPartySupport support) : base(support) => _mediator = mediator;

    [HttpGet("third-party-logistics/mappings")]
    [HasPermission(ThirdPartyLogisticsPermissions.MappingsRead)]
    public async Task<IActionResult> List([FromQuery] string? partnerId, [FromQuery] string[]? kind, [FromQuery] string[]? status, [FromQuery] string? page,
        [FromQuery] string? pageSize, CancellationToken ct)
        => Result(await _mediator.Send(new GetThirdPartyMappingListQuery(partnerId, kind ?? [], status ?? [], page, pageSize), ct));

    [HttpPost("third-party-logistics/mappings")]
    [HasPermission(ThirdPartyLogisticsPermissions.MappingsUpdate)]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.MappingCreateMembers, b => new FormBody(b.Mapping(), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        return WithETag(await _mediator.Send(new CreateThirdPartyMappingCommand(body.Form, key), ct), m => m.Version);
    }

    [HttpPost("third-party-logistics/mappings/{mappingId:guid}/update")]
    [HasPermission(ThirdPartyLogisticsPermissions.MappingsUpdate)]
    public async Task<IActionResult> Update(Guid mappingId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.MappingUpdateMembers, b => new ValueBody(b.String("partnerValue"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new UpdateThirdPartyMappingCommand(mappingId, body.PartnerValue, key, version), ct), m => m.Version);
    }

    [HttpPost("third-party-logistics/mappings/{mappingId:guid}/deactivate")]
    [HasPermission(ThirdPartyLogisticsPermissions.MappingsUpdate)]
    public async Task<IActionResult> Deactivate(Guid mappingId, CancellationToken ct)
    {
        var read = await ReadAsync(ThirdPartyRequestReader.KeyOnlyMembers, b => new KeyBody(b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (KeyError(body.Key, out var key) is { } keyError) return Invalid(keyError);
        if (IfMatch() is not { } version) return Invalid("If-Match is required.");
        return WithETag(await _mediator.Send(new DeactivateThirdPartyMappingCommand(mappingId, key, version), ct), m => m.Version);
    }

    private sealed record FormBody(ThirdPartyMappingFormInput Form, string? Key);

    private sealed record ValueBody(string? PartnerValue, string? Key);

    private sealed record KeyBody(string? Key);
}
