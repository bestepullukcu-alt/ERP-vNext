using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WaveKpis;
using Diten.InventoryService.Application.Features.WaveKpis.Validators;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;

namespace Diten.InventoryService.Application.Features.WavePlanning.Services;

/// <summary>
/// MOD-0180 DL-5 — the ONE read behind the performance page and its CSV (pack §8.16: "aynı seriler aynı süzgeçle"): the filter is checked, the
/// warehouse must be an Active warehouse of the caller's company (another company's is 404), its wave setting names the time zone the days are
/// cut in (no setting or no zone → 422 <c>WAVE_SETTINGS_REQUIRED</c>; the series never falls back to the server's zone), the waves come from
/// MOD-0180's own store and the <c>Posted</c> confirmations from MOD-0178's tasks through the read-only port. Nothing is written.
/// </summary>
public sealed class WaveKpiReader(IWaveRepository repository, IWaveInventoryReader inventory)
{
    public async Task<(WaveKpiSeriesDto? Series, Response<T>? Refusal)> ReadAsync<T>(string? warehouseId, string? from, string? to, string? waveType, CancellationToken ct)
    {
        if (WaveKpiRequestValidator.Validate(warehouseId, from, to, waveType, out var filter) is { } refusal)
            return (null, WaveSupport.Fail<T>(refusal.Code, refusal.Message, 400));

        try
        {
            if (await inventory.WarehouseAsync(filter.WarehouseId, ct) is null) return (null, WaveSupport.UnknownWarehouse<T>(filter.WarehouseId, 404));
            var settings = await repository.FindSettingsAsync(filter.WarehouseId, ct);
            if (WaveCutoffRules.Zone(settings?.TimeZoneId) is not { } zone) return (null, WaveSupport.SettingsRequired<T>());

            var start = WaveKpiRules.DayStartUtc(filter.From, zone);
            var end = WaveKpiRules.DayStartUtc(filter.To.AddDays(1), zone);
            var waves = await repository.KpiWavesAsync(filter.WarehouseId, filter.WaveType, start, end, ct);
            var confirmations = await inventory.PickConfirmationsAsync(waves.Select(w => w.Id).ToList(), start, end, ct);
            var days = WaveKpiRules.Series(filter.From, filter.To, zone,
                waves.Select(w => new WaveKpiWave(w.Status, w.ReleasedAt, w.CompletedAt, w.CutoffAtUtc)).ToList(),
                confirmations.Select(c => new WaveKpiConfirmation(c.ConfirmedBy, c.ConfirmedAtUtc)).ToList());

            return (new WaveKpiSeriesDto
            {
                WarehouseId = filter.WarehouseId.ToString("D"),
                From = WaveKpiRules.Wire(filter.From),
                To = WaveKpiRules.Wire(filter.To),
                WaveType = filter.WaveType?.ToString(),
                Days = days.Select(d => new WaveKpiDayDto
                {
                    Date = WaveKpiRules.Wire(d.Date),
                    ReleasedCount = d.ReleasedCount,
                    AvgCompletionMinutes = d.AvgCompletionMinutes,
                    CutoffHitRate = d.CutoffHitRate,
                    LinesPerPickerHour = d.LinesPerPickerHour
                }).ToList()
            }, null);
        }
        catch (WaveInventoryUnavailableException)
        {
            return (null, WaveSupport.InventoryUnavailable<T>());
        }
    }
}
