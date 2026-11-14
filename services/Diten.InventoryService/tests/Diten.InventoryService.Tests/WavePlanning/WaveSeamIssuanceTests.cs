using System.Text.Json;
using Diten.InventoryService.Application.Features.OutboundShipments.Services;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Tests.TestInfrastructure;
using Diten.InventoryService.Tests.Warehouse;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.Warehouse.WarehouseScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-2 — the behaviour MOD-0180 added to MOD-0178 (pack §5.1 X-1…X-5, §8.6; AC-18, AC-19, AC-20, AC-15 (o)), measured in MOD-0180's
/// own test tree on the REAL host with REAL outbounds: the deferral at allocation and MOD-0178's issuance port
/// (<c>WavePickIssuanceService</c>) called directly — issue for a wave, issue without a wave, withdraw.
/// </summary>
public sealed class WaveSeamIssuanceTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveSeamIssuanceTests(WaveApiFactory factory) => _factory = factory;

    private static readonly string[] IdentityMembers =
        ["_id", "Number", "CreatedAt", "OutboundId", "OutboundNumber", "ReservationId", "CorrelationId", "SourceRef", "WaveRef", "AllocSeq", "LineSeq", "FefoRank"];

    /// <summary>A task document without the members that name ITS outbound / allocation — what must be equal between two issuance paths.</summary>
    private static BsonDocument Shape(BsonDocument task)
    {
        var copy = task.DeepClone().AsBsonDocument;
        foreach (var member in IdentityMembers) copy.Remove(member);
        return copy;
    }

    // ── AC-18 second half: the deferral ───────────────────────────────────────────────────────────────────

    /// <summary>S-18: invert the policy check (defer in every warehouse) → MOD-0178's own S2 tests are red; here the deferral itself.</summary>
    [Fact]
    public async Task AC18_a_wave_managed_warehouse_allocates_and_defers_no_task_and_no_task_number()
    {
        var s = await WaveSeam.ReadyAsync(_factory);

        var outbound = await s.O.CreatedAsync(s.O.Line(40, orderLineId: "SO-1/1"));
        var id = Guid.Parse(OutboundScenario.Id(outbound));

        Assert.Equal("Allocated", outbound.GetProperty("status").GetString());
        Assert.Equal(["state"], outbound.GetProperty("pickIssuance").EnumerateObject().Select(p => p.Name));
        Assert.Equal("Deferred", outbound.GetProperty("pickIssuance").GetProperty("state").GetString());
        Assert.Empty(outbound.GetProperty("pickTasks").EnumerateArray());
        Assert.Equal(2, OutboundScenario.Allocations(outbound).Count);                       // the plan and the reservations are there
        Assert.All(OutboundScenario.Allocations(outbound), a => Assert.True(a.TryGetProperty("reservationId", out _)));
        Assert.Equal("Deferred", s.IssuanceState(id));
        Assert.Empty(s.Tasks(id));
        Assert.Empty(s.O.P.W.Stored(WarehouseCollections.Tasks));                              // no task of any outbound
        var allocated = Assert.Single(s.OutboundEvents(id), e => e["Kind"].AsString == "Allocated");
        Assert.Equal(string.Empty, allocated["Data"]["pickTasks"].AsString);
        Assert.Equal("Deferred", allocated["Data"]["pickIssuance"].AsString);
        Assert.Equal((1, 0), s.O.Central("CreateOutboundShipmentCommand"));

        // no PCK number was taken: the first task the port opens later is number 000001
        var issued = await s.IssueImmediateAsync(id);
        Assert.Equal(["GMG-PCK-000001", "GMG-PCK-000002"], issued.TaskNumbers.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task AC18_a_warehouse_whose_setting_says_not_managed_opens_its_tasks_at_allocation()
    {
        var s = await WaveSeam.ReadyAsync(_factory, managed: false);
        await s.W.ConfiguredAsync(false);                                                    // a setting record with waveManaged = false

        var outbound = await s.O.CreatedAsync(s.O.Line(40));
        var id = Guid.Parse(OutboundScenario.Id(outbound));

        Assert.False(outbound.TryGetProperty("pickIssuance", out _));
        Assert.Equal(2, outbound.GetProperty("pickTasks").GetArrayLength());
        Assert.Null(s.IssuanceState(id));
        Assert.All(s.Tasks(id), t => Assert.False(t.Contains("WaveRef")));
    }

    /// <summary>X-11: the host's policy is MOD-0180's, MOD-0178's port is MOD-0178's own service (the production registrations, no test seam).</summary>
    [Fact]
    public void X11_the_service_resolves_the_wave_policy_and_the_MOD_0178_issuance_service()
    {
        using var plain = new InventoryApiFactory();
        using var scope = plain.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<Diten.InventoryService.Application.Common.ITenantContext>().SetScope(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        Assert.IsType<WavePickIssuancePolicy>(scope.ServiceProvider.GetRequiredService<IPickIssuancePolicy>());
        Assert.IsType<WavePickIssuanceService>(scope.ServiceProvider.GetRequiredService<IWavePickIssuance>());
    }

    // ── AC-19: issuance for a wave ────────────────────────────────────────────────────────────────────────

    /// <summary>S-19: drop the item-set equality check → the missing-item call opens a task less; S-19b is the architecture case.</summary>
    [Fact]
    public async Task AC19_issue_for_a_wave_opens_one_task_per_planned_pick_built_like_the_allocation_builds_it()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var id = await s.OutboundAsync(40);                                                  // two allocations, two bins
        var wave = Guid.NewGuid();
        var plan = s.Plan(id);
        var items = new List<WaveIssueItem> { plan[0] with { Sequence = 7 }, plan[1] with { Sequence = 3 } };
        var before = s.Stored(id);

        var result = await s.IssueAsync(id, wave, "GMG-WAV-000042", items);

        Assert.True(result.Issued);
        Assert.False(result.Replay);
        var tasks = s.Tasks(id);
        Assert.Equal(2, tasks.Count);
        Assert.Equal(result.TaskIds.Select(x => x.ToString("D")).Order(), tasks.Select(t => t["_id"].ToString()).Order());
        var allocations = before["Lines"][0]["Allocations"].AsBsonArray;
        foreach (var item in items)
        {
            var task = Assert.Single(tasks, t => t["AllocSeq"].AsInt32 == item.AllocSeq && t["FromLocationId"].ToString() == item.LocationId.ToString("D"));
            var allocation = allocations.Single(a => a["AllocSeq"].AsInt32 == item.AllocSeq);
            Assert.Equal("Pick", task["Kind"].AsString);
            Assert.Equal("Open", task["Status"].AsString);
            Assert.Equal("Outbound", task["Origin"].AsString);
            Assert.Equal(s.O.S01.ToString("D"), task["ToLocationId"].ToString());                                  // the outbound's Staging
            Assert.Equal(allocation["PlannedBins"][0]["Quantity"].ToDecimal(), task["PlannedQuantity"].ToDecimal());
            Assert.Equal(allocation["ReservationId"].ToString(), task["ReservationId"].ToString());
            Assert.Equal(allocation["LotId"].ToString(), task["LotId"].ToString());
            Assert.Equal(wave.ToString("D"), task["WaveRef"]["WaveId"].ToString());
            Assert.Equal("GMG-WAV-000042", task["WaveRef"]["WaveNumber"].AsString);
            Assert.Equal(item.Sequence, task["WaveRef"]["Sequence"].AsInt32);
        }

        var stored = s.Stored(id);
        Assert.Equal("Allocated", stored["Status"].AsString);
        Assert.Equal("Issued", stored["PickIssuance"]["State"].AsString);
        Assert.Equal(wave.ToString("D"), stored["PickIssuance"]["WaveId"].ToString());
        Assert.Equal("GMG-WAV-000042", stored["PickIssuance"]["WaveNumber"].AsString);
        Assert.Equal(before["Version"].AsInt32 + 1, stored["Version"].AsInt32);
        var issuedEvent = Assert.Single(s.OutboundEvents(id), e => e["Kind"].AsString == "PickTasksIssued");
        Assert.Equal(wave.ToString("D"), issuedEvent["Data"]["waveId"].AsString);
        Assert.Equal(string.Join(",", tasks.Select(t => t["Number"].AsString)), string.Join(",", issuedEvent["Data"]["pickTasks"].AsString.Split(',').Order(StringComparer.Ordinal)));
        Assert.Equal(2, s.TaskEvents(id).Count(e => e["Kind"].AsString == "Created"));

        // the frozen contract (closed schemas): pickIssuance and wave on MOD-0178's own reads; the tasks are in the pick task list
        var view = await s.ViewAsync(id);
        Assert.Equal("Issued", view.GetProperty("pickIssuance").GetProperty("state").GetString());
        Assert.Equal([3, 7], view.GetProperty("pickTasks").EnumerateArray().Select(t => t.GetProperty("wave").GetProperty("sequence").GetInt32()).Order());
        var listed = await s.Flow.PickTasksAsync(id.ToString("D"));
        Assert.Equal(2, listed.Count);
        Assert.All(listed, t => Assert.Equal(wave.ToString("D"), t.GetProperty("wave").GetProperty("waveId").GetString()));

        // … and MOD-0178's confirmation machine posts them (one confirmation Posted)
        var confirmed = await s.Flow.ConfirmedAsync(listed[0]);
        Assert.Equal("Posted", confirmed.GetProperty("confirmations")[0].GetProperty("status").GetString());
    }

    [Fact]
    public async Task AC19_items_that_are_not_the_outbounds_whole_plan_are_PlanMismatch_and_nothing_is_written()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var id = await s.OutboundAsync(40);
        var plan = s.Plan(id);
        var version = s.Stored(id)["Version"].AsInt32;

        var missing = await s.IssueAsync(id, Guid.NewGuid(), items: [plan[0]]);
        var extra = await s.IssueAsync(id, Guid.NewGuid(), items: [.. plan, new WaveIssueItem(9, s.O.R01, 3)]);
        var other = await s.IssueAsync(id, Guid.NewGuid(), items: [plan[0], plan[1] with { LocationId = s.O.R01 }]);
        var twice = await s.IssueAsync(id, Guid.NewGuid(), items: [plan[0], plan[0] with { Sequence = 2 }]);

        Assert.All(new[] { missing, extra, other, twice }, r =>
        {
            Assert.False(r.Issued);
            Assert.Equal(WaveIssueIneligibleCode.PlanMismatch, r.Code);
        });
        Assert.Empty(s.Tasks(id));
        Assert.Equal("Deferred", s.IssuanceState(id));
        Assert.Equal(version, s.Stored(id)["Version"].AsInt32);
        Assert.DoesNotContain(s.OutboundEvents(id), e => e["Kind"].AsString == "PickTasksIssued");
    }

    /// <summary>S-21a: drop the port's replay branch → the second call opens a second task set.</summary>
    [Fact]
    public async Task AC21_the_same_wave_again_is_a_replay_the_same_tasks_and_no_write()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var id = await s.OutboundAsync(40);
        var wave = Guid.NewGuid();
        var first = await s.IssueAsync(id, wave);
        var version = s.Stored(id)["Version"].AsInt32;
        var events = s.OutboundEvents(id).Count;

        var second = await s.IssueAsync(id, wave);

        Assert.True(second.Issued);
        Assert.True(second.Replay);
        Assert.Equal(first.TaskIds.Order(), second.TaskIds.Order());
        Assert.Equal(first.TaskNumbers.Order(StringComparer.Ordinal), second.TaskNumbers.Order(StringComparer.Ordinal));
        Assert.Equal(2, s.Tasks(id).Count);
        Assert.Equal(version, s.Stored(id)["Version"].AsInt32);
        Assert.Equal(events, s.OutboundEvents(id).Count);
    }

    [Fact]
    public async Task AC19_the_ineligible_answers_of_the_port_write_nothing()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var wave = Guid.NewGuid();

        // issued to a wave → another wave, and the wave-less issuance, are refused
        var issued = await s.OutboundAsync(10);
        await s.IssueAsync(issued, wave);
        Assert.Equal(WaveIssueIneligibleCode.IssuedToOtherWave, (await s.IssueAsync(issued, Guid.NewGuid())).Code);
        Assert.Equal(WaveIssueIneligibleCode.IssuedToOtherWave, (await s.IssueImmediateAsync(issued)).Code);
        Assert.Single(s.Tasks(issued));

        // cancelled in MOD-0178: the cancel leaves PickIssuance as it was (X-1) and the port refuses
        var cancelled = await s.OutboundAsync(10);
        await Expect(s.Flow.ReasonedAsync($"/api/warehouse/outbound-shipments/{cancelled:D}/cancel", OutboundFlow.Reason, await s.Flow.ETagOfOutboundAsync(cancelled.ToString("D"))), 200);
        Assert.Equal("Cancelled", s.Stored(cancelled)["Status"].AsString);
        Assert.Equal("Deferred", s.IssuanceState(cancelled));
        Assert.Equal(WaveIssueIneligibleCode.OutboundCancelled, (await s.IssueAsync(cancelled, wave)).Code);
        Assert.Equal(WaveIssueIneligibleCode.OutboundCancelled, (await s.IssueImmediateAsync(cancelled)).Code);
        Assert.Empty(s.Tasks(cancelled));

        // an outbound of another company / an unknown id does not exist for the port
        Assert.Equal(WaveIssueIneligibleCode.NotAllocated, (await s.IssueAsync(Guid.NewGuid(), wave, items: [])).Code);
    }

    // ── AC-15 (o): issuance without a wave ────────────────────────────────────────────────────────────────

    /// <summary>S-15l: drop the replay branch of IssueImmediateAsync → the second call answers Ineligible.</summary>
    [Fact]
    public async Task AC15_o1_issue_without_a_wave_twice_is_a_replay()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var id = await s.OutboundAsync(40);

        var first = await s.IssueImmediateAsync(id);
        var version = s.Stored(id)["Version"].AsInt32;
        var outboundEvents = s.OutboundEvents(id).Count;
        var taskEvents = s.TaskEvents(id).Count;
        var second = await s.IssueImmediateAsync(id);

        Assert.True(first.Issued);
        Assert.False(first.Replay);
        Assert.True(second.Issued);
        Assert.True(second.Replay);
        Assert.Equal(first.TaskIds.Order(), second.TaskIds.Order());
        Assert.Equal(2, s.Tasks(id).Count);
        Assert.Equal(outboundEvents, s.OutboundEvents(id).Count);
        Assert.Equal(taskEvents, s.TaskEvents(id).Count);
        Assert.Equal(version, s.Stored(id)["Version"].AsInt32);

        var stored = s.Stored(id)["PickIssuance"].AsBsonDocument;
        Assert.Equal("Issued", stored["State"].AsString);
        Assert.True(stored["WaveId"].IsBsonNull);
        Assert.All(s.Tasks(id), t => Assert.False(t.Contains("WaveRef")));
        var issuedEvent = Assert.Single(s.OutboundEvents(id), e => e["Kind"].AsString == "PickTasksIssued");
        Assert.Equal("WaveManagementDisabled", issuedEvent["Data"]["reason"].AsString);
        Assert.False(issuedEvent["Data"].AsBsonDocument.Contains("waveId"));
        Assert.Equal(["state", "issuedAtUtc"], (await s.ViewAsync(id)).GetProperty("pickIssuance").EnumerateObject().Select(p => p.Name));
    }

    /// <summary>S-15r: treat a null PickIssuance like Deferred → a second task set for an outbound whose tasks were opened at allocation.</summary>
    [Fact]
    public async Task AC15_o2_an_outbound_whose_tasks_were_opened_at_allocation_is_NotDeferred()
    {
        var s = await WaveSeam.ReadyAsync(_factory, managed: false);
        var id = await s.OutboundAsync(40);
        Assert.Equal(2, s.Tasks(id).Count);

        var immediate = await s.IssueImmediateAsync(id);
        var forWave = await s.IssueAsync(id, Guid.NewGuid());

        Assert.Equal(WaveIssueIneligibleCode.NotDeferred, immediate.Code);
        Assert.Equal(WaveIssueIneligibleCode.NotDeferred, forWave.Code);
        Assert.Equal(2, s.Tasks(id).Count);
        Assert.Null(s.IssuanceState(id));
    }

    /// <summary>
    /// AC-15 (g) "alan alan aynı": the tasks a wave-less issuance opens are the tasks the allocation opens — same stock, same order size, one
    /// outbound opened at allocation and one deferred and then issued; the documents differ only in what names their own outbound.
    /// </summary>
    [Fact]
    public async Task AC15_g_tasks_opened_without_a_wave_equal_the_tasks_opened_at_allocation()
    {
        var s = await WaveSeam.ReadyAsync(_factory, managed: false, l1: 0, l2: 100);
        var atAllocation = await s.OutboundAsync(10);
        await s.W.ConfiguredAsync(true);
        var deferred = await s.OutboundAsync(10);
        Assert.Empty(s.Tasks(deferred));

        await s.IssueImmediateAsync(deferred);

        var a = Assert.Single(s.Tasks(atAllocation));
        var b = Assert.Single(s.Tasks(deferred));
        var shapeA = Shape(a);
        var shapeB = Shape(b);
        Assert.Equal(shapeA.Names.ToArray(), shapeB.Names.ToArray());
        Assert.Equal(shapeA, shapeB);
        Assert.Equal(a.Names.ToArray(), b.Names.ToArray());                                   // member for member, WaveRef in neither
        var createdA = Assert.Single(s.TaskEvents(atAllocation));
        var createdB = Assert.Single(s.TaskEvents(deferred));
        Assert.Equal(createdA["Data"].AsBsonDocument.Names.ToArray(), createdB["Data"].AsBsonDocument.Names.ToArray());
        Assert.Equal(createdA["Kind"], createdB["Kind"]);
    }

    // ── AC-20: one outbound, one transaction ──────────────────────────────────────────────────────────────

    /// <summary>S-20: take the task insert out of the transaction → the outbound is Issued with no task.</summary>
    [Fact]
    public async Task AC20_a_failing_task_write_leaves_the_outbound_Deferred_with_no_task_and_no_event()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var id = await s.OutboundAsync(40);
        var version = s.Stored(id)["Version"].AsInt32;
        // the second task's number is taken: its insert hits the task-number unique index INSIDE the port's transaction
        _factory.Collection(WarehouseCollections.Tasks).InsertOne(new BsonDocument
        {
            ["_id"] = Guid.NewGuid().ToString("D"), ["TenantId"] = s.Tenant.ToString("D"), ["LegalEntityId"] = s.O.LegalEntity.ToString("D"),
            ["Number"] = "GMG-PCK-000002", ["Kind"] = "Putaway", ["Status"] = "Cancelled", ["IsDeleted"] = false, ["Version"] = 1
        });

        await Assert.ThrowsAnyAsync<Exception>(() => s.IssueAsync(id, Guid.NewGuid()));

        Assert.Equal("Deferred", s.IssuanceState(id));
        Assert.Equal(version, s.Stored(id)["Version"].AsInt32);
        Assert.Empty(s.Tasks(id));
        Assert.DoesNotContain(s.OutboundEvents(id), e => e["Kind"].AsString == "PickTasksIssued");
    }

    // ── withdrawal (the port face DL-3's recall calls) ────────────────────────────────────────────────────

    [Fact]
    public async Task Withdraw_cancels_the_waves_untouched_tasks_defers_the_outbound_and_replays()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var id = await s.OutboundAsync(40);
        var wave = Guid.NewGuid();
        await s.IssueAsync(id, wave);

        var result = await s.WithdrawAsync(id, wave);

        Assert.Equal(WaveWithdrawOutcome.Withdrawn, result.Outcome);
        Assert.Equal(2, result.CancelledTaskNumbers.Count);
        Assert.All(s.Tasks(id), t =>
        {
            Assert.Equal("Cancelled", t["Status"].AsString);
            Assert.Equal(WaveScenario.Reason, t["CancelReason"].AsString);
        });
        // each cancelled task has its Cancelled timeline row, marked as a wave recall (pack §8.6)
        Assert.Equal(2, s.TaskEvents(id).Count(e => e["Kind"].AsString == "Cancelled" && e["Data"]["waveRecalled"].AsString == "true"));
        var stored = s.Stored(id);
        Assert.Equal("Allocated", stored["Status"].AsString);
        Assert.Equal("Deferred", stored["PickIssuance"]["State"].AsString);
        Assert.True(stored["PickIssuance"]["WaveId"].IsBsonNull);
        Assert.Single(s.OutboundEvents(id), e => e["Kind"].AsString == "PickTasksWithdrawn");
        Assert.Equal(["state"], (await s.ViewAsync(id)).GetProperty("pickIssuance").EnumerateObject().Select(p => p.Name));

        // again: the replay, nothing written
        var version = stored["Version"].AsInt32;
        Assert.Equal(WaveWithdrawOutcome.Withdrawn, (await s.WithdrawAsync(id, wave)).Outcome);
        Assert.Equal(version, s.Stored(id)["Version"].AsInt32);
        Assert.Single(s.OutboundEvents(id), e => e["Kind"].AsString == "PickTasksWithdrawn");

        // deferred again: another wave can open its tasks (new tasks; the cancelled ones stay)
        var next = Guid.NewGuid();
        Assert.True((await s.IssueAsync(id, next)).Issued);
        Assert.Equal(4, s.Tasks(id).Count);
        Assert.Equal(2, s.Tasks(id).Count(t => t["Status"].AsString == "Open" && t["WaveRef"]["WaveId"].ToString() == next.ToString("D")));
    }

    /// <summary>
    /// MOD-0178 defect fixed with the owner's approval (XMC-001, Beste 2026-11-13): cancelling an outbound that was never picked (no
    /// put-back task is opened) closes its pick tasks — each of them now has its <c>Cancelled</c> timeline row (the store dropped the rows
    /// when no new task came with them). Sabotage: put the early return back → this case and the withdrawal's rows are red.
    /// </summary>
    [Fact]
    public async Task MOD0178_cancelling_an_unpicked_outbound_writes_a_Cancelled_row_for_each_pick_task_it_closes()
    {
        var s = await WaveSeam.ReadyAsync(_factory, managed: false);
        var id = await s.OutboundAsync(40);                                                   // two pick tasks, opened at allocation
        Assert.Equal(2, s.Tasks(id).Count);

        await s.CancelOutboundAsync(id);

        Assert.All(s.Tasks(id), t => Assert.Equal("Cancelled", t["Status"].AsString));
        Assert.Equal(2, s.O.P.W.Stored(WarehouseCollections.Tasks).Count(t => t["Kind"].AsString == "Pick"));   // no put-back task was opened
        var rows = s.TaskEvents(id).Where(e => e["Kind"].AsString == "Cancelled").ToList();
        Assert.Equal(s.Tasks(id).Select(t => t["_id"].ToString()).Order(), rows.Select(e => e["TaskId"].ToString()).Order());
        Assert.All(rows, e => Assert.Equal(OutboundFlow.Reason, e["Data"]["cancelReason"].AsString));
    }

    [Fact]
    public async Task Withdraw_of_a_started_order_writes_nothing_and_of_a_foreign_wave_is_NotIssuedByWave()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var id = await s.OutboundAsync(40);
        var wave = Guid.NewGuid();
        await s.IssueAsync(id, wave);
        var listed = await s.Flow.PickTasksAsync(id.ToString("D"));
        await s.Flow.ConfirmedAsync(listed[0], 1);                                             // one posted confirmation: the order is started
        var version = s.Stored(id)["Version"].AsInt32;

        var started = await s.WithdrawAsync(id, wave);
        var foreign = await s.WithdrawAsync(id, Guid.NewGuid());

        Assert.Equal(WaveWithdrawOutcome.Started, started.Outcome);
        Assert.Equal(WaveWithdrawOutcome.NotIssuedByWave, foreign.Outcome);
        Assert.Equal(version, s.Stored(id)["Version"].AsInt32);
        Assert.DoesNotContain(s.Tasks(id), t => t["Status"].AsString == "Cancelled");
        Assert.Equal("Issued", s.IssuanceState(id));
    }
}
