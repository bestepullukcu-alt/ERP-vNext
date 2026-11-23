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
/// <c>listWaveOrders</c>: the wave's memberships (every state unless filtered), in the order they were added. DL-4 (owner decision K-5):
/// an <c>Issued</c> membership also answers its pick / pack / ship status, computed NOW from MOD-0178's records through the reader port
/// (<c>Find</c> only, the page's orders in two reads). When those records cannot be read the three members are simply absent (draft §1
/// rule 4) — the list itself still answers.
/// </summary>
public sealed class GetWaveOrderListHandler(IWaveRepository repository, IWaveInventoryReader reader) : IRequestHandler<GetWaveOrderListQuery, Response<WaveOrderPageDto>>
{
    public async Task<Response<WaveOrderPageDto>> Handle(GetWaveOrderListQuery request, CancellationToken ct)
    {
        if (WavePaging.Parse(request.Page, request.PageSize) is not { } paging) return WaveSupport.Invalid<WaveOrderPageDto>("page must be ≥ 1 and pageSize 1-200.");
        var states = new List<WaveOrderState>();
        foreach (var raw in request.State)
        {
            if (!Enum.TryParse<WaveOrderState>(raw, false, out var s) || !Enum.IsDefined(s) || raw != s.ToString())
                return WaveSupport.Invalid<WaveOrderPageDto>("state must be one of " + string.Join(", ", Enum.GetNames<WaveOrderState>()) + ".");
            states.Add(s);
        }

        if (await repository.FindAsync(request.WaveId, ct) is null) return WaveSupport.NotFound<WaveOrderPageDto>();
        var page = await repository.OrdersAsync(request.WaveId, states, paging.Page, paging.PageSize, ct);
        var statuses = await StatusesAsync(page.Items.Where(o => o.State == WaveOrderState.Issued).ToList(), ct);
        var items = page.Items.Select(o => statuses.TryGetValue(o.Id, out var s)
            ? WaveReads.Order(o) with { PickStatus = s.Pick, PackStatus = s.Pack, ShipStatus = s.Ship }
            : WaveReads.Order(o)).ToList();
        return Response<WaveOrderPageDto>.Success(new WaveOrderPageDto(items, page.Total, paging.Page, paging.PageSize));
    }

    private async Task<IReadOnlyDictionary<Guid, (string Pick, string Pack, string Ship)>> StatusesAsync(IReadOnlyList<Domain.WavePlanning.Entities.WaveOrder> issued,
        CancellationToken ct)
    {
        var result = new Dictionary<Guid, (string Pick, string Pack, string Ship)>();
        if (issued.Count == 0) return result;
        try
        {
            var outbounds = (await reader.OutboundsAsync(issued.Select(o => o.OutboundId).Distinct().ToList(), ct)).ToDictionary(o => o.Id);
            var tasks = (await reader.TasksAsync(issued.SelectMany(o => o.IssuedTaskIds).Distinct().ToList(), ct)).ToDictionary(t => t.Id);
            foreach (var order in issued)
            {
                if (!outbounds.TryGetValue(order.OutboundId, out var outbound)) continue;                 // not readable: no status is invented
                var own = order.IssuedTaskIds.Where(tasks.ContainsKey).Select(id => (tasks[id].Status, tasks[id].Confirmations.Count)).ToList();
                if (own.Count != order.IssuedTaskIds.Count) continue;
                result[order.Id] = (WaveReconcileRules.OrderPickStatus(own), WaveReconcileRules.OrderPackStatus(outbound.Status),
                    WaveReconcileRules.OrderShipStatus(outbound.Status));
            }
        }
        catch (WaveInventoryUnavailableException)
        {
            result.Clear();
        }

        return result;
    }
}
