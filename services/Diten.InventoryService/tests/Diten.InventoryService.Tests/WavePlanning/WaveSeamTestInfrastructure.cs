using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.Waves;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Persistence.WavePlanning;
using MediatR;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Tests.Warehouse;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// The wave maintenance LOOPS are off in the test process: every test host shares one database, so a timer of any host would complete
/// releases and open pending orders of another test's tenant in the middle of its staged case. Set once, before the first host is built
/// (<c>Warehouse:Wave:MaintenanceEnabled</c> through the environment — production code has no test branch). The single-round methods are
/// what the tests call, for their own tenant.
/// </summary>
internal static class WaveTestProcess
{
#pragma warning disable CA2255 // a test assembly: the initializer is the one place that runs before every WebApplicationFactory
    [ModuleInitializer]
    internal static void DisableWaveMaintenanceLoops() => Environment.SetEnvironmentVariable("Warehouse__Wave__MaintenanceEnabled", "false");
#pragma warning restore CA2255
}

/// <summary>
/// DL-2 fixture: ONE tenant with the REAL MOD-0178 outbound world (<see cref="OutboundScenario"/> — real location tree, real stock through
/// the ledger API, real allocation, real pick tasks) and the wave world on top of it (<see cref="WaveScenario"/>). From DL-2 on a deferred
/// outbound is what MOD-0178 itself writes in a wave-managed warehouse — nothing is seeded into MOD-0178's collections here. Stock: lot L1
/// (expiry 2027-01-31) on bin B, lot L2 (2027-03-31) on bin A — FEFO takes L1 first, so an order larger than what is left of L1 has two
/// allocations in two bins (two planned picks).
/// </summary>
public sealed class WaveSeam
{
    private WaveSeam(WaveApiFactory factory, OutboundScenario? onTenantOf = null)
    {
        Factory = factory;
        O = onTenantOf ?? new OutboundScenario(factory);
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

    // ── DL-2: waves over real outbounds ───────────────────────────────────────────────────────────────────

    private static readonly JsonSerializerOptions WireOptions = new(JsonSerializerDefaults.Web) { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    /// <summary>A Draft wave with these outbounds as members (through the REAL wave API).</summary>
    public async Task<JsonElement> WaveWithAsync(Dictionary<string, object?>? form, params Guid[] outbounds)
    {
        var wave = await W.CreatedAsync(form);
        return outbounds.Length == 0 ? wave : await W.AddedAsync(wave, outbounds);
    }

    public Task<JsonElement> WaveWithAsync(params Guid[] outbounds) => WaveWithAsync(null, outbounds);

    /// <summary>
    /// Sends a command through the host's REAL MediatR pipeline (validation, central audit) in a scope bound to this tenant, company and
    /// user, and renders the answer as the controller would: the status, and the success body or <c>{ error: { code, details } }</c>.
    /// </summary>
    public async Task<(int Status, JsonElement Body)> SendAsync<T>(IRequest<Response<T>> command, Guid? user = null, Guid? legalEntity = null)
    {
        using var scope = Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantContext>().SetScope(O.Tenant, legalEntity ?? O.LegalEntity, user ?? O.User);
        scope.ServiceProvider.GetRequiredService<ICorrelationContext>().Set(Guid.NewGuid());
        var response = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);
        return response.IsSuccessful
            ? (response.StatusCode, JsonSerializer.SerializeToElement(response.Data, WireOptions))
            : (response.StatusCode, JsonSerializer.SerializeToElement(new { error = new { code = response.ErrorCode, details = response.ErrorDetails } }, WireOptions));
    }

    /// <summary>
    /// <c>releaseWave</c> through the REAL endpoint for the wave as read (its version is the If-Match); every answer is checked against the
    /// draft by <see cref="WaveDraftContractHandler"/>. The status and the body (the success body or the <c>Error</c> envelope).
    /// </summary>
    public async Task<(int Status, JsonElement Body)> ReleaseAsync(JsonElement wave, bool confirm = false, string? key = null, int? version = null)
    {
        using var response = await W.ReleaseAsync(WaveScenario.Id(wave), $"W/\"{version ?? wave.GetProperty("version").GetInt32()}\"", confirm ? true : null, key);
        var text = await response.Content.ReadAsStringAsync();
        return ((int)response.StatusCode, JsonDocument.Parse(text).RootElement.Clone());
    }

    public async Task<JsonElement> ReleasedAsync(JsonElement wave, bool confirm = false)
    {
        var (status, body) = await ReleaseAsync(wave, confirm);
        Xunit.Assert.True(status == 200, $"release: expected 200, got {status}: {body.GetRawText()}");
        return body;
    }

    public static string Code((int Status, JsonElement Body) answer) => answer.Body.GetProperty("error").GetProperty("code").GetString()!;

    /// <summary>One reconcile round of the PRODUCTION maintenance service, for this tenant only; how many commands it sent.</summary>
    public Task<int> ReconcileAsync()
        => Factory.Services.GetRequiredService<WaveMaintenanceHostedService>().RunReconcileOnceAsync(default, [Tenant]);

    public BsonDocument StoredWave(JsonElement wave) => W.StoredWave(WaveScenario.Id(wave));

    public List<BsonDocument> Members(JsonElement wave) => W.Orders(WaveScenario.Id(wave));

    public BsonDocument Member(JsonElement wave, Guid outboundId) => Members(wave).Single(m => m["OutboundId"].ToString() == outboundId.ToString("D") && m["State"].AsString != "Removed");

    public List<string> EventKinds(JsonElement wave) => W.Events(WaveScenario.Id(wave)).Select(e => e["Kind"].AsString).ToList();

    /// <summary>
    /// The tenant's central rows of one command class as (forwarded, abandoned). DIAGNOSIS (MOD-0180 DL-3, CT open point 1): every test host
    /// of the suite shares one database, and <c>ReleaseOrphansAsync</c> has no tenant in its filter — a dispatcher cycle of ANOTHER host whose
    /// clock is past <c>OrphanAfter</c> turns a row of a command that is still in flight here into <c>Pending</c> /
    /// <c>ConfirmedByCommand = false</c>, and the command's own confirmation or abandonment then matches nothing. Such a row measures the
    /// other host, not this command: it is named here, with its fields, instead of a bare count mismatch at the caller.
    /// </summary>
    public (int Forwarded, int Abandoned) Central(string requestType)
    {
        var released = O.CentralRows(requestType)
            .Where(r => r.Contains("ConfirmedByCommand") && !r["ConfirmedByCommand"].AsBoolean
                        && r.GetValue("LastError", BsonNull.Value) is BsonString error && error.Value.StartsWith("Released by the dispatcher", StringComparison.Ordinal))
            .ToList();
        if (released.Count > 0)
        {
            var hostNow = Factory.Services.GetRequiredService<TimeProvider>().GetUtcNow().UtcDateTime;
            Xunit.Assert.Fail($"central audit interference: {released.Count} {requestType} row(s) of this tenant were released by a dispatcher while the command "
                              + $"was in flight (not by this command). utcNow {DateTime.UtcNow:O}, host clock {hostNow:O}; "
                              + string.Join(" | ", released.Select(r => $"Status {r["Status"]}, ConfirmedByCommand {r["ConfirmedByCommand"]}, "
                                                                        + $"CreatedAtUtc {r["CreatedAtUtc"]}, LastError {r["LastError"]}")));
        }

        return O.Central(requestType);
    }

    /// <summary>Gives a LOCATION bin a code in the bulk format (the scenario's own codes are random and outside it — the route's fallback).</summary>
    public void SetBinCode(Guid binId, string code)
        => Xunit.Assert.Equal(1, Factory.Collection("inventory_locations").UpdateOne(new BsonDocument("_id", binId.ToString("D")),
            new BsonDocument("$set", new BsonDocument("Code", code))).MatchedCount);

    // ── DL-2: switching wave management off ───────────────────────────────────────────────────────────────

    public BsonDocument StoredSettings() => Xunit.Assert.Single(W.Stored(WaveCollections.Settings), d => d["WarehouseId"].ToString() == W.Warehouse.ToString("D"));

    public async Task<JsonElement> SettingsAsync() => await WaveScenario.Expect(W.GetSettingsAsync(), 200);

    /// <summary>Switches wave management OFF through the REAL endpoint (C1 + the first round); the answer with <c>pendingRelease</c>.</summary>
    public async Task<JsonElement> CloseAsync(string? key = null)
    {
        var current = await SettingsAsync();
        return await WaveScenario.Expect(W.PutSettingsAsync(W.SettingsBody(false), WaveScenario.ETag(current), key: key), 200);
    }

    public async Task<JsonElement> ReopenAsync()
    {
        var current = await SettingsAsync();
        return await WaveScenario.Expect(W.PutSettingsAsync(W.SettingsBody(true), WaveScenario.ETag(current)), 200);
    }

    /// <summary>
    /// FIXTURE: flips the stored setting's flag directly — no command, no round. A CLOSED warehouse with pending orders is what a first
    /// round leaves behind (budget, failure, race); the fixture arranges that state without replaying one.
    /// </summary>
    /// <summary>The warehouse's <c>PendingTaskMinutes</c> written RAW (the threshold itself is a DL-1 setting; the case is about its use).</summary>
    public void SetPendingTaskMinutes(int minutes)
        => Xunit.Assert.Equal(1, Factory.Collection(WaveCollections.Settings).UpdateOne(new BsonDocument("_id", StoredSettings()["_id"]),
            new BsonDocument("$set", new BsonDocument("PendingTaskMinutes", minutes))).MatchedCount);

    public void SetManagedRaw(bool managed)
        => Xunit.Assert.Equal(1, Factory.Collection(WaveCollections.Settings).UpdateOne(new BsonDocument("_id", StoredSettings()["_id"]),
            new BsonDocument("$set", new BsonDocument("WaveManaged", managed))).MatchedCount);

    /// <summary>
    /// A PENDING order (Allocated + Deferred) written by MOD-0178's REAL create API; when the warehouse is closed the fixture opens the flag
    /// for the create only (a pending order in a closed warehouse — pack §8.19 "Yarış (b)" — is what the round exists for).
    /// </summary>
    public async Task<Guid> PendingAsync(decimal quantity = 5)
    {
        var closed = !StoredSettings()["WaveManaged"].AsBoolean;
        if (closed) SetManagedRaw(true);
        try
        {
            return await OutboundAsync(quantity);
        }
        finally
        {
            if (closed) SetManagedRaw(false);
        }
    }

    /// <summary>One pending-order round of the PRODUCTION maintenance service for this tenant only; how many commands (batches) it sent.</summary>
    public Task<int> PendingRoundAsync()
        => Factory.Services.GetRequiredService<WaveMaintenanceHostedService>().RunPendingReleaseOnceAsync(default, [Tenant]);

    public List<Guid> StuckIds() => StoredSettings()["PendingReleaseStuck"].AsBsonArray.Select(s => Guid.Parse(s["OutboundId"].ToString()!)).ToList();

    public List<BsonDocument> SettingsEvents() => W.Events(StoredSettings()["_id"].ToString()!);

    public List<string> SettingsEventKinds() => SettingsEvents().Select(e => e["Kind"].AsString).ToList();

    /// <summary>The outbounds the port was asked to open without a wave, in call order.</summary>
    public List<Guid> ImmediateCalls => Calls.Where(c => c.Kind == "Immediate").Select(c => c.OutboundId).ToList();

    /// <summary>Makes the port fail for these outbounds — the wrapper throws INSTEAD of calling MOD-0178 (it decides nothing else).</summary>
    public void Poison(Func<Guid, Exception?> failure)
        => Factory.AroundIssuance[Tenant] = (call, work) => call.Kind == "Immediate" && failure(call.OutboundId) is { } ex ? throw ex : work();

    public void Unpoison() => Factory.AroundIssuance.TryRemove(Tenant, out _);

    /// <summary>Cancels the outbound through MOD-0178's REAL cancel API.</summary>
    public async Task CancelOutboundAsync(Guid outboundId)
        => await WarehouseScenario.Expect(Flow.ReasonedAsync($"/api/warehouse/outbound-shipments/{outboundId:D}/cancel", OutboundFlow.Reason,
            await Flow.ETagOfOutboundAsync(outboundId.ToString("D"))), 200);
}
