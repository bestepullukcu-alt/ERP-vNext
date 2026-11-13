using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using MediatR;
using Microsoft.Extensions.Options;

namespace Diten.InventoryService.Application.Features.Waves.Handlers.CommandHandlers;

/// <summary>
/// <c>releaseWave</c> (pack §8.6 steps 1–3, §8.7, §8.5, §8.19 "Sıralama"; AC-21, AC-22 a, AC-23). Order: the key (a replay answers the stored
/// result) → the wave (404) → Releasing (409 <c>WAVE_RELEASE_IN_PROGRESS</c>) → If-Match → Draft → at least one Planned member (422
/// <c>WAVE_EMPTY</c>) → the warehouse wave managed (422) → every member's outbound still eligible (422 <c>WAVE_ORDERS_INELIGIBLE</c> with
/// each order) → the technical ceiling (422) → an exceeded business limit confirmed (409 <c>WAVE_LIMIT_CONFIRMATION_REQUIRED</c>) → the route,
/// with ONE LOCATION read for all its bins. Nothing is written up to here. Then R1 — the wave Releasing with its lock, the plan, the route
/// summary and the request, the <c>ReleaseStarted</c> key event and the gate write on the warehouse setting, ONE transaction: a warehouse
/// switched off meanwhile → 422 <c>WAVE_SETTINGS_REQUIRED</c>, nothing written — and steps 4–5 (<see cref="WaveReleaseEngine"/>).
/// </summary>
public sealed class ReleaseWaveHandler : WaveCommandHandler, IRequestHandler<ReleaseWaveCommand, Response<WaveReleaseResultDto>>
{
    private readonly WaveChecks _checks;
    private readonly IWaveInventoryReader _inventory;
    private readonly WaveReleaseEngine _engine;
    private readonly WaveOptions _options;

    public ReleaseWaveHandler(IWaveRepository repository, WaveSupport support, WaveChecks checks, IWaveInventoryReader inventory, WaveReleaseEngine engine,
        IOptions<WaveOptions> options) : base(repository, support)
    {
        _checks = checks;
        _inventory = inventory;
        _engine = engine;
        _options = options.Value;
    }

    public async Task<Response<WaveReleaseResultDto>> Handle(ReleaseWaveCommand request, CancellationToken ct)
        => await AttemptAsync(request, retryGate: true, ct);

    private async Task<Response<WaveReleaseResultDto>> AttemptAsync(ReleaseWaveCommand request, bool retryGate, CancellationToken ct)
    {
        const string op = WaveContract.OpReleaseWave;
        var fingerprint = WaveSupport.Fingerprint(("op", op), ("waveId", request.WaveId.ToString("D")),
            ("confirmLimitOverride", request.ConfirmLimitOverride ? "true" : "false"));
        if (await ReplayAsync(request.WaveId, op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

        var wave = await Repository.FindAsync(request.WaveId, ct);
        if (wave is null) return WaveSupport.NotFound<WaveReleaseResultDto>();
        if (wave.Status == WaveStatus.Releasing) return WaveSupport.ReleaseInProgress<WaveReleaseResultDto>();
        if (wave.Version != request.ExpectedVersion) return WaveSupport.Conflict<WaveReleaseResultDto>();
        if (!WaveRules.IsDraft(wave)) return WaveSupport.InvalidState<WaveReleaseResultDto>(wave.Status);

        var planned = (await Repository.ActiveOrdersAsync(wave.Id, ct)).Where(m => m.State == WaveOrderState.Planned).ToList();
        if (planned.Count == 0)
            return WaveSupport.Fail<WaveReleaseResultDto>(WaveErrorCodes.Empty, "The wave has no order; add orders before releasing it.", 422);
        var (settings, settingsRefusal) = await _checks.ManagedSettingsAsync<WaveReleaseResultDto>(wave.WarehouseId, ct);
        if (settings is null) return settingsRefusal!;

        Dictionary<Guid, WaveOutbound> outbounds;
        try
        {
            outbounds = (await _inventory.OutboundsAsync(planned.Select(m => m.OutboundId).ToList(), ct)).ToDictionary(o => o.Id);
        }
        catch (WaveInventoryUnavailableException)
        {
            return WaveSupport.InventoryUnavailable<WaveReleaseResultDto>();
        }

        var ineligible = planned.Select(m => (m.OutboundId, Code: Ineligible(wave, outbounds.GetValueOrDefault(m.OutboundId)))).Where(x => x.Code is not null).ToList();
        if (ineligible.Count > 0)
        {
            return WaveSupport.Fail<WaveReleaseResultDto>(WaveErrorCodes.OrdersIneligible,
                "Not every order of the wave can be released; remove the named orders and release again.", 422, new Dictionary<string, object?>
                {
                    ["orders"] = ineligible.Select(x => new Dictionary<string, object?> { ["outboundId"] = x.OutboundId.ToString("D"), ["code"] = x.Code }).ToList()
                });
        }

        var totals = await TotalsAsync(wave.Id, ct);
        if (WaveRules.ExceedsTechnicalLimit(totals))
        {
            return WaveSupport.Fail<WaveReleaseResultDto>(WaveErrorCodes.TooLarge,
                $"A wave holds at most {WaveRules.TechnicalMaxOrders} orders and {WaveRules.TechnicalMaxPlannedTasks} planned pick tasks.", 422,
                new Dictionary<string, object?> { ["orderCount"] = totals.OrderCount, ["plannedTaskCount"] = totals.PlannedTaskCount });
        }

        var warnings = WaveRules.LimitWarnings(wave.MaxOrders, wave.MaxLines, totals);
        if (warnings.Count > 0 && !request.ConfirmLimitOverride)
        {
            return WaveSupport.Fail<WaveReleaseResultDto>(WaveErrorCodes.LimitConfirmationRequired,
                "The wave exceeds its order or line limit; confirm the release to go on.", 409, new Dictionary<string, object?>
                {
                    ["limits"] = warnings.Select(w => new Dictionary<string, object?> { ["kind"] = w.Kind.ToString(), ["limit"] = w.Limit, ["actual"] = w.Actual }).ToList()
                });
        }

        // the route: every bin of the request is read from LOCATION once, then the pure rule sorts (pack §8.7)
        var picks = planned.SelectMany(m => outbounds[m.OutboundId].Plan.Select(p => (m.OutboundId, Pick: p))).ToList();
        Dictionary<Guid, WaveBin> bins;
        try
        {
            bins = (await _inventory.BinsAsync(picks.Select(p => p.Pick.LocationId).Distinct().ToList(), ct)).ToDictionary(b => b.Id);
        }
        catch (WaveInventoryUnavailableException)
        {
            return WaveSupport.InventoryUnavailable<WaveReleaseResultDto>();
        }

        var now = Support.Now();
        var route = WaveRouteRules.Compute(picks.Select(p =>
        {
            var bin = bins.GetValueOrDefault(p.Pick.LocationId);
            return new WaveRouteInput(p.OutboundId, p.Pick.LineSeq, p.Pick.AllocSeq, p.Pick.LocationId, bin?.Code ?? p.Pick.LocationId.ToString("D"), bin?.ZoneKey ?? string.Empty);
        }), now);

        // R1
        var copy = Copy(wave);
        copy.Status = WaveStatus.Releasing;
        copy.ReleaseLeaseUntilUtc = now.AddSeconds(_options.ReleaseLeaseSeconds);
        copy.PickPlan = route.Plan.ToList();
        copy.RouteSummary = route.Summary;
        copy.ReleaseRequest = new WaveReleaseRequest
        {
            IdempotencyKey = request.IdempotencyKey, RequestFingerprint = fingerprint, ActorUserId = Support.UserId, ConfirmLimitOverride = request.ConfirmLimitOverride
        };
        copy.Version = wave.Version + 1;
        copy.UpdatedAt = now;
        var started = Support.Event(copy, WaveEventKind.ReleaseStarted, now, new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["orderCount"] = WaveSupport.Int(planned.Count),
            ["taskCount"] = WaveSupport.Int(route.Summary.TaskCount),
            ["fallbackCount"] = WaveSupport.Int(route.Summary.FallbackCount),
            ["proxyDistance"] = WaveSupport.Int(route.Summary.ProxyDistance),
            ["algorithm"] = route.Summary.Algorithm,
            ["confirmLimitOverride"] = request.ConfirmLimitOverride ? "true" : "false",
            ["limitWarnings"] = warnings.Count == 0 ? null : WaveSupport.List(warnings.Select(w => $"{w.Kind}:{w.Actual}/{w.Limit}"))
        }, request.IdempotencyKey, op, fingerprint);
        try
        {
            // pack §8.19 "Sıralama": no wave becomes Releasing in a warehouse switched off meanwhile — the gate write decides in THIS transaction
            var saved = await SaveKeyedAsync(copy, wave.Version, [started], (session, tx) => session.PassGateAsync(wave.WarehouseId, settings.Version, tx), ct);
            if (!saved)
            {
                if (await ReplayAsync(request.WaveId, op, request.IdempotencyKey, fingerprint, ct) is { } twin) return twin;
                // lost: when the warehouse was switched off meanwhile (its first round changed the wave) the answer is the switch's 422
                return (await _checks.ManagedSettingsAsync<WaveReleaseResultDto>(wave.WarehouseId, ct)).Settings is null
                    ? WaveSupport.SettingsRequired<WaveReleaseResultDto>()
                    : WaveSupport.Conflict<WaveReleaseResultDto>();
            }
        }
        catch (WaveGateClosedException)
        {
            var (still, _) = await _checks.ManagedSettingsAsync<WaveReleaseResultDto>(wave.WarehouseId, ct);
            if (still is null) return WaveSupport.SettingsRequired<WaveReleaseResultDto>();
            return retryGate ? await AttemptAsync(request, retryGate: false, ct) : WaveSupport.Conflict<WaveReleaseResultDto>();
        }

        return await _engine.CompleteAsync(wave.Id, ct);
    }

    /// <summary>Pack §8.2 rule 2 for a member at release time: null = still eligible; otherwise the row code.</summary>
    private static string? Ineligible(Wave wave, WaveOutbound? outbound)
    {
        if (outbound is null) return WaveContract.OrderNotFound;
        if (outbound.WarehouseId != wave.WarehouseId) return WaveContract.OrderOtherWarehouse;
        if (outbound.Status != WaveRules.EligibleOutboundStatus) return WaveContract.OrderNotAllocated;
        return outbound.PickIssuanceState != WaveRules.DeferredPickIssuance ? WaveContract.OrderNotDeferred : null;
    }

    /// <summary>null = this key was not used for this wave; otherwise the keyed request's stored answer (or 400 for another request).</summary>
    private async Task<Response<WaveReleaseResultDto>?> ReplayAsync(Guid waveId, string op, string key, string fingerprint, CancellationToken ct)
    {
        switch (await KeyUsedAsync(waveId, op, key, fingerprint, ct))
        {
            case null:
                return null;
            case false:
                return WaveSupport.KeyReused<WaveReleaseResultDto>();
        }

        var wave = await Repository.FindAsync(waveId, ct);
        return wave is null ? WaveSupport.NotFound<WaveReleaseResultDto>() : await _engine.StoredAnswerAsync(wave, ct);
    }
}
