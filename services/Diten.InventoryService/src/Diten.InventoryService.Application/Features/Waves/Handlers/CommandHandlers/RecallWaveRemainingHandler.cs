using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.InventoryService.Application.Features.Waves.Handlers.CommandHandlers;

/// <summary>
/// <see cref="RecallWaveRemainingCommand"/> (pack §8.9). For each Issued order, in number order:
/// <list type="number">
/// <item>MOD-0178's port decides — <c>Withdrawn</c> (its untouched tasks were cancelled, the outbound is Deferred again), <c>Started</c>
/// (a task was touched: the order stays, an order is never split) or a technical failure;</item>
/// <item>a withdrawn order's membership is closed at once as <c>Withdrawn</c> (its own transaction, conditional on state + version), so
/// the order is free for another Draft wave;</item>
/// <item>last, the wave gets the recall in <c>Recalls[]</c> and one <c>RemainingRecalled</c> timeline row with the reason.</item>
/// </list>
/// A technical failure on an order is a row in <c>failed[]</c> of a 200 answer: the order stays Issued and the command can be sent again
/// with the same key — the port replays, so a repeated withdrawal cancels nothing twice. The key is stored only by a recall without a
/// failed row. The wave's status is not changed here: the reconcile round decides (PartiallyCompleted once the rest is done).
/// </summary>
public sealed class RecallWaveRemainingHandler : WaveCommandHandler, IRequestHandler<RecallWaveRemainingCommand, Response<WaveRecallResultDto>>
{
    private const int FinalWriteAttempts = 3;

    private readonly IWavePickIssuance _issuance;
    private readonly ILogger<RecallWaveRemainingHandler> _logger;

    public RecallWaveRemainingHandler(IWaveRepository repository, WaveSupport support, IWavePickIssuance issuance, ILogger<RecallWaveRemainingHandler> logger)
        : base(repository, support)
    {
        _issuance = issuance;
        _logger = logger;
    }

    public async Task<Response<WaveRecallResultDto>> Handle(RecallWaveRemainingCommand request, CancellationToken ct)
    {
        const string op = WaveContract.OpRecallWaveRemaining;
        if (WaveRules.Reason(request.Reason) is not { } reason) return WaveSupport.ReasonRequired<WaveRecallResultDto>();
        var fingerprint = WaveSupport.Fingerprint(("op", op), ("waveId", request.WaveId.ToString("D")), ("reason", reason));
        if (await ReplayAsync(request.WaveId, op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

        var wave = await Repository.FindAsync(request.WaveId, ct);
        if (wave is null) return WaveSupport.NotFound<WaveRecallResultDto>();
        if (wave.Version != request.ExpectedVersion) return WaveSupport.Conflict<WaveRecallResultDto>();
        if (wave.Status is not (WaveStatus.Released or WaveStatus.Picking)) return WaveSupport.InvalidState<WaveRecallResultDto>(wave.Status);

        var issued = (await Repository.OrdersInStatesAsync(wave.Id, [WaveOrderState.Issued], ct)).OrderBy(m => m.OutboundNumber, StringComparer.Ordinal).ToList();
        var withdrawn = new List<(WaveOrder Member, IReadOnlyList<string> TaskNumbers)>();
        var started = new List<WaveOrder>();
        var failed = new List<WaveRecallFailureDto>();
        foreach (var member in issued)
        {
            WaveWithdrawResult result;
            try
            {
                result = await _issuance.WithdrawAsync(new WaveWithdrawRequest(wave.Id, member.OutboundId, Support.UserId, reason), ct);
            }
            catch (Exception ex) when (!(ex is OperationCanceledException && ct.IsCancellationRequested))
            {
                // MOD-0178 did not answer for this order: it stays Issued; the same request can be sent again (the port replays)
                _logger.LogWarning(ex, "wms.wave.recall_order_failed {WaveId} {WaveNumber} {OutboundId}", wave.Id, wave.Number, member.OutboundId);
                failed.Add(new WaveRecallFailureDto(member.OutboundId.ToString("D"), WaveErrorCodes.InventoryUnavailable));
                continue;
            }

            switch (result.Outcome)
            {
                case WaveWithdrawOutcome.Withdrawn:
                    if (await CloseWithdrawnAsync(wave, member, reason, ct)) withdrawn.Add((member, result.CancelledTaskNumbers));
                    else failed.Add(new WaveRecallFailureDto(member.OutboundId.ToString("D"), WaveErrorCodes.Conflict));
                    break;
                case WaveWithdrawOutcome.Started:
                    started.Add(member);
                    break;
                default:
                    // MOD-0178 does not hold the outbound as issued by this wave and its tasks are not all cancelled: nothing to withdraw
                    failed.Add(new WaveRecallFailureDto(member.OutboundId.ToString("D"), nameof(WaveWithdrawOutcome.NotIssuedByWave)));
                    break;
            }
        }

        for (var attempt = 0; attempt < FinalWriteAttempts; attempt++)
        {
            var current = attempt == 0 ? wave : await Repository.FindAsync(wave.Id, ct);
            if (current is null) return WaveSupport.NotFound<WaveRecallResultDto>();
            var now = Support.Now();
            var copy = Copy(current);
            copy.Version = current.Version + 1;
            copy.UpdatedAt = now;
            copy.Recalls.Add(new WaveRecall
            {
                By = Support.UserId, At = now, Reason = reason, WithdrawnOutboundIds = withdrawn.Select(w => w.Member.OutboundId).ToList(),
                StartedOutboundIds = started.Select(s => s.OutboundId).ToList()
            });
            var data = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["reason"] = reason,
                ["withdrawnOutboundIds"] = WaveSupport.List(withdrawn.Select(w => w.Member.OutboundId.ToString("D"))),
                ["withdrawnOutboundNumbers"] = WaveSupport.List(withdrawn.Select(w => w.Member.OutboundNumber)),
                ["startedOutboundIds"] = WaveSupport.List(started.Select(s => s.OutboundId.ToString("D"))),
                ["startedOutboundNumbers"] = WaveSupport.List(started.Select(s => s.OutboundNumber)),
                ["cancelledTaskNumbers"] = WaveSupport.List(withdrawn.SelectMany(w => w.TaskNumbers).Order(StringComparer.Ordinal)),
                ["failed"] = failed.Count == 0 ? null : WaveSupport.List(failed.Select(f => $"{f.OutboundId}:{f.Code}"))
            };
            // the key is kept only by a recall that left no failed row: with one, the same key runs the command again (pack §8.9)
            var recalled = failed.Count == 0
                ? Support.Event(copy, WaveEventKind.RemainingRecalled, now, data, request.IdempotencyKey, op, fingerprint)
                : Support.Event(copy, WaveEventKind.RemainingRecalled, now, data);
            if (await SaveKeyedAsync(copy, current.Version, [recalled], null, ct))
            {
                return Response<WaveRecallResultDto>.Success(new WaveRecallResultDto(WaveReads.Dto(copy, await TotalsAsync(copy.Id, ct)),
                    withdrawn.Select(w => new WaveRecallOrderDto(w.Member.OutboundId.ToString("D"), w.Member.OutboundNumber)).ToList(),
                    started.Select(s => new WaveRecallOrderDto(s.OutboundId.ToString("D"), s.OutboundNumber)).ToList(), failed));
            }

            // a twin of this request finished first → its answer; otherwise the wave moved under the write (a reconcile round): once more
            if (await ReplayAsync(request.WaveId, op, request.IdempotencyKey, fingerprint, ct) is { } twin) return twin;
        }

        return WaveSupport.Conflict<WaveRecallResultDto>();
    }

    /// <summary>Closes the membership of an order MOD-0178 withdrew; true also when another writer already closed it as Withdrawn.</summary>
    private async Task<bool> CloseWithdrawnAsync(Wave wave, WaveOrder member, string reason, CancellationToken ct)
    {
        var at = Support.Now();
        var outcome = await Repository.InTransactionAsync(async (session, tx) =>
            new WaveWriteOutcome(await session.CloseOrderAsync(member.Id, member.Version, WaveOrderState.Issued, WaveOrderState.Withdrawn, reason, Support.UserId, at, tx)
                ? 1
                : 0, wave.Id), ct);
        if (outcome.Affected == 1) return true;
        var latest = (await Repository.MembershipsAsync(wave.Id, [member.OutboundId], ct)).FirstOrDefault(m => m.Id == member.Id);
        return latest?.State == WaveOrderState.Withdrawn;
    }

    /// <summary>The replay of a recall that kept its key: the wave as it is now, with the rows of the stored recall.</summary>
    private async Task<Response<WaveRecallResultDto>?> ReplayAsync(Guid waveId, string op, string key, string fingerprint, CancellationToken ct)
    {
        var earlier = await Repository.FindKeyEventAsync(waveId, Support.UserId, op, key, ct);
        if (earlier is null) return null;
        if (earlier.RequestFingerprint != fingerprint) return WaveSupport.KeyReused<WaveRecallResultDto>();
        if (await CurrentAsync(waveId, ct) is not { } wave) return WaveSupport.NotFound<WaveRecallResultDto>();
        return Response<WaveRecallResultDto>.Success(new WaveRecallResultDto(wave, Rows(earlier, "withdrawnOutboundIds", "withdrawnOutboundNumbers"),
            Rows(earlier, "startedOutboundIds", "startedOutboundNumbers"), []));
    }

    private static List<WaveRecallOrderDto> Rows(WaveEvent row, string ids, string numbers)
    {
        var id = Items(row.Data.GetValueOrDefault(ids));
        var number = Items(row.Data.GetValueOrDefault(numbers));
        return id.Select((x, i) => new WaveRecallOrderDto(x, i < number.Count ? number[i] : string.Empty)).ToList();
    }

    private static List<string> Items(string? list)
        => string.IsNullOrEmpty(list) || list.Length < 2 ? [] : list[1..^1].Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
}
