using Diten.InventoryService.Api.WavePlanning;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Application.Features.Waves.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.WavePlanning;

/// <summary>
/// WMS-WAVE-BUNDLE v1 (draft §4.2, DL-3) — the exception queue of MOD-0180 under <c>/api/warehouse/waves/exceptions</c> (pack §3: the base is
/// the controller's, the template names the whole path; namespace <c>Controllers.WavePlanning</c>). GET / POST only — an exception is never
/// deleted, it is Resolved or Ignored. The queue reads carry <c>warehouse.waves.exceptions.read</c>, the action
/// <c>warehouse.waves.exceptions.resolve</c>; the scope is the token's tenant + the selected company (another company's exception is 404).
/// No business rule here: the body is parsed, the key / If-Match headers are read, and the handler decides.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class WaveExceptionsController : CustomBaseController
{
    private readonly IMediator _mediator;

    public WaveExceptionsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("waves/exceptions")]
    [HasPermission(WavePermissions.ExceptionsRead)]
    public async Task<IActionResult> List([FromQuery] string? warehouseId, [FromQuery] string[]? status, [FromQuery] string[]? kind, [FromQuery] string? waveId,
        [FromQuery] string? page, [FromQuery] string? pageSize, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetWaveExceptionListQuery(warehouseId, status ?? [], kind ?? [], waveId, page, pageSize), ct));

    [HttpGet("waves/exceptions/{exceptionId:guid}")]
    [HasPermission(WavePermissions.ExceptionsRead)]
    public async Task<IActionResult> Get(Guid exceptionId, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetWaveExceptionByIdQuery(exceptionId), ct);
        if (response.IsSuccessful && response.Data is not null) Response.Headers.ETag = $"W/\"{response.Data.Version}\"";
        return CreateActionResultInstance(response);
    }

    [HttpPost("waves/exceptions/{exceptionId:guid}/resolve")]
    [HasPermission(WavePermissions.ExceptionsResolve)]
    public async Task<IActionResult> Resolve(Guid exceptionId, CancellationToken ct)
    {
        var read = await WaveRequestReader.ReadAsync(Request.Body, WaveRequestReader.ResolveMembers,
            b => new ResolveBody(b.String("action"), b.String("targetWaveId"), b.String("reason"), b.String("idempotencyKey")), ct);
        if (read.Value is not { } body) return Invalid(read.Error);
        if (WaveSupport.KeyError(Request.Headers[InventoryContract.IdempotencyKeyHeader].ToString(), body.Key, out var key) is { } keyError) return Invalid(keyError);
        var header = Request.Headers[InventoryContract.IfMatchHeader].ToString();
        if (string.IsNullOrWhiteSpace(header)) return Invalid("If-Match is required.");

        var response = await _mediator.Send(
            new ResolveWaveExceptionCommand(exceptionId, body.Action, body.TargetWaveId, body.Reason, key, WaveSupport.ExpectedVersion(header)), ct);
        if (response.IsSuccessful && response.Data is not null) Response.Headers.ETag = $"W/\"{response.Data.Exception.Version}\"";
        return CreateActionResultInstance(response);
    }

    private sealed record ResolveBody(string? Action, string? TargetWaveId, string? Reason, string? Key);

    private IActionResult Invalid(string? message)
        => ContractFailure(StatusCodes.Status400BadRequest, InventoryErrorCodes.InvalidRequest, message ?? "The request is malformed.");
}
