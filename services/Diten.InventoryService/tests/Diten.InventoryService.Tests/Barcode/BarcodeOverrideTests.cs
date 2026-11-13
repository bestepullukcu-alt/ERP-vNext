using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.InventoryService.Persistence.Barcode;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.Barcode.BarcodeScanFixtures;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-1 — the supervisor PIN and the override through the REAL host (pack §8.5; AC-18, AC-19 and the override halves of AC-9,
/// AC-11 … AC-13). The check order is measured by what a WRONG PIN does in each position: only on the caller's own, overridable, not yet
/// overridden event may it move the supervisor's counter.
/// </summary>
public sealed class BarcodeOverrideTests : IClassFixture<BarcodeApiFactory>
{
    private const string WrongPin = "9053";
    private readonly BarcodeApiFactory _factory;

    public BarcodeOverrideTests(BarcodeApiFactory factory) => _factory = factory;

    private static DateTimeOffset InDays(int days) => new(DateTime.UtcNow.Date.AddDays(days), TimeSpan.Zero);

    private static int Failed(BarcodeScenario s) => s.StoredPin(s.SupervisorId)["FailedAttempts"].AsInt32;

    private static List<BsonDocument> Attempts(BarcodeScenario s) => s.Stored(BarcodeCollections.OverrideAttempts);

    private static string[] ErrorKeys(JsonElement error) => error.GetProperty("error").EnumerateObject().Select(p => p.Name).OrderBy(x => x).ToArray();

    // ── AC-18 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_valid_supervisor_pin_overrides_the_workers_own_overridable_scan_once_and_the_event_is_not_changed()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();
        var (scan, _) = await s.OverridableScanAsync(device);
        var scanId = ScanId(scan);
        var eventBefore = Assert.Single(s.Scans(), e => e["_id"].ToString() == scanId).ToJson();

        // the WORKER's token (scans.create only — no scan-overrides.approve) with the supervisor's PIN
        var key = BarcodeScenario.NewKey();
        var answer = await BarcodeScenario.Expect(s.OverrideRaw(device, scanId, key: key, note: "Raf dolu"), 201);
        Assert.Equal("WRONG_LOCATION", answer.GetProperty("override").GetProperty("overriddenReasonCode").GetString());
        Assert.Equal("Mehmet Sorumlu", answer.GetProperty("override").GetProperty("supervisorName").GetString());
        Assert.Contains("Mehmet Sorumlu", answer.GetProperty("message").GetString(), StringComparison.Ordinal);

        // one override record, one central record; the event document is byte for byte what it was
        var stored = Assert.Single(s.Stored(BarcodeCollections.ScanOverrides));
        Assert.Equal(scanId, stored["ScanId"].AsString);
        Assert.Single(s.CentralRows("OverrideScanCommand"));
        Assert.Equal(eventBefore, Assert.Single(s.Scans(), e => e["_id"].ToString() == scanId).ToJson());

        // the read joins it: "overridden — supervisor"
        var detail = await BarcodeScenario.Expect(s.GetAsync($"/api/warehouse/barcode/scan-events/{scanId}"), 200);
        Assert.Equal("Warning", detail.GetProperty("outcome").GetString());
        Assert.Equal("Mehmet Sorumlu", detail.GetProperty("override").GetProperty("supervisorName").GetString());
        var listed = await BarcodeScenario.Expect(s.GetAsync($"/api/warehouse/barcode/scan-events?warehouseId={s.Warehouse:D}&overridden=true"), 200);
        Assert.Equal(scanId, Assert.Single(listed.GetProperty("items").EnumerateArray()).GetProperty("scanId").GetString());

        // AC-9 (r4) + AC-19 (a): the replay is the first answer — not 409 — even when only the PIN differs; no PIN is evaluated
        var replay = await BarcodeScenario.Expect(s.OverrideRaw(device, scanId, pin: WrongPin, key: key, note: "Raf dolu"), 201);
        Assert.Equal(answer.GetRawText(), replay.GetRawText());
        Assert.Equal(0, Failed(s));
        Assert.Empty(Attempts(s));
        Assert.Single(s.CentralRows("OverrideScanCommand"));
        // the same key with another supervisor is another request
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, scanId, supervisor: Guid.NewGuid(), key: key, note: "Raf dolu"), 400));

        // a second override of the same event (new key) is refused; without scans.create the endpoint is closed
        Assert.Equal("BARCODE_ALREADY_OVERRIDDEN", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, scanId), 409));
        using var denied = await s.OverrideRaw(device, scanId, token: s.TokenFor(s.WorkerId, [BarcodeScenario.Approve]));
        Assert.Equal(403, (int)denied.StatusCode);
        Assert.Single(s.Stored(BarcodeCollections.ScanOverrides));
    }

    [Fact]
    public async Task Every_check_that_needs_no_pin_comes_before_the_pin_so_a_wrong_pin_moves_the_counter_only_on_an_overridable_own_event()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();
        var lot = s.RegisterLot("LOT-ORD", InDays(400));
        var task = TaskId(await s.PutawayTaskAsync(lot, s.P.A01));

        // (i) a result that cannot be overridden (the refused bin; another lot) + a WRONG pin → 422 not allowed; also with the RIGHT pin
        var refused = await s.ScanAsync(device, s.ScanBody("Putaway", "Location", s.BinCode(s.P.R01), task));
        Assert.Equal("BARCODE_OVERRIDE_NOT_ALLOWED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(refused), pin: WrongPin), 422));
        Assert.Equal("BARCODE_OVERRIDE_NOT_ALLOWED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(refused)), 422));
        s.RegisterLot("LOT-OTH", InDays(400));
        var otherLot = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-OTH"), task));
        Assert.Equal("DIFFERENT_LOT", Reason(otherLot));
        Assert.Equal("BARCODE_OVERRIDE_NOT_ALLOWED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(otherLot)), 422));
        // AC-12: a Pick result is never overridable, a valid PIN included
        var pick = s.SeedPickTask(lot, s.P.A01);
        var wrongBin = await s.ScanAsync(device, s.ScanBody("Pick", "Location", s.BinCode(s.P.B01), pick));
        Assert.Equal("BARCODE_OVERRIDE_NOT_ALLOWED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(wrongBin)), 422));
        // an accepted scan has nothing to override
        var accepted = await s.ScanAsync(device, s.ScanBody("Putaway", "Location", s.BinCode(s.P.A01), task));
        Assert.Equal("BARCODE_OVERRIDE_NOT_ALLOWED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(accepted), pin: WrongPin), 422));

        // (ii) the supervisor's OWN overridable scan + a wrong pin → 422 self
        var own = await s.ScanAsync(device, s.ScanBody("Putaway", "Location", s.BinCode(s.P.B01), task), token: s.Supervisor);
        Assert.True(Overridable(own));
        Assert.Equal("BARCODE_OVERRIDE_SELF", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(own), pin: WrongPin, token: s.Supervisor), 422));

        // (iv) ANOTHER user's overridable scan + a wrong pin → 404 (its existence is not opened)
        Assert.Equal("BARCODE_SCAN_NOT_FOUND", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(own), pin: WrongPin), 404));
        Assert.Equal("BARCODE_SCAN_NOT_FOUND", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, Guid.NewGuid().ToString("D"), pin: WrongPin), 404));

        // (iii) an already overridden event + a wrong pin → 409
        var mine = await s.ScanAsync(device, s.ScanBody("Putaway", "Location", s.BinCode(s.P.B01), task));
        await BarcodeScenario.Expect(s.OverrideRaw(device, ScanId(mine)), 201);
        Assert.Equal("BARCODE_ALREADY_OVERRIDDEN", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(mine), pin: WrongPin), 409));

        // through all of it: no PIN was evaluated — the counter never moved, no attempt was trailed, no override beyond the one
        Assert.Equal(0, Failed(s));
        Assert.Empty(Attempts(s));
        Assert.Single(s.Stored(BarcodeCollections.ScanOverrides));
        Assert.Single(s.CentralRows("OverrideScanCommand"));

        // a supervisor without a PIN; the device identity; the shape
        var third = await s.ScanAsync(device, s.ScanBody("Putaway", "Location", s.BinCode(s.P.B01), task));
        Assert.Equal("BARCODE_PIN_NOT_SET", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(third), supervisor: Guid.NewGuid()), 422));
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(s.OverrideRaw(null, ScanId(third)), 403));
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(s.OverrideRaw(device with { Key = "x" }, ScanId(third), pin: "ab"), 403));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(third), pin: "12"), 400));
    }

    [Fact]
    public async Task Wrong_pins_raise_the_counter_the_limit_sets_the_lock_and_every_failed_try_leaves_a_trail_without_a_count()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();
        var (scan, _) = await s.OverridableScanAsync(device);
        var scanId = ScanId(scan);

        // two wrong PINs: 422, the counter stays although the command failed
        var first = await BarcodeScenario.Expect(s.OverrideRaw(device, scanId, pin: WrongPin), 422);
        Assert.Equal("BARCODE_PIN_INVALID", first.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal(["code", "correlationId", "message"], ErrorKeys(first)); // no attempt count, no remaining tries
        Assert.Equal(1, Failed(s));
        Assert.Equal("BARCODE_PIN_INVALID", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, scanId, pin: WrongPin), 422));
        Assert.Equal(2, Failed(s));

        // the third reaches PinMaxAttempts (3): the lock is set and THIS try answers 423 with lockedUntil — and nothing else
        var third = await BarcodeScenario.Expect(s.OverrideRaw(device, scanId, pin: WrongPin), 423);
        Assert.Equal("BARCODE_PIN_LOCKED", third.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal(["code", "correlationId", "details", "message"], ErrorKeys(third));
        var details = third.GetProperty("error").GetProperty("details");
        Assert.Equal(["lockedUntil"], details.EnumerateObject().Select(p => p.Name).ToArray());
        var pin = s.StoredPin(s.SupervisorId);
        Assert.Equal(pin["LockedUntil"].ToUniversalTime(), DateTime.Parse(details.GetProperty("lockedUntil").GetString()!).ToUniversalTime());
        Assert.Equal(TimeSpan.FromMinutes(5), pin["LockedUntil"].ToUniversalTime() - Attempts(s).Single(a => a["Result"] == "LockSet")["At"].ToUniversalTime());

        // while locked the RIGHT PIN is refused too
        Assert.Equal("BARCODE_PIN_LOCKED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, scanId), 423));
        Assert.Empty(s.Stored(BarcodeCollections.ScanOverrides));
        Assert.Empty(s.CentralRows("OverrideScanCommand")); // a failed override files no central record

        // the local trail: who tried, on which device and event, against which supervisor — never the PIN, never a count on the wire
        Assert.Equal(["PinInvalid", "PinInvalid", "LockSet", "Locked"], Attempts(s).OrderBy(a => a["At"].ToUniversalTime()).Select(a => a["Result"].AsString).ToArray());
        var detail = await BarcodeScenario.Expect(s.GetAsync($"/api/warehouse/barcode/scan-events/{scanId}"), 200);
        var shown = detail.GetProperty("overrideAttempts").EnumerateArray().ToList();
        Assert.Equal(4, shown.Count);
        Assert.Equal("Ayse Calisan", shown[0].GetProperty("attemptedByName").GetString());
        Assert.Equal("Mehmet Sorumlu", shown[0].GetProperty("supervisorName").GetString());
        Assert.DoesNotContain("failedAttempts", detail.GetRawText(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("remaining", detail.GetRawText(), StringComparison.OrdinalIgnoreCase);
        var deviceNow = await s.DeviceAsync(device.Id);
        Assert.True(deviceNow.GetProperty("health").GetProperty("pinLock").GetBoolean());
        Assert.Equal(4, deviceNow.GetProperty("overrideAttempts").GetArrayLength());

        // the lock ends → the right PIN overrides and clears the counter
        _factory.BarcodeClock.Advance(TimeSpan.FromMinutes(5) + TimeSpan.FromSeconds(1));
        await BarcodeScenario.Expect(s.OverrideRaw(device, scanId), 201);
        Assert.Equal(0, Failed(s));
    }

    [Fact]
    public async Task Concurrent_wrong_pins_raise_the_counter_by_exactly_their_number()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();
        var settings = await BarcodeScenario.Expect(s.GetAsync("/api/warehouse/barcode/settings"), 200);
        await BarcodeScenario.Expect(s.Post("/api/warehouse/barcode/settings/update", BarcodeDeviceTests.BarcodeSettingsBody(pinMaxAttempts: 10),
            ifMatch: BarcodeScenario.ETag(settings)), 200);
        var (scan, _) = await s.OverridableScanAsync(device);

        // nine tries wait in front of the counter write until all nine are there
        var arrived = 0;
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _factory.BeforePinIncrement[s.Tenant] = async () =>
        {
            if (Interlocked.Increment(ref arrived) == 9) gate.TrySetResult();
            await gate.Task.WaitAsync(TimeSpan.FromSeconds(30));
        };
        try
        {
            var calls = await Task.WhenAll(Enumerable.Range(0, 9).Select(_ => s.OverrideRaw(device, ScanId(scan), pin: WrongPin)));
            Assert.All(calls, c => Assert.Equal(422, (int)c.StatusCode));
        }
        finally
        {
            _factory.BeforePinIncrement.TryRemove(s.Tenant, out _);
        }

        Assert.Equal(9, Failed(s)); // no lost increment
        Assert.Equal("BARCODE_PIN_LOCKED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(scan), pin: WrongPin), 423)); // the tenth sets the lock
        Assert.Equal(10, Attempts(s).Count);
    }

    // ── CT FIX-01 O-1: the try is reserved atomically before the PIN is looked at ─────────────────────────

    private async Task<HttpResponseMessage[]> TenAtOnce(BarcodeScenario s, TestDevice device, string scanId, string pin)
    {
        // all ten have READ the supervisor's record (not locked, counter 0) and wait in front of the reservation until all are there
        var arrived = 0;
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _factory.BeforePinIncrement[s.Tenant] = async () =>
        {
            if (Interlocked.Increment(ref arrived) == 10) gate.TrySetResult();
            await gate.Task.WaitAsync(TimeSpan.FromSeconds(30));
        };
        try
        {
            return await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => s.OverrideRaw(device, scanId, pin: pin)));
        }
        finally
        {
            _factory.BeforePinIncrement.TryRemove(s.Tenant, out _);
        }
    }

    [Fact]
    public async Task FIX01_ten_concurrent_wrong_pins_get_at_most_the_limit_of_evaluations_and_set_the_lock()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();
        var (scan, _) = await s.OverridableScanAsync(device);

        var statuses = (await TenAtOnce(s, device, ScanId(scan), WrongPin)).Select(c => (int)c.StatusCode).ToList();

        // limit 3: at most two wrong tries are answered 422, the try reaching the limit and every other request are 423
        Assert.All(statuses, status => Assert.Contains(status, new[] { 422, 423 }));
        Assert.InRange(statuses.Count(x => x == 422), 0, 2);
        Assert.InRange(statuses.Count(x => x == 423), 8, 10);
        var results = Attempts(s).Select(a => a["Result"].AsString).ToList();
        Assert.Equal(10, results.Count);
        Assert.InRange(results.Count(r => r == "PinInvalid"), 0, 2); // never a third evaluated wrong try below the limit
        Assert.Contains("LockSet", results);
        Assert.True(s.StoredPin(s.SupervisorId)["LockedUntil"].ToUniversalTime() > DateTime.UtcNow);
        Assert.Empty(s.Stored(BarcodeCollections.ScanOverrides));
    }

    [Fact]
    public async Task FIX01_the_limit_bounds_the_evaluations_whatever_the_requests_read_before()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();
        var (scan, _) = await s.OverridableScanAsync(device);

        // ten requests with the RIGHT PIN: only three tries exist — the other seven are refused without their PIN being looked at
        var statuses = (await TenAtOnce(s, device, ScanId(scan), BarcodeScenario.Pin)).Select(c => (int)c.StatusCode).ToList();

        Assert.InRange(statuses.Count(x => x == 423), 7, 10);
        Assert.InRange(s.Stored(BarcodeCollections.ScanOverrides).Count, 0, 1);
        Assert.InRange(s.CentralRows("OverrideScanCommand").Count, 0, 1);
    }

    [Fact]
    public async Task FIX01_a_right_pin_is_refused_when_the_lock_was_set_after_the_record_was_read()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();
        var (scan, _) = await s.OverridableScanAsync(device);
        var pins = _factory.Collection(BarcodeCollections.SupervisorPins);
        var mine = new BsonDocument("UserId", s.SupervisorId.ToString("D"));
        var until = _factory.BarcodeClock.GetUtcNow().UtcDateTime.AddMinutes(5); // the module's own clock (other cases of the class moved it)

        // (b) the lock arrives between the handler's read and its reservation: the reservation does not match → 423, no override
        _factory.BeforePinIncrement[s.Tenant] = () =>
        {
            pins.UpdateOne(mine, new BsonDocument("$set", new BsonDocument("LockedUntil", until)));
            return Task.CompletedTask;
        };
        try
        {
            Assert.Equal("BARCODE_PIN_LOCKED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(scan)), 423));
        }
        finally
        {
            _factory.BeforePinIncrement.TryRemove(s.Tenant, out _);
        }

        Assert.Empty(s.Stored(BarcodeCollections.ScanOverrides));

        // the lock arrives AFTER the try was reserved and the PIN verified, right before the override's transaction: verified again → 423
        pins.UpdateOne(mine, new BsonDocument("$set", new BsonDocument { { "LockedUntil", BsonNull.Value }, { "FailedAttempts", 0 } }));
        _factory.BeforeBarcodeTransaction[s.Tenant] = () =>
        {
            pins.UpdateOne(mine, new BsonDocument("$set", new BsonDocument("LockedUntil", until)));
            return Task.CompletedTask;
        };
        try
        {
            Assert.Equal("BARCODE_PIN_LOCKED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(scan)), 423));
        }
        finally
        {
            _factory.BeforeBarcodeTransaction.TryRemove(s.Tenant, out _);
        }

        Assert.Empty(s.Stored(BarcodeCollections.ScanOverrides));
        Assert.Empty(s.CentralRows("OverrideScanCommand"));
    }

    // ── AC-19 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_pin_is_stored_only_as_a_salted_pbkdf2_hash_on_its_owners_record_and_is_in_no_other_record_log_or_answer()
    {
        const string pin = "86429753";
        const string wrong = "97531864";
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();

        // only a holder of scan-overrides.approve sets a PIN — their own; weak PINs are refused
        using (var denied = await s.SetPinRaw(pin, s.Worker)) Assert.Equal(403, (int)denied.StatusCode);
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.SetPinRaw("1111"), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.SetPinRaw("123456"), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.SetPinRaw("12a4"), 400));
        var key = BarcodeScenario.NewKey();
        var set = await BarcodeScenario.Expect(s.SetPinRaw(pin, key: key), 200);
        Assert.Equal(["contractVersion", "expiresAt", "setAt"], set.EnumerateObject().Select(p => p.Name).OrderBy(x => x).ToArray());

        // PBKDF2-SHA256, salted, at least 100 000 rounds — the stored hash IS that derivation of the PIN
        var record = s.StoredPin(s.SupervisorId);
        var iterations = record["Iterations"].AsInt32;
        Assert.True(iterations >= 100_000, $"iterations = {iterations}");
        var salt = Convert.FromBase64String(record["Salt"].AsString);
        Assert.True(salt.Length >= 16);
        Assert.Equal(Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(pin), salt, iterations, HashAlgorithmName.SHA256, 32)), record["PinHash"].AsString);
        Assert.Equal(TimeSpan.FromDays(90), record["ExpiresAt"].ToUniversalTime() - record["SetAt"].ToUniversalTime());
        Assert.Equal(s.SupervisorId.ToString("D"), record["UserId"].AsString);

        // (a) the same key with another PIN is a replay of the first answer — the stored hash does not change
        var replay = await BarcodeScenario.Expect(s.SetPinRaw(wrong, key: key), 200);
        Assert.Equal(set.GetRawText(), replay.GetRawText());
        Assert.Equal(record["PinHash"].AsString, s.StoredPin(s.SupervisorId)["PinHash"].AsString);
        Assert.Single(s.CentralRows("SetSupervisorPinCommand"));

        // a wrong try and a right one
        var (scan, _) = await s.OverridableScanAsync(device);
        Assert.Equal("BARCODE_PIN_INVALID", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(scan), pin: wrong), 422));
        await BarcodeScenario.Expect(s.OverrideRaw(device, ScanId(scan), pin: pin), 201);

        // (b) the store scan: neither PIN, nor a plain hash of one, nor the PBKDF2 hash is in any OTHER record or in a central record
        string[] secrets =
        [
            pin, wrong, record["PinHash"].AsString,
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(pin))), Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(pin))),
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(wrong))), Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(wrong)))
        ];
        var others = BarcodeCollections.All.Where(c => c != BarcodeCollections.SupervisorPins).SelectMany(s.Stored).Select(d => d.ToJson())
            .Concat(s.CentralRows("OverrideScanCommand").Select(d => d.ToJson())).Concat(s.CentralRows("SetSupervisorPinCommand").Select(d => d.ToJson())).ToList();
        Assert.NotEmpty(others);
        foreach (var secret in secrets) Assert.DoesNotContain(others, text => text.Contains(secret, StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(pin, s.StoredPin(s.SupervisorId).ToJson(), StringComparison.Ordinal);

        // … and in no log line of the host
        Assert.DoesNotContain(_factory.Logs.Lines, line => line.Contains(pin, StringComparison.Ordinal) || line.Contains(wrong, StringComparison.Ordinal));
    }

    [Fact]
    public async Task An_expired_pin_is_no_pin()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var settings = await BarcodeScenario.Expect(s.GetAsync("/api/warehouse/barcode/settings"), 200);
        await BarcodeScenario.Expect(s.Post("/api/warehouse/barcode/settings/update", BarcodeDeviceTests.BarcodeSettingsBody(pinValidityDays: 1),
            ifMatch: BarcodeScenario.ETag(settings)), 200);
        await s.PinSetAsync();
        var (scan, _) = await s.OverridableScanAsync(device);

        _factory.BarcodeClock.Advance(TimeSpan.FromDays(1) + TimeSpan.FromSeconds(1));

        Assert.Equal("BARCODE_PIN_NOT_SET", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(scan)), 422));
        Assert.Equal(0, Failed(s));
    }
}
