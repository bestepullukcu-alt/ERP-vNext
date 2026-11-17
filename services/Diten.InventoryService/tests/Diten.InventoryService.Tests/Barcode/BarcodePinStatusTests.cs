using System.Globalization;
using System.Text.Json;
using Diten.InventoryService.Persistence.Barcode;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.Barcode.BarcodeScanFixtures;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-2 — <c>GET /barcode/supervisor-pin</c> (<c>getSupervisorPinStatus</c>; pack §8.5, AC-37 (a) … (g), the CT case of
/// WP-0182-DL2 §7.1) and the scan monitor's read rules (AC-35: the 24-hour dashboard window, the 31-day list limit) — through the REAL
/// host. Every lock in these cases is set by the real override endpoint with wrong PINs, unless a case says it writes the store itself.
/// </summary>
public sealed class BarcodePinStatusTests : IClassFixture<BarcodeApiFactory>
{
    private const string Status = "/api/warehouse/barcode/supervisor-pin";
    private const string WrongPin = "9053";
    private readonly BarcodeApiFactory _factory;

    public BarcodePinStatusTests(BarcodeApiFactory factory) => _factory = factory;

    private static async Task<JsonElement> Read(BarcodeScenario s, string? token = null)
        => await BarcodeScenario.Expect(s.GetAsync(Status, token ?? s.Supervisor), 200);

    private static string[] Members(JsonElement answer) => answer.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).ToArray();

    private static bool Has(JsonElement answer, string member) => answer.TryGetProperty(member, out _);

    private static DateTime Utc(JsonElement answer, string member)
        => DateTime.Parse(answer.GetProperty(member).GetString()!, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);

    private static DateTime StoredLock(BarcodeScenario s, Guid supervisor) => s.StoredPin(supervisor)["LockedUntil"].ToUniversalTime();

    /// <summary>Three wrong PINs against <paramref name="supervisor"/> through the real override endpoint: 422, 422, then 423 — the lock is set.</summary>
    private static async Task LockAsync(BarcodeScenario s, TestDevice device, Guid supervisor)
    {
        var (scan, _) = await s.OverridableScanAsync(device);
        Assert.Equal("BARCODE_PIN_INVALID", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(scan), pin: WrongPin, supervisor: supervisor), 422));
        Assert.Equal("BARCODE_PIN_INVALID", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(scan), pin: WrongPin, supervisor: supervisor), 422));
        Assert.Equal("BARCODE_PIN_LOCKED", await BarcodeScenario.ErrorCode(s.OverrideRaw(device, ScanId(scan), pin: WrongPin, supervisor: supervisor), 423));
    }

    // ── AC-37 (a), (c), (e) ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37a_a_supervisor_reads_the_dates_of_the_own_pin_and_the_lock_only_while_it_lasts()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();

        // (a) the record's own dates; no lock → no lockedUntil; never locked → no lastLockedUntil
        var open = await Read(s);
        var pin = s.StoredPin(s.SupervisorId);
        Assert.Equal(pin["SetAt"].ToUniversalTime(), Utc(open, "setAt"));
        Assert.Equal(pin["ExpiresAt"].ToUniversalTime(), Utc(open, "expiresAt"));
        Assert.Equal(["contractVersion", "expiresAt", "setAt"], Members(open));

        // locked: lockedUntil is the record's LockedUntil
        await LockAsync(s, device, s.SupervisorId);
        // (e) what is on file before the reads below — they must add nothing to it
        var central = _factory.Collection("central_audit_outbox").CountDocuments(new BsonDocument("TenantId", s.Tenant.ToString("D")));
        var requests = s.Stored(BarcodeCollections.CommandRequests).Count;
        var attempts = s.Stored(BarcodeCollections.OverrideAttempts).Count;
        var locked = await Read(s);
        Assert.Equal(StoredLock(s, s.SupervisorId), Utc(locked, "lockedUntil"));

        // (c) the closed list — these four and the contract version, nothing of the secret or of the counter
        Assert.Equal(["contractVersion", "expiresAt", "lastLockedUntil", "lockedUntil", "setAt"], Members(locked));
        foreach (var forbidden in new[] { "pin", "pinHash", "salt", "iterations", "failedAttempts", "remainingAttempts", "version" })
            Assert.False(Has(locked, forbidden), forbidden);
        foreach (var fragment in new[] { "hash", "salt", "attempt", "iteration", "\"pin" })
            Assert.DoesNotContain(fragment, locked.GetRawText(), StringComparison.OrdinalIgnoreCase);
        using var raw = await s.GetAsync(Status, s.Supervisor);
        Assert.False(raw.Headers.Contains("ETag")); // the record's version is not handed out (pack §12)

        // an expired PIN still shows its dates (the page says "expired")
        _factory.BarcodeClock.Advance(TimeSpan.FromDays(91));
        var expired = await Read(s);
        Assert.Equal(pin["ExpiresAt"].ToUniversalTime(), Utc(expired, "expiresAt"));
        Assert.True(Utc(expired, "expiresAt") < _factory.BarcodeClock.GetUtcNow().UtcDateTime);
        Assert.False(Has(expired, "lockedUntil"));

        // (e) a read: the three reads since filed no central record, no idempotency record and no trail row
        Assert.Equal(central, _factory.Collection("central_audit_outbox").CountDocuments(new BsonDocument("TenantId", s.Tenant.ToString("D"))));
        Assert.Equal(requests, s.Stored(BarcodeCollections.CommandRequests).Count);
        Assert.Equal(attempts, s.Stored(BarcodeCollections.OverrideAttempts).Count);
    }

    // ── AC-37 (b), (d) ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37b_only_the_callers_own_record_of_this_company_is_read_and_the_key_is_scan_overrides_approve()
    {
        var s = new BarcodeScenario(_factory);
        await s.PinSetAsync(); // the scenario's supervisor has a PIN in this company

        // (b) another supervisor of the SAME company, with no record of their own: 200 and none of the four members
        var other = s.TokenFor(Guid.NewGuid(), [BarcodeScenario.Approve], "Zeynep Sorumlu");
        Assert.Equal(["contractVersion"], Members(await Read(s, other)));

        // (b) the same USER in another company of the tenant: this company's record is not theirs there
        var company2 = Guid.NewGuid();
        _factory.LegalEntities.RegisterName(company2, "GMB", "Grand Medical B");
        var elsewhere = s.TokenFor(s.SupervisorId, [BarcodeScenario.Approve], "Mehmet Sorumlu", legalEntity: company2);
        Assert.Equal(["contractVersion"], Members(await Read(s, elsewhere)));
        // … and the same user in another TENANT
        var foreign = s.TokenFor(s.SupervisorId, [BarcodeScenario.Approve], "Mehmet Sorumlu", tenant: Guid.NewGuid());
        Assert.Equal(["contractVersion"], Members(await Read(s, foreign)));

        // there is no way to name another user: a query member does not move the read off the caller
        var named = await BarcodeScenario.Expect(s.GetAsync($"{Status}?userId={s.SupervisorId:D}&supervisorUserId={s.SupervisorId:D}", other), 200);
        Assert.Equal(["contractVersion"], Members(named));

        // (d) without scan-overrides.approve: 403 — also for a caller who holds scan-events.read and every other barcode key
        var reader = s.TokenFor(s.SupervisorId, BarcodeScenario.AllKeys.Where(k => k != BarcodeScenario.Approve).ToArray());
        using var denied = await s.GetAsync(Status, reader);
        Assert.Equal(403, (int)denied.StatusCode);
        using var readOnly = await s.GetAsync(Status, s.TokenFor(s.SupervisorId, [BarcodeScenario.ScanEventsRead]));
        Assert.Equal(403, (int)readOnly.StatusCode);
        using var anonymous = await s.GetAsync(Status, string.Empty);
        Assert.Equal(401, (int)anonymous.StatusCode);
    }

    // ── AC-37 (g) ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37g_the_last_lock_outlives_the_lock_and_a_new_pin_and_is_only_the_callers_own_in_this_company()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();

        // never locked: no member
        Assert.False(Has(await Read(s), "lastLockedUntil"));

        // locked by wrong PINs (the real override endpoint): while it lasts lastLockedUntil = lockedUntil = the record's LockedUntil
        await LockAsync(s, device, s.SupervisorId);
        var first = StoredLock(s, s.SupervisorId);
        var during = await Read(s);
        Assert.Equal(first, Utc(during, "lockedUntil"));
        Assert.Equal(first, Utc(during, "lastLockedUntil"));

        // "the lock ended": lockedUntil is gone, lastLockedUntil stays what it was
        _factory.BarcodeClock.Advance(TimeSpan.FromMinutes(5) + TimeSpan.FromSeconds(1));
        var after = await Read(s);
        Assert.False(Has(after, "lockedUntil"));
        Assert.Equal(first, Utc(after, "lastLockedUntil"));

        // "the PIN was set again": the record's LockedUntil is deleted — the last lock is still shown
        await s.PinSetAsync("7391");
        Assert.False(s.StoredPin(s.SupervisorId).Contains("LockedUntil") && !s.StoredPin(s.SupervisorId)["LockedUntil"].IsBsonNull);
        var renewed = await Read(s);
        Assert.False(Has(renewed, "lockedUntil"));
        Assert.Equal(first, Utc(renewed, "lastLockedUntil"));

        // a second lock: the end of the lock set LAST
        await LockAsync(s, device, s.SupervisorId);
        var second = StoredLock(s, s.SupervisorId);
        Assert.True(second > first);
        Assert.Equal(second, Utc(await Read(s), "lastLockedUntil"));

        // "another supervisor's lock": a NEWER lock of another supervisor of the same company does not become the caller's
        var otherId = Guid.NewGuid();
        var other = s.TokenFor(otherId, [BarcodeScenario.Approve], "Zeynep Sorumlu");
        await BarcodeScenario.Expect(s.SetPinRaw("6284", other), 200);
        _factory.BarcodeClock.Advance(TimeSpan.FromSeconds(2));
        await LockAsync(s, device, otherId);
        var theirs = StoredLock(s, otherId);
        Assert.True(theirs > second);
        Assert.Equal(second, Utc(await Read(s), "lastLockedUntil"));
        Assert.Equal(theirs, Utc(await Read(s, other), "lastLockedUntil"));

        // "the own lock in another company": the same user's record there, locked later still, is not read here — and is read there
        var shape = s.StoredPin(s.SupervisorId)["LockedUntil"]; // read before the second company's record exists
        var company2 = Guid.NewGuid();
        _factory.LegalEntities.RegisterName(company2, "GMB", "Grand Medical B");
        var elsewhere = s.TokenFor(s.SupervisorId, [BarcodeScenario.Approve], "Mehmet Sorumlu", legalEntity: company2);
        await BarcodeScenario.Expect(s.SetPinRaw("5173", elsewhere), 200);
        var far = _factory.BarcodeClock.GetUtcNow().UtcDateTime.AddHours(3);
        far = new DateTime(far.Ticks - far.Ticks % TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);
        var written = _factory.Collection(BarcodeCollections.SupervisorPins).UpdateOne(
            new BsonDocument { ["UserId"] = s.SupervisorId.ToString("D"), ["LegalEntityId"] = company2.ToString("D") },
            new BsonDocument("$set", new BsonDocument("LockedUntil", StoredLockShape(shape, far))));
        Assert.Equal(1, written.ModifiedCount);
        Assert.Equal(far, Utc(await Read(s, elsewhere), "lastLockedUntil"));
        Assert.Equal(second, Utc(await Read(s), "lastLockedUntil"));
    }

    /// <summary>A lock time in the shape the store keeps it: <paramref name="sample"/> (a stored lock of this tenant) moved to <paramref name="at"/>.</summary>
    private static BsonValue StoredLockShape(BsonValue sample, DateTime at)
    {
        // the driver keeps a DateTimeOffset as a document { DateTime, Ticks, Offset } or as a date, depending on its serializer
        return sample is BsonDocument
            ? new BsonDocument { ["DateTime"] = new BsonDateTime(at), ["Ticks"] = at.Ticks, ["Offset"] = 0 }
            : sample is BsonArray ? new BsonArray { at.Ticks, 0 }
            : sample.IsString ? new BsonString(at.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffffK", CultureInfo.InvariantCulture))
            : new BsonDateTime(at);
    }

    // ── WP-0182-DL2 §7.1 — CT case (review 2026-11-14-6838d397 F-1) ───────────────────────────────────────

    [Fact]
    public async Task AC37g_CT_a_lock_on_the_record_with_no_trail_row_is_the_last_lock_and_a_newer_record_lock_wins_over_an_older_trail_row()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        await s.PinSetAsync();

        // first arm: a real lock, so the store shows how a lock is kept — then its trail rows are removed: "lock on the record, no trail"
        await LockAsync(s, device, s.SupervisorId);
        var attempts = _factory.Collection(BarcodeCollections.OverrideAttempts);
        var mine = new BsonDocument { ["TenantId"] = s.Tenant.ToString("D"), ["SupervisorUserId"] = s.SupervisorId.ToString("D") };
        attempts.DeleteMany(mine);
        Assert.Empty(s.Stored(BarcodeCollections.OverrideAttempts));
        var onRecord = StoredLock(s, s.SupervisorId);
        var untrailed = await Read(s);
        Assert.Equal(onRecord, Utc(untrailed, "lockedUntil"));
        Assert.Equal(onRecord, Utc(untrailed, "lastLockedUntil"));

        // second arm: an OLDER LockSet trail row exists, the record carries a NEWER lock (its trail write failed) → the record's value
        _factory.BarcodeClock.Advance(TimeSpan.FromMinutes(5) + TimeSpan.FromSeconds(1));
        await LockAsync(s, device, s.SupervisorId); // trail row + record lock, equal
        var trailed = StoredLock(s, s.SupervisorId);
        var newer = trailed.AddMinutes(20);
        var written = _factory.Collection(BarcodeCollections.SupervisorPins).UpdateOne(
            new BsonDocument { ["UserId"] = s.SupervisorId.ToString("D"), ["TenantId"] = s.Tenant.ToString("D") },
            new BsonDocument("$set", new BsonDocument("LockedUntil", StoredLockShape(s.StoredPin(s.SupervisorId)["LockedUntil"], newer))));
        Assert.Equal(1, written.ModifiedCount);
        var answer = await Read(s);
        Assert.Equal(newer, Utc(answer, "lockedUntil"));
        Assert.Equal(newer, Utc(answer, "lastLockedUntil"));
    }

    // ── AC-35 (service side) ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC35_the_dashboard_counts_the_last_24_hours_across_a_calendar_day_and_the_list_reads_at_most_31_days()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var cards = $"/api/warehouse/barcode/scan-events/dashboard?warehouseId={s.Warehouse:D}";

        // the fake clock is moved to 23:00 UTC: one scan before midnight, one after — two calendar days, 2 hours apart
        var now = _factory.BarcodeClock.GetUtcNow();
        var lateEvening = new DateTimeOffset(now.UtcDateTime.Date.AddDays(1).AddHours(23), TimeSpan.Zero);
        _factory.BarcodeClock.Advance(lateEvening - now);
        await s.ScanAsync(device, s.ScanBody("Query", "Location", "YOK-1"));
        _factory.BarcodeClock.Advance(TimeSpan.FromHours(2));
        await s.ScanAsync(device, s.ScanBody("Query", "Location", "YOK-2"));
        Assert.NotEqual(s.Scans()[0]["ReceivedAt"].ToUniversalTime().Date, s.Scans()[1]["ReceivedAt"].ToUniversalTime().Date);

        // both are counted (the window is 24 hours back from the call, not the calendar day); the answer states its window
        var both = await BarcodeScenario.Expect(s.GetAsync(cards), 200);
        Assert.Equal(2, both.GetProperty("scanCount").GetInt32());
        Assert.Equal(TimeSpan.FromHours(24), Utc(both, "to") - Utc(both, "from"));
        Assert.True(Utc(both, "to") - _factory.BarcodeClock.GetUtcNow().UtcDateTime < TimeSpan.FromMinutes(1));

        // 22.5 hours later the first scan is older than 24 hours: it is no longer counted, the second still is
        _factory.BarcodeClock.Advance(TimeSpan.FromHours(22.5));
        Assert.Equal(1, (await BarcodeScenario.Expect(s.GetAsync(cards), 200)).GetProperty("scanCount").GetInt32());

        // the list: the warehouse is required, the range is at most 31 days — one second more is 400
        var list = $"/api/warehouse/barcode/scan-events?warehouseId={s.Warehouse:D}";
        var to = _factory.BarcodeClock.GetUtcNow().UtcDateTime;
        static string Iso(DateTime value) => Uri.EscapeDataString(value.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
        var whole = await BarcodeScenario.Expect(s.GetAsync($"{list}&from={Iso(to.AddDays(-31))}&to={Iso(to)}"), 200);
        Assert.Equal(2, whole.GetProperty("total").GetInt64());
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.GetAsync($"{list}&from={Iso(to.AddDays(-31).AddSeconds(-1))}&to={Iso(to)}"), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.GetAsync($"{list}&from={Iso(to.AddDays(-400))}&to={Iso(to)}"), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.GetAsync("/api/warehouse/barcode/scan-events?from=" + Iso(to.AddDays(-1))), 400));
    }
}
