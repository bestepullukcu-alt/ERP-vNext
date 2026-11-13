using System.Text.Json;
using Diten.InventoryService.Tests.TestInfrastructure;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-2 endpoints (draft §4.2; pack §14, §8.7, AC-28): <c>POST /waves/{waveId}/release</c> (key <c>warehouse.waves.release</c>) and
/// <c>GET /waves/{waveId}/tasks</c> (key <c>warehouse.waves.read</c>) on the REAL host — authorization, the request shape, the tenant /
/// company scope, the ETag, and the task list read from the STORED plan.
/// </summary>
public sealed class WaveReleaseApiTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveReleaseApiTests(WaveApiFactory factory) => _factory = factory;

    private async Task<(WaveSeam S, JsonElement Wave, Guid[] Orders)> DraftAsync(params decimal[] quantities)
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        s.SetBinCode(s.O.A02, "A-01-01-01");
        s.SetBinCode(s.O.A01, "A-02-01-01");
        var orders = new List<Guid>();
        foreach (var quantity in quantities) orders.Add(await s.OutboundAsync(quantity));
        return (s, await s.WaveWithAsync([.. orders]), [.. orders]);
    }

    /// <summary>Pack §14 (Tier 3): only <c>warehouse.waves.release</c> releases — the planner's <c>update</c> does not.</summary>
    [Fact]
    public async Task Release_needs_the_release_key_and_a_token()
    {
        var (s, wave, orders) = await DraftAsync(10);
        var planner = s.W.TokenFor(s.W.User, Read, Create, Update, Cancel, Configure);

        using var forbidden = await s.W.ReleaseAsync(Id(wave), ETag(wave), token: planner);
        using var anonymous = await s.W.ReleaseAsync(Id(wave), ETag(wave), token: string.Empty);

        Assert.Equal(403, (int)forbidden.StatusCode);
        Assert.Equal(401, (int)anonymous.StatusCode);
        Assert.Equal("Draft", s.StoredWave(wave)["Status"].AsString);
        Assert.Empty(s.Tasks(orders[0]));

        var releaser = s.W.TokenFor(s.W.User, Release);                                       // the key alone is enough
        using var released = await s.W.ReleaseAsync(Id(wave), ETag(wave), token: releaser);
        Assert.Equal(200, (int)released.StatusCode);
        Assert.Equal($"W/\"{s.StoredWave(wave)["Version"].AsInt32}\"", released.Headers.ETag?.ToString());
    }

    [Fact]
    public async Task Release_requires_If_Match_the_key_in_header_and_body_and_only_the_drafts_members()
    {
        var (s, wave, _) = await DraftAsync(10);
        var path = $"/api/warehouse/waves/{Id(wave)}/release";
        var key = NewKey();

        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.ReleaseAsync(Id(wave), null), 400));                                  // no If-Match
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, path, new { idempotencyKey = key }, NewKey(), ETag(wave)), 400)); // header ≠ body
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, path, new { idempotencyKey = key, confirmLimitOverride = "yes" }, key, ETag(wave)), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, path, new { idempotencyKey = key, tenantId = s.Tenant }, key, ETag(wave)), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, path, new { idempotencyKey = key, reason = "serbest birakma notu" }, key, ETag(wave)), 400));
        Assert.Equal("WAVE_CONFLICT", await ErrorCode(s.W.ReleaseAsync(Id(wave), "W/\"999\""), 409));
        Assert.Equal("Draft", s.StoredWave(wave)["Status"].AsString);
        Assert.Equal(["Created", "OrdersAdded"], s.EventKinds(wave));
    }

    [Fact]
    public async Task Another_companys_wave_does_not_exist_for_release_or_for_its_task_list()
    {
        var (s, wave, _) = await DraftAsync(10);
        var otherCompany = TestTokens.Mint(s.Tenant, Guid.NewGuid(), s.W.User, AllKeys);
        var otherTenant = TestTokens.Mint(Guid.NewGuid(), s.W.LegalEntity, s.W.User, AllKeys);

        Assert.Equal("WAVE_NOT_FOUND", await ErrorCode(s.W.ReleaseAsync(Id(wave), ETag(wave), token: otherCompany), 404));
        Assert.Equal("WAVE_NOT_FOUND", await ErrorCode(s.W.ReleaseAsync(Id(wave), ETag(wave), token: otherTenant), 404));
        Assert.Equal("WAVE_NOT_FOUND", await ErrorCode(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}/tasks", otherCompany), 404));
        Assert.Equal("WAVE_NOT_FOUND", await ErrorCode(s.W.GetAsync($"/api/warehouse/waves/{Guid.NewGuid():D}/tasks"), 404));
        Assert.Equal("Draft", s.StoredWave(wave)["Status"].AsString);
    }

    /// <summary>
    /// The task list is the stored plan in its sequence with MOD-0178's task on each row (draft §3.9 <c>WaveTask</c>); a wave that was not
    /// released has no row; the reader needs <c>read</c>.
    /// </summary>
    [Fact]
    public async Task The_task_list_is_the_stored_plan_in_route_order_with_MOD_0178s_task_on_each_row()
    {
        var (s, wave, orders) = await DraftAsync(40, 10);
        var path = $"/api/warehouse/waves/{Id(wave)}/tasks";
        Assert.Equal(0, (await Expect(s.W.GetAsync(path), 200)).GetProperty("total").GetInt32());   // a Draft: nothing opened

        await s.ReleasedAsync(wave);
        var confirmed = (await s.Flow.PickTasksAsync(orders[1].ToString("D")))[0];
        await s.Flow.ConfirmedAsync(confirmed, 4);                                             // MOD-0178 moves on: 4 of 10 picked

        var page = await Expect(s.W.GetAsync(path), 200);
        var rows = page.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal((3, 1, 25), (page.GetProperty("total").GetInt32(), page.GetProperty("page").GetInt32(), page.GetProperty("pageSize").GetInt32()));
        Assert.Equal([1, 2, 3], rows.Select(r => r.GetProperty("sequence").GetInt32()));
        Assert.Equal(["A-01-01-01", "A-02-01-01", "A-02-01-01"], rows.Select(r => r.GetProperty("binCode").GetString()));
        Assert.All(rows, r => Assert.False(r.TryGetProperty("routeFallback", out _)));
        foreach (var row in rows)
        {
            var task = Assert.Single(orders.SelectMany(s.Tasks), t => t["_id"].ToString() == row.GetProperty("taskId").GetString());
            Assert.Equal(task["Number"].AsString, row.GetProperty("taskNumber").GetString());
            Assert.Equal(task["WaveRef"]["Sequence"].AsInt32, row.GetProperty("sequence").GetInt32());
            Assert.Equal(task["FromLocationId"].ToString(), row.GetProperty("fromLocationId").GetString());
            Assert.Equal(task["OutboundId"].ToString(), row.GetProperty("outboundId").GetString());
            Assert.Equal(task["Status"].AsString, row.GetProperty("status").GetString());
        }

        var picked = Assert.Single(rows, r => r.GetProperty("taskId").GetString() == PutawayScenario.TaskId(confirmed));
        Assert.Equal(("InProgress", "4", "10"), (picked.GetProperty("status").GetString(), picked.GetProperty("confirmedQuantity").GetString()!.TrimEnd('0').TrimEnd('.'),
            picked.GetProperty("plannedQuantity").GetString()!.TrimEnd('0').TrimEnd('.')));

        // paging keeps the route order; a reader without the read key gets nothing
        var second = await Expect(s.W.GetAsync(path + "?page=2&pageSize=2"), 200);
        Assert.Equal([3], second.GetProperty("items").EnumerateArray().Select(r => r.GetProperty("sequence").GetInt32()));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync(path + "?pageSize=0"), 400));
        Assert.Equal(403, (int)(await s.W.GetAsync(path, s.W.TokenFor(s.W.User, Release))).StatusCode);
    }

    /// <summary>
    /// AC-28: the plan and the route summary are written once — LOCATION changes afterwards, the detail read ("Önerilen yol") still shows
    /// what the release stored (S-28: recompute the route in the detail read → the rows follow the new codes).
    /// </summary>
    [Fact]
    public async Task AC28_the_stored_route_is_what_the_detail_reads_show_after_LOCATION_changed()
    {
        var (s, wave, _) = await DraftAsync(40, 10);
        var released = (await s.ReleasedAsync(wave)).GetProperty("wave");
        var summary = released.GetProperty("routeSummary").GetRawText();
        var plan = s.StoredWave(wave)["PickPlan"].DeepClone();
        var before = (await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}/tasks"), 200)).GetProperty("items").EnumerateArray()
            .Select(r => (r.GetProperty("sequence").GetInt32(), r.GetProperty("binCode").GetString(), r.GetProperty("zoneKey").GetString(), r.GetProperty("taskId").GetString())).ToList();

        // the bins are renamed out of the code format and swapped: a route computed now would be a different one (all fallback, other order)
        s.SetBinCode(s.O.A02, "ZZ-DOCK");
        s.SetBinCode(s.O.A01, "AA-DOCK");

        var after = (await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}/tasks"), 200)).GetProperty("items").EnumerateArray()
            .Select(r => (r.GetProperty("sequence").GetInt32(), r.GetProperty("binCode").GetString(), r.GetProperty("zoneKey").GetString(), r.GetProperty("taskId").GetString())).ToList();
        Assert.Equal(before, after);
        Assert.Equal(summary, (await s.W.WaveAsync(Id(wave))).GetProperty("routeSummary").GetRawText());
        Assert.Equal(plan, s.StoredWave(wave)["PickPlan"]);
        await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}/orders"), 200);          // other reads leave it alone too
        Assert.Equal(plan, s.StoredWave(wave)["PickPlan"]);
    }

    /// <summary>A bin outside the code format is marked on its row (pack §8.7 rule 5 — the screen's "kod sırası kullanıldı" note).</summary>
    [Fact]
    public async Task A_fallback_pick_is_marked_on_its_row()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        s.SetBinCode(s.O.A02, "DOCK-1");
        s.SetBinCode(s.O.A01, "A-01-01-01");
        var wave = await s.WaveWithAsync(await s.OutboundAsync(40));

        var released = (await s.ReleasedAsync(wave)).GetProperty("wave");
        var rows = (await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}/tasks"), 200)).GetProperty("items").EnumerateArray().ToList();

        Assert.Equal(1, released.GetProperty("routeSummary").GetProperty("fallbackCount").GetInt32());
        Assert.Equal(["A-01-01-01", "DOCK-1"], rows.Select(r => r.GetProperty("binCode").GetString()));
        Assert.False(rows[0].TryGetProperty("routeFallback", out _));
        Assert.True(rows[1].GetProperty("routeFallback").GetBoolean());
    }
}
