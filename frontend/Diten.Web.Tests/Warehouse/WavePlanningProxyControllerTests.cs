using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.Web.Controllers;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Models.Inventory;
using Diten.Web.Views.Warehouse.PickTasks;
using Diten.Web.Views.Warehouse.WaveExceptions;
using Diten.Web.Views.Warehouse.WaveKpis;
using Diten.Web.Views.Warehouse.WavePlanner;
using Diten.Web.Views.Warehouse.Waves;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Primitives;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0180 DL-4 — the three same-origin wave proxies driven on the REAL controllers with a Gateway handler (pack §11; WP-0180-DL4 §3):
/// every write carries [ValidateAntiForgeryToken]; every action without ITS OWN key is refused 403 and never reaches the Gateway; the page's
/// Accept-Language travels on every Gateway request; Idempotency-Key and If-Match are passed on; no tenant or company is ever written into a body
/// or a query; a service refusal comes back as the resx sentence with its status and code kept (503 → "Stok servisine ulaşılamadı.", 409
/// WAVE_CONFLICT → "Kayıt değişti, yenileyin.", 404 → the not-found sentence, never a redirect); a query outside the contract is refused before
/// the Gateway; without a warehouse the lists answer an empty page that says so.
/// </summary>
public sealed class WavePlanningProxyControllerTests
{
    private const string Gateway = "http://gateway.test";
    private static readonly Guid TenantId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    private static readonly Guid CompanyId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    private const string Me = "55555555-0000-0000-0000-000000000001";
    private const string WaveId = "b1111111-0000-0000-0000-000000000001";
    private const string TargetId = "b1111111-0000-0000-0000-000000000009";
    private const string ExceptionId = "b2222222-0000-0000-0000-000000000002";
    private const string WarehouseId = "a2222222-0000-0000-0000-000000000002";
    private const string Outbound = "a3333333-0000-0000-0000-000000000003";
    private const string Key = "d5555555-0000-4000-8000-000000000005";
    private const string Waves = "/api/warehouse/waves";

    private static readonly string[] AllWaveKeys =
    [
        WavePermissionKeys.Read, WavePermissionKeys.Create, WavePermissionKeys.Update, WavePermissionKeys.Cancel, WavePermissionKeys.Release, WavePermissionKeys.Recall,
        WavePermissionKeys.ExceptionsRead, WavePermissionKeys.ExceptionsResolve
    ];

    private static string Wave(string status = "Draft", int version = 3, string id = WaveId) =>
        $$"""{"waveId":"{{id}}","number":"GMG-WAV-000001","warehouseId":"{{WarehouseId}}","warehouseCode":"WH-01","waveType":"Cargo","cutoffLocal":"2026-11-20T14:30","cutoffAtUtc":"2026-11-20T11:30:00.000Z","timeZoneId":"Europe/Istanbul","status":"{{status}}","orderCount":2,"lineCount":5,"plannedTaskCount":6,"createdBy":"{{Me}}","createdAt":"2026-11-18T08:00:00.000Z","version":{{version}},"contractVersion":"v1"}""";

    private static string Exception(string kind, string status = "Open", bool withOrder = true) =>
        $$"""{"exceptionId":"{{ExceptionId}}","waveId":"{{WaveId}}","waveNumber":"GMG-WAV-000001","warehouseId":"{{WarehouseId}}","kind":"{{kind}}",{{(withOrder ? $"\"outboundId\":\"{Outbound}\",\"outboundNumber\":\"GMG-OUT-000123\"," : "")}}"detectedAt":"2026-11-18T09:00:00.000Z","status":"{{status}}","version":2}""";

    private static WaveWriteRequest Form() => new()
    {
        IdempotencyKey = Key, IfMatch = "W/\"3\"", WarehouseId = WarehouseId, WaveType = "Cargo", CutoffLocal = "2026-11-20T14:30", ShipToFilter = " Ankara ", MaxOrders = 100,
        MaxLines = 2000, ResponsibleUserId = Me, Note = " ilk dalga ", Reason = "Vardiya bitti - kalan siparisler.", OutboundIds = [Outbound], Action = "Ignore"
    };

    // ── antiforgery and permissions ──────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(typeof(WavesController), 8)]                  // 7 wave writes + the warehouse setting
    [InlineData(typeof(WavePlannerController), 2)]
    [InlineData(typeof(WaveExceptionsController), 1)]
    [InlineData(typeof(WaveKpisController), 0)]               // DL-5: the performance page only reads
    public void Every_write_carries_the_antiforgery_check_every_action_one_verb_and_there_is_no_delete(Type controller, int writes)
    {
        var actions = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any()).ToList();
        var posts = actions.Where(m => m.GetCustomAttribute<HttpPostAttribute>() is not null).ToList();
        Assert.Equal(writes, posts.Count);
        Assert.All(posts, m => Assert.True(m.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>() is not null, $"{controller.Name}.{m.Name} lacks [ValidateAntiForgeryToken]"));
        Assert.All(actions, m => Assert.Single(m.GetCustomAttributes<HttpMethodAttribute>()));
        Assert.DoesNotContain(actions, m => m.GetCustomAttribute<HttpDeleteAttribute>() is not null);        // G-0180-01: nothing is deleted
        Assert.DoesNotContain(actions, m => m.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase));
        Assert.Equal("Authorize", controller.GetCustomAttributes().Select(a => a.GetType().Name.Replace("Attribute", string.Empty)).Single(n => n == "Authorize"));
    }

    [Fact]
    public async Task Every_read_without_its_key_is_refused_and_never_reaches_the_gateway()
    {
        var gateway = new FakeGateway();
        string[] others = [WavePermissionKeys.ExceptionsRead, WavePermissionKeys.ExceptionsResolve, WavePermissionKeys.Create, "warehouse.pick-tasks.read"];
        string[] waveOnly = [WavePermissionKeys.Read, WavePermissionKeys.Update];
        var results = new[]
        {
            await WavesOf(gateway, others, ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId)).List(CancellationToken.None),
            await WavesOf(gateway, others, ("warehouseId", WarehouseId)).Export(CancellationToken.None),                // S-EX5: the file needs the page's read key
            await WavesOf(gateway, others).Dashboard(WarehouseId, CancellationToken.None),
            await WavesOf(gateway, [.. others, WavePermissionKeys.SettingsConfigure]).Settings(WarehouseId, CancellationToken.None),   // the setting is read with the page's key
            await WavesOf(gateway, others).Detail(WaveId, CancellationToken.None),
            await WavesOf(gateway, others).Orders(WaveId, 1, CancellationToken.None),
            await WavesOf(gateway, others).Tasks(WaveId, 1, CancellationToken.None),
            await WavesOf(gateway, others).Events(WaveId, 1, CancellationToken.None),
            await WavesOf(gateway, others).Load(WaveId, CancellationToken.None),
            await WavesOf(gateway, others).Warehouses(CancellationToken.None),
            await WavesOf(gateway, others).People("a", CancellationToken.None),
            await WavesOf(gateway, [WavePermissionKeys.Read]).Suggestions(WaveId, CancellationToken.None),          // the suggestion read needs update
            await PlannerOf(gateway, others).Candidates(WarehouseId, null, null, 1, CancellationToken.None),
            await PlannerOf(gateway, others).Waves(WarehouseId, CancellationToken.None),
            await PlannerOf(gateway, others).Orders(WaveId, CancellationToken.None),
            await PlannerOf(gateway, others).Warehouses(CancellationToken.None),
            await ExceptionsOf(gateway, waveOnly, ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId)).List(CancellationToken.None),
            await ExceptionsOf(gateway, waveOnly, ("warehouseId", WarehouseId)).Export(CancellationToken.None),
            await ExceptionsOf(gateway, waveOnly).Detail(ExceptionId, CancellationToken.None),
            await ExceptionsOf(gateway, waveOnly).Warehouses(CancellationToken.None),
            await ExceptionsOf(gateway, [WavePermissionKeys.Read, WavePermissionKeys.ExceptionsRead]).Targets(WarehouseId, CancellationToken.None)
        };

        Assert.All(results, r => Assert.Equal(403, Assert.IsType<JsonResult>(r).StatusCode));
        Assert.All(results, r => Assert.Equal("Wave.Error.NoPermission", Body(r).GetProperty("error").GetProperty("message").GetString()));
        Assert.Empty(gateway.Requests);
    }

    /// <summary>Each write needs ITS OWN key (pack §14): a reader holding every other wave key is still refused.</summary>
    [Theory]
    [InlineData("create", WavePermissionKeys.Create)]
    [InlineData("edit", WavePermissionKeys.Update)]
    [InlineData("release", WavePermissionKeys.Release)]
    [InlineData("cancel", WavePermissionKeys.Cancel)]
    [InlineData("recall", WavePermissionKeys.Recall)]
    [InlineData("add-orders", WavePermissionKeys.Update)]
    [InlineData("remove-orders", WavePermissionKeys.Update)]
    [InlineData("planner-add", WavePermissionKeys.Update)]
    [InlineData("planner-remove", WavePermissionKeys.Update)]
    [InlineData("resolve", WavePermissionKeys.ExceptionsResolve)]
    [InlineData("settings", WavePermissionKeys.SettingsConfigure)]
    public async Task Every_write_is_refused_without_its_own_key_and_passes_with_it(string action, string ownKey)
    {
        async Task<IActionResult> SendAsync(FakeGateway gateway, string[] keys) => action switch
        {
            "create" => await WavesOf(gateway, keys).Create(Form(), CancellationToken.None),
            "edit" => await WavesOf(gateway, keys).Edit(WaveId, Form(), CancellationToken.None),
            "release" => await WavesOf(gateway, keys).Release(WaveId, Form(), CancellationToken.None),
            "cancel" => await WavesOf(gateway, keys).Cancel(WaveId, Form(), CancellationToken.None),
            "recall" => await WavesOf(gateway, keys).Recall(WaveId, Form(), CancellationToken.None),
            "add-orders" => await WavesOf(gateway, keys).AddOrders(WaveId, Form(), CancellationToken.None),
            "remove-orders" => await WavesOf(gateway, keys).RemoveOrders(WaveId, Form(), CancellationToken.None),
            "planner-add" => await PlannerOf(gateway, keys).AddOrders(WaveId, Form(), CancellationToken.None),
            "planner-remove" => await PlannerOf(gateway, keys).RemoveOrders(WaveId, Form(), CancellationToken.None),
            "settings" => await WavesOf(gateway, keys).SaveSettings(WarehouseId, SettingsForm("W/\"3\""), CancellationToken.None),
            _ => await ExceptionsOf(gateway, keys).Resolve(ExceptionId, Form(), CancellationToken.None)
        };

        var refused = new FakeGateway();
        var without = await SendAsync(refused, AllWaveKeys.Where(k => k != ownKey).ToArray());
        Assert.Equal(403, Assert.IsType<JsonResult>(without).StatusCode);
        Assert.Empty(refused.Requests);

        var gateway = new FakeGateway();
        gateway.On(Waves, 200, action is "release" or "recall" or "add-orders" or "remove-orders" or "planner-add" or "planner-remove"
            ? $$"""{"wave":{{Wave()}},"orders":[],"issuedOrderCount":2,"issuedTaskCount":6,"excludedOrders":[],"withdrawn":[],"started":[],"failed":[]}"""
            : action == "resolve" ? $$"""{"exception":{{Exception("ShortPick", "Ignored")}} }""" : Wave());
        var with = await SendAsync(gateway, [ownKey]);
        Assert.True(Body(with).GetProperty("success").GetBoolean());
        var call = Assert.Single(gateway.Requests);
        Assert.Equal("POST", call.Method);
        Assert.Equal(Key, call.IdempotencyKey);
        Assert.Equal(action == "create" ? null : "W/\"3\"", call.IfMatch);
        // tenant isolation: the proxy never writes a tenant or a company into the body or the query — the service resolves both itself
        Assert.DoesNotContain("tenantId", call.Body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("legalEntityId", call.Body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(CompanyId.ToString(), call.Body + call.PathAndQuery, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(TenantId.ToString(), call.Body + call.PathAndQuery, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(TenantId.ToString(), call.Tenant);                                                      // the tenant travels as the header only
    }

    // ── language ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task The_pages_Accept_Language_travels_on_reads_and_writes_of_all_three_proxies()
    {
        var gateway = new FakeGateway();
        gateway.On(Waves, 200, Wave());
        gateway.On($"{Waves}/exceptions", 200, $$"""{"items":[],"total":0,"page":1,"pageSize":25,"contractVersion":"v1"}""");
        gateway.On($"{Waves}/candidates", 200, """{"items":[],"total":0,"page":1,"pageSize":100,"contractVersion":"v1"}""");

        await WavesOf(gateway, AllWaveKeys, "ar").Detail(WaveId, CancellationToken.None);
        await WavesOf(gateway, AllWaveKeys, "ar").Cancel(WaveId, Form(), CancellationToken.None);
        await PlannerOf(gateway, AllWaveKeys, "ar").Candidates(WarehouseId, null, null, 1, CancellationToken.None);
        await ExceptionsOf(gateway, AllWaveKeys, "ar", ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId)).List(CancellationToken.None);

        Assert.Equal(4, gateway.Requests.Count);
        Assert.All(gateway.Requests, r => Assert.Equal("ar", r.Language));
    }

    // ── refusals (AC-43 server half: 503 / 409 / 404 come back as their sentences, status and code kept) ──

    [Theory]
    [InlineData(503, "WAVE_INVENTORY_UNAVAILABLE", "Wave.Error.WAVE_INVENTORY_UNAVAILABLE")]
    [InlineData(503, null, "Wave.Error.ServiceUnavailable")]
    [InlineData(409, "WAVE_CONFLICT", "Wave.Error.WAVE_CONFLICT")]
    [InlineData(409, "WAVE_LIMIT_CONFIRMATION_REQUIRED", "Wave.Error.WAVE_LIMIT_CONFIRMATION_REQUIRED")]
    [InlineData(404, "WAVE_NOT_FOUND", "Wave.Error.WAVE_NOT_FOUND")]
    [InlineData(404, null, "Wave.Error.NotFound")]
    [InlineData(400, "WAVE_REASON_REQUIRED", "Wave.Error.WAVE_REASON_REQUIRED")]
    [InlineData(422, "SOMETHING_NEW", "Wave.Error.Invalid")]
    public async Task A_service_refusal_comes_back_as_its_sentence_with_the_status_and_the_code_kept(int status, string? code, string sentence)
    {
        var gateway = new FakeGateway();
        gateway.On(Waves, status, code is null ? "" : $$"""{"error":{"code":"{{code}}","message":"x","correlationId":"c-7","details":{"limitWarnings":[]} },"contractVersion":"v1"}""");

        var result = await WavesOf(gateway, AllWaveKeys).Release(WaveId, Form(), CancellationToken.None);

        var json = Assert.IsType<JsonResult>(result);
        Assert.Equal(status, json.StatusCode);
        var error = Body(result).GetProperty("error");
        Assert.Equal(sentence, error.GetProperty("message").GetString());
        Assert.Equal(code ?? "ERROR", error.GetProperty("code").GetString());
        Assert.DoesNotContain("Forbidden", Body(result).ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_unreachable_gateway_is_the_stock_service_sentence_503_and_a_malformed_id_is_not_found_without_a_call()
    {
        var down = new FakeGateway { Throw = true };
        var list = await WavesOf(down, AllWaveKeys, ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId)).List(CancellationToken.None);
        Assert.Equal(503, Assert.IsType<JsonResult>(list).StatusCode);
        Assert.Equal("Wave.Error.ServiceUnavailable", Body(list).GetProperty("error").GetProperty("message").GetString());

        var gateway = new FakeGateway();
        var detail = await WavesOf(gateway, AllWaveKeys).Detail("not-a-uuid", CancellationToken.None);
        Assert.Equal(404, Assert.IsType<JsonResult>(detail).StatusCode);                                     // a JSON refusal — never a redirect
        Assert.Equal("Wave.Error.WAVE_NOT_FOUND", Body(detail).GetProperty("error").GetProperty("message").GetString());
        var exception = await ExceptionsOf(gateway, AllWaveKeys).Detail("x", CancellationToken.None);
        Assert.Equal("Wave.Error.WAVE_EXCEPTION_NOT_FOUND", Body(exception).GetProperty("error").GetProperty("message").GetString());
        Assert.Empty(gateway.Requests);
    }

    // ── the wave list ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Without_a_warehouse_the_lists_answer_an_empty_page_that_says_so_and_ask_nothing()
    {
        var gateway = new FakeGateway();
        var waves = Body(await WavesOf(gateway, AllWaveKeys, ("start", "0"), ("length", "25")).List(CancellationToken.None));
        var queue = Body(await ExceptionsOf(gateway, AllWaveKeys, ("start", "0"), ("length", "25")).List(CancellationToken.None));

        foreach (var page in new[] { waves, queue })
        {
            Assert.True(page.GetProperty("warehouseRequired").GetBoolean());
            Assert.Equal(0, page.GetProperty("data").GetProperty("total").GetInt32());
            Assert.Equal(0, page.GetProperty("data").GetProperty("items").GetArrayLength());
        }

        Assert.Empty(gateway.Requests);
    }

    [Fact]
    public async Task The_wave_list_translates_the_filters_for_listWaves_and_decorates_the_rows()
    {
        var gateway = new FakeGateway();
        gateway.On(Waves, 200, $$"""{"items":[{{Wave("Released")}}],"total":41,"page":2,"pageSize":25,"contractVersion":"v1"}""");

        var json = Body(await WavesOf(gateway, [WavePermissionKeys.Read], ("start", "25"), ("length", "25"), ("draw", "4"), ("warehouseId", WarehouseId.ToUpperInvariant()),
            ("status", "Released"), ("status", "Picking"), ("waveType", "Cargo"), ("atRisk", "true"), ("search", "WAV 0001")).List(CancellationToken.None));

        var call = Assert.Single(gateway.Requests);
        Assert.Equal($"{Waves}?page=2&pageSize=25&warehouseId={WarehouseId}&status=Released&status=Picking&waveType=Cargo&atRisk=true&q=WAV%200001", call.PathAndQuery);
        Assert.Equal(41, json.GetProperty("data").GetProperty("total").GetInt64());
        Assert.Equal(4, json.GetProperty("draw").GetInt32());
        Assert.False(json.GetProperty("warehouseRequired").GetBoolean());
        var row = json.GetProperty("data").GetProperty("items")[0];
        Assert.Equal("W/\"3\"", row.GetProperty("etag").GetString());
        Assert.False(row.TryGetProperty("createdByName", out _));          // a name the directory cannot say is left out — never the id in a display member
    }

    /// <summary>The cutoff range is two days of the WAREHOUSE's calendar: its time zone (the warehouse's wave setting) makes them instants.</summary>
    [Fact]
    public async Task The_cutoff_days_become_instants_on_the_warehouses_clock()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/settings/{WarehouseId}", 200,
            $$"""{"warehouseId":"{{WarehouseId}}","waveManaged":true,"timeZoneId":"Europe/Istanbul","riskMinutesBeforeCutoff":90,"riskProgressPercent":70,"pendingTaskMinutes":30,"deferredOrderCount":0,"releasingOrderCount":0,"stuckOrders":[],"version":1,"contractVersion":"v1"}""");
        gateway.On($"{Waves}?", 200, """{"items":[],"total":0,"page":1,"pageSize":25,"contractVersion":"v1"}""");

        await WavesOf(gateway, [WavePermissionKeys.Read], ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId), ("cutoffFromDay", "2026-11-20"), ("cutoffToDay", "2026-11-21"))
            .List(CancellationToken.None);

        Assert.Equal(2, gateway.Requests.Count);
        Assert.Equal($"{Waves}/settings/{WarehouseId}", gateway.Requests[0].PathAndQuery);
        // Istanbul is UTC+3: the 20th starts at 21:00Z on the 19th; the 21st ends at 20:59:59Z on the 21st
        Assert.EndsWith("&cutoffFrom=2026-11-19T21%3A00%3A00Z&cutoffTo=2026-11-21T20%3A59%3A59Z", gateway.Requests[1].PathAndQuery, StringComparison.Ordinal);

        Assert.Equal("&warehouseId=" + WarehouseId + "&cutoffFrom=2026-11-20T00%3A00%3A00Z",
            WavesController.ListQuery(Query(("warehouseId", WarehouseId), ("cutoffFromDay", "2026-11-20")), TimeZoneInfo.Utc));
        Assert.Same(TimeZoneInfo.Utc, WavesController.Zone(null));                                           // a warehouse without a zone yet: UTC
        Assert.Same(TimeZoneInfo.Utc, WavesController.Zone("Mars/Olympus"));
    }

    [Theory]
    [InlineData("status", "Deleted")]
    [InlineData("waveType", "Truck")]
    [InlineData("warehouseId", "not-a-uuid")]
    [InlineData("atRisk", "yes")]
    [InlineData("cutoffFromDay", "20.11.2026")]
    public async Task A_wave_query_outside_the_contract_is_refused_before_the_gateway(string key, string value)
    {
        var gateway = new FakeGateway();
        var query = new List<(string, string)> { ("start", "0"), ("length", "25"), (key, value) };
        if (key != "warehouseId") query.Add(("warehouseId", WarehouseId));
        var result = await WavesOf(gateway, [WavePermissionKeys.Read], [.. query]).List(CancellationToken.None);
        Assert.Equal(400, Assert.IsType<JsonResult>(result).StatusCode);
        Assert.Empty(gateway.Requests);
    }

    // ── the Draft form and the wave's actions ────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_sends_exactly_the_eight_form_fields_and_the_key_and_edit_adds_If_Match()
    {
        var gateway = new FakeGateway();
        gateway.On(Waves, 201, Wave(), etag: "W/\"1\"");

        var created = Body(await WavesOf(gateway, [WavePermissionKeys.Create]).Create(Form(), CancellationToken.None));

        var call = Assert.Single(gateway.Requests);
        Assert.Equal(Waves, call.PathAndQuery);
        using (var sent = JsonDocument.Parse(call.Body))
        {
            Assert.Equal(["cutoffLocal", "idempotencyKey", "maxLines", "maxOrders", "note", "responsibleUserId", "shipToFilter", "warehouseId", "waveType"],
                sent.RootElement.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
            Assert.Equal(("Ankara", "ilk dalga", 100), (sent.RootElement.GetProperty("shipToFilter").GetString(), sent.RootElement.GetProperty("note").GetString(),
                sent.RootElement.GetProperty("maxOrders").GetInt32()));
        }

        Assert.Equal(("GMG-WAV-000001", "W/\"1\"", "Wave.Saved.Created"),
            (created.GetProperty("number").GetString(), created.GetProperty("etag").GetString(), created.GetProperty("message").GetString()));

        var edit = new FakeGateway();
        edit.On(Waves, 200, Wave());
        await WavesOf(edit, [WavePermissionKeys.Update]).Edit(WaveId, Form(), CancellationToken.None);
        Assert.Equal(($"{Waves}/{WaveId}/update", "W/\"3\""), (edit.Requests[0].PathAndQuery, edit.Requests[0].IfMatch));

        // an optional member left empty is not sent at all (the service then clears it)
        var bare = new FakeGateway();
        bare.On(Waves, 201, Wave());
        await WavesOf(bare, [WavePermissionKeys.Create]).Create(new WaveWriteRequest { IdempotencyKey = Key, WarehouseId = WarehouseId, WaveType = "Manual", CutoffLocal = "2026-11-20T14:30" },
            CancellationToken.None);
        using var minimal = JsonDocument.Parse(bare.Requests[0].Body);
        Assert.Equal(["cutoffLocal", "idempotencyKey", "warehouseId", "waveType"], minimal.RootElement.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("warehouse")]
    [InlineData("type")]
    [InlineData("cutoff")]
    [InlineData("limit")]
    [InlineData("responsible")]
    [InlineData("key")]
    public async Task A_form_outside_the_contracts_shapes_is_refused_before_the_gateway(string broken)
    {
        var form = Form();
        switch (broken)
        {
            case "warehouse": form.WarehouseId = "x"; break;
            case "type": form.WaveType = "Truck"; break;
            case "cutoff": form.CutoffLocal = "2026-11-20 14:30:00"; break;
            case "limit": form.MaxOrders = 0; break;
            case "responsible": form.ResponsibleUserId = "someone"; break;
            default: form.IdempotencyKey = "not-a-key"; break;
        }

        var gateway = new FakeGateway();
        var result = await WavesOf(gateway, [WavePermissionKeys.Create]).Create(form, CancellationToken.None);
        Assert.Equal(400, Assert.IsType<JsonResult>(result).StatusCode);
        Assert.Equal("Wave.Error.VALIDATION_ERROR", Body(result).GetProperty("error").GetProperty("message").GetString());
        Assert.Empty(gateway.Requests);
    }

    [Fact]
    public async Task Release_sends_the_limit_confirmation_only_when_the_reader_gave_it_and_answers_the_counts()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/{WaveId}/release", 200,
            $$"""{"wave":{{Wave("Released", 5)}},"issuedOrderCount":2,"issuedTaskCount":6,"excludedOrders":[{"outboundId":"{{Outbound}}","outboundNumber":"GMG-OUT-000123","code":"NotDeferred"}],"contractVersion":"v1"}""");

        var plain = Body(await WavesOf(gateway, [WavePermissionKeys.Release]).Release(WaveId, new WaveWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"4\"" }, CancellationToken.None));
        await WavesOf(gateway, [WavePermissionKeys.Release]).Release(WaveId, new WaveWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"4\"", ConfirmLimitOverride = true },
            CancellationToken.None);

        Assert.DoesNotContain("confirmLimitOverride", gateway.Requests[0].Body, StringComparison.Ordinal);
        Assert.Contains("\"confirmLimitOverride\":true", gateway.Requests[1].Body, StringComparison.Ordinal);
        Assert.Equal((2, 6, 1, "Released", "W/\"5\""), (plain.GetProperty("issuedOrderCount").GetInt32(), plain.GetProperty("issuedTaskCount").GetInt32(),
            plain.GetProperty("excludedOrders").GetArrayLength(), plain.GetProperty("status").GetString(), plain.GetProperty("etag").GetString()));
    }

    [Fact]
    public async Task Cancel_and_recall_send_the_reason_and_recall_answers_what_happened_to_the_orders()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/{WaveId}/cancel", 200, Wave("Cancelled", 4));
        gateway.On($"{Waves}/{WaveId}/recall", 200,
            $$"""{"wave":{{Wave("Picking", 6)}},"withdrawn":[{"outboundId":"{{Outbound}}","outboundNumber":"A"}],"started":[{"outboundId":"{{Outbound}}","outboundNumber":"B"},{"outboundId":"{{Outbound}}","outboundNumber":"C"}],"failed":[]}""");

        var cancelled = Body(await WavesOf(gateway, [WavePermissionKeys.Cancel]).Cancel(WaveId, Form(), CancellationToken.None));
        var recalled = Body(await WavesOf(gateway, [WavePermissionKeys.Recall]).Recall(WaveId, Form(), CancellationToken.None));

        Assert.All(gateway.Requests, r => Assert.Contains("\"reason\":\"Vardiya bitti - kalan siparisler.\"", r.Body, StringComparison.Ordinal));
        Assert.Equal(("Cancelled", "Wave.Saved.Cancelled"), (cancelled.GetProperty("status").GetString(), cancelled.GetProperty("message").GetString()));
        Assert.Equal((1, 2, 0), (recalled.GetProperty("withdrawn").GetInt32(), recalled.GetProperty("started").GetInt32(), recalled.GetProperty("failed").GetInt32()));
    }

    // ── the planner: one write whatever the gesture ──────────────────────────────────────────────────────

    [Fact]
    public async Task The_planner_adds_and_removes_through_the_services_two_order_writes_with_the_waves_ETag()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/{WaveId}/orders", 200, $$"""{"wave":{{Wave("Draft", 4)}},"orders":[{"outboundId":"{{Outbound}}","outcome":"Added"}],"contractVersion":"v1"}""", etag: "W/\"4\"");

        var added = Body(await PlannerOf(gateway, [WavePermissionKeys.Update])
            .AddOrders(WaveId, new WaveWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"", OutboundIds = [Outbound.ToUpperInvariant()] }, CancellationToken.None));
        await PlannerOf(gateway, [WavePermissionKeys.Update])
            .RemoveOrders(WaveId, new WaveWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"4\"", OutboundIds = [Outbound] }, CancellationToken.None);

        Assert.Equal(($"{Waves}/{WaveId}/orders", "W/\"3\""), (gateway.Requests[0].PathAndQuery, gateway.Requests[0].IfMatch));
        Assert.Equal(($"{Waves}/{WaveId}/orders/remove", "W/\"4\""), (gateway.Requests[1].PathAndQuery, gateway.Requests[1].IfMatch));
        using var sent = JsonDocument.Parse(gateway.Requests[0].Body);
        Assert.Equal([Outbound], sent.RootElement.GetProperty("outboundIds").EnumerateArray().Select(e => e.GetString()));
        Assert.Equal(("W/\"4\"", "Planner.Saved.Added"), (added.GetProperty("wave").GetProperty("etag").GetString(), added.GetProperty("message").GetString()));

        var empty = await PlannerOf(gateway, [WavePermissionKeys.Update]).AddOrders(WaveId, new WaveWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"", OutboundIds = [] },
            CancellationToken.None);
        Assert.Equal(400, Assert.IsType<JsonResult>(empty).StatusCode);
        Assert.Equal(2, gateway.Requests.Count);
    }

    [Fact]
    public async Task The_planner_reads_the_candidates_and_only_the_draft_waves_of_the_warehouse()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/candidates", 200,
            $$"""{"items":[{"outboundId":"{{Outbound}}","outboundNumber":"GMG-OUT-000123","shipTo":{"name":"A","country":"tr"},"lineCount":3,"allocationCount":4,"plannedTaskCount":5,"createdAt":"2026-11-18T08:00:00.000Z","eligible":false,"ineligibleReason":"AllocationPending"}],"total":1,"page":1,"pageSize":100,"contractVersion":"v1"}""");
        gateway.On($"{Waves}?", 200, $$"""{"items":[{{Wave()}}],"total":1,"page":1,"pageSize":200,"contractVersion":"v1"}""");

        var candidates = Body(await PlannerOf(gateway, [WavePermissionKeys.Read]).Candidates(WarehouseId, " OUT 12 ", "Ankara", 0, CancellationToken.None));
        var waves = Body(await PlannerOf(gateway, [WavePermissionKeys.Read]).Waves(WarehouseId, CancellationToken.None));

        Assert.Equal($"{Waves}/candidates?warehouseId={WarehouseId}&page=1&pageSize=100&q=OUT%2012&shipTo=Ankara", gateway.Requests[0].PathAndQuery);
        Assert.Equal($"{Waves}?warehouseId={WarehouseId}&status=Draft&page=1&pageSize=200", gateway.Requests[1].PathAndQuery);
        Assert.False(candidates.GetProperty("items")[0].GetProperty("eligible").GetBoolean());
        Assert.Equal("W/\"3\"", waves.GetProperty("items")[0].GetProperty("etag").GetString());
    }

    // ── the exception queue ──────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("ShortPick", "Open", true, "Ignore")]
    [InlineData("StockMissing", "Open", true, "RemoveOrder,MoveToNextWave,Ignore")]
    [InlineData("LotUnderRecall", "Open", true, "RemoveOrder,MoveToNextWave,Ignore")]
    [InlineData("TaskWaitingLong", "Open", true, "RemoveOrder,MoveToNextWave,Ignore")]
    [InlineData("OrderCancelledInWave", "Open", true, "Ignore")]
    [InlineData("OrderNotIssuable", "Open", true, "MoveToNextWave,Ignore")]
    [InlineData("CutoffMissed", "Open", false, "Ignore")]                   // its subject is the wave: no order, so nothing to remove or move
    [InlineData("StockMissing", "Resolved", true, "")]                      // a closed exception has no action
    [InlineData("StockMissing", "Ignored", true, "")]
    public async Task A_queue_row_offers_exactly_the_actions_its_kind_and_status_allow(string kind, string status, bool withOrder, string expected)
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/exceptions", 200, $$"""{"items":[{{Exception(kind, status, withOrder)}}],"total":1,"page":1,"pageSize":25,"contractVersion":"v1"}""");

        var json = Body(await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsRead], ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId), ("status", "Open"),
            ("kind", kind), ("waveId", WaveId)).List(CancellationToken.None));

        Assert.Equal($"{Waves}/exceptions?page=1&pageSize=25&warehouseId={WarehouseId}&status=Open&kind={kind}&waveId={WaveId}", Assert.Single(gateway.Requests).PathAndQuery);
        var row = json.GetProperty("data").GetProperty("items")[0];
        Assert.Equal(expected, string.Join(",", row.GetProperty("allowedActions").EnumerateArray().Select(a => a.GetString())));
        Assert.Equal("W/\"2\"", row.GetProperty("etag").GetString());
        Assert.Equal(withOrder, row.TryGetProperty("outboundNumber", out _));
    }

    [Theory]
    [InlineData("status", "Closed")]
    [InlineData("kind", "Lost")]
    [InlineData("waveId", "x")]
    [InlineData("warehouseId", "x")]
    public async Task A_queue_query_outside_the_contract_is_refused_before_the_gateway(string key, string value)
    {
        var gateway = new FakeGateway();
        var query = new List<(string, string)> { ("start", "0"), ("length", "25"), (key, value) };
        if (key != "warehouseId") query.Add(("warehouseId", WarehouseId));
        var result = await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsRead], [.. query]).List(CancellationToken.None);
        Assert.Equal(400, Assert.IsType<JsonResult>(result).StatusCode);
        Assert.Empty(gateway.Requests);
    }

    [Fact]
    public async Task Resolve_sends_the_action_the_reason_and_the_target_only_for_a_move()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/exceptions/{ExceptionId}/resolve", 200,
            $$"""{"exception":{{Exception("StockMissing", "Resolved")}},"wave":{{Wave("Picking", 8)}},"targetWave":{{Wave("Draft", 2, TargetId).Replace("000001", "000007")}} }""", etag: "W/\"3\"");

        var moved = Body(await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsResolve]).Resolve(ExceptionId,
            new WaveWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"2\"", Action = "MoveToNextWave", TargetWaveId = TargetId, Reason = " Stok yok - sonraki dalgaya. " }, CancellationToken.None));

        var call = Assert.Single(gateway.Requests);
        Assert.Equal(("W/\"2\"", Key), (call.IfMatch, call.IdempotencyKey));
        using (var sent = JsonDocument.Parse(call.Body))
        {
            Assert.Equal(["action", "idempotencyKey", "reason", "targetWaveId"], sent.RootElement.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
            Assert.Equal(("MoveToNextWave", TargetId, "Stok yok - sonraki dalgaya."),
                (sent.RootElement.GetProperty("action").GetString(), sent.RootElement.GetProperty("targetWaveId").GetString(), sent.RootElement.GetProperty("reason").GetString()));
        }

        Assert.Equal(("Resolved", "W/\"3\"", "GMG-WAV-000007", "WaveException.Saved.MoveToNextWave"), (moved.GetProperty("status").GetString(), moved.GetProperty("etag").GetString(),
            moved.GetProperty("targetWaveNumber").GetString(), moved.GetProperty("message").GetString()));

        // a target on another action, an unknown action or a missing ETag never reach the Gateway
        foreach (var bad in new[]
                 {
                     new WaveWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"2\"", Action = "Ignore", TargetWaveId = TargetId, Reason = "yeterince uzun gerekce" },
                     new WaveWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"2\"", Action = "Delete", Reason = "yeterince uzun gerekce" },
                     new WaveWriteRequest { IdempotencyKey = Key, Action = "Ignore", Reason = "yeterince uzun gerekce" }
                 })
            Assert.Equal(400, Assert.IsType<JsonResult>(await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsResolve]).Resolve(ExceptionId, bad, CancellationToken.None)).StatusCode);
        Assert.Single(gateway.Requests);
    }

    [Fact]
    public async Task The_move_targets_are_the_warehouses_draft_waves_and_a_resolver_without_the_wave_read_key_gets_none()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}?", 200, $$"""{"items":[{{Wave()}}],"total":1,"page":1,"pageSize":200,"contractVersion":"v1"}""");

        var with = Body(await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsResolve, WavePermissionKeys.Read]).Targets(WarehouseId, CancellationToken.None));
        Assert.True(with.GetProperty("available").GetBoolean());
        Assert.Equal((WaveId, "GMG-WAV-000001"), (with.GetProperty("items")[0].GetProperty("value").GetString(), with.GetProperty("items")[0].GetProperty("text").GetString()));
        Assert.Equal($"{Waves}?warehouseId={WarehouseId}&status=Draft&page=1&pageSize=200", Assert.Single(gateway.Requests).PathAndQuery);

        var without = Body(await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsResolve]).Targets(WarehouseId, CancellationToken.None));
        Assert.False(without.GetProperty("available").GetBoolean());       // the service then takes the default target (D-13)
        Assert.Single(gateway.Requests);
    }

    // ── the warehouse's wave setting (FU-0180-SETTINGS-UI; pack §4.5, §8.13, §8.19) ──────────────────────────────────────

    private static string Settings(int version, bool managed = true, string? extra = null) =>
        "{\"warehouseId\":\"" + WarehouseId + "\",\"waveManaged\":" + (managed ? "true" : "false") + (managed ? ",\"timeZoneId\":\"Europe/Istanbul\"" : "")
        + ",\"riskMinutesBeforeCutoff\":90,\"riskProgressPercent\":70,\"pendingTaskMinutes\":30,\"deferredOrderCount\":4,\"releasingOrderCount\":0,\"stuckOrders\":[]"
        + (extra ?? "") + ",\"version\":" + version + ",\"contractVersion\":\"v1\"}";

    private static WaveWriteRequest SettingsForm(string ifMatch = "W/\"0\"") => new()
    {
        IdempotencyKey = Key, IfMatch = ifMatch, WaveManaged = true, TimeZoneId = " Europe/Istanbul ", RiskMinutesBeforeCutoff = 90, RiskProgressPercent = 70,
        PendingTaskMinutes = 30, Reason = " D01 deposunda dalga planlama aciliyor. "
    };

    [Fact]
    public async Task The_setting_read_answers_the_stored_setting_with_its_ETag_and_a_warehouse_without_a_record_is_version_zero()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/settings/{WarehouseId}", 200, Settings(0, managed: false));

        var json = Body(await WavesOf(gateway, [WavePermissionKeys.Read]).Settings(WarehouseId.ToUpperInvariant(), CancellationToken.None));

        var call = Assert.Single(gateway.Requests);
        Assert.Equal(("GET", $"{Waves}/settings/{WarehouseId}"), (call.Method, call.PathAndQuery));
        Assert.Equal("W/\"0\"", json.GetProperty("etag").GetString());                                        // the first write's If-Match
        Assert.False(json.GetProperty("settings").GetProperty("waveManaged").GetBoolean());
        Assert.False(json.GetProperty("settings").TryGetProperty("timeZoneId", out _));                       // not set yet: the panel then requires it
        Assert.Equal(4, json.GetProperty("settings").GetProperty("deferredOrderCount").GetInt32());

        var refused = new FakeGateway();
        Assert.Equal(400, Assert.IsType<JsonResult>(await WavesOf(refused, [WavePermissionKeys.Read]).Settings("not-a-uuid", CancellationToken.None)).StatusCode);
        Assert.Empty(refused.Requests);
    }

    /// <summary>S-ST2: do not pass If-Match on → red. S-ST1: delete the configure check → the own-key theory is red.</summary>
    [Fact]
    public async Task The_setting_write_sends_the_whole_setting_the_reason_the_key_and_If_Match_to_the_services_own_endpoint()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/settings/{WarehouseId}/update", 200, Settings(1), etag: "W/\"1\"");

        var saved = Body(await WavesOf(gateway, [WavePermissionKeys.SettingsConfigure]).SaveSettings(WarehouseId, SettingsForm(), CancellationToken.None));

        var call = Assert.Single(gateway.Requests);
        Assert.Equal(("POST", $"{Waves}/settings/{WarehouseId}/update", "W/\"0\"", Key), (call.Method, call.PathAndQuery, call.IfMatch, call.IdempotencyKey));
        using (var sent = JsonDocument.Parse(call.Body))
        {
            // exactly the service's SettingsMembers — no tenant, no company, no warehouse in the body
            Assert.Equal(["idempotencyKey", "pendingTaskMinutes", "reason", "riskMinutesBeforeCutoff", "riskProgressPercent", "timeZoneId", "waveManaged"],
                sent.RootElement.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
            Assert.Equal((true, "Europe/Istanbul", 90, 70, 30, "D01 deposunda dalga planlama aciliyor."), (sent.RootElement.GetProperty("waveManaged").GetBoolean(),
                sent.RootElement.GetProperty("timeZoneId").GetString(), sent.RootElement.GetProperty("riskMinutesBeforeCutoff").GetInt32(),
                sent.RootElement.GetProperty("riskProgressPercent").GetInt32(), sent.RootElement.GetProperty("pendingTaskMinutes").GetInt32(),
                sent.RootElement.GetProperty("reason").GetString()));
        }

        Assert.Equal((true, "W/\"1\"", "Wave.Saved.Settings", 1), (saved.GetProperty("success").GetBoolean(), saved.GetProperty("etag").GetString(),
            saved.GetProperty("message").GetString(), saved.GetProperty("settings").GetProperty("version").GetInt32()));
    }

    [Fact]
    public async Task Switching_wave_management_off_needs_no_time_zone_and_the_services_pendingRelease_comes_back_untouched()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/settings/{WarehouseId}/update", 200, Settings(4, managed: false,
            ",\"pendingRelease\":{\"issuedCount\":12,\"failed\":[{\"outboundId\":\"" + Outbound + "\",\"outboundNumber\":\"GMG-OUT-000123\",\"code\":\"StockMissing\"}],\"remainingCount\":7,\"stopReason\":\"RoundBudgetReached\"}"));

        var form = SettingsForm("W/\"3\"");
        form.WaveManaged = false;
        form.TimeZoneId = null;
        var saved = Body(await WavesOf(gateway, [WavePermissionKeys.SettingsConfigure]).SaveSettings(WarehouseId, form, CancellationToken.None));

        var call = Assert.Single(gateway.Requests);
        Assert.Contains("\"waveManaged\":false", call.Body, StringComparison.Ordinal);
        Assert.DoesNotContain("timeZoneId", call.Body, StringComparison.Ordinal);
        var pending = saved.GetProperty("settings").GetProperty("pendingRelease");
        Assert.Equal((12, 7, "RoundBudgetReached", "GMG-OUT-000123"), (pending.GetProperty("issuedCount").GetInt32(), pending.GetProperty("remainingCount").GetInt32(),
            pending.GetProperty("stopReason").GetString(), pending.GetProperty("failed")[0].GetProperty("outboundNumber").GetString()));
        Assert.Equal("W/\"4\"", saved.GetProperty("etag").GetString());
    }

    [Theory]
    [InlineData(409, "WAVE_CONFLICT", "Wave.Error.WAVE_CONFLICT")]                 // somebody else wrote the setting
    [InlineData(400, "WAVE_REASON_REQUIRED", "Wave.Error.WAVE_REASON_REQUIRED")]
    [InlineData(400, "INVALID_REQUEST", "Wave.Error.INVALID_REQUEST")]            // e.g. a zone the service does not know
    [InlineData(404, "UNKNOWN_LOCATION", "Wave.Error.UNKNOWN_LOCATION")]
    [InlineData(503, "WAVE_INVENTORY_UNAVAILABLE", "Wave.Error.WAVE_INVENTORY_UNAVAILABLE")]
    public async Task A_refused_setting_write_comes_back_as_its_sentence_with_the_status_and_the_code_kept(int status, string code, string sentence)
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/settings", status, "{\"error\":{\"code\":\"" + code + "\",\"message\":\"x\",\"correlationId\":\"c-9\"},\"contractVersion\":\"v1\"}");

        var result = await WavesOf(gateway, [WavePermissionKeys.SettingsConfigure]).SaveSettings(WarehouseId, SettingsForm("W/\"2\""), CancellationToken.None);

        Assert.Equal(status, Assert.IsType<JsonResult>(result).StatusCode);
        Assert.Equal((code, sentence), (Body(result).GetProperty("error").GetProperty("code").GetString(), Body(result).GetProperty("error").GetProperty("message").GetString()));
    }

    /// <summary>S-ST3: do not require the time zone while wave management is on → the "zone" row reaches the Gateway (red).</summary>
    [Theory]
    [InlineData("zone")]
    [InlineData("blank-zone")]
    [InlineData("managed")]
    [InlineData("risk-minutes")]
    [InlineData("risk-percent")]
    [InlineData("pending-minutes")]
    [InlineData("pending-missing")]
    [InlineData("if-match")]
    [InlineData("key")]
    [InlineData("warehouse")]
    public async Task A_setting_outside_the_contracts_shapes_is_refused_before_the_gateway(string broken)
    {
        var form = SettingsForm();
        var warehouse = WarehouseId;
        switch (broken)
        {
            case "zone": form.TimeZoneId = null; break;                      // wave management on without a time zone
            case "blank-zone": form.TimeZoneId = "   "; break;
            case "managed": form.WaveManaged = null; break;                  // the whole setting, every time
            case "risk-minutes": form.RiskMinutesBeforeCutoff = 1441; break;
            case "risk-percent": form.RiskProgressPercent = 101; break;
            case "pending-minutes": form.PendingTaskMinutes = 0; break;
            case "pending-missing": form.PendingTaskMinutes = null; break;
            case "if-match": form.IfMatch = null; break;
            case "key": form.IdempotencyKey = "not-a-key"; break;
            default: warehouse = "x"; break;
        }

        var gateway = new FakeGateway();
        var result = await WavesOf(gateway, [WavePermissionKeys.SettingsConfigure]).SaveSettings(warehouse, form, CancellationToken.None);
        Assert.Equal(400, Assert.IsType<JsonResult>(result).StatusCode);
        Assert.Equal("Wave.Error.VALIDATION_ERROR", Body(result).GetProperty("error").GetProperty("message").GetString());
        Assert.Empty(gateway.Requests);
    }

    // ── server export (BL-452; owner decision 2026-11-18): the file is the list — every matching row, the same filters ─────

    private static string Page(IEnumerable<string> items, long total, int page) =>
        "{\"items\":[" + string.Join(",", items) + "],\"total\":" + total + ",\"page\":" + page + ",\"pageSize\":200,\"contractVersion\":\"v1\"}";

    private static List<string> Csv(IActionResult result)
    {
        var file = Assert.IsType<FileContentResult>(result);
        Assert.Equal("text/csv; charset=utf-8", file.ContentType);
        Assert.Equal(0xEF, file.FileContents[0]);                                                            // UTF-8 BOM: Excel reads the seven languages
        return Encoding.UTF8.GetString(file.FileContents).TrimStart('﻿').Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.TrimEnd('\r')).ToList();
    }

    /// <summary>S-EX1: drop the filters from the export's request → the path assertion is red. S-EX7: resolve the cutoff days on UTC → red.</summary>
    [Fact]
    public async Task The_wave_export_asks_listWaves_with_the_lists_own_filters_and_writes_the_screens_columns()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/settings/{WarehouseId}", 200, "{\"warehouseId\":\"" + WarehouseId + "\",\"timeZoneId\":\"Europe/Istanbul\",\"version\":1,\"contractVersion\":\"v1\"}");
        var rich = Wave("Released").Replace("\"version\":3",
            "\"atRisk\":true,\"responsibleUserId\":\"" + Me + "\",\"progress\":{\"pickTasksDone\":2,\"pickTasksTotal\":6,\"pickPercent\":33},\"version\":3");
        gateway.On($"{Waves}?", 200, Page([rich, Wave("Draft", 1, TargetId)], 2, 1));

        // the factory's export request: format + the visible columns + search + the applied filters — and no start / length / draw
        var lines = Csv(await WavesOf(gateway, [WavePermissionKeys.Read], ("format", "csv"), ("columns", "number,status"), ("warehouseId", WarehouseId), ("status", "Released"),
            ("status", "Draft"), ("waveType", "Cargo"), ("cutoffFromDay", "2026-11-20"), ("cutoffToDay", "2026-11-21"), ("atRisk", "true"), ("search", "WAV 0001")).Export(CancellationToken.None));

        Assert.Equal(2, gateway.Requests.Count);
        Assert.Equal($"{Waves}/settings/{WarehouseId}", gateway.Requests[0].PathAndQuery);
        Assert.Equal($"{Waves}?page=1&pageSize=200&warehouseId={WarehouseId}&status=Released&status=Draft&waveType=Cargo"
            + "&cutoffFrom=2026-11-19T21%3A00%3A00Z&cutoffTo=2026-11-21T20%3A59%3A59Z&atRisk=true&q=WAV%200001", gateway.Requests[1].PathAndQuery);
        Assert.All(gateway.Requests, r => Assert.Equal("GET", r.Method));                                    // an export is a read: nothing is written
        Assert.Equal("ColNumber,ColStatus,ColType,ColCutoff,ColOrders,ColPickTasks,ColResponsible,ColCreated", lines[0]);
        Assert.Equal("GMG-WAV-000001,Wave.Status.Released · Wave.Risk.AtRisk,Wave.Type.Cargo,2026-11-20T14:30 Europe/Istanbul,OrdersLinesShort,PickTasksValue,NameUnknown,2026-11-18T08:00:00.000Z",
            lines[1]);
        // no risk, no progress and nobody responsible: the cells are empty — never an id, never a "false"
        Assert.Equal("GMG-WAV-000001,Wave.Status.Draft,Wave.Type.Cargo,2026-11-20T14:30 Europe/Istanbul,OrdersLinesShort,,,2026-11-18T08:00:00.000Z", lines[2]);
        Assert.Equal(3, lines.Count);
        Assert.DoesNotContain(Me, string.Join('\n', lines), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>S-EX2 / S-EX4: delete the MaxRows check → a file comes back instead of 413 (red). S-EX8: stop after the first page → 200 rows (red).</summary>
    [Fact]
    public async Task The_exports_read_every_page_and_refuse_more_than_MaxRows_without_a_file()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}?page=1&", 200, Page(Enumerable.Range(0, 200).Select(_ => Wave()), 201, 1));
        gateway.On($"{Waves}?page=2&", 200, Page([Wave("Picking")], 201, 2));
        var lines = Csv(await WavesOf(gateway, [WavePermissionKeys.Read], ("warehouseId", WarehouseId)).Export(CancellationToken.None));
        Assert.Equal(202, lines.Count);                                                                      // the header + every matching wave, not the page
        Assert.Contains("Wave.Status.Picking", lines[201], StringComparison.Ordinal);
        Assert.Equal([$"{Waves}?page=1&pageSize=200&warehouseId={WarehouseId}", $"{Waves}?page=2&pageSize=200&warehouseId={WarehouseId}"], gateway.Requests.Select(r => r.PathAndQuery));

        var queue = new FakeGateway();
        queue.On($"{Waves}/exceptions?page=1&", 200, Page(Enumerable.Range(0, 200).Select(_ => Exception("ShortPick")), 201, 1));
        queue.On($"{Waves}/exceptions?page=2&", 200, Page([Exception("StockMissing")], 201, 2));
        Assert.Equal(202, Csv(await ExceptionsOf(queue, [WavePermissionKeys.ExceptionsRead], ("warehouseId", WarehouseId)).Export(CancellationToken.None)).Count);
        Assert.Equal(2, queue.Requests.Count);

        var large = new FakeGateway();
        large.On($"{Waves}?", 200, Page([Wave()], WarehouseCsv.MaxRows + 1, 1));
        large.On($"{Waves}/exceptions?", 200, Page([Exception("ShortPick")], WarehouseCsv.MaxRows + 1, 1));
        var refusals = new[]
        {
            await WavesOf(large, [WavePermissionKeys.Read], ("warehouseId", WarehouseId)).Export(CancellationToken.None),
            await ExceptionsOf(large, [WavePermissionKeys.ExceptionsRead], ("warehouseId", WarehouseId)).Export(CancellationToken.None)
        };
        Assert.All(refusals, r => Assert.Equal(413, Assert.IsType<JsonResult>(r).StatusCode));
        Assert.Equal(2, large.Requests.Count);                                                               // refused on the first page — the rest is not read

        // exactly MaxRows is still a file
        var edge = new FakeGateway();
        edge.On($"{Waves}?", 200, Page([Wave()], 1, 1).Replace("\"total\":1,", "\"total\":" + WarehouseCsv.MaxRows + ","));
        Assert.IsType<FileContentResult>(await WavesOf(edge, [WavePermissionKeys.Read], ("warehouseId", WarehouseId)).Export(CancellationToken.None));
    }

    /// <summary>S-EX3: drop the filters from the queue export's request → red.</summary>
    [Fact]
    public async Task The_queue_export_keeps_the_queues_filters_and_says_who_closed_each_exception()
    {
        var gateway = new FakeGateway();
        var byPerson = Exception("StockMissing", "Resolved").Replace("\"version\":2", "\"lineSeq\":3,\"resolution\":{\"action\":\"RemoveOrder\",\"by\":\"" + Me + "\"},\"version\":2");
        var bySystem = Exception("ShortPick", "Resolved").Replace("\"version\":2", "\"resolution\":{\"action\":\"SystemCleared\"},\"version\":2");
        gateway.On($"{Waves}/exceptions", 200, Page([byPerson, bySystem, Exception("CutoffMissed", "Open", false)], 3, 1));

        var lines = Csv(await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsRead], ("format", "csv"), ("warehouseId", WarehouseId), ("status", "Open"), ("status", "Resolved"),
            ("kind", "StockMissing"), ("kind", "ShortPick"), ("waveId", WaveId)).Export(CancellationToken.None));

        Assert.Equal($"{Waves}/exceptions?page=1&pageSize=200&warehouseId={WarehouseId}&status=Open&status=Resolved&kind=StockMissing&kind=ShortPick&waveId={WaveId}",
            Assert.Single(gateway.Requests).PathAndQuery);
        Assert.Equal("ColWave,ColOrder,ColLine,ColKind,ColDetected,ColStatus,ColResolvedBy", lines[0]);
        Assert.Equal("GMG-WAV-000001,GMG-OUT-000123,3,WaveException.Kind.StockMissing,2026-11-18T09:00:00.000Z,WaveException.Status.Resolved,NameUnknown", lines[1]);
        Assert.Equal("GMG-WAV-000001,GMG-OUT-000123,,WaveException.Kind.ShortPick,2026-11-18T09:00:00.000Z,WaveException.Status.Resolved,ActorSystem", lines[2]);
        Assert.Equal("GMG-WAV-000001,,,WaveException.Kind.CutoffMissed,2026-11-18T09:00:00.000Z,WaveException.Status.Open,", lines[3]);
        Assert.DoesNotContain(Me, string.Join('\n', lines), StringComparison.OrdinalIgnoreCase);              // never the id in a display cell
    }

    [Fact]
    public async Task Without_a_warehouse_an_export_is_the_header_alone_and_a_query_outside_the_contract_is_refused_before_the_gateway()
    {
        var gateway = new FakeGateway();
        Assert.Equal(["ColNumber,ColStatus,ColType,ColCutoff,ColOrders,ColPickTasks,ColResponsible,ColCreated"],
            Csv(await WavesOf(gateway, [WavePermissionKeys.Read], ("format", "csv")).Export(CancellationToken.None)));
        Assert.Equal(["ColWave,ColOrder,ColLine,ColKind,ColDetected,ColStatus,ColResolvedBy"],
            Csv(await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsRead], ("format", "csv")).Export(CancellationToken.None)));

        var refusals = new[]
        {
            await WavesOf(gateway, [WavePermissionKeys.Read], ("warehouseId", WarehouseId), ("status", "Deleted")).Export(CancellationToken.None),
            await WavesOf(gateway, [WavePermissionKeys.Read], ("warehouseId", WarehouseId), ("atRisk", "yes")).Export(CancellationToken.None),
            await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsRead], ("warehouseId", WarehouseId), ("kind", "Lost")).Export(CancellationToken.None),
            await ExceptionsOf(gateway, [WavePermissionKeys.ExceptionsRead], ("warehouseId", "x")).Export(CancellationToken.None)
        };
        Assert.All(refusals, r => Assert.Equal(400, Assert.IsType<JsonResult>(r).StatusCode));
        Assert.Empty(gateway.Requests);

        // a service refusal is the refusal's sentence — never half a file
        var down = new FakeGateway();
        down.On(Waves, 503, "");
        var failed = await WavesOf(down, [WavePermissionKeys.Read], ("warehouseId", WarehouseId)).Export(CancellationToken.None);
        Assert.Equal(503, Assert.IsType<JsonResult>(failed).StatusCode);
        Assert.Equal("Wave.Error.ServiceUnavailable", Body(failed).GetProperty("error").GetProperty("message").GetString());
    }

    /// <summary>S-EX6: take the declaration out of a list script → CSV / Excel would write only the page DataTables holds (red).</summary>
    [Theory]
    [InlineData("Waves", "/Warehouse/Waves/export")]
    [InlineData("WaveExceptions", "/Warehouse/WaveExceptions/export")]
    public void Each_list_script_declares_the_server_export_of_its_own_proxy(string screen, string url)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "frontend", "Diten.Web", "wwwroot"))) directory = directory.Parent;
        Assert.NotNull(directory);
        var script = File.ReadAllText(Path.Combine(directory!.FullName, "frontend", "Diten.Web", "wwwroot", "assets", "js", "Warehouse", screen, "index.js"));
        Assert.Contains("export: { mode: 'server', url: '" + url + "'", script, StringComparison.Ordinal);
        Assert.Contains("dataMode: 'server'", script, StringComparison.Ordinal);
    }

    // ── X-7 (AC-50, Web half): MOD-0178's Pick Tasks proxy filtered by a wave, in the wave's route order ─────────────────

    private const string Picks = "/api/warehouse/pick-tasks";

    private static string Task(string number, int? sequence) =>
        $$"""{"taskId":"{{Guid.NewGuid():D}}","number":"{{number}}","status":"Open","origin":"Outbound","warehouseId":"{{WarehouseId}}","warehouseCode":"WH-01","plannedQuantity":"5","confirmedQuantity":"0","baseUomId":"EA","version":1{{(sequence is null ? "" : $",\"wave\":{{\"waveId\":\"{WaveId}\",\"waveNumber\":\"GMG-WAV-000001\",\"sequence\":{sequence}}}")}} }""";

    /// <summary>S-50b: drop <c>waveId</c> from the white list → the tail has no waveId (red). S-50c: keep <c>-createdAt</c> with a waveId → red.</summary>
    [Fact]
    public void X7_the_pick_task_query_takes_waveId_and_orders_by_the_wave_route_only_with_it()
    {
        Assert.Equal("&orderBy=-createdAt", PickTasksController.ListQuery(Query()));                                     // MOD-0178's list as before
        Assert.Equal($"&orderBy=-createdAt&status=Open&warehouseId={WarehouseId}",
            PickTasksController.ListQuery(Query(("status", "Open"), ("warehouseId", WarehouseId))));
        Assert.Equal($"&orderBy=waveSequence&waveId={WaveId}", PickTasksController.ListQuery(Query(("waveId", WaveId.ToUpperInvariant()))));
        Assert.Equal($"&orderBy=waveSequence&status=Open&warehouseId={WarehouseId}&waveId={WaveId}&q=PCK",
            PickTasksController.ListQuery(Query(("status", "Open"), ("warehouseId", WarehouseId), ("waveId", WaveId), ("search", "PCK"))));
        Assert.Null(PickTasksController.ListQuery(Query(("waveId", "not-a-uuid"))));                                     // outside the contract: refused before the Gateway
    }

    [Fact]
    public async Task X7_the_pick_list_proxy_sends_waveId_in_route_order_and_each_row_carries_its_wave()
    {
        var gateway = new FakeGateway();
        gateway.On(Picks, 200, $$"""{"items":[{{Task("GMG-PCK-000007", 1)}},{{Task("GMG-PCK-000003", 2)}}],"total":2,"page":1,"pageSize":25,"contractVersion":"v1"}""");

        var json = Body(await PickOf(gateway, ("start", "0"), ("length", "25"), ("waveId", WaveId)).List(CancellationToken.None));

        Assert.Equal($"{Picks}?page=1&pageSize=25&orderBy=waveSequence&waveId={WaveId}", gateway.Requests.First(r => r.PathAndQuery.StartsWith(Picks, StringComparison.Ordinal)).PathAndQuery);
        var rows = json.GetProperty("data").GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(["GMG-PCK-000007", "GMG-PCK-000003"], rows.Select(r => r.GetProperty("number").GetString()));       // the service's order (the route) is kept
        Assert.Equal([1, 2], rows.Select(r => r.GetProperty("wave").GetProperty("sequence").GetInt32()));
        Assert.All(rows, r => Assert.Equal((WaveId, "GMG-WAV-000001"), (r.GetProperty("wave").GetProperty("waveId").GetString(), r.GetProperty("wave").GetProperty("number").GetString())));

        // a task no wave opened has no wave member, and the list without waveId stays newest first
        var plain = new FakeGateway();
        plain.On(Picks, 200, $$"""{"items":[{{Task("GMG-PCK-000009", null)}}],"total":1,"page":1,"pageSize":25,"contractVersion":"v1"}""");
        var without = Body(await PickOf(plain, ("start", "0"), ("length", "25")).List(CancellationToken.None));
        Assert.Equal($"{Picks}?page=1&pageSize=25&orderBy=-createdAt", plain.Requests.First(r => r.PathAndQuery.StartsWith(Picks, StringComparison.Ordinal)).PathAndQuery);
        Assert.Equal(JsonValueKind.Null, without.GetProperty("data").GetProperty("items")[0].GetProperty("wave").ValueKind);

        var refused = new FakeGateway();
        Assert.Equal(400, Assert.IsType<JsonResult>(await PickOf(refused, ("start", "0"), ("length", "25"), ("waveId", "x")).List(CancellationToken.None)).StatusCode);
        Assert.Empty(refused.Requests);
    }

    [Fact]
    public void X7_Row_reads_the_wave_from_the_DTO()
    {
        var withWave = new WmsPickTaskDto { TaskId = "t1", Number = "GMG-PCK-000001", Wave = new WmsTaskWaveDto { WaveId = WaveId, WaveNumber = "GMG-WAV-000001", Sequence = 4 } };
        var row = JsonDocument.Parse(JsonSerializer.Serialize(PickTasksController.Row(withWave, MasterLabels.None, new Dictionary<string, string>()),
            new JsonSerializerOptions(JsonSerializerDefaults.Web))).RootElement;
        Assert.Equal((WaveId, "GMG-WAV-000001", 4), (row.GetProperty("wave").GetProperty("waveId").GetString(), row.GetProperty("wave").GetProperty("number").GetString(),
            row.GetProperty("wave").GetProperty("sequence").GetInt32()));

        var none = JsonDocument.Parse(JsonSerializer.Serialize(PickTasksController.Row(new WmsPickTaskDto { TaskId = "t2" }, MasterLabels.None, new Dictionary<string, string>()),
            new JsonSerializerOptions(JsonSerializerDefaults.Web))).RootElement;
        Assert.Equal(JsonValueKind.Null, none.GetProperty("wave").ValueKind);
    }

    [Fact]
    public async Task X7_the_CSV_of_a_wave_is_in_route_order_and_its_columns_are_unchanged()
    {
        var gateway = new FakeGateway();
        gateway.On(Picks, 200, $$"""{"items":[{{Task("GMG-PCK-000007", 1)}},{{Task("GMG-PCK-000003", 2)}}],"total":2,"page":1,"pageSize":200,"contractVersion":"v1"}""");

        var file = Assert.IsType<FileContentResult>(await PickOf(gateway, ("waveId", WaveId)).Export(CancellationToken.None));

        Assert.Equal($"{Picks}?page=1&pageSize=200&orderBy=waveSequence&waveId={WaveId}", gateway.Requests.First(r => r.PathAndQuery.StartsWith(Picks, StringComparison.Ordinal)).PathAndQuery);
        var lines = Encoding.UTF8.GetString(file.FileContents).TrimStart('\uFEFF').Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.TrimEnd('\r')).ToList();
        // the ten columns of MOD-0178's export, in its order — no "Dalga" column in v1 (the KeyLocalizer answers each header with its key)
        Assert.Matches("^\"?ColNumber\"?[;,]\"?ColStatus\"?[;,]\"?ColFlag\"?[;,]\"?ColOutbound\"?[;,]\"?ColProduct\"?[;,]\"?ColLot\"?[;,]\"?ColFrom\"?[;,]\"?FieldPlanned\"?[;,]\"?FieldConfirmed\"?[;,]\"?ColAssignee\"?$", lines[0]);
        Assert.DoesNotContain("ColWave", lines[0], StringComparison.Ordinal);
        Assert.Equal(3, lines.Count);
        Assert.Contains("GMG-PCK-000007", lines[1], StringComparison.Ordinal);                                           // the route's first stop first
        Assert.Contains("GMG-PCK-000003", lines[2], StringComparison.Ordinal);

        var plain = new FakeGateway();
        plain.On(Picks, 200, """{"items":[],"total":0,"page":1,"pageSize":200,"contractVersion":"v1"}""");
        Assert.IsType<FileContentResult>(await PickOf(plain).Export(CancellationToken.None));
        Assert.Equal($"{Picks}?page=1&pageSize=200&orderBy=-createdAt", plain.Requests.First(r => r.PathAndQuery.StartsWith(Picks, StringComparison.Ordinal)).PathAndQuery);
    }

    private static PickTasksController PickOf(FakeGateway gateway, params (string Key, string Value)[] query)
        => new(new HttpClient(gateway), Configuration(), new Permissions([WarehousePermissionKeys.PickTasksRead]), new KeyLocalizer<PickTasksIndex>(), NullLogger<PickTasksController>.Instance)
        {
            ControllerContext = Context(query, null)
        };

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────

    // ── MOD-0180 DL-5: the performance page's proxy (WaveKpisController) ──────────────────────────────────

    private const string KpiQuery = "warehouseId=" + WarehouseId + "&from=2026-03-10&to=2026-03-12";
    private const string KpiSeries = """{"warehouseId":"a2222222-0000-0000-0000-000000000002","from":"2026-03-10","to":"2026-03-12","days":[{"date":"2026-03-10","releasedCount":2,"avgCompletionMinutes":120,"cutoffHitRate":1,"linesPerPickerHour":3.2},{"date":"2026-03-11","releasedCount":0},{"date":"2026-03-12","releasedCount":1}]}""";

    private static (string Key, string Value)[] KpiFilter(string from = "2026-03-10", string to = "2026-03-12", string? type = null, string warehouse = WarehouseId)
    {
        var filter = new List<(string, string)> { ("warehouseId", warehouse), ("from", from), ("to", to) };
        if (type is not null) filter.Add(("waveType", type));
        return [.. filter];
    }

    private static WaveKpisController KpisOf(FakeGateway gateway, string[] permissions, string? language, params (string Key, string Value)[] query)
    {
        var controller = new WaveKpisController(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<WaveKpisIndex>(),
            NullLogger<WaveKpisController>.Instance)
        {
            ControllerContext = Context(query, language)
        };
        controller.HttpContext.Response.Body = new MemoryStream();
        return controller;
    }

    /// <summary>
    /// AC-54 (S-54: drop the check from the page action → red): the page ACTION decides whether the page is drawn — it tells the view "allowed"
    /// only for a reader holding warehouse.waves.kpis.read; every other wave key together is not enough. No redirect either way.
    /// </summary>
    [Fact]
    public void AC54_the_page_action_allows_the_page_only_for_the_kpi_reader_and_never_redirects()
    {
        var reader = Assert.IsType<ViewResult>(KpisOf(new FakeGateway(), [WavePermissionKeys.KpisRead], null).Index());
        var stranger = Assert.IsType<ViewResult>(KpisOf(new FakeGateway(), [.. AllWaveKeys, WavePermissionKeys.SettingsConfigure, WavePermissionKeys.KpisExport], null).Index());

        Assert.True(reader.ViewData[WaveKpisIndex.AllowedKey] is true);
        Assert.True(stranger.ViewData[WaveKpisIndex.AllowedKey] is false);
        Assert.Equal("~/Views/Warehouse/WaveKpis/Index.cshtml", reader.ViewName);
        Assert.Equal(reader.ViewName, stranger.ViewName);                       // the same address answers: the view draws the access explanation, nobody is sent away
    }

    /// <summary>AC-53 (Web half): the series needs kpis.read, the file needs kpis.export — each ITS OWN key; a refused read never reaches the Gateway.</summary>
    [Fact]
    public async Task AC53_the_series_and_the_csv_each_need_their_own_key_and_a_refusal_never_reaches_the_gateway()
    {
        var gateway = new FakeGateway();
        string[] everythingElse = [.. AllWaveKeys, WavePermissionKeys.SettingsConfigure];
        var results = new[]
        {
            await KpisOf(gateway, everythingElse, null, KpiFilter()).Series(CancellationToken.None),
            await KpisOf(gateway, [.. everythingElse, WavePermissionKeys.KpisExport], null, KpiFilter()).Series(CancellationToken.None),
            await KpisOf(gateway, everythingElse, null, KpiFilter()).Export(CancellationToken.None),
            await KpisOf(gateway, [.. everythingElse, WavePermissionKeys.KpisRead], null, KpiFilter()).Export(CancellationToken.None),   // the page's reader does not get the file
            await KpisOf(gateway, [.. everythingElse, WavePermissionKeys.KpisExport], null).Warehouses(CancellationToken.None)
        };

        Assert.All(results, r => Assert.Equal(403, Assert.IsType<JsonResult>(r).StatusCode));
        Assert.All(results, r => Assert.Equal("Wave.Error.NoPermission", Body(r).GetProperty("error").GetProperty("message").GetString()));
        Assert.Empty(gateway.Requests);
    }

    [Fact]
    public async Task The_series_is_the_services_answer_and_only_the_four_filter_members_and_the_pages_language_travel()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/kpis?", 200, KpiSeries);
        var controller = KpisOf(gateway, [WavePermissionKeys.KpisRead], "tr",
            [.. KpiFilter(type: "Cargo"), ("tenantId", TenantId.ToString()), ("legalEntityId", CompanyId.ToString()), ("page", "2")]);

        var result = Assert.IsType<ContentResult>(await controller.Series(CancellationToken.None));

        Assert.Equal(KpiSeries, result.Content);
        Assert.StartsWith("application/json", result.ContentType, StringComparison.Ordinal);
        var sent = Assert.Single(gateway.Requests);
        Assert.Equal(("GET", $"{Waves}/kpis?{KpiQuery}&waveType=Cargo", TenantId.ToString(), "tr"), (sent.Method, sent.PathAndQuery, sent.Tenant, sent.Language));
    }

    /// <summary>
    /// Pack §11: the CSV is the service's file — passed through byte for byte (BOM included), as a stream, with its media type and its name, and
    /// asked for in the page's language (the service words the header row with it).
    /// </summary>
    [Theory]
    [InlineData("tr")]
    [InlineData("ar")]
    public async Task AC53_the_csv_is_passed_through_unchanged_as_a_stream_and_asked_for_in_the_pages_language(string language)
    {
        var file = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes("التاريخ,Tarih\r\n2026-03-10,2,120,1,3.2\r\n")).ToArray();
        var gateway = new FakeGateway();
        gateway.OnFile($"{Waves}/kpis/export?", file, "text/csv; charset=utf-8", "wave-kpis-2026-03-10-2026-03-12.csv");
        var controller = KpisOf(gateway, [WavePermissionKeys.KpisExport], language, KpiFilter());       // the file's key alone is enough for the file

        Assert.IsType<EmptyResult>(await controller.Export(CancellationToken.None));

        var response = controller.HttpContext.Response;
        Assert.Equal(200, response.StatusCode);
        Assert.Equal("text/csv; charset=utf-8", response.ContentType);
        Assert.Contains("wave-kpis-2026-03-10-2026-03-12.csv", response.Headers.ContentDisposition.ToString(), StringComparison.Ordinal);
        Assert.Equal(file, ((MemoryStream)response.Body).ToArray());
        var sent = Assert.Single(gateway.Requests);
        Assert.Equal(("GET", $"{Waves}/kpis/export?{KpiQuery}", TenantId.ToString(), language), (sent.Method, sent.PathAndQuery, sent.Tenant, sent.Language));

        // "as a stream": the door reads the headers first and copies the body stream to stream — it never holds the file as bytes or text
        var source = File.ReadAllText(Path.Combine(Diten.Web.Tests.Traceability.TraceViewRenderer.WebRoot, "Models", "Warehouse", "WaveProxy.cs"));
        var door = source[source.IndexOf("StreamFileAsync(", StringComparison.Ordinal)..source.IndexOf("PeopleAsync(", StringComparison.Ordinal)];
        Assert.Contains("HttpCompletionOption.ResponseHeadersRead", door, StringComparison.Ordinal);
        Assert.Contains("CopyToAsync(target.Body", door, StringComparison.Ordinal);
        Assert.DoesNotContain("ReadAsByteArrayAsync", door, StringComparison.Ordinal);
    }

    /// <summary>The filter is checked before the Gateway: 92 days pass, 93 are refused with the 92-day sentence; a missing warehouse or day says which.</summary>
    [Fact]
    public async Task AC52_a_filter_outside_the_contract_is_refused_before_the_gateway_with_its_own_sentence()
    {
        var gateway = new FakeGateway();
        gateway.On($"{Waves}/kpis?", 200, KpiSeries);
        string[] keys = [WavePermissionKeys.KpisRead, WavePermissionKeys.KpisExport];

        Assert.IsType<ContentResult>(await KpisOf(gateway, keys, null, KpiFilter("2026-01-01", "2026-04-02")).Series(CancellationToken.None));   // 92 days
        Assert.Single(gateway.Requests);

        async Task RefusedAsync(string code, string message, params (string Key, string Value)[] query)
        {
            foreach (var result in new[] { await KpisOf(gateway, keys, null, query).Series(CancellationToken.None), await KpisOf(gateway, keys, null, query).Export(CancellationToken.None) })
            {
                Assert.Equal(400, Assert.IsType<JsonResult>(result).StatusCode);
                Assert.Equal((code, message), (Body(result).GetProperty("error").GetProperty("code").GetString(), Body(result).GetProperty("error").GetProperty("message").GetString()));
            }
        }

        await RefusedAsync("WAVE_KPI_RANGE_TOO_LARGE", "WaveKpi.Error.RangeTooLarge", KpiFilter("2026-01-01", "2026-04-03"));                      // 93 days
        await RefusedAsync("VALIDATION_ERROR", "WaveKpi.Error.RangeInvalid", KpiFilter("2026-03-12", "2026-03-10"));
        await RefusedAsync("VALIDATION_ERROR", "WaveKpi.Error.RangeInvalid", KpiFilter("10.03.2026"));
        await RefusedAsync("VALIDATION_ERROR", "WaveKpi.Error.RangeInvalid", ("warehouseId", WarehouseId), ("from", "2026-03-10"));
        await RefusedAsync("VALIDATION_ERROR", "WaveKpi.Error.WarehouseRequired", ("from", "2026-03-10"), ("to", "2026-03-12"));
        await RefusedAsync("VALIDATION_ERROR", "WaveKpi.Error.WarehouseRequired", KpiFilter(warehouse: "x"));
        await RefusedAsync("VALIDATION_ERROR", "Wave.Error.Invalid", KpiFilter(type: "Express"));
        Assert.Single(gateway.Requests);                                                                                                          // none of the refused ones travelled
    }

    /// <summary>A service refusal reaches the reader as the resx sentence with its status and code kept — on the series and on the file alike.</summary>
    [Theory]
    [InlineData(400, "WAVE_KPI_RANGE_TOO_LARGE", "WaveKpi.Error.RangeTooLarge")]
    [InlineData(422, "WAVE_SETTINGS_REQUIRED", "Wave.Error.WAVE_SETTINGS_REQUIRED")]
    [InlineData(404, "UNKNOWN_LOCATION", "Wave.Error.UNKNOWN_LOCATION")]
    [InlineData(503, "WAVE_INVENTORY_UNAVAILABLE", "Wave.Error.WAVE_INVENTORY_UNAVAILABLE")]
    [InlineData(403, null, "Wave.Error.NoPermission")]
    public async Task A_service_refusal_of_the_series_or_the_file_is_the_resx_sentence_with_its_status_and_code(int status, string? code, string message)
    {
        var gateway = new FakeGateway();
        var body = code is null ? "{}" : $$"""{"error":{"code":"{{code}}","message":"service words","correlationId":"c0000000-0000-0000-0000-000000000001"},"contractVersion":"v1"}""";
        gateway.On($"{Waves}/kpis", status, body);
        string[] keys = [WavePermissionKeys.KpisRead, WavePermissionKeys.KpisExport];

        var export = KpisOf(gateway, keys, null, KpiFilter());
        foreach (var result in new[] { await KpisOf(gateway, keys, null, KpiFilter()).Series(CancellationToken.None), await export.Export(CancellationToken.None) })
        {
            Assert.Equal(status, Assert.IsType<JsonResult>(result).StatusCode);
            Assert.Equal(message, Body(result).GetProperty("error").GetProperty("message").GetString());
            if (code is not null) Assert.Equal(code, Body(result).GetProperty("error").GetProperty("code").GetString());
        }

        Assert.Equal(0, export.HttpContext.Response.Body.Length);                                       // a refused file writes nothing to the response
    }

    [Fact]
    public async Task An_unreachable_gateway_is_the_unreachable_sentence_for_the_series_and_the_file()
    {
        var gateway = new FakeGateway { Throw = true };
        string[] keys = [WavePermissionKeys.KpisRead, WavePermissionKeys.KpisExport];
        foreach (var result in new[] { await KpisOf(gateway, keys, null, KpiFilter()).Series(CancellationToken.None), await KpisOf(gateway, keys, null, KpiFilter()).Export(CancellationToken.None) })
        {
            Assert.Equal(503, Assert.IsType<JsonResult>(result).StatusCode);
            Assert.Equal("Wave.Error.ServiceUnavailable", Body(result).GetProperty("error").GetProperty("message").GetString());
        }
    }

    private static JsonElement Body(IActionResult result) =>
        JsonDocument.Parse(JsonSerializer.Serialize(Assert.IsType<JsonResult>(result).Value, new JsonSerializerOptions(JsonSerializerDefaults.Web))).RootElement;

    private static WavesController WavesOf(FakeGateway gateway, string[] permissions, params (string Key, string Value)[] query) => WavesOf(gateway, permissions, null, query);

    private static WavesController WavesOf(FakeGateway gateway, string[] permissions, string? language, params (string Key, string Value)[] query)
        => new(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<WavesIndex>(), NullLogger<WavesController>.Instance)
        {
            ControllerContext = Context(query, language)
        };

    private static WavePlannerController PlannerOf(FakeGateway gateway, string[] permissions, string? language = null)
        => new(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<WavePlannerIndex>(), NullLogger<WavePlannerController>.Instance)
        {
            ControllerContext = Context([], language)
        };

    private static WaveExceptionsController ExceptionsOf(FakeGateway gateway, string[] permissions, params (string Key, string Value)[] query) => ExceptionsOf(gateway, permissions, null, query);

    private static WaveExceptionsController ExceptionsOf(FakeGateway gateway, string[] permissions, string? language, params (string Key, string Value)[] query)
        => new(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<WaveExceptionsIndex>(), NullLogger<WaveExceptionsController>.Instance)
        {
            ControllerContext = Context(query, language)
        };

    private static IConfiguration Configuration() =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = Gateway }).Build();

    private static QueryCollection Query(params (string Key, string Value)[] query)
        => new(query.GroupBy(p => p.Key).ToDictionary(g => g.Key, g => new StringValues(g.Select(p => p.Value).ToArray())));

    private static ControllerContext Context((string Key, string Value)[] query, string? language)
    {
        var claims = new List<Claim> { new("tenantId", TenantId.ToString()), new("sub", Me), new("legal_entity_id", CompanyId.ToString()) };
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        if (language is not null) http.Request.Headers.AcceptLanguage = language;
        http.Request.Query = Query(query);
        return new ControllerContext { HttpContext = http };
    }

    private sealed class Permissions(string[] keys) : IPermissionSnapshot
    {
        public bool Has(string permissionKey) => keys.Contains(permissionKey, StringComparer.OrdinalIgnoreCase);
        public IReadOnlyCollection<string> Keys => keys;
    }

    /// <summary>Answers with the KEY, so a test can assert which resx sentence was chosen.</summary>
    private sealed class KeyLocalizer<T> : IStringLocalizer<T>
    {
        public LocalizedString this[string name] => new(name, name);
        public LocalizedString this[string name, params object[] arguments] => new(name, name);
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }

    private sealed class FakeGateway : HttpMessageHandler
    {
        private List<(string Prefix, int Status, string Body, string? ETag)> Routes { get; } = [];

        public List<(string Method, string PathAndQuery, string? Tenant, string? IdempotencyKey, string? IfMatch, string Body, string? Language)> Requests { get; } = [];

        /// <summary>The Gateway cannot be reached at all (connection refused).</summary>
        public bool Throw { get; init; }

        public void On(string prefix, int status, string body, string? etag = null) => Routes.Add((prefix, status, body, etag));

        private List<(string Prefix, byte[] Content, string MediaType, string FileName)> Files { get; } = [];

        /// <summary>DL-5: a file answer (the KPI CSV) — its bytes as they are, its media type and its download name.</summary>
        public void OnFile(string prefix, byte[] content, string mediaType, string fileName) => Files.Add((prefix, content, mediaType, fileName));

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (Throw) throw new HttpRequestException("connection refused");
            var pathAndQuery = request.RequestUri!.PathAndQuery;
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            // the user-directory reads are not the subject here: no route = 404, a name is then simply absent
            if (pathAndQuery.StartsWith("/api/warehouse", StringComparison.Ordinal))
            {
                lock (Requests)
                {
                    Requests.Add((request.Method.Method, pathAndQuery,
                        request.Headers.TryGetValues("X-Tenant-Id", out var tenant) ? tenant.Single() : null,
                        request.Headers.TryGetValues("Idempotency-Key", out var key) ? key.Single() : null,
                        request.Headers.TryGetValues("If-Match", out var ifMatch) ? ifMatch.Single() : null,
                        body,
                        request.Headers.TryGetValues("Accept-Language", out var lang) ? string.Join(",", lang) : null));
                }
            }

            var file = Files.FirstOrDefault(f => pathAndQuery.StartsWith(f.Prefix, StringComparison.Ordinal));
            if (file.Prefix is not null)
            {
                var content = new ByteArrayContent(file.Content);
                content.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse(file.MediaType);
                content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment") { FileName = file.FileName };
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
            }

            var route = Routes.Where(r => pathAndQuery.StartsWith(r.Prefix, StringComparison.Ordinal)).OrderByDescending(r => r.Prefix.Length).FirstOrDefault();
            if (route.Prefix is null) return new HttpResponseMessage(HttpStatusCode.NotFound);
            var response = new HttpResponseMessage((HttpStatusCode)route.Status) { Content = new StringContent(route.Body, Encoding.UTF8, "application/json") };
            if (route.ETag is not null) response.Headers.ETag = new System.Net.Http.Headers.EntityTagHeaderValue(route.ETag[2..], isWeak: true);
            return response;
        }
    }
}
