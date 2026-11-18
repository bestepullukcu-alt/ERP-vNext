using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.Waves;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using Microsoft.Extensions.Logging;

namespace Diten.InventoryService.Application.Features.WavePlanning.Services;

/// <summary>
/// Steps 4–5 of the release (pack §8.6), shared by the request (<c>ReleaseWaveCommand</c>, after its R1 write) and the recovery
/// (<c>CompleteWaveReleaseCommand</c>): for a wave that IS Releasing,
/// <list type="number">
/// <item>each still-Planned member, in the order of its first pick in the STORED plan, is handed to MOD-0178's port with the plan's items —
/// the route is never recomputed here (AC-21 c, AC-28); the port's answer is written to the membership at once (R2): <c>Issued</c> with the
/// task ids, or <c>Excluded</c> with the port's code. A port answer that was already written earlier is a replay — no second task;</item>
/// <item>a technical failure stops the loop: the wave stays Releasing and the answer is 503 <c>WAVE_RELEASE_OUTCOME_UNKNOWN</c>;</item>
/// <item>R3: at least one order issued → the wave is Released (events <c>OrderExcluded</c> per excluded order + <c>Released</c>); none →
/// back to Draft with <c>ReleaseAborted</c>, the plan dropped and this attempt's Excluded memberships closed as Removed
/// (<c>ReleaseAborted</c>) — a Draft never keeps an Excluded member (F-7); 422 <c>WAVE_NOTHING_ISSUED</c>.</item>
/// </list>
/// Every write is a compare-and-set; a writer that loses answers what the stored wave says.
/// </summary>
public sealed class WaveReleaseEngine
{
    private readonly IWaveRepository _waves;
    private readonly IWavePickIssuance _issuance;
    private readonly WaveSupport _support;
    private readonly ILogger<WaveReleaseEngine> _logger;

    public WaveReleaseEngine(IWaveRepository waves, IWavePickIssuance issuance, WaveSupport support, ILogger<WaveReleaseEngine> logger)
    {
        _waves = waves;
        _issuance = issuance;
        _support = support;
        _logger = logger;
    }

    /// <summary>Runs steps 4–5 for the wave and answers the release (200 / 422 / 503); a wave that is no longer Releasing answers its stored result.</summary>
    public async Task<Response<WaveReleaseResultDto>> CompleteAsync(Guid waveId, CancellationToken ct)
    {
        var wave = await _waves.FindAsync(waveId, ct);
        if (wave is null) return WaveSupport.NotFound<WaveReleaseResultDto>();
        if (wave.Status != WaveStatus.Releasing) return await StoredAnswerAsync(wave, ct);

        var actor = wave.ReleaseRequest?.ActorUserId ?? _support.UserId;
        var planned = await _waves.OrdersInStatesAsync(waveId, [WaveOrderState.Planned], ct);
        var firstPick = wave.PickPlan.GroupBy(p => p.OutboundId).ToDictionary(g => g.Key, g => g.Min(p => p.Sequence));
        // DL-3 (pack §8.6 steps 4–5): an order the port answers Ineligible leaves the wave WITH an exception — the same detection key is
        // never opened twice (an order re-added after an aborted attempt keeps its first row, also when that row was Ignored)
        var knownExceptions = (await _waves.WaveExceptionsAsync(waveId, ct)).Select(e => e.SubjectKey).ToHashSet(StringComparer.Ordinal);
        foreach (var order in planned.OrderBy(o => firstPick.GetValueOrDefault(o.OutboundId, int.MaxValue)).ThenBy(o => o.OutboundId.ToString("D"), StringComparer.Ordinal))
        {
            var items = wave.PickPlan.Where(p => p.OutboundId == order.OutboundId).Select(p => new WaveIssueItem(p.AllocSeq, p.LocationId, p.Sequence)).ToList();
            try
            {
                var result = await _issuance.IssueAsync(new WaveIssueRequest(wave.Id, wave.Number, actor, order.OutboundId, items), ct);
                var at = _support.Now();
                WaveException? exception = null;
                if (!result.Issued)
                {
                    var kind = result.Code == WaveIssueIneligibleCode.OutboundCancelled ? WaveExceptionKind.OrderCancelledInWave : WaveExceptionKind.OrderNotIssuable;
                    var key = WaveReconcileRules.Key(kind, wave.Id, order.OutboundId);
                    if (knownExceptions.Add(key))
                        exception = WaveExceptions.New(wave, new WaveExceptionFinding(kind, key, order.OutboundId, order.OutboundNumber, null, null, null), at);
                }

                await _waves.InTransactionAsync(async (session, tx) =>
                {
                    var written = result.Issued
                        ? await session.MarkOrderIssuedAsync(order.Id, order.Version, result.TaskIds, result.TaskNumbers, at, tx)
                        : await session.CloseOrderAsync(order.Id, order.Version, WaveOrderState.Planned, WaveOrderState.Excluded, result.Code?.ToString(), null, at, tx);
                    // the exception is written with the Excluded membership, in the same transaction (DetectedAt = the release's time)
                    if (written && exception is not null) await session.InsertExceptionsAsync([exception], tx);
                    return new WaveWriteOutcome(written ? 1 : 0, wave.Id);
                }, ct);
            }
            catch (Exception ex)
            {
                // a failure, a timeout or a cancellation may come AFTER MOD-0178 committed: never read as "not issued" (the port replays)
                _logger.LogWarning(ex, "wms.wave.release_outcome_unknown {WaveId} {WaveNumber} {OutboundId}", wave.Id, wave.Number, order.OutboundId);
                return OutcomeUnknown();
            }
        }

        try
        {
            return await FinishAsync(wave, actor, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "wms.wave.release_finish_failed {WaveId} {WaveNumber}", wave.Id, wave.Number);
            return OutcomeUnknown();
        }
    }

    /// <summary>R3 (pack §8.6 step 5).</summary>
    private async Task<Response<WaveReleaseResultDto>> FinishAsync(Wave wave, Guid actor, CancellationToken ct)
    {
        var members = await _waves.OrdersInStatesAsync(wave.Id, [WaveOrderState.Issued, WaveOrderState.Excluded], ct);
        var issued = members.Where(m => m.State == WaveOrderState.Issued).ToList();
        var excluded = members.Where(m => m.State == WaveOrderState.Excluded).ToList();
        var excludedText = excluded.Count == 0 ? null : WaveSupport.List(excluded.Select(e => $"{e.OutboundNumber}:{e.CloseReason}"));
        var now = _support.Now();
        var copy = WaveSupport.Copy(wave);
        copy.Version = wave.Version + 1;
        copy.UpdatedAt = now;
        copy.ReleaseLeaseUntilUtc = null;
        var events = new List<WaveEvent>();
        // the exceptions THIS attempt opened (written with the Excluded membership: the same instant) get their timeline row here — R2 does
        // not write the wave, so the wave's event sequence is taken in R3
        var opened = (await _waves.WaveExceptionsAsync(wave.Id, ct))
            .Where(x => excluded.Any(e => e.OutboundId == x.OutboundId && e.ClosedAt == x.DetectedAt)).ToDictionary(x => x.OutboundId!.Value);
        if (issued.Count > 0)
        {
            copy.Status = WaveStatus.Released;
            copy.ReleasedBy = actor;
            copy.ReleasedAt = now;
            foreach (var e in excluded)
            {
                events.Add(_support.Event(copy, WaveEventKind.OrderExcluded, now, new Dictionary<string, string?>(StringComparer.Ordinal)
                {
                    ["outboundId"] = e.OutboundId.ToString("D"), ["outboundNumber"] = e.OutboundNumber, ["code"] = e.CloseReason
                }));
                if (opened.TryGetValue(e.OutboundId, out var raised)) events.Add(_support.Event(copy, WaveEventKind.ExceptionRaised, now, WaveExceptions.Data(raised)));
            }

            events.Add(_support.Event(copy, WaveEventKind.Released, now, new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["issuedOrderCount"] = WaveSupport.Int(issued.Count),
                ["issuedTaskCount"] = WaveSupport.Int(issued.Sum(o => o.IssuedTaskIds.Count)),
                ["excludedOrderCount"] = WaveSupport.Int(excluded.Count),
                ["excludedOrders"] = excludedText,
                ["issuedOutboundNumbers"] = WaveSupport.List(issued.Select(o => o.OutboundNumber).Order(StringComparer.Ordinal)),
                ["taskNumbers"] = WaveSupport.List(issued.SelectMany(o => o.IssuedTaskNumbers).Order(StringComparer.Ordinal))
            }));
        }
        else
        {
            // nothing was opened: the wave is a Draft again, with no plan and no Excluded member
            copy.Status = WaveStatus.Draft;
            copy.PickPlan = [];
            copy.RouteSummary = null;
            copy.ReleaseRequest = null;
            // the attempt's exceptions stay Open although its Excluded memberships are closed as Removed (pack §8.6 step 5)
            foreach (var e in excluded)
            {
                if (opened.TryGetValue(e.OutboundId, out var raised)) events.Add(_support.Event(copy, WaveEventKind.ExceptionRaised, now, WaveExceptions.Data(raised)));
            }

            events.Add(_support.Event(copy, WaveEventKind.ReleaseAborted, now, new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["excludedOrderCount"] = WaveSupport.Int(excluded.Count), ["orders"] = excludedText
            }));
        }

        var saved = false;
        try
        {
            var outcome = await _waves.InTransactionAsync(async (session, tx) =>
            {
                if (!await session.ReplaceWaveAsync(copy, wave.Version, tx)) return new WaveWriteOutcome(0, wave.Id);
                if (issued.Count == 0)
                {
                    foreach (var e in excluded)
                    {
                        if (!await session.CloseOrderAsync(e.Id, e.Version, WaveOrderState.Excluded, WaveOrderState.Removed, WaveRules.CloseReasonReleaseAborted, null, now, tx))
                            throw new ReleaseWriteLostException();
                    }
                }

                await session.InsertEventsAsync(events, tx);
                return new WaveWriteOutcome(1, wave.Id);
            }, ct);
            saved = outcome.Affected == 1;
        }
        catch (ReleaseWriteLostException)
        {
            // a membership changed inside R3: another writer finished the release
        }
        catch (WaveDuplicateException ex) when (ex.Index == WaveUniqueIndex.Event)
        {
            // a concurrent finisher wrote the same timeline seq
        }

        if (!saved)
        {
            var current = await _waves.FindAsync(wave.Id, ct);
            return current is null ? WaveSupport.NotFound<WaveReleaseResultDto>() : await StoredAnswerAsync(current, ct);
        }

        var rows = excluded.Select(e => new WaveExcludedOrderDto(e.OutboundId.ToString("D"), e.OutboundNumber, e.CloseReason ?? string.Empty)).ToList();
        return issued.Count > 0 ? await ReleasedAsync(copy, issued, rows, ct) : NothingIssued(rows);
    }

    /// <summary>
    /// What a wave that is NOT being released by this call answers to a release (the replay of a keyed request, or a writer that lost):
    /// Releasing → 409 in progress; Released and after → 200 with the stored result; Draft / Cancelled → the attempt was aborted, 422.
    /// </summary>
    public async Task<Response<WaveReleaseResultDto>> StoredAnswerAsync(Wave wave, CancellationToken ct)
    {
        if (wave.Status == WaveStatus.Releasing) return WaveSupport.ReleaseInProgress<WaveReleaseResultDto>();
        if (wave.Status is WaveStatus.Draft or WaveStatus.Cancelled) return NothingIssued([]);
        var members = await _waves.OrdersInStatesAsync(wave.Id, Enum.GetValues<WaveOrderState>(), ct);
        return await ReleasedAsync(wave, members.Where(m => m.IssuedAtUtc is not null).ToList(),
            members.Where(m => m.State == WaveOrderState.Excluded)
                .Select(e => new WaveExcludedOrderDto(e.OutboundId.ToString("D"), e.OutboundNumber, e.CloseReason ?? string.Empty)).ToList(), ct);
    }

    private async Task<Response<WaveReleaseResultDto>> ReleasedAsync(Wave wave, IReadOnlyList<WaveOrder> issued, IReadOnlyList<WaveExcludedOrderDto> excluded,
        CancellationToken ct)
    {
        var totals = (await _waves.TotalsAsync([wave.Id], ct)).GetValueOrDefault(wave.Id, WaveTotals.Empty);
        return Response<WaveReleaseResultDto>.Success(new WaveReleaseResultDto(WaveReads.Dto(wave, totals), issued.Count, issued.Sum(o => o.IssuedTaskIds.Count), excluded));
    }

    private static Response<WaveReleaseResultDto> NothingIssued(IReadOnlyList<WaveExcludedOrderDto> excluded)
        => WaveSupport.Fail<WaveReleaseResultDto>(WaveErrorCodes.NothingIssued, "No pick task could be opened; the wave is a draft again.", 422,
            new Dictionary<string, object?>
            {
                ["orders"] = excluded.Select(e => new Dictionary<string, object?> { ["outboundId"] = e.OutboundId, ["outboundNumber"] = e.OutboundNumber, ["code"] = e.Code }).ToList()
            });

    private static Response<WaveReleaseResultDto> OutcomeUnknown()
        => WaveSupport.Fail<WaveReleaseResultDto>(WaveErrorCodes.ReleaseOutcomeUnknown,
            "The release did not finish; the warehouse maintenance completes it with the same request.", 503);

    private sealed class ReleaseWriteLostException() : Exception("A membership changed inside the release's last write.");
}
