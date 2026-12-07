using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.Web.Controllers;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.BarcodeSettings;
using Diten.Web.Views.Warehouse.ScanDevices;
using Diten.Web.Views.Warehouse.ScanEvents;
using Diten.Web.Views.Warehouse.SupervisorPin;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0182 DL-2 — the four same-origin barcode proxies driven on the REAL controllers with a Gateway handler (pack §11; AC-34 … AC-37):
/// every write carries [ValidateAntiForgeryToken] and there is no delete; an action without its key is refused 403 and never reaches the
/// Gateway; the page's Accept-Language, the Idempotency-Key and the If-Match travel on; a Web registration ALWAYS asks for
/// <c>keyDelivery = Pairing</c> and the device key never comes back to the browser; the scan list needs a warehouse and at most 31 days; the
/// settings form writes the whole setting with If-Match; the PIN proxy reads only the caller's status, hands on only the four dates — and
/// NEVER logs the PIN.
/// </summary>
public sealed class BarcodeProxyControllerTests
{
    private const string Gateway = "http://gateway.test";
    private static readonly Guid TenantId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    private static readonly Guid CompanyId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    private const string Me = "55555555-0000-0000-0000-000000000001";
    private const string DeviceId = "b1111111-0000-0000-0000-000000000001";
    private const string ScanId = "b2222222-0000-0000-0000-000000000002";
    private const string WarehouseId = "a2222222-0000-0000-0000-000000000002";
    private const string Key = "d5555555-0000-4000-8000-000000000005";
    private const string Pin = "482739";
    private const string Reason = "Cihaz kayip - DEV-2026-182";
    private const string DeviceKey = "KEY0KEY0KEY0KEY0KEY0KEY0KEY0KEY0KEY0KEY0KEY";

    private static string Device(string status = "Active") =>
        $$"""{"deviceId":"{{DeviceId}}","number":"GMG-DVC-000001","name":"Depo Telefonu","deviceType":"PhoneCamera","platform":"Android","installationId":"inst-0001-abcdef","warehouseId":"{{WarehouseId}}","warehouseCode":"ANK","status":"{{status}}","keySet":false,"lastUserId":"{{Me}}","lastUserName":"Ayse Calisan","health":{"silent":false,"lowBattery":false,"pinLock":true},"createdBy":"{{Me}}","createdByName":"Ayse Calisan","createdAt":"2026-11-14T08:00:00.000Z","version":3,"contractVersion":"v1","keyHash":"HASH","deviceKey":"{{DeviceKey}}"}""";

    private static string Scan() =>
        $$"""{"scanId":"{{ScanId}}","sessionId":"{{Key}}","deviceId":"{{DeviceId}}","deviceNumber":"GMG-DVC-000001","deviceName":"Depo Telefonu","warehouseId":"{{WarehouseId}}","userId":"{{Me}}","userName":"Ayse Calisan","source":"Camera","rawValue":"LOT-1","parsed":{"kind":"Plain"},"resolved":{"lotId":"{{Key}}","lotNumber":"LOT-1","skuId":"{{Key}}","skuCode":"SKU-1"},"context":{"kind":"Putaway","refId":"{{Key}}","step":"Lot"},"outcome":"Warning","reasonCode":"WRONG_LOCATION","overridable":true,"receivedAt":"2026-11-14T08:00:00.000Z","override":{"overriddenReasonCode":"WRONG_LOCATION","supervisorUserId":"{{Me}}","supervisorName":"Mehmet Sorumlu","deviceId":"{{DeviceId}}","approvedAt":"2026-11-14T08:01:00.000Z"},"overrideAttempts":[{"scanId":"{{ScanId}}","deviceId":"{{DeviceId}}","deviceNumber":"GMG-DVC-000001","attemptedBy":"{{Me}}","attemptedByName":"Ayse Calisan","supervisorUserId":"{{Me}}","supervisorName":"Mehmet Sorumlu","result":"PinInvalid","at":"2026-11-14T08:00:30.000Z"}]}""";

    // ── antiforgery, verbs, no delete ────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(typeof(ScanEventsController), 0)]
    [InlineData(typeof(ScanDevicesController), 4)]
    [InlineData(typeof(BarcodeSettingsController), 1)]
    [InlineData(typeof(SupervisorPinController), 1)]
    public void Every_write_carries_the_antiforgery_check_and_no_screen_has_a_delete(Type controller, int writes)
    {
        var actions = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any()).ToList();
        var posts = actions.Where(m => m.GetCustomAttribute<HttpPostAttribute>() is not null).ToList();
        Assert.Equal(writes, posts.Count);
        Assert.All(posts, m => Assert.True(m.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>() is not null, $"{controller.Name}.{m.Name} lacks [ValidateAntiForgeryToken]"));
        Assert.All(actions, m => Assert.Single(m.GetCustomAttributes<HttpMethodAttribute>()));
        // G-0182-01: no delete, no bulk — a device is blocked, a scan event is insert-only
        Assert.DoesNotContain(actions, m => m.GetCustomAttribute<HttpDeleteAttribute>() is not null || m.GetCustomAttribute<HttpPutAttribute>() is not null);
        Assert.DoesNotContain(actions, m => m.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase) || m.Name.Contains("Bulk", StringComparison.OrdinalIgnoreCase));
        Assert.NotNull(controller.GetCustomAttribute<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>());
    }

    [Fact]
    public async Task Every_action_without_its_key_is_refused_and_never_reaches_the_gateway()
    {
        var gateway = new FakeGateway();
        var device = new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"", Name = "Depo Telefonu", DeviceType = "PhoneCamera", Platform = "Android", InstallationId = "inst-0001-abcdef", Reason = Reason };
        var edit = new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"", Name = "Depo Telefonu" };
        var settings = new BarcodeSettingsWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"0\"", SilentDeviceHours = 24, LowBatteryPercent = 20, PinMaxAttempts = 3, PinLockMinutes = 5, PinValidityDays = 90, ScanSessionMaxMinutes = 30 };
        string[] devicesRead = [BarcodePermissionKeys.DevicesRead];
        // each caller holds every barcode key EXCEPT the action's own
        string[] Without(string key) => new[]
        {
            BarcodePermissionKeys.ScanEventsRead, BarcodePermissionKeys.ScanOverridesApprove, BarcodePermissionKeys.DevicesRead, BarcodePermissionKeys.DevicesCreate,
            BarcodePermissionKeys.DevicesUpdate, BarcodePermissionKeys.DevicesActivate, BarcodePermissionKeys.DevicesDeactivate, BarcodePermissionKeys.SettingsRead,
            BarcodePermissionKeys.SettingsConfigure
        }.Where(k => k != key).ToArray();

        var results = new[]
        {
            await Events(gateway, Without(BarcodePermissionKeys.ScanEventsRead), ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId)).List(CancellationToken.None),
            await Events(gateway, Without(BarcodePermissionKeys.ScanEventsRead)).Dashboard(WarehouseId, CancellationToken.None),
            await Events(gateway, Without(BarcodePermissionKeys.ScanEventsRead)).Detail(ScanId, CancellationToken.None),
            await Events(gateway, Without(BarcodePermissionKeys.ScanEventsRead), ("warehouseId", WarehouseId)).Export(CancellationToken.None),
            await Events(gateway, Without(BarcodePermissionKeys.ScanEventsRead)).Warehouses(CancellationToken.None),
            await Events(gateway, Without(BarcodePermissionKeys.ScanEventsRead)).Devices(null, CancellationToken.None),
            await Events(gateway, Without(BarcodePermissionKeys.ScanEventsRead)).People(null, CancellationToken.None),
            await Devices(gateway, Without(BarcodePermissionKeys.DevicesRead), ("start", "0"), ("length", "25")).List(CancellationToken.None),
            await Devices(gateway, Without(BarcodePermissionKeys.DevicesRead)).Device(DeviceId, CancellationToken.None),
            await Devices(gateway, Without(BarcodePermissionKeys.DevicesRead)).Export(CancellationToken.None),
            await Devices(gateway, Without(BarcodePermissionKeys.DevicesRead)).Warehouses(CancellationToken.None),
            await Devices(gateway, Without(BarcodePermissionKeys.DevicesCreate)).Create(device, CancellationToken.None),
            await Devices(gateway, Without(BarcodePermissionKeys.DevicesUpdate)).Edit(DeviceId, edit, CancellationToken.None),
            await Devices(gateway, Without(BarcodePermissionKeys.DevicesActivate)).Activate(DeviceId, device, CancellationToken.None),
            await Devices(gateway, Without(BarcodePermissionKeys.DevicesDeactivate)).Deactivate(DeviceId, device, CancellationToken.None),
            await Settings(gateway, Without(BarcodePermissionKeys.SettingsRead)).Data(CancellationToken.None),
            await Settings(gateway, Without(BarcodePermissionKeys.SettingsRead)).Warehouses(CancellationToken.None),
            await Settings(gateway, Without(BarcodePermissionKeys.SettingsConfigure)).Save(settings, CancellationToken.None),
            await PinController(gateway, Without(BarcodePermissionKeys.ScanOverridesApprove), out _).Status(CancellationToken.None),
            await PinController(gateway, Without(BarcodePermissionKeys.ScanOverridesApprove), out _).Set(new SupervisorPinWriteRequest { IdempotencyKey = Key, Pin = Pin }, CancellationToken.None)
        };

        Assert.All(results, r => Assert.Equal(403, Assert.IsType<JsonResult>(r).StatusCode));
        Assert.All(results, r => Assert.Contains("Barcode.Error.NoPermission", JsonSerializer.Serialize(((JsonResult)r).Value), StringComparison.Ordinal));
        Assert.Empty(gateway.Requests);
        _ = devicesRead;
    }

    // ── AC-35: the scan monitor ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC35_the_scan_list_needs_a_warehouse_reads_at_most_31_days_and_hands_names_not_ids()
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/barcode/scan-events", 200, $$"""{"items":[{{Scan()}}],"total":1,"page":1,"pageSize":25,"contractVersion":"v1"}""");
        string[] read = [BarcodePermissionKeys.ScanEventsRead];

        // no warehouse: an empty list that says a warehouse is required — the Gateway is not asked
        var empty = Body(await Events(gateway, read, ("start", "0"), ("length", "25")).List(CancellationToken.None));
        Assert.True(empty.GetProperty("warehouseRequired").GetBoolean());
        Assert.Equal(0, empty.GetProperty("data").GetProperty("items").GetArrayLength());
        Assert.Empty(gateway.Requests);

        // 31 days pass; one more day, a reversed range, a foreign enum and a non-canonical id are refused before the Gateway
        var now = new DateTime(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc);
        static QueryCollection Query(params (string Key, string Value)[] pairs) =>
            new(pairs.GroupBy(p => p.Key).ToDictionary(g => g.Key, g => new StringValues(g.Select(p => p.Value).ToArray())));
        Assert.Equal($"&warehouseId={WarehouseId}", ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId)), now));
        var month = ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId), ("from", "2026-10-01"), ("to", "2026-10-31")), now);
        Assert.Equal($"&warehouseId={WarehouseId}&from=2026-10-01T00%3A00%3A00Z&to=2026-10-31T23%3A59%3A59Z", month);
        Assert.Null(ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId), ("from", "2026-09-30"), ("to", "2026-10-31")), now)); // 32 days
        Assert.Null(ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId), ("from", "2026-01-01"), ("to", "2026-10-31")), now));
        Assert.Null(ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId), ("from", "2026-10-31"), ("to", "2026-10-01")), now));
        Assert.Null(ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId), ("from", "2026-10-01")), now)); // half a range
        Assert.Null(ScanEventsController.ListQuery(Query(("warehouseId", "x")), now));
        Assert.Null(ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId), ("outcome", "Deleted")), now));
        Assert.Null(ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId), ("deviceId", "x")), now));
        Assert.Equal($"&warehouseId={WarehouseId}&deviceId={DeviceId}&outcome=Rejected&outcome=Warning&contextKind=Pick&manual=true",
            ScanEventsController.ListQuery(Query(("warehouseId", WarehouseId), ("deviceId", DeviceId), ("outcome", "Rejected,Warning"), ("contextKind", "Pick"), ("manual", "true")), now));
        var refused = Assert.IsType<JsonResult>(await Events(gateway, read, ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId), ("from", "2026-01-01"), ("to", "2026-10-31"))
            .List(CancellationToken.None));
        Assert.Equal(400, refused.StatusCode);
        Assert.Empty(gateway.Requests);

        // the row: names and codes; the ids the page has no use for are gone, the bound task is a link by its kind
        var page = Body(await Events(gateway, read, ("start", "0"), ("length", "25"), ("warehouseId", WarehouseId)).List(CancellationToken.None));
        var row = page.GetProperty("data").GetProperty("items")[0];
        Assert.Equal(ScanId, row.GetProperty("scanId").GetString());
        Assert.Equal("/Warehouse/PutawayTasks", row.GetProperty("taskUrl").GetString());
        var raw = row.GetRawText();
        foreach (var gone in new[] { "\"sessionId\"", "\"userId\"", "\"deviceId\"", "\"warehouseId\"", "\"refId\"", "\"lotId\"", "\"skuId\"", "\"supervisorUserId\"", "\"attemptedBy\"" })
            Assert.DoesNotContain(gone, raw, StringComparison.Ordinal);
        Assert.Equal(1, System.Text.RegularExpressions.Regex.Matches(raw, "[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}").Count); // the scan's own id only
        foreach (var kept in new[] { "Ayse Calisan", "Depo Telefonu", "GMG-DVC-000001", "Mehmet Sorumlu", "SKU-1", "LOT-1" }) Assert.Contains(kept, raw, StringComparison.Ordinal);
        Assert.Contains(gateway.Requests, r => r.PathAndQuery == $"/api/warehouse/barcode/scan-events?page=1&pageSize=25&warehouseId={WarehouseId}");

        // the cards: the service's window travels on; the warehouse id does not
        gateway.On("/api/warehouse/barcode/scan-events/dashboard", 200,
            $$"""{"warehouseId":"{{WarehouseId}}","from":"2026-11-13T12:00:00.000Z","to":"2026-11-14T12:00:00.000Z","scanCount":4,"rejectedCount":1,"rejectRatePercent":25.0,"topRejectReason":"WRONG_PRODUCT","manualCount":0,"manualRatePercent":0.0,"contractVersion":"v1"}""");
        var cards = Json(await Events(gateway, read).Dashboard(WarehouseId, CancellationToken.None)).GetProperty("dashboard");
        Assert.Equal("2026-11-13T12:00:00.000Z", cards.GetProperty("from").GetString());
        Assert.Equal("2026-11-14T12:00:00.000Z", cards.GetProperty("to").GetString());
        Assert.Equal(4, cards.GetProperty("scanCount").GetInt32());
        Assert.False(cards.TryGetProperty("warehouseId", out _));
    }

    // ── AC-36: the devices ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC36_a_web_registration_always_asks_for_pairing_and_the_device_key_never_reaches_the_browser()
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/barcode/devices", 201,
            $$"""{"device":{{Device("Pending")}},"deviceKey":"{{DeviceKey}}","pairing":{"code":"PAIRPAIRPAIRPAIRPAIRPAIRPAIRPAIRPAIRPAIRPAI","qrPng":"QRPNG","expiresAt":"2026-11-14T08:10:00.000Z"},"contractVersion":"v1"}""", "W/\"1\"");
        var controller = Devices(gateway, [BarcodePermissionKeys.DevicesCreate], language: "tr");
        var result = await controller.Create(new ScanDeviceWriteRequest
        {
            IdempotencyKey = Key, Name = "  Depo Telefonu  ", DeviceType = "PhoneCamera", Platform = "Android", InstallationId = "inst-0001-abcdef", WarehouseId = WarehouseId, Note = " not "
        }, CancellationToken.None);

        // what went to the Gateway: keyDelivery = Pairing — whatever the browser sent, the model has no member for it
        var sent = Assert.Single(gateway.Requests);
        Assert.Equal(("POST", "/api/warehouse/barcode/devices", Key, "tr"), (sent.Method, sent.PathAndQuery, sent.IdempotencyKey, sent.Language));
        using var body = JsonDocument.Parse(sent.Body);
        Assert.Equal("Pairing", body.RootElement.GetProperty("keyDelivery").GetString());
        Assert.Equal("Pairing", ScanDevicesController.KeyDelivery);
        Assert.Equal("Depo Telefonu", body.RootElement.GetProperty("name").GetString());
        Assert.Equal("not", body.RootElement.GetProperty("note").GetString());
        Assert.Null(typeof(ScanDeviceWriteRequest).GetProperty("KeyDelivery"));

        // what came back to the browser: the pairing code + QR, once — and NO key, although the (misbehaving) upstream sent one
        var answer = Json(result);
        Assert.Equal("PAIRPAIRPAIRPAIRPAIRPAIRPAIRPAIRPAIRPAIRPAI", answer.GetProperty("pairing").GetProperty("code").GetString());
        Assert.Equal("QRPNG", answer.GetProperty("pairing").GetProperty("qrPng").GetString());
        Assert.DoesNotContain(DeviceKey, answer.GetRawText(), StringComparison.Ordinal);
        Assert.DoesNotContain("HASH", answer.GetRawText(), StringComparison.Ordinal);
        Assert.False(answer.TryGetProperty("deviceKey", out _));
        Assert.Equal("no-store", controller.Response.Headers.CacheControl.ToString());

        // the row and the detail are a closed set: no key, no key hash, no creator / last-user id
        gateway.On($"/api/warehouse/barcode/devices/{DeviceId}", 200, Device());
        gateway.On("/api/warehouse/barcode/devices?", 200, $$"""{"items":[{{Device()}}],"total":1,"page":1,"pageSize":25,"contractVersion":"v1"}""");
        var detail = Json(await Devices(gateway, [BarcodePermissionKeys.DevicesRead]).Device(DeviceId, CancellationToken.None)).GetProperty("device");
        var list = Body(await Devices(gateway, [BarcodePermissionKeys.DevicesRead], ("start", "0"), ("length", "25"), ("status", "Active,Blocked")).List(CancellationToken.None));
        foreach (var shown in new[] { detail.GetRawText(), list.GetRawText() })
        {
            Assert.DoesNotContain(DeviceKey, shown, StringComparison.Ordinal);
            Assert.DoesNotContain("HASH", shown, StringComparison.Ordinal);
            Assert.DoesNotContain("\"createdBy\"", shown, StringComparison.Ordinal);
            Assert.DoesNotContain("\"lastUserId\"", shown, StringComparison.Ordinal);
        }

        Assert.Equal("W/\"3\"", detail.GetProperty("etag").GetString());
        Assert.True(detail.GetProperty("health").GetProperty("pinLock").GetBoolean());
        Assert.Contains(gateway.Requests, r => r.PathAndQuery == "/api/warehouse/barcode/devices?page=1&pageSize=25&status=Active&status=Blocked");
    }

    [Fact]
    public async Task AC36_block_needs_a_reason_and_every_device_write_carries_its_key_and_if_match()
    {
        var gateway = new FakeGateway();
        gateway.On($"/api/warehouse/barcode/devices/{DeviceId}/", 200, $$"""{"device":{{Device("Blocked")}},"contractVersion":"v1"}""", "W/\"4\"");
        string[] all = [BarcodePermissionKeys.DevicesRead, BarcodePermissionKeys.DevicesUpdate, BarcodePermissionKeys.DevicesActivate, BarcodePermissionKeys.DevicesDeactivate];

        // "Engelle" without a reason, with a short one, without If-Match: refused here, the Gateway is not asked
        foreach (var bad in new[]
                 {
                     new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"" },
                     new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"", Reason = "kayıp" },
                     new ScanDeviceWriteRequest { IdempotencyKey = Key, Reason = Reason },
                     new ScanDeviceWriteRequest { IdempotencyKey = "x", IfMatch = "W/\"3\"", Reason = Reason }
                 })
        {
            Assert.Equal(400, Assert.IsType<JsonResult>(await Devices(gateway, all).Deactivate(DeviceId, bad, CancellationToken.None)).StatusCode);
        }

        var noReason = Assert.IsType<JsonResult>(await Devices(gateway, all).Deactivate(DeviceId, new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"" }, CancellationToken.None));
        Assert.Contains("Barcode.Error.BARCODE_REASON_REQUIRED", JsonSerializer.Serialize(noReason.Value), StringComparison.Ordinal);
        Assert.Empty(gateway.Requests);

        await Devices(gateway, all).Deactivate(DeviceId, new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"", Reason = $"  {Reason}  " }, CancellationToken.None);
        await Devices(gateway, all).Activate(DeviceId, new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"4\"" }, CancellationToken.None);
        await Devices(gateway, all).Edit(DeviceId, new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"5\"", Name = "Yeni Ad" }, CancellationToken.None);
        Assert.Equal(
            [("POST", $"/api/warehouse/barcode/devices/{DeviceId}/deactivate", "W/\"3\""), ("POST", $"/api/warehouse/barcode/devices/{DeviceId}/activate", "W/\"4\""),
             ("POST", $"/api/warehouse/barcode/devices/{DeviceId}/update", "W/\"5\"")],
            gateway.Requests.Select(r => (r.Method, r.PathAndQuery, r.IfMatch!)).ToArray());
        Assert.All(gateway.Requests, r => Assert.Equal(Key, r.IdempotencyKey));
        Assert.Contains($"\"reason\":\"{Reason}\"", gateway.Requests[0].Body, StringComparison.Ordinal);
        Assert.DoesNotContain("reason", gateway.Requests[1].Body, StringComparison.Ordinal); // an approval needs none
        // the edit cannot change what is set once
        Assert.Equal(400, Assert.IsType<JsonResult>(await Devices(gateway, all).Edit(DeviceId,
            new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"5\"", Name = "Yeni Ad", Platform = "iOS" }, CancellationToken.None)).StatusCode);

        // a service refusal comes back as the resx sentence with its status and code kept
        var conflict = new FakeGateway();
        conflict.On("/api/warehouse/barcode/devices/", 409, """{"error":{"code":"BARCODE_CONFLICT","message":"x","correlationId":"c0000000-0000-0000-0000-000000000001"},"contractVersion":"v1"}""");
        var stale = Assert.IsType<JsonResult>(await Devices(conflict, all).Edit(DeviceId, new ScanDeviceWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"1\"", Name = "Yeni Ad" }, CancellationToken.None));
        Assert.Equal(409, stale.StatusCode);
        Assert.Contains("Barcode.Error.BARCODE_CONFLICT", JsonSerializer.Serialize(stale.Value), StringComparison.Ordinal);
    }

    // ── AC-37: settings ──────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37_the_settings_form_writes_the_whole_setting_with_if_match()
    {
        var gateway = new FakeGateway();
        const string settings = """{"silentDeviceHours":24,"lowBatteryPercent":20,"pinMaxAttempts":3,"pinLockMinutes":5,"pinValidityDays":90,"scanSessionMaxMinutes":30,"version":4,"contractVersion":"v1"}""";
        gateway.On("/api/warehouse/barcode/settings", 200, settings, "W/\"4\"");
        string[] both = [BarcodePermissionKeys.SettingsRead, BarcodePermissionKeys.SettingsConfigure];

        var read = Json(await Settings(gateway, both).Data(CancellationToken.None));
        Assert.Equal("W/\"4\"", read.GetProperty("etag").GetString());
        Assert.Equal(24, read.GetProperty("settings").GetProperty("silentDeviceHours").GetInt32());

        BarcodeSettingsWriteRequest Form(string? ifMatch = "W/\"4\"", int? pinMax = 3, int? lock_ = 5) => new()
        {
            IdempotencyKey = Key, IfMatch = ifMatch, SilentDeviceHours = 48, LowBatteryPercent = 20, PinMaxAttempts = pinMax, PinLockMinutes = lock_, PinValidityDays = 90, ScanSessionMaxMinutes = 30
        };

        // without If-Match, with a member missing or out of its range: refused here
        gateway.Requests.Clear();
        foreach (var bad in new[] { Form(ifMatch: null), Form(ifMatch: "4"), Form(pinMax: null), Form(pinMax: 11), Form(pinMax: 0), Form(lock_: 1441) })
            Assert.Equal(400, Assert.IsType<JsonResult>(await Settings(gateway, both).Save(bad, CancellationToken.None)).StatusCode);
        Assert.Empty(gateway.Requests);

        await Settings(gateway, both).Save(Form(), CancellationToken.None);
        var sent = Assert.Single(gateway.Requests);
        Assert.Equal(("POST", "/api/warehouse/barcode/settings/update", Key, "W/\"4\""), (sent.Method, sent.PathAndQuery, sent.IdempotencyKey, sent.IfMatch));
        using var body = JsonDocument.Parse(sent.Body);
        Assert.Equal(new[] { "idempotencyKey", "lowBatteryPercent", "pinLockMinutes", "pinMaxAttempts", "pinValidityDays", "scanSessionMaxMinutes", "silentDeviceHours" },
            body.RootElement.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal(48, body.RootElement.GetProperty("silentDeviceHours").GetInt32());
        Assert.Equal(6, BarcodeSettingsController.Fields.Count);
    }

    /// <summary>
    /// MOD-0182 DL-3 (CCC-37 (a)) — "scan required warehouses": not sent → the member is not forwarded (the stored list stays); sent → the
    /// whole list, canonical and distinct; more than 200 or a value that is not a uuid → refused here, the Gateway is not asked.
    /// </summary>
    [Fact]
    public async Task DL3_the_scan_required_warehouses_travel_whole_and_distinct_and_a_bad_list_is_refused_here()
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/barcode/settings/update", 200, """{"silentDeviceHours":24,"version":5,"contractVersion":"v1"}""", "W/\"5\"");
        string[] both = [BarcodePermissionKeys.SettingsRead, BarcodePermissionKeys.SettingsConfigure];
        BarcodeSettingsWriteRequest Form(List<string?>? ids) => new()
        {
            IdempotencyKey = Key, IfMatch = "W/\"4\"", SilentDeviceHours = 24, LowBatteryPercent = 20, PinMaxAttempts = 3, PinLockMinutes = 5, PinValidityDays = 90,
            ScanSessionMaxMinutes = 30, ScanRequiredWarehouseIds = ids
        };

        foreach (var bad in new List<string?>?[] { Enumerable.Range(0, 201).Select(_ => (string?)Guid.NewGuid().ToString("D")).ToList(), ["WH-01"], [null],
                     [Guid.Empty.ToString("D")], [Guid.NewGuid().ToString("N")] })
            Assert.Equal(400, Assert.IsType<JsonResult>(await Settings(gateway, both).Save(Form(bad), CancellationToken.None)).StatusCode);
        Assert.Empty(gateway.Requests);

        await Settings(gateway, both).Save(Form(null), CancellationToken.None);
        using (var notSent = JsonDocument.Parse(Assert.Single(gateway.Requests).Body))
            Assert.False(notSent.RootElement.TryGetProperty("scanRequiredWarehouseIds", out _));

        gateway.Requests.Clear();
        var other = "a3333333-0000-0000-0000-000000000003";
        await Settings(gateway, both).Save(Form([WarehouseId.ToUpperInvariant(), " " + other + " ", WarehouseId]), CancellationToken.None);
        using var body = JsonDocument.Parse(Assert.Single(gateway.Requests).Body);
        Assert.Equal(new[] { WarehouseId, other }, body.RootElement.GetProperty("scanRequiredWarehouseIds").EnumerateArray().Select(e => e.GetString()).ToArray());

        gateway.Requests.Clear();
        await Settings(gateway, both).Save(Form([]), CancellationToken.None);
        using var cleared = JsonDocument.Parse(Assert.Single(gateway.Requests).Body);
        Assert.Equal(0, cleared.RootElement.GetProperty("scanRequiredWarehouseIds").GetArrayLength());
    }

    // ── AC-37: the supervisor PIN ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37_the_pin_status_is_the_callers_own_and_only_the_four_dates_travel_on()
    {
        var gateway = new FakeGateway();
        // an upstream that (wrongly) sent more than the contract: nothing of it reaches the page
        gateway.On("/api/warehouse/barcode/supervisor-pin", 200,
            """{"setAt":"2026-11-01T08:00:00.000Z","expiresAt":"2027-01-30T08:00:00.000Z","lockedUntil":"2026-11-14T08:05:00.000Z","lastLockedUntil":"2026-11-14T08:05:00.000Z","failedAttempts":2,"pinHash":"HASH","salt":"SALT","iterations":210000,"version":7,"userId":"55555555-0000-0000-0000-000000000001","contractVersion":"v1"}""");
        var controller = PinController(gateway, [BarcodePermissionKeys.ScanOverridesApprove], out _, ("userId", "c4444444-0000-0000-0000-000000000004"));
        var status = Json(await controller.Status(CancellationToken.None)).GetProperty("status");

        Assert.Equal(new[] { "expired", "expiresAt", "lastLockedUntil", "lockedUntil", "setAt" }, status.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal("2027-01-30T08:00:00.000Z", status.GetProperty("expiresAt").GetString());
        Assert.Equal("2026-11-14T08:05:00.000Z", status.GetProperty("lockedUntil").GetString());
        Assert.Equal("2026-11-14T08:05:00.000Z", status.GetProperty("lastLockedUntil").GetString());
        Assert.Equal("no-store", controller.Response.Headers.CacheControl.ToString());
        // the read names no user: the path is the bare endpoint, whatever the page's query says
        var sent = Assert.Single(gateway.Requests);
        Assert.Equal(("GET", "/api/warehouse/barcode/supervisor-pin"), (sent.Method, sent.PathAndQuery));

        // "expired" is computed from expiresAt; no record → no member at all; a lock that ended → no lockedUntil, the last lock stays
        Assert.True(SupervisorPinController.Shape(JsonDocumentNode("""{"setAt":"2026-01-01T08:00:00.000Z","expiresAt":"2026-04-01T08:00:00.000Z"}"""), new DateTimeOffset(2026, 11, 14, 0, 0, 0, TimeSpan.Zero))["expired"]!.GetValue<bool>());
        Assert.False(SupervisorPinController.Shape(JsonDocumentNode("""{"setAt":"2026-11-01T08:00:00.000Z","expiresAt":"2027-01-30T08:00:00.000Z"}"""), new DateTimeOffset(2026, 11, 14, 0, 0, 0, TimeSpan.Zero))["expired"]!.GetValue<bool>());
        Assert.Empty(SupervisorPinController.Shape(JsonDocumentNode("""{"contractVersion":"v1"}"""), DateTimeOffset.UtcNow));
        var ended = SupervisorPinController.Shape(JsonDocumentNode("""{"setAt":"2026-11-01T08:00:00.000Z","expiresAt":"2027-01-30T08:00:00.000Z","lastLockedUntil":"2026-11-10T08:05:00.000Z"}"""), DateTimeOffset.UtcNow);
        Assert.False(ended.ContainsKey("lockedUntil"));
        Assert.Equal("2026-11-10T08:05:00.000Z", ended["lastLockedUntil"]!.GetValue<string>());
    }

    [Fact]
    public async Task AC37_the_pin_proxy_never_logs_the_pin()
    {
        // every path of the set: success, a refused easy PIN (400), a service outage (503), a malformed PIN refused here, an unreachable Gateway
        var answers = new (int Status, string Body)[]
        {
            (200, """{"setAt":"2026-11-14T08:00:00.000Z","expiresAt":"2027-02-12T08:00:00.000Z","contractVersion":"v1"}"""),
            (400, $$"""{"error":{"code":"INVALID_REQUEST","message":"pin {{Pin}} is too easy","correlationId":"c0000000-0000-0000-0000-000000000001"},"contractVersion":"v1"}"""),
            (503, """{"error":{"code":"BARCODE_INVENTORY_UNAVAILABLE","message":"x","correlationId":"c0000000-0000-0000-0000-000000000001"},"contractVersion":"v1"}"""),
            (0, string.Empty)
        };
        foreach (var (status, body) in answers)
        {
            var gateway = new FakeGateway();
            if (status == 0) gateway.Unreachable = true; else gateway.On("/api/warehouse/barcode/supervisor-pin", status, body);
            var controller = PinController(gateway, [BarcodePermissionKeys.ScanOverridesApprove], out var log);
            var model = new SupervisorPinWriteRequest { IdempotencyKey = Key, Pin = Pin };
            var result = await controller.Set(model, CancellationToken.None);

            // the PIN went to the Gateway in the body — and nowhere else: no log line, no model dump, no answer to the browser
            if (status != 0) Assert.Contains($"\"pin\":\"{Pin}\"", Assert.Single(gateway.Requests).Body, StringComparison.Ordinal);
            Assert.All(log.Lines, line => Assert.DoesNotContain(Pin, line, StringComparison.Ordinal));
            Assert.DoesNotContain(Pin, model.ToString(), StringComparison.Ordinal);
            var shown = result is ContentResult content ? content.Content! : JsonSerializer.Serialize(((JsonResult)result).Value);
            Assert.DoesNotContain(Pin, shown, StringComparison.Ordinal);
            if (status == 200) Assert.Empty(log.Lines); // a success logs nothing at all
            else Assert.NotEmpty(log.Lines.Where(l => l.Contains("Supervisor PIN", StringComparison.Ordinal))); // the refusal IS logged — without the body
            if (status == 400) Assert.Contains("Barcode.Pin.Invalid", shown, StringComparison.Ordinal); // "what a PIN must be", not the service's sentence
        }

        // a PIN outside 4–8 digits is refused here, never sent, never logged
        foreach (var bad in new[] { "12", "123456789", "12a4", " 1234", null })
        {
            var gateway = new FakeGateway();
            var controller = PinController(gateway, [BarcodePermissionKeys.ScanOverridesApprove], out var log);
            Assert.Equal(400, Assert.IsType<JsonResult>(await controller.Set(new SupervisorPinWriteRequest { IdempotencyKey = Key, Pin = bad }, CancellationToken.None)).StatusCode);
            Assert.Empty(gateway.Requests);
            Assert.Empty(log.Lines);
        }

        // the proxy's source has no line that could carry a body or a model into a log
        var source = File.ReadAllText(Path.Combine(Diten.Web.Tests.Traceability.TraceViewRenderer.WebRoot, "Controllers", "SupervisorPinController.cs"));
        Assert.DoesNotMatch(@"_logger\.\w+\([^;]*(model|\.Pin|reply\.Body|Request\.Body|body)\b", source);
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────

    private static System.Text.Json.Nodes.JsonObject JsonDocumentNode(string json) => System.Text.Json.Nodes.JsonNode.Parse(json)!.AsObject();

    private static JsonElement Body(IActionResult result) => JsonSerializer.SerializeToElement(Assert.IsType<JsonResult>(result).Value);

    private static JsonElement Json(IActionResult result) => JsonDocument.Parse(Assert.IsType<ContentResult>(result).Content!).RootElement;

    private static ScanEventsController Events(FakeGateway gateway, string[] permissions, params (string Key, string Value)[] query)
    {
        var controller = new ScanEventsController(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<ScanEventsIndex>(), new ListLogger<ScanEventsController>());
        controller.ControllerContext = Context(query, null);
        return controller;
    }

    private static ScanDevicesController Devices(FakeGateway gateway, string[] permissions, params (string Key, string Value)[] query) => Devices(gateway, permissions, null, query);

    private static ScanDevicesController Devices(FakeGateway gateway, string[] permissions, string? language, params (string Key, string Value)[] query)
    {
        var controller = new ScanDevicesController(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<ScanDevicesIndex>(), new ListLogger<ScanDevicesController>());
        controller.ControllerContext = Context(query, language);
        return controller;
    }

    private static BarcodeSettingsController Settings(FakeGateway gateway, string[] permissions)
    {
        var controller = new BarcodeSettingsController(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<BarcodeSettingsIndex>(), new ListLogger<BarcodeSettingsController>());
        controller.ControllerContext = Context([], null);
        return controller;
    }

    private static SupervisorPinController PinController(FakeGateway gateway, string[] permissions, out ListLogger<SupervisorPinController> log, params (string Key, string Value)[] query)
    {
        log = new ListLogger<SupervisorPinController>();
        var controller = new SupervisorPinController(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<SupervisorPinIndex>(), log);
        controller.ControllerContext = Context(query, null);
        return controller;
    }

    private static IConfiguration Configuration() =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = Gateway }).Build();

    private static ControllerContext Context((string Key, string Value)[] query, string? language)
    {
        var claims = new List<Claim> { new("tenantId", TenantId.ToString()), new("sub", Me), new("legal_entity_id", CompanyId.ToString()) };
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        if (language is not null) http.Request.Headers.AcceptLanguage = language;
        http.Request.Query = new QueryCollection(query.GroupBy(p => p.Key).ToDictionary(g => g.Key, g => new StringValues(g.Select(p => p.Value).ToArray())));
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

    /// <summary>Keeps every formatted log line (with its state's values), so a test can assert what a log does NOT carry.</summary>
    private sealed class ListLogger<T> : ILogger<T>
    {
        public List<string> Lines { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var values = state is IEnumerable<KeyValuePair<string, object?>> pairs ? string.Join(" | ", pairs.Select(p => $"{p.Key}={p.Value}")) : string.Empty;
            lock (Lines) Lines.Add($"{logLevel} {formatter(state, exception)} {values} {exception}");
        }
    }

    private sealed class FakeGateway : HttpMessageHandler
    {
        private List<(string Prefix, int Status, string Body, string? ETag)> Routes { get; } = [];

        public List<(string Method, string PathAndQuery, string? IdempotencyKey, string? IfMatch, string Body, string? Language)> Requests { get; } = [];

        public bool Unreachable { get; set; }

        public void On(string prefix, int status, string body, string? etag = null) => Routes.Add((prefix, status, body, etag));

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (Unreachable) throw new HttpRequestException("unreachable");
            var pathAndQuery = request.RequestUri!.PathAndQuery;
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            // the master-name reads (locations, users) are not the subject here: no route = 404, names are simply absent
            if (pathAndQuery.StartsWith("/api/warehouse", StringComparison.Ordinal))
            {
                lock (Requests)
                {
                    Requests.Add((request.Method.Method, pathAndQuery,
                        request.Headers.TryGetValues("Idempotency-Key", out var key) ? key.Single() : null,
                        request.Headers.TryGetValues("If-Match", out var ifMatch) ? ifMatch.Single() : null,
                        body,
                        request.Headers.TryGetValues("Accept-Language", out var lang) ? string.Join(",", lang) : null));
                }
            }

            var route = Routes.Where(r => pathAndQuery.StartsWith(r.Prefix, StringComparison.Ordinal)).OrderByDescending(r => r.Prefix.Length).FirstOrDefault();
            if (route.Prefix is null) return new HttpResponseMessage(HttpStatusCode.NotFound);
            var response = new HttpResponseMessage((HttpStatusCode)route.Status) { Content = new StringContent(route.Body, Encoding.UTF8, "application/json") };
            if (route.ETag is not null) response.Headers.ETag = new System.Net.Http.Headers.EntityTagHeaderValue(route.ETag[2..], isWeak: true);
            return response;
        }
    }
}
