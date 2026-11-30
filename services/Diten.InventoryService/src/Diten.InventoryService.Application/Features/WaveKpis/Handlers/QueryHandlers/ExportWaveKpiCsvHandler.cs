using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WaveKpis.Queries;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using MediatR;

namespace Diten.InventoryService.Application.Features.WaveKpis.Handlers.QueryHandlers;

/// <summary>
/// The CSV of the performance series (pack §8.16): the SAME read as the page (one reader), written with the header in the request's language
/// and the numbers in the invariant culture. The file is not stored; a read writes no central record (pack §21, Q-18 = A).
/// </summary>
public sealed class ExportWaveKpiCsvHandler(WaveKpiReader reader) : IRequestHandler<ExportWaveKpiCsvQuery, Response<WaveKpiCsvDto>>
{
    public async Task<Response<WaveKpiCsvDto>> Handle(ExportWaveKpiCsvQuery request, CancellationToken ct)
    {
        var (series, refusal) = await reader.ReadAsync<WaveKpiCsvDto>(request.WarehouseId, request.From, request.To, request.WaveType, ct);
        if (series is null) return refusal!;
        return Response<WaveKpiCsvDto>.Success(new WaveKpiCsvDto(WaveKpiCsv.Render(series, WaveKpiText.Normal(request.Language)), WaveKpiCsv.FileName(series)));
    }
}
