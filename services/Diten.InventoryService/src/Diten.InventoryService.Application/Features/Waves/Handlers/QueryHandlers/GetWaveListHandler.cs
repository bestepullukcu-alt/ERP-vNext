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

/// <summary>
/// <c>listWaves</c> (draft §4.1): the caller's company and the warehouse asked for — the warehouse is required (pack §8.1); earliest cutoff
/// first; a bad parameter is 400.
/// </summary>
public sealed class GetWaveListHandler(IWaveRepository repository, WaveFacts facts, WaveSupport support) : IRequestHandler<GetWaveListQuery, Response<WavePageDto>>
{
    public async Task<Response<WavePageDto>> Handle(GetWaveListQuery request, CancellationToken ct)
    {
        if (WavePaging.Parse(request.Page, request.PageSize) is not { } paging) return WaveSupport.Invalid<WavePageDto>("page must be ≥ 1 and pageSize 1-200.");
        if (!WaveSupport.TryParseId(request.WarehouseId, out var warehouse)) return WaveSupport.Invalid<WavePageDto>("warehouseId is required and must be a canonical UUID.");
        var statuses = new List<WaveStatus>();
        foreach (var raw in request.Status)
        {
            if (!Enum.TryParse<WaveStatus>(raw, false, out var s) || !Enum.IsDefined(s) || raw != s.ToString())
                return WaveSupport.Invalid<WavePageDto>("status must be one of " + string.Join(", ", Enum.GetNames<WaveStatus>()) + ".");
            statuses.Add(s);
        }

        WaveType? type = null;
        if (request.WaveType is not null)
        {
            if (!Enum.TryParse<WaveType>(request.WaveType, false, out var t) || !Enum.IsDefined(t) || request.WaveType != t.ToString())
                return WaveSupport.Invalid<WavePageDto>("waveType must be one of " + string.Join(", ", Enum.GetNames<WaveType>()) + ".");
            type = t;
        }

        if (!Instant(request.CutoffFrom, out var from) || !Instant(request.CutoffTo, out var to))
            return WaveSupport.Invalid<WavePageDto>("cutoffFrom and cutoffTo must be UTC instants (yyyy-MM-ddTHH:mm:ss[.fff]Z).");

        if (request.AtRisk is not (null or "true" or "false")) return WaveSupport.Invalid<WavePageDto>("atRisk must be true or false.");
        if (request.AtRisk == "true") return await AtRiskAsync(warehouse, statuses, type, WaveSupport.Trimmed(request.Q), from, to, paging.Page, paging.PageSize, ct);

        var page = await repository.ListAsync(new WaveQuery(warehouse, statuses, type, WaveSupport.Trimmed(request.Q), from, to, paging.Page, paging.PageSize), ct);
        var totals = await repository.TotalsAsync(page.Items.Select(w => w.Id).ToList(), ct);
        var items = new List<WaveDto>(page.Items.Count);
        try
        {
            // DL-3: the list answers progress and risk too (the dashboard's "at risk" filter reads them); the warehouse is one, so is its setting
            var settings = page.Items.Count == 0 ? null : await repository.FindSettingsAsync(warehouse, ct);
            var now = support.Now();
            foreach (var w in page.Items)
                items.Add(await facts.WithProgressAsync(WaveReads.Dto(w, totals.GetValueOrDefault(w.Id, WaveTotals.Empty)), w, settings, now, ct));
        }
        catch (WavePlanning.Ports.WaveInventoryUnavailableException)
        {
            return WaveSupport.InventoryUnavailable<WavePageDto>();
        }

        return Response<WavePageDto>.Success(new WavePageDto(items, page.Total, paging.Page, paging.PageSize));
    }

    /// <summary>
    /// K-6: risk is never stored (pack §8.11), so it cannot be a store filter. Only an open wave can be at risk: the Released / Picking
    /// waves of the warehouse that pass the other filters are read (a <c>status</c> filter narrows them — the intersection), the risk of
    /// each is computed NOW, and the page is cut from the risky ones. <c>total</c> is the number of risky waves.
    /// </summary>
    private async Task<Response<WavePageDto>> AtRiskAsync(Guid warehouse, IReadOnlyCollection<WaveStatus> statuses, WaveType? type, string? search, DateTimeOffset? from,
        DateTimeOffset? to, int pageNumber, int pageSize, CancellationToken ct)
    {
        WaveStatus[] open = [WaveStatus.Released, WaveStatus.Picking];
        var wanted = statuses.Count == 0 ? open : open.Where(statuses.Contains).ToArray();
        if (wanted.Length == 0) return Response<WavePageDto>.Success(new WavePageDto([], 0, pageNumber, pageSize));

        var waves = new List<Domain.WavePlanning.Entities.Wave>();
        for (var n = 1; ; n++)
        {
            var batch = await repository.ListAsync(new WaveQuery(warehouse, wanted, type, search, from, to, n, WaveContract.MaxPageSize), ct);
            waves.AddRange(batch.Items);
            if (batch.Items.Count < WaveContract.MaxPageSize || waves.Count >= batch.Total) break;
        }

        var risky = new List<WaveDto>();
        try
        {
            var settings = waves.Count == 0 ? null : await repository.FindSettingsAsync(warehouse, ct);
            var totals = await repository.TotalsAsync(waves.Select(w => w.Id).ToList(), ct);
            var now = support.Now();
            foreach (var w in waves)
            {
                var dto = await facts.WithProgressAsync(WaveReads.Dto(w, totals.GetValueOrDefault(w.Id, WaveTotals.Empty)), w, settings, now, ct);
                if (dto.AtRisk == true) risky.Add(dto);
            }
        }
        catch (WavePlanning.Ports.WaveInventoryUnavailableException)
        {
            return WaveSupport.InventoryUnavailable<WavePageDto>();
        }

        return Response<WavePageDto>.Success(new WavePageDto(risky.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList(), risky.Count, pageNumber, pageSize));
    }

    private static bool Instant(string? raw, out DateTimeOffset? value)
    {
        value = null;
        if (raw is null) return true;
        if (!raw.EndsWith('Z') || !DateTimeOffset.TryParse(raw, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out var parsed))
            return false;
        value = parsed;
        return true;
    }
}
