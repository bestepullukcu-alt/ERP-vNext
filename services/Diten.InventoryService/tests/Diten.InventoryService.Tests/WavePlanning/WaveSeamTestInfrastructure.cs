using System.Text.Json;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Tests.Warehouse;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// DL-2 fixture: ONE tenant with the REAL MOD-0178 outbound world (<see cref="OutboundScenario"/> — real location tree, real stock through
/// the ledger API, real allocation, real pick tasks) and the wave world on top of it (<see cref="WaveScenario"/>). From DL-2 on a deferred
/// outbound is what MOD-0178 itself writes in a wave-managed warehouse — nothing is seeded into MOD-0178's collections here. Stock: lot L1
/// (expiry 2027-01-31) on bin B, lot L2 (2027-03-31) on bin A — FEFO takes L1 first, so an order larger than what is left of L1 has two
/// allocations in two bins (two planned picks).
/// </summary>
public sealed class WaveSeam
{
    private WaveSeam(WaveApiFactory factory)
    {
        Factory = factory;
        O = new OutboundScenario(factory);
        factory.TrackWaveTenant(O.Tenant);
        W = new WaveScenario(factory, O.P.Inventory);
        Flow = new OutboundFlow(O);
    }

    /// <summary>The world ready for outbounds; <paramref name="managed"/> = the warehouse is wave managed (Europe/Istanbul) before the first outbound.</summary>
    public static async Task<WaveSeam> ReadyAsync(WaveApiFactory factory, bool managed = true, decimal l1 = 30, decimal l2 = 500)
    {
        var s = new WaveSeam(factory);
        await s.O.ReadyAsync();
        s.L1 = s.O.Lot("2027-01-31");
        s.L2 = s.O.Lot("2027-03-31");
        if (l1 > 0) await s.O.ReceiveAsync(l1, s.O.A02, s.L1);
        if (l2 > 0) await s.O.ReceiveAsync(l2, s.O.A01, s.L2);
        if (managed) await s.W.ConfiguredAsync(true);
        return s;
    }

    public WaveApiFactory Factory { get; }

    public OutboundScenario O { get; }

    public WaveScenario W { get; }

    public OutboundFlow Flow { get; }

    public string L1 { get; private set; } = string.Empty;

    public string L2 { get; private set; } = string.Empty;

    public Guid Tenant => O.Tenant;

    /// <summary>An outbound of <paramref name="quantity"/> EA through MOD-0178's REAL create API (201); its id.</summary>
    public async Task<Guid> OutboundAsync(decimal quantity = 10)
        => Guid.Parse(OutboundScenario.Id(await O.CreatedAsync(O.Line(quantity))));

    public BsonDocument Stored(Guid outboundId) => O.StoredOutbound(outboundId.ToString("D"));

    public string? IssuanceState(Guid outboundId)
        => Stored(outboundId) is var d && d.Contains("PickIssuance") && d["PickIssuance"].IsBsonDocument ? d["PickIssuance"]["State"].AsString : null;

    public List<BsonDocument> Tasks(Guid outboundId) => O.PickTasks(outboundId.ToString("D")).OrderBy(t => t["Number"].AsString, StringComparer.Ordinal).ToList();

    public List<BsonDocument> OutboundEvents(Guid outboundId) => O.OutboundEvents(outboundId.ToString("D"));

    public List<BsonDocument> TaskEvents(Guid outboundId)
    {
        var ids = Tasks(outboundId).Select(t => t["_id"].ToString()).ToHashSet();
        return O.P.W.Stored(WarehouseCollections.TaskEvents).Where(e => ids.Contains(e["TaskId"].ToString())).ToList();
    }

    /// <summary>The outbound's persisted plan as the wave would hand it to the port: every (allocation, bin), sequence 1..n in plan order.</summary>
    public List<WaveIssueItem> Plan(Guid outboundId)
    {
        var items = new List<WaveIssueItem>();
        foreach (var line in Stored(outboundId)["Lines"].AsBsonArray)
        {
            foreach (var allocation in line["Allocations"].AsBsonArray)
            {
                foreach (var bin in allocation["PlannedBins"].AsBsonArray)
                    items.Add(new WaveIssueItem(allocation["AllocSeq"].AsInt32, Guid.Parse(bin["LocationId"].ToString()!), items.Count + 1));
            }
        }

        return items;
    }

    /// <summary>Runs <paramref name="work"/> on the host's issuance port in a scope bound to this tenant, company and user (no command in flight).</summary>
    public async Task<T> PortAsync<T>(Func<IWavePickIssuance, Task<T>> work)
    {
        using var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantContext>().SetScope(O.Tenant, O.LegalEntity, O.User);
        scope.ServiceProvider.GetRequiredService<ICorrelationContext>().Set(Guid.NewGuid());
        return await work(scope.ServiceProvider.GetRequiredService<IWavePickIssuance>());
    }

    public Task<WaveIssueResult> IssueAsync(Guid outboundId, Guid waveId, string waveNumber = "GMG-WAV-000001", IReadOnlyList<WaveIssueItem>? items = null)
        => PortAsync(p => p.IssueAsync(new WaveIssueRequest(waveId, waveNumber, O.User, outboundId, items ?? Plan(outboundId))));

    public Task<WaveIssueResult> IssueImmediateAsync(Guid outboundId)
        => PortAsync(p => p.IssueImmediateAsync(new WaveImmediateIssueRequest(outboundId, O.User, "WaveManagementDisabled")));

    public Task<WaveWithdrawResult> WithdrawAsync(Guid outboundId, Guid waveId, string reason = WaveScenario.Reason)
        => PortAsync(p => p.WithdrawAsync(new WaveWithdrawRequest(waveId, outboundId, O.User, reason)));

    public async Task<JsonElement> ViewAsync(Guid outboundId) => await WarehouseScenario.Expect(O.ViewAsync(outboundId.ToString("D")), 200);

    public IReadOnlyList<WaveIssuanceCall> Calls => Factory.IssuanceCalls.TryGetValue(Tenant, out var q) ? q.ToArray() : [];
}
