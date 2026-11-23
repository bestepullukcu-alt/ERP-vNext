using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Queries;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Handlers.QueryHandlers;

/// <summary><c>getWave</c>: the wave of the caller's company, or 404 (another tenant's / company's wave does not exist here).</summary>
public sealed class GetWaveByIdHandler(IWaveRepository repository, WaveFacts facts, WaveSupport support) : IRequestHandler<GetWaveByIdQuery, Response<WaveDto>>
{
    public async Task<Response<WaveDto>> Handle(GetWaveByIdQuery request, CancellationToken ct)
    {
        var wave = await repository.FindAsync(request.WaveId, ct);
        if (wave is null) return WaveSupport.NotFound<WaveDto>();
        var totals = (await repository.TotalsAsync([wave.Id], ct)).GetValueOrDefault(wave.Id, WaveTotals.Empty);
        try
        {
            // DL-3 (pack §8.8, §8.11): progress and risk are computed at read time from MOD-0178's records; nothing is written
            var settings = await repository.FindSettingsAsync(wave.WarehouseId, ct);
            return Response<WaveDto>.Success(await facts.WithProgressAsync(WaveReads.Dto(wave, totals), wave, settings, support.Now(), ct));
        }
        catch (WavePlanning.Ports.WaveInventoryUnavailableException)
        {
            return WaveSupport.InventoryUnavailable<WaveDto>();
        }
    }
}
