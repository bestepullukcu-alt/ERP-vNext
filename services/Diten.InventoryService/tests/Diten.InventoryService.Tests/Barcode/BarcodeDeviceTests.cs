using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Persistence.Barcode;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-1 — device registration and life cycle through the REAL host (pack §8.2; AC-2, AC-3, AC-9 device replays, AC-20, AC-21,
/// AC-24, AC-27). Every answer is checked against the SCAN-BUNDLE draft; the secrets are looked for in the stored documents themselves.
/// </summary>
public sealed class BarcodeDeviceTests : IClassFixture<BarcodeApiFactory>
{
    private const string Devices = "/api/warehouse/barcode/devices";
    private readonly BarcodeApiFactory _factory;

    public BarcodeDeviceTests(BarcodeApiFactory factory) => _factory = factory;

    private static string Text(BsonDocument document) => document.ToJson();

    /// <summary>Every stored MOD-0182 document and central-audit row of the tenant, as text — what a secret must not be found in.</summary>
    private static string Everything(BarcodeScenario s)
        => string.Join("\n", BarcodeCollections.All.SelectMany(s.Stored).Select(Text)
            .Concat(s.Factory.Collection("central_audit_outbox").Find(new BsonDocument("TenantId", s.Tenant.ToString("D"))).ToList().Select(Text)));

    private static Task<HttpResponseMessage> Heartbeat(BarcodeScenario s, TestDevice device, string? key = null, int? battery = null, string? ifMatch = null,
        string? token = null)
    {
        var body = new Dictionary<string, object?> { ["appVersion"] = "1.4.2" };
        if (battery is { } b) body["batteryPercent"] = b;
        return s.Send(HttpMethod.Post, $"{Devices}/{device.Id}/heartbeat", body, null, ifMatch, token ?? s.Worker, key is null ? device : device with { Key = key });
    }

    // ── AC-2, AC-24 ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_phone_registers_itself_pending_with_a_DVC_number_and_gets_its_key_once()
    {
        var s = new BarcodeScenario(_factory);
        var first = await s.RegisteredAsync();
        var second = await s.RegisteredAsync();

        // Q-8: always Pending; the number is {COMPANY}-DVC-{6 digits} from MOD-0178's counter, one after the other
        Assert.Equal("Pending", first.Json.GetProperty("status").GetString());
        Assert.Matches("^GMG-DVC-[0-9]{6}$", first.Number);
        Assert.Equal(int.Parse(first.Number[^6..]) + 1, int.Parse(second.Number[^6..]));
        Assert.Contains(s.Stored("wms_number_counters"), c => Text(c).Contains("DVC", StringComparison.Ordinal));
        Assert.Equal("Ayse Calisan", first.Json.GetProperty("createdByName").GetString());

        // only the SHA-256 of the key is stored — and the key is in no document, no idempotency record and no central record
        var stored = s.StoredDevice(first.Id);
        Assert.Equal(BarcodeSecrets.Hash(first.Key), stored["KeyHash"].AsString);
        Assert.DoesNotContain(first.Key, Everything(s), StringComparison.Ordinal);

        // no read carries the key or its hash
        var single = await s.DeviceAsync(first.Id);
        var list = await BarcodeScenario.Expect(s.GetAsync($"{Devices}?status=Pending"), 200);
        foreach (var body in new[] { single.GetRawText(), list.GetRawText() })
        {
            Assert.DoesNotContain(first.Key, body, StringComparison.Ordinal);
            Assert.DoesNotContain(stored["KeyHash"].AsString, body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("keyHash", body, StringComparison.OrdinalIgnoreCase);
        }

        Assert.True(single.GetProperty("keySet").GetBoolean());
        Assert.Equal(2, list.GetProperty("total").GetInt64());
        Assert.Equal(2, s.CentralRows("RegisterScanDeviceCommand").Count);
    }

    [Fact]
    public async Task A_registration_replay_returns_the_first_answer_without_the_key_and_makes_no_new_key()
    {
        var s = new BarcodeScenario(_factory);
        var key = BarcodeScenario.NewKey();
        var body = s.DeviceBody();
        var first = await BarcodeScenario.Expect(s.Post(Devices, body, key, token: s.Worker), 201);
        var device = new TestDevice(first.GetProperty("device").GetProperty("deviceId").GetString()!, first.GetProperty("deviceKey").GetString()!, "", first.GetProperty("device"));
        var hashBefore = s.StoredDevice(device.Id)["KeyHash"].AsString;

        var replay = await BarcodeScenario.Expect(s.Post(Devices, body, key, token: s.Worker, language: "tr"), 201);

        Assert.False(replay.TryGetProperty("deviceKey", out _));
        Assert.Equal("BARCODE_DEVICE_KEY_NOT_REPLAYED", replay.GetProperty("deviceKeyNotice").GetString());
        Assert.Contains("yeniden etkinle", replay.GetProperty("noticeMessage").GetString(), StringComparison.Ordinal);
        Assert.Equal(device.Id, replay.GetProperty("device").GetProperty("deviceId").GetString());
        // nothing new: one device, one central record, the same hash — and the FIRST key still identifies the device
        Assert.Single(s.Stored(BarcodeCollections.Devices));
        Assert.Single(s.CentralRows("RegisterScanDeviceCommand"));
        Assert.Equal(hashBefore, s.StoredDevice(device.Id)["KeyHash"].AsString);
        await BarcodeScenario.Expect(Heartbeat(s, device), 200);
        // the idempotency record holds neither the key nor its hash
        var record = Text(Assert.Single(s.Stored(BarcodeCollections.CommandRequests)));
        Assert.DoesNotContain(device.Key, record, StringComparison.Ordinal);
        Assert.DoesNotContain(hashBefore, record, StringComparison.OrdinalIgnoreCase);

        // the same key with another body is refused
        var other = new Dictionary<string, object?>(body) { ["name"] = "Baska Ad" };
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await BarcodeScenario.ErrorCode(s.Post(Devices, other, key, token: s.Worker), 400));
        // the same installation under a new key is already registered
        Assert.Equal("BARCODE_DEVICE_ALREADY_REGISTERED", await BarcodeScenario.ErrorCode(s.Post(Devices, body, token: s.Worker), 409));
    }

    // ── AC-3: QR pairing ──────────────────────────────────────────────────────────────────────────────────

    private static async Task<(TestDevice Device, string Code, JsonElement Answer)> WebRegisteredAsync(BarcodeScenario s, string? installationId = null)
    {
        var answer = await BarcodeScenario.Expect(s.Post(Devices, s.DeviceBody(installationId: installationId, keyDelivery: "Pairing")), 201);
        var device = answer.GetProperty("device");
        return (new TestDevice(device.GetProperty("deviceId").GetString()!, string.Empty, device.GetProperty("number").GetString()!, device),
            answer.GetProperty("pairing").GetProperty("code").GetString()!, answer);
    }

    private static Task<HttpResponseMessage> Pair(BarcodeScenario s, string code, string installationId, string? key = null, string? token = null)
        => s.Post($"{Devices}/pair", new() { ["pairingCode"] = code, ["installationId"] = installationId }, key, token: token ?? s.Worker);

    /// <summary>Reads the QR back out of the PNG the server drew: inflate the image data, hand the grey pixels to the library's reader.</summary>
    private static string DecodeQr(byte[] png)
    {
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, png[..8]);
        var width = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4));
        var height = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4));
        using var data = new MemoryStream();
        for (var offset = 8; offset < png.Length;)
        {
            var length = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(offset, 4));
            if (System.Text.Encoding.ASCII.GetString(png, offset + 4, 4) == "IDAT") data.Write(png, offset + 8, length);
            offset += 12 + length;
        }

        data.Position = 0;
        using var raw = new MemoryStream();
        using (var zlib = new ZLibStream(data, CompressionMode.Decompress)) zlib.CopyTo(raw);
        var rows = raw.ToArray();
        var grey = new byte[width * height];
        for (var y = 0; y < height; y++) Array.Copy(rows, y * (width + 1) + 1, grey, y * width, width);
        var source = new RGBLuminanceSource(grey, width, height, RGBLuminanceSource.BitmapFormat.Gray8);
        var hints = new Dictionary<DecodeHintType, object> { [DecodeHintType.PURE_BARCODE] = true, [DecodeHintType.TRY_HARDER] = true };
        var result = new QRCodeReader().decode(new BinaryBitmap(new GlobalHistogramBinarizer(source)), hints)
                     ?? new QRCodeReader().decode(new BinaryBitmap(new HybridBinarizer(source)));
        Assert.True(result is not null, $"the PNG ({width}x{height}) does not decode as a QR code");
        return result!.Text;
    }

    [Fact]
    public async Task A_web_registration_issues_a_one_time_pairing_code_and_the_phone_gets_its_key_by_pairing()
    {
        var s = new BarcodeScenario(_factory);
        var installation = s.NewInstallationId();
        var (device, code, answer) = await WebRegisteredAsync(s, installation);

        // no key anywhere in the answer; the code, its QR and its ten minutes
        Assert.False(answer.TryGetProperty("deviceKey", out _));
        Assert.False(device.Json.GetProperty("keySet").GetBoolean());
        Assert.Equal("diten-scan-pair:1:" + code, DecodeQr(Convert.FromBase64String(answer.GetProperty("pairing").GetProperty("qrPng").GetString()!)));
        var stored = s.StoredDevice(device.Id);
        Assert.Equal(TimeSpan.FromMinutes(10), stored["PairingExpiresAt"].ToUniversalTime() - stored["CreatedAt"].ToUniversalTime());
        Assert.Equal(answer.GetProperty("pairing").GetProperty("expiresAt").GetString(), device.Json.GetProperty("pairingExpiresAt").GetString());
        // only the hash of the code is stored; the code itself is in no document
        Assert.Equal(BarcodeSecrets.Hash(code), stored["PairingCodeHash"].AsString);
        Assert.True(stored["KeyHash"].IsBsonNull);
        Assert.DoesNotContain(code, Everything(s), StringComparison.Ordinal);

        // the worker (devices.create only) pairs: the key, once; the device stays Pending and its version does not move
        var pairKey = BarcodeScenario.NewKey();
        var paired = await BarcodeScenario.Expect(Pair(s, code, installation, pairKey), 200);
        var deviceKey = paired.GetProperty("deviceKey").GetString()!;
        Assert.True(paired.GetProperty("device").GetProperty("keySet").GetBoolean());
        Assert.Equal("Pending", paired.GetProperty("device").GetProperty("status").GetString());
        Assert.Equal(device.Json.GetProperty("version").GetInt32(), paired.GetProperty("device").GetProperty("version").GetInt32());
        Assert.False(paired.GetProperty("device").TryGetProperty("pairingExpiresAt", out _));
        var hash = s.StoredDevice(device.Id)["KeyHash"].AsString;
        Assert.Equal(BarcodeSecrets.Hash(deviceKey), hash);
        await BarcodeScenario.Expect(Heartbeat(s, device with { Key = deviceKey }), 200);
        Assert.Single(s.CentralRows("PairScanDeviceCommand"));

        // the SAME code a second time: it does not exist any more — no new key
        Assert.Equal("BARCODE_PAIRING_NOT_FOUND", await BarcodeScenario.ErrorCode(Pair(s, code, installation), 404));
        Assert.Equal(hash, s.StoredDevice(device.Id)["KeyHash"].AsString);

        // the pairing's replay: the first answer without the key
        var replay = await BarcodeScenario.Expect(Pair(s, code, installation, pairKey), 200);
        Assert.False(replay.TryGetProperty("deviceKey", out _));
        Assert.Equal("BARCODE_DEVICE_KEY_NOT_REPLAYED", replay.GetProperty("deviceKeyNotice").GetString());
        Assert.Equal(hash, s.StoredDevice(device.Id)["KeyHash"].AsString);
        Assert.Single(s.CentralRows("PairScanDeviceCommand"));

        // neither the key nor the code is stored anywhere
        var everything = Everything(s);
        Assert.DoesNotContain(deviceKey, everything, StringComparison.Ordinal);
        Assert.DoesNotContain(code, everything, StringComparison.Ordinal);

        // the registration's replay: no code again
        var registration = BarcodeScenario.NewKey();
        var body = s.DeviceBody(keyDelivery: "Pairing");
        await BarcodeScenario.Expect(s.Post(Devices, body, registration), 201);
        var again = await BarcodeScenario.Expect(s.Post(Devices, body, registration), 201);
        Assert.False(again.TryGetProperty("pairing", out _));
        Assert.Equal("BARCODE_PAIRING_CODE_NOT_REPLAYED", again.GetProperty("pairingCodeNotice").GetString());
    }

    [Fact]
    public async Task A_pairing_code_is_refused_without_the_permission_for_another_installation_and_for_another_company_or_tenant()
    {
        var s = new BarcodeScenario(_factory);
        var installation = s.NewInstallationId();
        var (device, code, _) = await WebRegisteredAsync(s, installation);

        // devices.create is what the endpoint asks for
        using (var denied = await Pair(s, code, installation, token: s.TokenFor(s.WorkerId, [BarcodeScenario.ScansCreate])))
            Assert.Equal(403, (int)denied.StatusCode);

        // another installation: 422, and the code stays usable
        Assert.Equal("BARCODE_PAIRING_INVALID", await BarcodeScenario.ErrorCode(Pair(s, code, s.NewInstallationId()), 422));

        // the QR carries no company: with another company selected — or another tenant's token — the code does not exist
        var otherCompany = s.TokenFor(s.WorkerId, [BarcodeScenario.DevicesCreate], legalEntity: Guid.NewGuid());
        var otherTenant = new BarcodeScenario(_factory);
        using (var cross = await Pair(s, code, installation, token: otherCompany)) Assert.Contains((int)cross.StatusCode, new[] { 403, 404 });
        Assert.Equal("BARCODE_PAIRING_NOT_FOUND", await BarcodeScenario.ErrorCode(Pair(otherTenant, code, installation), 404));
        Assert.True(s.StoredDevice(device.Id)["KeyHash"].IsBsonNull);

        // a malformed code is a shape error
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(Pair(s, "kisa", installation), 400));

        await BarcodeScenario.Expect(Pair(s, code, installation), 200);
    }

    [Fact]
    public async Task Of_two_concurrent_pairings_with_one_code_exactly_one_gets_a_key()
    {
        var s = new BarcodeScenario(_factory);
        var installation = s.NewInstallationId();
        var (device, code, _) = await WebRegisteredAsync(s, installation);

        // both requests wait in front of their transaction until both are there
        var arrived = 0;
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _factory.BeforeBarcodeTransaction[s.Tenant] = async () =>
        {
            if (Interlocked.Increment(ref arrived) == 2) gate.TrySetResult();
            await gate.Task.WaitAsync(TimeSpan.FromSeconds(20));
        };
        try
        {
            var calls = await Task.WhenAll(Pair(s, code, installation), Pair(s, code, installation));
            var statuses = calls.Select(c => (int)c.StatusCode).OrderBy(x => x).ToArray();
            Assert.Equal([200, 404], statuses);
        }
        finally
        {
            _factory.BeforeBarcodeTransaction.TryRemove(s.Tenant, out _);
        }

        Assert.Single(s.CentralRows("PairScanDeviceCommand"));
        Assert.False(s.StoredDevice(device.Id)["KeyHash"].IsBsonNull);
    }

    [Fact]
    public async Task A_pairing_code_older_than_ten_minutes_is_expired_and_makes_no_key()
    {
        var s = new BarcodeScenario(_factory);
        var installation = s.NewInstallationId();
        var (device, code, _) = await WebRegisteredAsync(s, installation);

        _factory.BarcodeClock.Advance(TimeSpan.FromMinutes(10) + TimeSpan.FromSeconds(1));

        Assert.Equal("BARCODE_PAIRING_EXPIRED", await BarcodeScenario.ErrorCode(Pair(s, code, installation), 422));
        Assert.True(s.StoredDevice(device.Id)["KeyHash"].IsBsonNull);
        Assert.Empty(s.CentralRows("PairScanDeviceCommand"));
    }

    // ── CT FIX-01 D-1, D-2 ────────────────────────────────────────────────────────────────────────────────

    private static string? CacheControl(HttpResponseMessage response) => response.Headers.CacheControl?.ToString();

    [Fact]
    public async Task FIX01_an_answer_that_carries_the_key_or_the_pairing_code_is_marked_no_store()
    {
        var s = new BarcodeScenario(_factory);
        var installation = s.NewInstallationId();

        // Direct registration: the key
        var directKey = BarcodeScenario.NewKey();
        var directBody = s.DeviceBody();
        using var direct = await s.Post(Devices, directBody, directKey, token: s.Worker);
        Assert.Equal(201, (int)direct.StatusCode);
        Assert.Equal("no-store", CacheControl(direct));
        // its replay carries no secret — and is not marked
        using var replay = await s.Post(Devices, directBody, directKey, token: s.Worker);
        Assert.NotEqual("no-store", CacheControl(replay));

        // Web registration: the pairing code and its QR
        using var web = await s.Post(Devices, s.DeviceBody(installationId: installation, keyDelivery: "Pairing"));
        Assert.Equal("no-store", CacheControl(web));
        var registered = JsonDocument.Parse(await web.Content.ReadAsStringAsync()).RootElement;
        var deviceId = registered.GetProperty("device").GetProperty("deviceId").GetString()!;

        // pairing: the key
        using var paired = await Pair(s, registered.GetProperty("pairing").GetProperty("code").GetString()!, installation);
        Assert.Equal(200, (int)paired.StatusCode);
        Assert.Equal("no-store", CacheControl(paired));

        // approval carries no secret; re-activation carries a new pairing code
        using var approved = await s.Post($"{Devices}/{deviceId}/activate", [], ifMatch: BarcodeScenario.ETag(registered.GetProperty("device")));
        Assert.Equal(200, (int)approved.StatusCode);
        Assert.NotEqual("no-store", CacheControl(approved));
        var blocked = await BarcodeScenario.Expect(s.Post($"{Devices}/{deviceId}/deactivate", new() { ["reason"] = BarcodeScenario.Reason },
            ifMatch: BarcodeScenario.ETag(await s.DeviceAsync(deviceId))), 200);
        using var reactivated = await s.Post($"{Devices}/{deviceId}/activate", new() { ["reason"] = BarcodeScenario.Reason }, ifMatch: BarcodeScenario.ETag(blocked.GetProperty("device")));
        Assert.Equal(200, (int)reactivated.StatusCode);
        Assert.Equal("no-store", CacheControl(reactivated));
    }

    [Fact]
    public async Task FIX01_a_record_marked_deleted_is_not_read()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var kept = await s.ActiveDeviceAsync();
        Assert.Equal(2, (await BarcodeScenario.Expect(s.GetAsync(Devices), 200)).GetProperty("total").GetInt64());

        // no code path of MOD-0182 deletes; a document marked deleted by an operator is nonetheless invisible to every read
        _factory.Collection(BarcodeCollections.Devices).UpdateOne(new BsonDocument("_id", device.Id), new BsonDocument("$set", new BsonDocument("IsDeleted", true)));

        Assert.Equal("BARCODE_DEVICE_NOT_FOUND", await BarcodeScenario.ErrorCode(s.GetAsync($"{Devices}/{device.Id}"), 404));
        var list = await BarcodeScenario.Expect(s.GetAsync(Devices), 200);
        Assert.Equal(kept.Id, Assert.Single(list.GetProperty("items").EnumerateArray()).GetProperty("deviceId").GetString());
        // its key identifies nothing any more
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(Heartbeat(s, device), 403));
    }

    // ── AC-3: state machine ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task The_device_state_machine_is_pending_active_blocked_active_and_a_reactivation_invalidates_the_old_key()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.RegisteredAsync();
        var path = $"{Devices}/{device.Id}";
        async Task<JsonElement> Current() => await s.DeviceAsync(device.Id);

        // Pending cannot be blocked; approval needs no reason
        Assert.Equal("BARCODE_INVALID_STATE", await BarcodeScenario.ErrorCode(s.Post($"{path}/deactivate", new() { ["reason"] = BarcodeScenario.Reason }, ifMatch: device.ETag), 409));
        var active = await BarcodeScenario.Expect(s.Post($"{path}/activate", [], ifMatch: device.ETag), 200);
        Assert.Equal("Active", active.GetProperty("device").GetProperty("status").GetString());
        Assert.False(active.TryGetProperty("pairing", out _));
        Assert.Equal("BARCODE_INVALID_STATE", await BarcodeScenario.ErrorCode(s.Post($"{path}/activate", [], ifMatch: BarcodeScenario.ETag(await Current())), 409));

        // blocking needs a reason of 10..500
        Assert.Equal("BARCODE_REASON_REQUIRED", await BarcodeScenario.ErrorCode(s.Post($"{path}/deactivate", [], ifMatch: BarcodeScenario.ETag(await Current())), 400));
        Assert.Equal("BARCODE_REASON_REQUIRED", await BarcodeScenario.ErrorCode(s.Post($"{path}/deactivate", new() { ["reason"] = "kisa" }, ifMatch: BarcodeScenario.ETag(await Current())), 400));
        var blocked = (await s.BlockAsync(device)).GetProperty("device");
        Assert.Equal("Blocked", blocked.GetProperty("status").GetString());
        Assert.Equal(BarcodeScenario.Reason, blocked.GetProperty("blockedReason").GetString());
        Assert.Equal("BARCODE_INVALID_STATE", await BarcodeScenario.ErrorCode(s.Post($"{path}/deactivate", new() { ["reason"] = BarcodeScenario.Reason }, ifMatch: BarcodeScenario.ETag(blocked)), 409));
        // a blocked device still identifies itself (its scans are written as rejected events)
        await BarcodeScenario.Expect(Heartbeat(s, device), 200);

        // re-activation needs a reason, invalidates the old key at once and hands out a pairing code — no key
        Assert.Equal("BARCODE_REASON_REQUIRED", await BarcodeScenario.ErrorCode(s.Post($"{path}/activate", [], ifMatch: BarcodeScenario.ETag(blocked)), 400));
        var reactivationKey = BarcodeScenario.NewKey();
        var reactivated = await BarcodeScenario.Expect(s.Post($"{path}/activate", new() { ["reason"] = BarcodeScenario.Reason }, reactivationKey, BarcodeScenario.ETag(blocked)), 200);
        Assert.Equal("Active", reactivated.GetProperty("device").GetProperty("status").GetString());
        Assert.False(reactivated.GetProperty("device").GetProperty("keySet").GetBoolean());
        Assert.False(reactivated.TryGetProperty("deviceKey", out _));
        var code = reactivated.GetProperty("pairing").GetProperty("code").GetString()!;
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(Heartbeat(s, device), 403));

        // the re-activation's replay: no code, no new code
        var codeHash = s.StoredDevice(device.Id)["PairingCodeHash"].AsString;
        var replay = await BarcodeScenario.Expect(s.Post($"{path}/activate", new() { ["reason"] = BarcodeScenario.Reason }, reactivationKey, BarcodeScenario.ETag(blocked)), 200);
        Assert.False(replay.TryGetProperty("pairing", out _));
        Assert.Equal("BARCODE_PAIRING_CODE_NOT_REPLAYED", replay.GetProperty("pairingCodeNotice").GetString());
        Assert.Equal(codeHash, s.StoredDevice(device.Id)["PairingCodeHash"].AsString);

        // the new key comes by pairing only
        var paired = await BarcodeScenario.Expect(Pair(s, code, device.Json.GetProperty("installationId").GetString()!), 200);
        await BarcodeScenario.Expect(Heartbeat(s, device with { Key = paired.GetProperty("deviceKey").GetString()! }), 200);
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(Heartbeat(s, device), 403));

        // one central record per transition, none for the replay; there is no delete
        Assert.Equal(2, s.CentralRows("ActivateScanDeviceCommand").Count);
        Assert.Single(s.CentralRows("DeactivateScanDeviceCommand"));
        using var delete = await s.Send(HttpMethod.Delete, path, null, null, null);
        Assert.Contains((int)delete.StatusCode, new[] { 404, 405 });
    }

    // ── AC-20, AC-27, AC-9 (edit) ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_heartbeat_writes_the_last_seen_members_without_raising_the_version_or_filing_a_central_record()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var path = $"{Devices}/{device.Id}";
        var before = await s.DeviceAsync(device.Id);

        // no If-Match, no key; a stale If-Match that arrives is ignored
        var beat = await BarcodeScenario.Expect(Heartbeat(s, device, battery: 55), 200);
        await BarcodeScenario.Expect(Heartbeat(s, device, ifMatch: "W/\"99\""), 200);
        Assert.Equal("Active", beat.GetProperty("status").GetString());

        var after = await s.DeviceAsync(device.Id);
        Assert.Equal(before.GetProperty("version").GetInt32(), after.GetProperty("version").GetInt32());
        Assert.Equal(s.WorkerId.ToString("D"), after.GetProperty("lastUserId").GetString());
        Assert.Equal("Ayse Calisan", after.GetProperty("lastUserName").GetString());
        Assert.Equal("1.4.2", after.GetProperty("appVersion").GetString());
        Assert.Equal(55, after.GetProperty("batteryPercent").GetInt32());
        Assert.Empty(s.CentralRows("RecordDeviceHeartbeatCommand"));
        Assert.Empty(s.Stored(BarcodeCollections.CommandRequests).Where(r => r["RequestOp"].AsString.Contains("eartbeat", StringComparison.Ordinal)));

        // the identity gate comes before the shape: a wrong key is 403 even with a broken body; a right key with a broken body is 400
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(Heartbeat(s, device, key: BarcodeSecrets.New()), 403));
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(
            s.Send(HttpMethod.Post, $"{path}/heartbeat", new { nope = 1 }, null, null, s.Worker, device with { Key = "x" }), 403));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Send(HttpMethod.Post, $"{path}/heartbeat", new { batteryPercent = 101 }, null, null, s.Worker, device), 400));

        // an edit with the version read BEFORE the heartbeats still succeeds, and keeps what the heartbeat wrote
        var editKey = BarcodeScenario.NewKey();
        var edit = new Dictionary<string, object?> { ["name"] = "Raf Telefonu 7", ["note"] = "Koridor A" };
        var edited = await BarcodeScenario.Expect(s.Post($"{path}/update", edit, editKey, BarcodeScenario.ETag(before)), 200);
        Assert.Equal("Raf Telefonu 7", edited.GetProperty("device").GetProperty("name").GetString());
        Assert.Equal(before.GetProperty("version").GetInt32() + 1, edited.GetProperty("device").GetProperty("version").GetInt32());
        var stored = await s.DeviceAsync(device.Id);
        Assert.Equal("1.4.2", stored.GetProperty("appVersion").GetString());
        Assert.Equal(55, stored.GetProperty("batteryPercent").GetInt32());

        // AC-9 (r4): the edit's replay with its now stale If-Match is the first answer — not a 409, no second central record
        var replay = await BarcodeScenario.Expect(s.Post($"{path}/update", edit, editKey, BarcodeScenario.ETag(before)), 200);
        Assert.Equal(edited.GetProperty("device").GetProperty("version").GetInt32(), replay.GetProperty("device").GetProperty("version").GetInt32());
        Assert.Single(s.CentralRows("UpdateScanDeviceCommand"));

        // AC-27: a NEW request with the stale version is a conflict; a missing If-Match is 400 (not 428)
        Assert.Equal("BARCODE_CONFLICT", await BarcodeScenario.ErrorCode(s.Post($"{path}/update", edit, ifMatch: BarcodeScenario.ETag(before)), 409));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post($"{path}/update", edit), 400));
        Assert.Single(s.CentralRows("UpdateScanDeviceCommand"));
    }

    // ── AC-21 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Device_health_is_computed_at_read_time_from_the_company_thresholds()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await BarcodeScenario.Expect(Heartbeat(s, device, battery: 15), 200);

        var fresh = (await s.DeviceAsync(device.Id)).GetProperty("health");
        Assert.False(fresh.GetProperty("silent").GetBoolean());
        Assert.True(fresh.GetProperty("lowBattery").GetBoolean()); // 15 < 20, reported just now
        Assert.False(Text(s.StoredDevice(device.Id)).Contains("Silent", StringComparison.Ordinal)); // nothing of the health is stored

        _factory.BarcodeClock.Advance(TimeSpan.FromHours(25));
        var silent = (await s.DeviceAsync(device.Id)).GetProperty("health");
        Assert.True(silent.GetProperty("silent").GetBoolean()); // 25 h > 24 h
        Assert.False(silent.GetProperty("lowBattery").GetBoolean()); // the battery report is older than the window

        // the threshold changes → the NEXT read judges by it
        var settings = await BarcodeScenario.Expect(s.GetAsync("/api/warehouse/barcode/settings"), 200);
        await BarcodeScenario.Expect(s.Post("/api/warehouse/barcode/settings/update", BarcodeSettingsBody(silentDeviceHours: 48, lowBatteryPercent: 10),
            ifMatch: BarcodeScenario.ETag(settings)), 200);
        var relaxed = (await s.DeviceAsync(device.Id)).GetProperty("health");
        Assert.False(relaxed.GetProperty("silent").GetBoolean()); // 25 h < 48 h
        Assert.False(relaxed.GetProperty("lowBattery").GetBoolean()); // 15 is not below 10
    }

    internal static Dictionary<string, object?> BarcodeSettingsBody(int silentDeviceHours = 24, int lowBatteryPercent = 20, int pinMaxAttempts = 3, int pinLockMinutes = 5,
        int pinValidityDays = 90, int scanSessionMaxMinutes = 30) => new()
    {
        ["silentDeviceHours"] = silentDeviceHours, ["lowBatteryPercent"] = lowBatteryPercent, ["pinMaxAttempts"] = pinMaxAttempts, ["pinLockMinutes"] = pinLockMinutes,
        ["pinValidityDays"] = pinValidityDays, ["scanSessionMaxMinutes"] = scanSessionMaxMinutes
    };
}
