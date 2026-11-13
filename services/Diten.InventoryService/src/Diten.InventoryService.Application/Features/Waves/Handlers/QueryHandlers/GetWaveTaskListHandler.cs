using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Queries;
using Diten.InventoryService.Domain.Rules;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Handlers.QueryHandlers;

/// <summary>
/// <c>listWaveTasks</c> (pack §8.7 "Önerilen yol", AC-28): the STORED pick plan of the wave, in its sequence, one row per planned pick whose
/// order's tasks were opened — the place, bin code and zone come from the plan as the release wrote it (never recomputed, never re-read from
/// LOCATION); the task's number, state, assignee and quantities are read from MOD-0178 (by the ids the memberships hold — <c>Find</c> only).
/// A wave that was not released has no row.
/// </summary>
public sealed class GetWaveTaskListHandler : IRequestHandler<GetWaveTaskListQuery, Response<WaveTaskPageDto>>
{
    private readonly IWaveRepository _repository;
    private readonly IWaveInventoryReader _inventory;

    public GetWaveTaskListHandler(IWaveRepository repository, IWaveInventoryReader inventory)
    {
        _repository = repository;
        _inventory = inventory;
    }

    public async Task<Response<WaveTaskPageDto>> Handle(GetWaveTaskListQuery request, CancellationToken ct)
    {
        if (WavePaging.Parse(request.Page, request.PageSize) is not { } paging) return WaveSupport.Invalid<WaveTaskPageDto>("page / pageSize are out of range.");
        var wave = await _repository.FindAsync(request.WaveId, ct);
        if (wave is null) return WaveSupport.NotFound<WaveTaskPageDto>();

        var opened = (await _repository.OrdersInStatesAsync(wave.Id, Enum.GetValues<WaveOrderState>(), ct)).Where(m => m.IssuedAtUtc is not null)
            .GroupBy(m => m.OutboundId).ToDictionary(g => g.Key, g => g.First());
        var rows = wave.PickPlan.Where(p => opened.ContainsKey(p.OutboundId)).OrderBy(p => p.Sequence).ToList();
        var page = rows.Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToList();

        IReadOnlyList<WavePickTask> tasks;
        try
        {
            tasks = await _inventory.TasksAsync(page.Select(p => p.OutboundId).Distinct().SelectMany(id => opened[id].IssuedTaskIds).ToList(), ct);
        }
        catch (WaveInventoryUnavailableException)
        {
            return WaveSupport.InventoryUnavailable<WaveTaskPageDto>();
        }

        var byPick = tasks.Where(t => t.OutboundId is not null && t.AllocSeq is not null)
            .GroupBy(t => (t.OutboundId!.Value, t.AllocSeq!.Value, t.FromLocationId)).ToDictionary(g => g.Key, g => g.First());
        var items = new List<WaveTaskDto>();
        foreach (var pick in page)
        {
            if (!byPick.TryGetValue((pick.OutboundId, pick.AllocSeq, pick.LocationId), out var task)) continue;
            items.Add(new WaveTaskDto
            {
                TaskId = task.Id.ToString("D"),
                TaskNumber = task.Number,
                OutboundId = pick.OutboundId.ToString("D"),
                OutboundNumber = task.OutboundNumber ?? opened[pick.OutboundId].OutboundNumber,
                Sequence = pick.Sequence,
                FromLocationId = pick.LocationId.ToString("D"),
                BinCode = pick.BinCode,
                ZoneKey = pick.ZoneKey,
                RouteFallback = pick.RouteFallback ? true : null,
                Status = task.Status,
                AssigneeUserId = task.AssigneeUserId?.ToString("D"),
                PlannedQuantity = InventoryQuantity.ToWire(task.PlannedQuantity),
                ConfirmedQuantity = InventoryQuantity.ToWire(task.ConfirmedQuantity),
                BaseUomId = task.BaseUomId
            });
        }

        return Response<WaveTaskPageDto>.Success(new WaveTaskPageDto(items, rows.Count, paging.Page, paging.PageSize));
    }
}
