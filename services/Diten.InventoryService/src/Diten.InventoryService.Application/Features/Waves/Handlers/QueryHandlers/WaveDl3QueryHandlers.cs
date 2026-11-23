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

/// <summary>The exception queue of a warehouse (pack §3), newest detection first; tenant + company scoped by the repository.</summary>
public sealed class GetWaveExceptionListHandler(IWaveRepository repository) : IRequestHandler<GetWaveExceptionListQuery, Response<WaveExceptionPageDto>>
{
    public async Task<Response<WaveExceptionPageDto>> Handle(GetWaveExceptionListQuery request, CancellationToken ct)
    {
        if (WavePaging.Parse(request.Page, request.PageSize) is not { } paging) return WaveSupport.Invalid<WaveExceptionPageDto>("page must be 1 or more and pageSize 1-200.");
        if (!WaveSupport.TryParseId(request.WarehouseId, out var warehouse))
            return WaveSupport.Invalid<WaveExceptionPageDto>("warehouseId is required and must be a canonical UUID.");
        var statuses = new List<WaveExceptionStatus>();
        foreach (var raw in request.Status)
        {
            if (!Enum.TryParse<WaveExceptionStatus>(raw, false, out var s) || !Enum.IsDefined(s) || raw != s.ToString())
                return WaveSupport.Invalid<WaveExceptionPageDto>("status must be one of " + string.Join(", ", Enum.GetNames<WaveExceptionStatus>()) + ".");
            statuses.Add(s);
        }

        var kinds = new List<WaveExceptionKind>();
        foreach (var raw in request.Kind)
        {
            if (!Enum.TryParse<WaveExceptionKind>(raw, false, out var k) || !Enum.IsDefined(k) || raw != k.ToString())
                return WaveSupport.Invalid<WaveExceptionPageDto>("kind must be one of " + string.Join(", ", Enum.GetNames<WaveExceptionKind>()) + ".");
            kinds.Add(k);
        }

        Guid? waveId = null;
        if (request.WaveId is not null)
        {
            if (!WaveSupport.TryParseId(request.WaveId, out var parsed)) return WaveSupport.Invalid<WaveExceptionPageDto>("waveId must be a canonical UUID.");
            waveId = parsed;
        }

        var page = await repository.ExceptionsAsync(new WaveExceptionQuery(warehouse, statuses, kinds, waveId, paging.Page, paging.PageSize), ct);
        return Response<WaveExceptionPageDto>.Success(new WaveExceptionPageDto(page.Items.Select(WaveReads.Exception).ToList(), page.Total, paging.Page, paging.PageSize));
    }
}

public sealed class GetWaveExceptionByIdHandler(IWaveRepository repository) : IRequestHandler<GetWaveExceptionByIdQuery, Response<WaveExceptionDto>>
{
    public async Task<Response<WaveExceptionDto>> Handle(GetWaveExceptionByIdQuery request, CancellationToken ct)
    {
        var exception = await repository.FindExceptionAsync(request.ExceptionId, ct);
        return exception is null
            ? WaveSupport.Fail<WaveExceptionDto>(WaveErrorCodes.ExceptionNotFound, "Wave exception not found.", 404)
            : Response<WaveExceptionDto>.Success(WaveReads.Exception(exception));
    }
}

/// <summary>
/// The dashboard counts of a warehouse (pack §8.15; draft <c>WaveDashboard</c>), all computed at read time — nothing is stored: waves
/// released today (the day of the warehouse time zone; UTC when the warehouse has none), open waves (Released / Picking), the open waves
/// at risk (pack §8.11, with the progress read from MOD-0178), the average minutes from release to completion over the last 7 days, the
/// open exceptions, and the pending orders that are in no active wave (pack §4.5).
/// </summary>
public sealed class GetWaveDashboardHandler(IWaveRepository repository, IWaveInventoryReader inventory, WaveFacts facts, WaveSupport support)
    : IRequestHandler<GetWaveDashboardQuery, Response<WaveDashboardDto>>
{
    public async Task<Response<WaveDashboardDto>> Handle(GetWaveDashboardQuery request, CancellationToken ct)
    {
        if (!WaveSupport.TryParseId(request.WarehouseId, out var warehouse))
            return WaveSupport.Invalid<WaveDashboardDto>("warehouseId is required and must be a canonical UUID.");

        var now = support.Now();
        var settings = await repository.FindSettingsAsync(warehouse, ct);
        var (dayStart, dayEnd) = LocalDay(now, settings?.TimeZoneId);
        var open = await repository.WavesInStatusesAsync(warehouse, [WaveStatus.Released, WaveStatus.Picking], null, ct);
        var done = await repository.WavesInStatusesAsync(warehouse, [WaveStatus.Completed, WaveStatus.PartiallyCompleted], now.AddDays(-7), ct);
        var minutes = done.Where(w => w is { CompletedAt: not null, ReleasedAt: not null }).Select(w => (w.CompletedAt!.Value - w.ReleasedAt!.Value).TotalMinutes).ToList();

        try
        {
            var atRisk = 0;
            foreach (var wave in open)
            {
                var read = await facts.ReadAsync(wave, ct);
                var progress = WaveReconcileRules.Progress(read.Orders, read.Tasks);
                if (WaveReconcileRules.AtRisk(wave.Status, wave.CutoffAtUtc, now, progress.PickPercent,
                        settings?.RiskMinutesBeforeCutoff ?? WaveRules.DefaultRiskMinutesBeforeCutoff, settings?.RiskProgressPercent ?? WaveRules.DefaultRiskProgressPercent))
                    atRisk++;
            }

            var inWave = await repository.ActiveOutboundIdsAsync(warehouse, ct);
            var notInWave = (await inventory.CandidatesAsync(new WaveCandidateQuery(warehouse, null, null, false, inWave, 1, 1), ct)).Total;
            return Response<WaveDashboardDto>.Success(new WaveDashboardDto
            {
                ReleasedToday = await repository.ReleasedCountAsync(warehouse, dayStart, dayEnd, ct),
                Open = open.Count,
                AtRisk = atRisk,
                AvgCompletionMinutes7d = minutes.Count == 0 ? null : (int)Math.Round(minutes.Average(), MidpointRounding.AwayFromZero),
                OpenExceptions = await repository.OpenExceptionCountAsync(warehouse, ct),
                DeferredNotInWave = notInWave
            });
        }
        catch (WaveInventoryUnavailableException)
        {
            return WaveSupport.InventoryUnavailable<WaveDashboardDto>();
        }
    }

    /// <summary>The UTC bounds of "today" in the warehouse time zone (an unknown or missing zone is read as UTC).</summary>
    private static (DateTimeOffset Start, DateTimeOffset End) LocalDay(DateTimeOffset now, string? timeZoneId)
    {
        var zone = TimeZoneInfo.Utc;
        if (!string.IsNullOrEmpty(timeZoneId))
        {
            try
            {
                zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                zone = TimeZoneInfo.Utc;
            }
        }

        var local = TimeZoneInfo.ConvertTime(now, zone);
        var midnight = new DateTime(local.Year, local.Month, local.Day, 0, 0, 0, DateTimeKind.Unspecified);
        var start = new DateTimeOffset(midnight, zone.GetUtcOffset(midnight));
        var next = midnight.AddDays(1);
        return (start.ToUniversalTime(), new DateTimeOffset(next, zone.GetUtcOffset(next)).ToUniversalTime());
    }
}
