using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;

namespace Diten.InventoryService.Application.Features.WavePlanning.Services;

/// <summary>
/// What the memberships of a wave and the records of MOD-0178 say NOW. <see cref="Complete"/> is false when a task or an outbound the wave
/// opened could not be read back — the reconcile round then writes nothing (it never reads "not found" as "finished").
/// </summary>
public sealed record WaveFactSet(IReadOnlyList<WaveOrder> Members, IReadOnlyList<WaveOrderFact> Orders, IReadOnlyList<WaveTaskFact> Tasks, bool Complete)
{
    public static readonly WaveFactSet Empty = new([], [], [], true);
}

/// <summary>
/// MOD-0180 DL-3 — reads the facts of a wave for the progress, the risk and the reconcile round (pack §8.8): the memberships (0180) and,
/// through the reader port, the outbounds and the pick tasks MOD-0178 opened for them — by the task ids the port answered at issuance, with
/// <c>Find</c> only. Nothing is written here.
/// </summary>
public sealed class WaveFacts
{
    private readonly IWaveRepository _waves;
    private readonly IWaveInventoryReader _reader;

    public WaveFacts(IWaveRepository waves, IWaveInventoryReader reader)
    {
        _waves = waves;
        _reader = reader;
    }

    public async Task<WaveFactSet> ReadAsync(Wave wave, CancellationToken ct)
    {
        // a wave that never issued a task has no MOD-0178 fact: nothing is read
        if (wave.Status is WaveStatus.Draft or WaveStatus.Releasing or WaveStatus.Cancelled) return WaveFactSet.Empty;

        var members = await _waves.OrdersInStatesAsync(wave.Id, Enum.GetValues<WaveOrderState>(), ct);
        var opened = members.Where(m => m.IssuedAtUtc is not null).ToList();
        var outbounds = (await _reader.OutboundsAsync(opened.Select(m => m.OutboundId).Distinct().ToList(), ct)).ToDictionary(o => o.Id);
        var taskIds = opened.SelectMany(m => m.IssuedTaskIds).Distinct().ToList();
        var tasks = await _reader.TasksAsync(taskIds, ct);
        var ends = await _reader.TaskEndsAsync(taskIds, ct);
        var owner = opened.SelectMany(m => m.IssuedTaskIds.Select(id => (id, m.OutboundId))).GroupBy(x => x.id).ToDictionary(g => g.Key, g => g.First().OutboundId);
        var lineSeq = wave.PickPlan.GroupBy(p => (p.OutboundId, p.AllocSeq)).ToDictionary(g => g.Key, g => g.First().LineSeq);

        var orderFacts = members.Select(m =>
        {
            var outbound = outbounds.GetValueOrDefault(m.OutboundId);
            return new WaveOrderFact(m.OutboundId, m.OutboundNumber, m.State, outbound?.Status, m.IssuedAtUtc)
            {
                // MOD-0178 no longer holds it as issued by this wave and did not cancel it: the port withdrew it
                Detached = m.State == WaveOrderState.Issued && outbound is not null && outbound.Status != WaveReconcileRules.OutboundCancelled
                           && !(outbound.PickIssuanceState == WaveReconcileRules.PickIssued && outbound.PickIssuanceWaveId == wave.Id)
            };
        }).ToList();
        var taskFacts = tasks.Select(t =>
        {
            var outboundId = owner[t.Id];
            var end = ends.GetValueOrDefault(t.Id);
            return new WaveTaskFact(t.Id, t.Number, outboundId, t.Status, t.PlannedQuantity, t.ConfirmedQuantity,
                t.Confirmations.Select(c => new WaveTaskConfirmationFact(c.Seq, c.Status, c.ErrorCode)).ToList(), end?.ClosedShort ?? false, end?.TerminalAtUtc,
                t.AllocSeq is { } alloc && lineSeq.TryGetValue((outboundId, alloc), out var line) ? line : null);
        }).ToList();
        var complete = tasks.Count == taskIds.Count && opened.All(m => outbounds.ContainsKey(m.OutboundId));
        return new WaveFactSet(members, orderFacts, taskFacts, complete);
    }

    /// <summary>
    /// The wave as a read answers it (pack §8.8, §8.11): with the progress and the risk computed NOW for a wave that issued tasks. Nothing
    /// is stored. Throws <c>WaveInventoryUnavailableException</c> when MOD-0178's data cannot be read.
    /// </summary>
    public async Task<Waves.WaveDto> WithProgressAsync(Waves.WaveDto dto, Wave wave, WaveWarehouseSettings? settings, DateTimeOffset now, CancellationToken ct)
    {
        if (wave.Status is not (WaveStatus.Released or WaveStatus.Picking or WaveStatus.Completed or WaveStatus.PartiallyCompleted)) return dto;
        var facts = await ReadAsync(wave, ct);
        var progress = WaveReconcileRules.Progress(facts.Orders, facts.Tasks);
        return dto with
        {
            Progress = new Waves.WaveProgressDto(progress.PickPercent, progress.PackPercent, progress.ShipPercent, progress.ReadyToShipCount,
                progress.CompletedTaskCount, progress.TotalTaskCount),
            AtRisk = WaveReconcileRules.AtRisk(wave.Status, wave.CutoffAtUtc, now, progress.PickPercent,
                settings?.RiskMinutesBeforeCutoff ?? WaveRules.DefaultRiskMinutesBeforeCutoff, settings?.RiskProgressPercent ?? WaveRules.DefaultRiskProgressPercent)
        };
    }
}
