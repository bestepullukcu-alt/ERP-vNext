using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.WaveKpis.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.WavePlanning;

/// <summary>
/// WMS-WAVE-BUNDLE v1 (draft §4.2, DL-5) — the performance series of MOD-0180 under <c>/api/warehouse/waves/kpis</c> (pack §3, §8.16; the base
/// is the controller's, the template names the whole path; namespace <c>Controllers.WavePlanning</c>). Two GETs — both reads: nothing is
/// stored and no central record is written (pack §21). The series carries <c>warehouse.waves.kpis.read</c>; the CSV carries its OWN key
/// <c>warehouse.waves.kpis.export</c> (a reader of the page alone gets 403). The scope is the token's tenant + the selected company — a
/// tenant or a company named in the query is refused. The fixed segment <c>kpis</c> matches before <c>{waveId:guid}</c>.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class WaveKpisController : CustomBaseController
{
    private static readonly string[] ScopeParameters = ["tenantId", "legalEntityId", "tenant_id", "legal_entity_id"];

    private readonly IMediator _mediator;

    public WaveKpisController(IMediator mediator) => _mediator = mediator;

    [HttpGet("waves/kpis")]
    [HasPermission(WavePermissions.KpisRead)]
    public async Task<IActionResult> Get([FromQuery] string? warehouseId, [FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? waveType,
        CancellationToken ct)
    {
        if (ScopeInQuery() is { } refusal) return refusal;
        return CreateActionResultInstance(await _mediator.Send(new GetWaveKpiSeriesQuery(warehouseId, from, to, waveType), ct));
    }

    /// <summary>The same series as CSV: the header row in the request's <c>Accept-Language</c>, the numbers in the invariant culture.</summary>
    [HttpGet("waves/kpis/export")]
    [HasPermission(WavePermissions.KpisExport)]
    public async Task<IActionResult> Export([FromQuery] string? warehouseId, [FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? waveType,
        CancellationToken ct)
    {
        if (ScopeInQuery() is { } refusal) return refusal;
        var language = Request.GetTypedHeaders().AcceptLanguage.OrderByDescending(l => l.Quality ?? 1).Select(l => l.Value.Value).FirstOrDefault();
        var response = await _mediator.Send(new ExportWaveKpiCsvQuery(warehouseId, from, to, waveType, language), ct);
        if (!response.IsSuccessful || response.Data is null) return CreateActionResultInstance(response);
        return File(response.Data.Content, "text/csv; charset=utf-8", response.Data.FileName);
    }

    /// <summary>The scope is never accepted from a caller (pack §4): the token and the company selector name it.</summary>
    private IActionResult? ScopeInQuery()
    {
        var named = Request.Query.Keys.FirstOrDefault(k => ScopeParameters.Contains(k, StringComparer.OrdinalIgnoreCase));
        return named is null
            ? null
            : ContractFailure(StatusCodes.Status400BadRequest, InventoryErrorCodes.InvalidRequest,
                $"{named} is never accepted from a query; the scope comes from the token and the company selector.");
    }
}
