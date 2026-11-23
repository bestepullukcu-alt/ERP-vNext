using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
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
/// <see cref="ReconcileWaveCommand"/> (pack §8.3, §8.8, §8.10). Reads the facts of the wave (0180 memberships + MOD-0178 tasks, task timeline
/// and outbounds — <c>Find</c> only), asks <see cref="WaveReconcileRules.Plan"/> what to write and writes it in ONE 0180 transaction,
/// conditional on the <c>Version</c> of the wave: the wave (status, <c>CompletedAt</c>), the <c>OrderCancelled</c> memberships, the opened
/// and the cleared exceptions and one timeline row per fact. A writer that loses (a user command, a twin round, a detection key that already
/// exists) writes nothing — the next round reads again. Nothing to write → no write at all, so no central record (the MOD-0178 sweeper
/// pattern). The collections of MOD-0178 are never written.
/// </summary>
public sealed class ReconcileWaveHandler : WaveCommandHandler, IRequestHandler<ReconcileWaveCommand, Response<WaveReconcileResultDto>>
{
    private readonly WaveFacts _facts;
    private readonly ILogger<ReconcileWaveHandler> _logger;

    public ReconcileWaveHandler(IWaveRepository repository, WaveSupport support, WaveFacts facts, ILogger<ReconcileWaveHandler> logger)
        : base(repository, support)
    {
        _facts = facts;
        _logger = logger;
    }

    public async Task<Response<WaveReconcileResultDto>> Handle(ReconcileWaveCommand request, CancellationToken ct)
    {
        var wave = await Repository.FindAsync(request.WaveId, ct);
        if (wave is null) return WaveSupport.NotFound<WaveReconcileResultDto>();
        if (wave.Status is not (WaveStatus.Released or WaveStatus.Picking)) return Nothing(wave);

        WaveFactSet facts;
        try
        {
            facts = await _facts.ReadAsync(wave, ct);
        }
        catch (WaveInventoryUnavailableException)
        {
            return WaveSupport.InventoryUnavailable<WaveReconcileResultDto>();
        }

        if (!facts.Complete)
        {
            // a task or an outbound the wave opened could not be read back: never read as "finished"
            _logger.LogWarning("wms.wave.reconcile_incomplete_read {WaveId} {WaveNumber}", wave.Id, wave.Number);
            return Nothing(wave);
        }

        var settings = await Repository.FindSettingsAsync(wave.WarehouseId, ct);
        var known = await Repository.WaveExceptionsAsync(wave.Id, ct);
        var now = Support.Now();
        var plan = WaveReconcileRules.Plan(wave.Id, wave.Status, wave.CutoffAtUtc, now, settings?.PendingTaskMinutes ?? WaveRules.DefaultPendingTaskMinutes,
            facts.Orders, facts.Tasks, known.Select(e => e.SubjectKey).ToHashSet(StringComparer.Ordinal),
            known.Where(e => e is { Kind: WaveExceptionKind.TaskWaitingLong, Status: WaveExceptionStatus.Open }).Select(e => e.SubjectKey).ToHashSet(StringComparer.Ordinal));
        if (plan.Empty) return Nothing(wave);

        var copy = Copy(wave);
        copy.Version = wave.Version + 1;
        copy.UpdatedAt = now;
        var events = new List<WaveEvent>();

        var cancelled = facts.Members.Where(m => m.State == WaveOrderState.Issued && plan.CancelledOutboundIds.Contains(m.OutboundId)).ToList();
        foreach (var member in cancelled)
        {
            events.Add(Support.SystemEvent(copy, WaveEventKind.OrderCancelledUpstream, now, new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["outboundId"] = member.OutboundId.ToString("D"), ["outboundNumber"] = member.OutboundNumber,
                ["taskNumbers"] = WaveSupport.List(member.IssuedTaskNumbers.Order(StringComparer.Ordinal))
            }));
        }

        var detached = facts.Members.Where(m => m.State == WaveOrderState.Issued && plan.DetachedOutboundIds.Contains(m.OutboundId)).ToList();
        foreach (var member in detached)
        {
            events.Add(Support.SystemEvent(copy, WaveEventKind.OrderWithdrawn, now, new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["outboundId"] = member.OutboundId.ToString("D"), ["outboundNumber"] = member.OutboundNumber,
                ["reason"] = WaveReconcileRules.CloseReasonWithdrawnInWarehouse
            }));
        }

        var raised = plan.Raise.Select(r => WaveExceptions.New(wave, r, now)).ToList();
        foreach (var exception in raised) events.Add(Support.SystemEvent(copy, WaveEventKind.ExceptionRaised, now, WaveExceptions.Data(exception)));

        var cleared = known.Where(e => plan.ClearSubjectKeys.Contains(e.SubjectKey)).ToList();
        foreach (var exception in cleared)
        {
            var data = WaveExceptions.Data(exception);
            data["action"] = WaveExceptionAction.SystemCleared.ToString();
            events.Add(Support.SystemEvent(copy, WaveEventKind.ExceptionCleared, now, data));
        }

        if (plan.NewStatus is { } next)
        {
            copy.Status = next;
            if (next is WaveStatus.Completed or WaveStatus.PartiallyCompleted) copy.CompletedAt = plan.CompletedAt;
            var progress = WaveReconcileRules.Progress(facts.Orders, facts.Tasks);
            events.Add(Support.SystemEvent(copy, next switch
            {
                WaveStatus.Picking => WaveEventKind.PickingStarted,
                WaveStatus.Completed => WaveEventKind.Completed,
                _ => WaveEventKind.PartiallyCompleted
            }, now, new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["from"] = wave.Status.ToString(), ["to"] = next.ToString(), ["completedAt"] = WaveSupport.Wire(copy.CompletedAt),
                ["completedTaskCount"] = WaveSupport.Int(progress.CompletedTaskCount), ["totalTaskCount"] = WaveSupport.Int(progress.TotalTaskCount)
            }));
        }

        try
        {
            var outcome = await Repository.InTransactionAsync(async (session, tx) =>
            {
                if (!await session.ReplaceWaveAsync(copy, wave.Version, tx)) return new WaveWriteOutcome(0, wave.Id);
                foreach (var member in cancelled)
                {
                    if (!await session.CloseOrderAsync(member.Id, member.Version, WaveOrderState.Issued, WaveOrderState.OrderCancelled,
                            WaveReconcileRules.OutboundCancelled, null, now, tx))
                        throw new WaveMembershipChangedException();
                }

                foreach (var member in detached)
                {
                    if (!await session.CloseOrderAsync(member.Id, member.Version, WaveOrderState.Issued, WaveOrderState.Withdrawn,
                            WaveReconcileRules.CloseReasonWithdrawnInWarehouse, null, now, tx))
                        throw new WaveMembershipChangedException();
                }

                await session.InsertExceptionsAsync(raised, tx);
                foreach (var exception in cleared)
                {
                    if (!await session.CloseExceptionAsync(exception.Id, exception.Version, WaveExceptionStatus.Resolved,
                            new WaveExceptionResolution { Action = WaveExceptionAction.SystemCleared, At = now }, tx))
                        throw new WaveMembershipChangedException();
                }

                await session.InsertEventsAsync(events, tx);
                return new WaveWriteOutcome(1, wave.Id);
            }, ct);
            if (outcome.Affected == 0) return Nothing(wave);
        }
        catch (Exception ex) when (ex is WaveMembershipChangedException
                                   || ex is WaveDuplicateException { Index: WaveUniqueIndex.Event or WaveUniqueIndex.Exception })
        {
            // a user command or a twin round changed the wave, a membership or the queue under this write: the next round reads again
            return Nothing(wave);
        }

        return Response<WaveReconcileResultDto>.Success(new WaveReconcileResultDto(true, copy.Status.ToString(), raised.Count, cleared.Count, cancelled.Count));
    }

    private static Response<WaveReconcileResultDto> Nothing(Wave wave)
        => Response<WaveReconcileResultDto>.Success(new WaveReconcileResultDto(false, wave.Status.ToString(), 0, 0, 0));
}
