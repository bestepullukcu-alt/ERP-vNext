using System.Text.Json;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Persistence.Barcode;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.Barcode.BarcodeScanFixtures;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-1 — the draft's shape for every operation (AC-1), permissions at run time (AC-6), tenant / company isolation (AC-4), the
/// company setting (AC-22) and the central audit counts (AC-23), through the REAL host.
/// </summary>
public sealed class BarcodeAccessTests : IClassFixture<BarcodeApiFactory>
{
    private const string Base = "/api/warehouse/barcode";
    private readonly BarcodeApiFactory _factory;

    public BarcodeAccessTests(BarcodeApiFactory factory) => _factory = factory;

    private static DateTimeOffset InDays(int days) => new(DateTime.UtcNow.Date.AddDays(days), TimeSpan.Zero);

    // ── AC-1 ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>Every binding operation answers in the draft's shape — one walk through all 28 (DL-1's 16 + DL-2's PIN status + DL-4's 11), each validated by the contract handler.</summary>
    [Fact]
    public async Task AC1_every_binding_operation_answers_in_the_draft_shape()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync(s.Warehouse);                                                     // registerScanDevice, activateScanDevice
        var web = await BarcodeScenario.Expect(s.Post($"{Base}/devices", s.DeviceBody(keyDelivery: "Pairing")), 201);
        await BarcodeScenario.Expect(s.Post($"{Base}/devices/pair", new()
        {
            ["pairingCode"] = web.GetProperty("pairing").GetProperty("code").GetString(),
            ["installationId"] = web.GetProperty("device").GetProperty("installationId").GetString()
        }, token: s.Worker), 200);                                                                              // pairScanDevice
        await BarcodeScenario.Expect(s.Send(HttpMethod.Post, $"{Base}/devices/{device.Id}/heartbeat", new { appVersion = "2.0.0", batteryPercent = 80 },
            null, null, s.Worker, device), 200);                                                                // recordDeviceHeartbeat
        var current = await s.DeviceAsync(device.Id);                                                           // getScanDevice
        var edited = await BarcodeScenario.Expect(s.Post($"{Base}/devices/{device.Id}/update", new() { ["name"] = "Sozlesme Telefonu", ["note"] = "not" },
            ifMatch: BarcodeScenario.ETag(current)), 200);                                                      // updateScanDevice
        await BarcodeScenario.Expect(s.GetAsync($"{Base}/devices?status=Active&deviceType=PhoneCamera&q=Sozlesme"), 200); // listScanDevices

        await s.PinSetAsync();                                                                                  // setSupervisorPin
        await BarcodeScenario.Expect(s.GetAsync($"{Base}/supervisor-pin", s.Supervisor), 200);                  // getSupervisorPinStatus (DL-2)
        var (scan, _) = await s.OverridableScanAsync(device);                                                   // recordScan
        await BarcodeScenario.Expect(s.OverrideRaw(device, ScanId(scan), pin: "9053"), 422);
        await BarcodeScenario.Expect(s.OverrideRaw(device, ScanId(scan), note: "sozlesme"), 201);               // overrideScan
        await s.ReceiveAsync(2m, s.RegisterLot("LOT-AC1", InDays(300)), s.P.B01);
        await s.ScanAsync(device, s.ScanBody("Query", "Lot", "LOT-AC1"));
        await s.ScanAsync(device, s.ScanBody("Query", "Location", s.BinCode(s.P.B01)));
        await BarcodeScenario.Expect(s.GetAsync($"{Base}/scan-events?warehouseId={s.Warehouse:D}&outcome=Warning&contextKind=Putaway"), 200); // listScanEvents
        await BarcodeScenario.Expect(s.GetAsync($"{Base}/scan-events/{ScanId(scan)}"), 200);                    // getScanEvent
        await BarcodeScenario.Expect(s.GetAsync($"{Base}/scan-events/dashboard?warehouseId={s.Warehouse:D}"), 200); // getScanEventDashboard
        var settings = await BarcodeScenario.Expect(s.GetAsync($"{Base}/settings"), 200);                       // getBarcodeSettings
        await BarcodeScenario.Expect(s.Post($"{Base}/settings/update", BarcodeDeviceTests.BarcodeSettingsBody(silentDeviceHours: 12),
            ifMatch: BarcodeScenario.ETag(settings)), 200);                                                     // updateBarcodeSettings
        await s.BlockAsync(device with { Json = edited.GetProperty("device") });                                // deactivateScanDevice
        await BarcodeLabelTests.WalkLabelOperationsAsync(s);                                                    // the 11 of DL-4 (§4.4)

        // the handler validated a SUCCESS answer of each of the 28 operations (and the error envelope where one was asked for)
        foreach (var operation in BarcodeDraftContract.Operations)
        {
            Assert.Contains(BarcodeDraftContract.Validated.Keys, k => k.StartsWith(operation.OperationId + " 20", StringComparison.Ordinal));
        }

        Assert.Contains("overrideScan 422", BarcodeDraftContract.Validated.Keys);
    }

    // ── AC-6 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC6_each_operation_is_closed_to_a_caller_who_holds_every_barcode_key_but_its_own()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var id = device.Id;
        var scan = Guid.NewGuid();
        (string Method, string Path, string Key)[] operations =
        [
            ("POST", "/scans", BarcodeScenario.ScansCreate), ("POST", $"/scans/{scan:D}/override", BarcodeScenario.ScansCreate),
            ("GET", $"/scan-events?warehouseId={s.Warehouse:D}", BarcodeScenario.ScanEventsRead), ("GET", $"/scan-events/dashboard?warehouseId={s.Warehouse:D}", BarcodeScenario.ScanEventsRead),
            ("GET", $"/scan-events/{scan:D}", BarcodeScenario.ScanEventsRead), ("GET", "/devices", BarcodeScenario.DevicesRead),
            ("POST", "/devices", BarcodeScenario.DevicesCreate), ("POST", "/devices/pair", BarcodeScenario.DevicesCreate),
            ("GET", $"/devices/{id}", BarcodeScenario.DevicesRead), ("POST", $"/devices/{id}/update", BarcodeScenario.DevicesUpdate),
            ("POST", $"/devices/{id}/activate", BarcodeScenario.DevicesActivate), ("POST", $"/devices/{id}/deactivate", BarcodeScenario.DevicesDeactivate),
            ("POST", $"/devices/{id}/heartbeat", BarcodeScenario.ScansCreate), ("GET", "/settings", BarcodeScenario.SettingsRead),
            ("POST", "/settings/update", BarcodeScenario.SettingsConfigure), ("POST", "/supervisor-pin", BarcodeScenario.Approve),
            ("GET", "/supervisor-pin", BarcodeScenario.Approve)
        ];
        Assert.Equal(17, operations.Length);

        foreach (var (method, path, key) in operations)
        {
            var others = s.TokenFor(Guid.NewGuid(), BarcodeScenario.AllKeys.Where(k => k != key).ToArray());
            using var denied = await s.Send(new HttpMethod(method), Base + path, method == "POST" ? new { } : null, "k-12345678", "W/\"1\"", others, device);
            Assert.True(403 == (int)denied.StatusCode, $"{method} {path} without {key}: {(int)denied.StatusCode}");
            using var anonymous = await s.Send(new HttpMethod(method), Base + path, method == "POST" ? new { } : null, "k-12345678", "W/\"1\"", string.Empty, device);
            Assert.Equal(401, (int)anonymous.StatusCode);
        }

        // AC-22: reading the setting plus every devices.* key does not open the setting's write
        var almost = s.TokenFor(Guid.NewGuid(), BarcodeScenario.AllKeys.Where(k => k != BarcodeScenario.SettingsConfigure).ToArray());
        using var write = await s.Post($"{Base}/settings/update", BarcodeDeviceTests.BarcodeSettingsBody(), ifMatch: "W/\"0\"", token: almost);
        Assert.Equal(403, (int)write.StatusCode);
        Assert.Empty(s.Stored(BarcodeCollections.Settings));
    }

    // ── AC-22, AC-27 ─────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC22_the_company_setting_is_written_whole_with_if_match_inside_its_ranges()
    {
        var s = new BarcodeScenario(_factory);
        var path = $"{Base}/settings/update";

        // no record yet: the defaults, version 0
        var defaults = await BarcodeScenario.Expect(s.GetAsync($"{Base}/settings"), 200);
        Assert.Equal((24, 20, 3, 5, 90, 30, 0), (defaults.GetProperty("silentDeviceHours").GetInt32(), defaults.GetProperty("lowBatteryPercent").GetInt32(),
            defaults.GetProperty("pinMaxAttempts").GetInt32(), defaults.GetProperty("pinLockMinutes").GetInt32(), defaults.GetProperty("pinValidityDays").GetInt32(),
            defaults.GetProperty("scanSessionMaxMinutes").GetInt32(), defaults.GetProperty("version").GetInt32()));

        // every member out of its range is refused, nothing written
        foreach (var body in new[]
                 {
                     BarcodeDeviceTests.BarcodeSettingsBody(silentDeviceHours: 0), BarcodeDeviceTests.BarcodeSettingsBody(silentDeviceHours: 721),
                     BarcodeDeviceTests.BarcodeSettingsBody(lowBatteryPercent: 91), BarcodeDeviceTests.BarcodeSettingsBody(pinMaxAttempts: 11),
                     BarcodeDeviceTests.BarcodeSettingsBody(pinLockMinutes: 1441), BarcodeDeviceTests.BarcodeSettingsBody(pinValidityDays: 366),
                     BarcodeDeviceTests.BarcodeSettingsBody(scanSessionMaxMinutes: 481)
                 })
        {
            Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(path, body, ifMatch: "W/\"0\""), 400));
        }

        // a member of a later slice is not a member yet; a missing member is a shape error; a missing If-Match is 400
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(path, new(BarcodeDeviceTests.BarcodeSettingsBody()) { ["ssccCompanyPrefix"] = "8699512" }, ifMatch: "W/\"0\""), 400));
        var partial = BarcodeDeviceTests.BarcodeSettingsBody();
        partial.Remove("pinLockMinutes");
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(path, partial, ifMatch: "W/\"0\""), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(path, BarcodeDeviceTests.BarcodeSettingsBody()), 400));
        Assert.Empty(s.Stored(BarcodeCollections.Settings));

        // the first write creates the record from version 0; the next needs the new version
        var key = BarcodeScenario.NewKey();
        var first = await BarcodeScenario.Expect(s.Post(path, BarcodeDeviceTests.BarcodeSettingsBody(silentDeviceHours: 48, pinMaxAttempts: 5), key, "W/\"0\""), 200);
        Assert.Equal((48, 5, 1), (first.GetProperty("silentDeviceHours").GetInt32(), first.GetProperty("pinMaxAttempts").GetInt32(), first.GetProperty("version").GetInt32()));
        Assert.Equal("BARCODE_CONFLICT", await BarcodeScenario.ErrorCode(s.Post(path, BarcodeDeviceTests.BarcodeSettingsBody(), ifMatch: "W/\"0\""), 409));
        // the replay of the first write (its If-Match is stale by now) is the first answer
        var replay = await BarcodeScenario.Expect(s.Post(path, BarcodeDeviceTests.BarcodeSettingsBody(silentDeviceHours: 48, pinMaxAttempts: 5), key, "W/\"0\""), 200);
        Assert.Equal(first.GetRawText(), replay.GetRawText());
        var second = await BarcodeScenario.Expect(s.Post(path, BarcodeDeviceTests.BarcodeSettingsBody(lowBatteryPercent: 35), ifMatch: BarcodeScenario.ETag(first)), 200);
        Assert.Equal((24, 35, 2), (second.GetProperty("silentDeviceHours").GetInt32(), second.GetProperty("lowBatteryPercent").GetInt32(), second.GetProperty("version").GetInt32()));

        Assert.Single(s.Stored(BarcodeCollections.Settings));
        Assert.Equal(2, s.CentralRows("UpdateBarcodeSettingsCommand").Count);
    }

    // ── AC-4 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC4_another_tenant_sees_nothing_and_a_device_of_one_company_is_no_device_in_another()
    {
        var a = new BarcodeScenario(_factory);
        var b = new BarcodeScenario(_factory);
        var device = await a.ActiveDeviceAsync();
        await a.PinSetAsync();
        var (scan, _) = await a.OverridableScanAsync(device);
        var settings = await BarcodeScenario.Expect(a.Post($"{Base}/settings/update", BarcodeDeviceTests.BarcodeSettingsBody(silentDeviceHours: 99), ifMatch: "W/\"0\""), 200);

        // ANOTHER TENANT: every record of A does not exist — 404, never 403; its lists and its setting are its own
        var path = $"{Base}/devices/{device.Id}";
        Assert.Equal("BARCODE_DEVICE_NOT_FOUND", await BarcodeScenario.ErrorCode(b.GetAsync(path), 404));
        Assert.Equal("BARCODE_DEVICE_NOT_FOUND", await BarcodeScenario.ErrorCode(b.Post($"{path}/update", new() { ["name"] = "Ele Gecirildi" }, ifMatch: device.ETag), 404));
        Assert.Equal("BARCODE_DEVICE_NOT_FOUND", await BarcodeScenario.ErrorCode(b.Post($"{path}/activate", [], ifMatch: device.ETag), 404));
        Assert.Equal("BARCODE_DEVICE_NOT_FOUND", await BarcodeScenario.ErrorCode(b.Post($"{path}/deactivate", new() { ["reason"] = BarcodeScenario.Reason }, ifMatch: device.ETag), 404));
        Assert.Equal("BARCODE_SCAN_NOT_FOUND", await BarcodeScenario.ErrorCode(b.GetAsync($"{Base}/scan-events/{ScanId(scan)}"), 404));
        Assert.Equal(0, (await BarcodeScenario.Expect(b.GetAsync($"{Base}/devices"), 200)).GetProperty("total").GetInt64());
        Assert.Equal(0, (await BarcodeScenario.Expect(b.GetAsync($"{Base}/scan-events?warehouseId={a.Warehouse:D}"), 200)).GetProperty("total").GetInt64());
        Assert.Equal(24, (await BarcodeScenario.Expect(b.GetAsync($"{Base}/settings"), 200)).GetProperty("silentDeviceHours").GetInt32());
        // A's device id + key in B's tenant: no such device there
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(b.ScanRaw(device, b.ScanBody("Query", "Location", "X")), 403));
        var bDevice = await b.ActiveDeviceAsync();
        Assert.Equal("BARCODE_SCAN_NOT_FOUND", await BarcodeScenario.ErrorCode(b.OverrideRaw(bDevice, ScanId(scan), supervisor: a.SupervisorId), 404));
        // A's supervisor PIN is not a PIN in B
        await b.PinSetAsync();
        Assert.Equal(2, _factory.Collection(BarcodeCollections.SupervisorPins).CountDocuments(new BsonDocument("UserId", new BsonDocument("$in",
            new BsonArray { a.SupervisorId.ToString("D"), b.SupervisorId.ToString("D") }))));

        // ANOTHER COMPANY of the same tenant (r4 F-8): the same phone is a separate registration with its own number, key and approval
        var company2 = Guid.NewGuid();
        _factory.LegalEntities.RegisterName(company2, "GMB", "Grand Medical B");
        var admin2 = a.TokenFor(a.User, BarcodeScenario.AllKeys, legalEntity: company2);
        var worker2 = a.TokenFor(a.WorkerId, [BarcodeScenario.ScansCreate, BarcodeScenario.DevicesCreate], "Ayse Calisan", legalEntity: company2);
        var installation = device.Json.GetProperty("installationId").GetString()!;
        var registered2 = await BarcodeScenario.Expect(a.Post($"{Base}/devices", a.DeviceBody(installationId: installation), token: worker2), 201);
        var device2 = registered2.GetProperty("device");
        Assert.Equal("Pending", device2.GetProperty("status").GetString());
        Assert.StartsWith("GMB-DVC-", device2.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.NotEqual(device.Id, device2.GetProperty("deviceId").GetString());
        Assert.NotEqual(device.Key, registered2.GetProperty("deviceKey").GetString());
        // company 2 sees only its own device; company 1's device and setting do not exist for it
        Assert.Equal(1, (await BarcodeScenario.Expect(a.GetAsync($"{Base}/devices", admin2), 200)).GetProperty("total").GetInt64());
        Assert.Equal("BARCODE_DEVICE_NOT_FOUND", await BarcodeScenario.ErrorCode(a.GetAsync(path, admin2), 404));
        Assert.Equal(0, (await BarcodeScenario.Expect(a.GetAsync($"{Base}/settings", admin2), 200)).GetProperty("version").GetInt32());
        Assert.Equal(99, settings.GetProperty("silentDeviceHours").GetInt32());
        // company 1's device id + key under company 2's selection: 403, no event
        var before = a.Scans().Count;
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(a.ScanRaw(device, a.ScanBody("Query", "Location", "X"), token: worker2), 403));
        Assert.Equal(before, a.Scans().Count);
        // company 1 still sees exactly its own device
        Assert.Equal(1, (await BarcodeScenario.Expect(a.GetAsync($"{Base}/devices"), 200)).GetProperty("total").GetInt64());
    }

    /// <summary>
    /// The store itself (AC-4, S-4a / S-4b): the SAME ids read through the production repository and reader under another tenant with the
    /// same company id, and under another company of the same tenant, find nothing — each predicate is load-bearing on its own.
    /// </summary>
    [Fact]
    public async Task AC4_the_store_binds_every_read_to_the_tenant_and_to_the_company()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();
        var (scan, task) = await s.OverridableScanAsync(device);
        await BarcodeScenario.Expect(s.Post($"{Base}/settings/update", BarcodeDeviceTests.BarcodeSettingsBody(), ifMatch: "W/\"0\""), 200);
        var deviceId = Guid.Parse(device.Id);
        var scanId = Guid.Parse(ScanId(scan));
        var installation = device.Json.GetProperty("installationId").GetString()!;

        async Task<int> Visible(Guid tenant, Guid legalEntity)
        {
            using var scope = _factory.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<ITenantContext>().SetScope(tenant, legalEntity, s.User);
            var repository = scope.ServiceProvider.GetRequiredService<BarcodeRepository>();
            var reader = scope.ServiceProvider.GetRequiredService<ScanContextReader>();
            var found = 0;
            if (await repository.FindDeviceAsync(deviceId) is not null) found++;
            if (await repository.FindDeviceByInstallationAsync(installation) is not null) found++;
            if ((await repository.ListDevicesAsync(new ScanDeviceQuery([], [], null, null, 1, 50))).Total > 0) found++;
            if (await repository.FindScanAsync(scanId) is not null) found++;
            if ((await repository.ListScansAsync(new ScanEventQuery(s.Warehouse, DateTimeOffset.UtcNow.AddDays(-2), DateTimeOffset.UtcNow.AddDays(400), null, null, [], [], null,
                    null, 1, 50))).Total > 0) found++;
            if (await repository.FindPinAsync(s.SupervisorId) is not null) found++;
            if (await repository.FindSettingsAsync() is not null) found++;
            if (await reader.WorkAsync(ScanContextKind.Putaway, TaskId(task)) is not null) found++;
            if (await reader.BinByCodeAsync(s.Warehouse, s.BinCode(s.P.A01)) is not null) found++;
            return found;
        }

        Assert.Equal(9, await Visible(s.Tenant, s.LegalEntity));      // the owner sees all nine
        Assert.Equal(0, await Visible(Guid.NewGuid(), s.LegalEntity)); // another tenant, the same company id
        Assert.Equal(0, await Visible(s.Tenant, Guid.NewGuid()));      // the same tenant, another company
    }

    // ── AC-23 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC23_each_successful_write_files_exactly_one_central_record_of_BARCODE_RFID_and_a_replay_a_failure_or_a_heartbeat_none()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();                       // Register 1, Activate 1
        await s.PinSetAsync();                                          // SetSupervisorPin 1
        var (scan, _) = await s.OverridableScanAsync(device);           // RecordScan 1
        var key = BarcodeScenario.NewKey();
        await BarcodeScenario.Expect(s.OverrideRaw(device, ScanId(scan), key: key), 201);   // Override 1
        await BarcodeScenario.Expect(s.OverrideRaw(device, ScanId(scan), key: key), 201);   // replay 0
        await BarcodeScenario.Expect(s.OverrideRaw(device, ScanId(scan)), 409);             // failure 0
        await BarcodeScenario.Expect(s.Send(HttpMethod.Post, $"{Base}/devices/{device.Id}/heartbeat", new { appVersion = "1.0" }, null, null, s.Worker, device), 200);
        await BarcodeScenario.Expect(s.Post($"{Base}/devices/{device.Id}/update", new() { ["name"] = "x" }, ifMatch: BarcodeScenario.ETag(device.Json)), 400); // a shape failure: 0
        await BarcodeScenario.Expect(s.ScanRaw(device, s.ScanBody("Putaway", "Location", "X", Guid.NewGuid())), 404); // failure 0

        (string Command, int Expected)[] expected =
        [
            ("RegisterScanDeviceCommand", 1), ("ActivateScanDeviceCommand", 1), ("SetSupervisorPinCommand", 1), ("RecordScanCommand", 1), ("OverrideScanCommand", 1),
            ("RecordDeviceHeartbeatCommand", 0), ("UpdateScanDeviceCommand", 0), ("DeactivateScanDeviceCommand", 0), ("PairScanDeviceCommand", 0),
            ("UpdateBarcodeSettingsCommand", 0)
        ];
        foreach (var (command, count) in expected)
        {
            var rows = s.CentralRows(command);
            Assert.True(rows.Count == count, $"{command}: {rows.Count} central record(s), expected {count}");
            Assert.All(rows, row => Assert.Contains("BARCODE-RFID", row.ToJson(), StringComparison.Ordinal));
        }
    }
}
