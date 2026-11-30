using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WaveKpis.Queries;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using MediatR;

namespace Diten.InventoryService.Application.Features.WaveKpis.Handlers.QueryHandlers;

/// <summary>The performance series of a warehouse (pack §8.16) — read, computed, answered; nothing stored, no central record (pack §21).</summary>
public sealed class GetWaveKpiSeriesHandler(WaveKpiReader reader) : IRequestHandler<GetWaveKpiSeriesQuery, Response<WaveKpiSeriesDto>>
{
    public async Task<Response<WaveKpiSeriesDto>> Handle(GetWaveKpiSeriesQuery request, CancellationToken ct)
    {
        var (series, refusal) = await reader.ReadAsync<WaveKpiSeriesDto>(request.WarehouseId, request.From, request.To, request.WaveType, ct);
        return series is null ? refusal! : Response<WaveKpiSeriesDto>.Success(series);
    }
}
