using System.Globalization;
using System.Text.Json;
using Diten.InventoryService.Domain.Traceability.Entities;
using Diten.InventoryService.Persistence.Barcode;
using Diten.InventoryService.Persistence.Traceability;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.Barcode.BarcodeScanFixtures;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-3 — the scan-session gate of the MOD-0178 / MOD-0181 confirmations (pack §5.1 X-2 / X-3, §8.7; AC-41 … AC-45, AC-66 (d); WP
/// W-2, W-3; CCC-33 / CCC-34 / CCC-79) through the REAL MOD-0178 / MOD-0181 endpoints and handlers and the REAL <c>POST /barcode/scans</c>.
/// Every session is scanned by the confirming user (the scenario's user) on an approved device; the confirmations are the real ones.
/// </summary>
public sealed class BarcodeSessionGateTests : IClassFixture<BarcodeApiFactory>
{
    private const string SettingsPath = "/api/warehouse/barcode/settings";

    private static readonly string[] CountKeys =
        ["cycle-count.counts.read", "cycle-count.counts.create", "cycle-count.counts.update", "cycle-count.counts.cancel", "cycle-count.counts.record"];

    private readonly BarcodeApiFactory _factory;

    public BarcodeSessionGateTests(BarcodeApiFactory factory) => _factory = factory;

    private static DateTimeOffset InDays(int days) => new(DateTime.UtcNow.Date.AddDays(days), TimeSpan.Zero);

    private static string Ref(Guid session) => "scan-session:" + session.ToString("D");

    // ── the world ────────────────────────────────────────────────────────────────────────────────────────

    private sealed class World
    {
        private World(BarcodeScenario s, TestDevice device)
        {
            S = s;
            Device = device;
            Scanner = s.TokenFor(s.User, [BarcodeScenario.ScansCreate], "Ali Depocu");
            Counter = s.TokenFor(s.User, CountKeys);
        }

        public BarcodeScenario S { get; }

        public TestDevice Device { get; }

        /// <summary>The confirming user's scan token (the same user who confirms).</summary>
        public string Scanner { get; }

        public string Counter { get; }

        public static async Task<World> CreateAsync(BarcodeApiFactory factory, string? gtin = BarcodeScenario.Gtin)
        {
            var s = new BarcodeScenario(factory, gtin: gtin);
            return new World(s, await s.ActiveDeviceAsync());
        }

        public static async Task<World> OnAsync(BarcodeApiFactory factory, PutawayScenario p, string? gtin = BarcodeScenario.Gtin)
        {
            var s = new BarcodeScenario(factory, p, gtin);
            return new World(s, await s.ActiveDeviceAsync());
        }

        public Task<JsonElement> ScanAsync(string kind, string step, string raw, Guid refId, Guid session, string? lineRef = null, string? token = null)
            => S.ScanAsync(Device, S.ScanBody(kind, step, raw, refId, session, lineRef: lineRef), token: token ?? Scanner);

        /// <summary>Makes the warehouses scan-required (the real settings endpoint).</summary>
        public async Task RequireScanAsync(params Guid[] warehouses)
        {
            var current = await BarcodeScenario.Expect(S.GetAsync(SettingsPath), 200);
            var body = BarcodeDeviceTests.BarcodeSettingsBody();
            body["scanRequiredWarehouseIds"] = warehouses.Select(w => w.ToString("D")).ToArray();
            await BarcodeScenario.Expect(S.Post(SettingsPath + "/update", body, ifMatch: BarcodeScenario.ETag(current)), 200);
        }

        public List<BsonDocument> Bindings() => S.Stored(BarcodeCollections.SessionBindings);

        public BsonDocument Binding(Guid session) => Assert.Single(Bindings(), b => b["SessionId"].ToString() == session.ToString("D"));

        // ── putaway ──

        public async Task<(Guid Id, JsonElement Json, string Lot)> PutawayTaskAsync(Guid? to)
        {
            var number = "LOT-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
            var lot = S.RegisterLot(number, InDays(400));
            var json = await S.PutawayTaskAsync(lot, to);
            return (TaskId(json), json, number);
        }

        public async Task<Guid> PutawaySessionAsync(Guid task, string lot, Guid bin, Guid? session = null)
        {
            var id = session ?? Guid.NewGuid();
            Assert.Equal("Accepted", Outcome(await ScanAsync("Putaway", "Product", BarcodeScenario.Gs1(lot: lot), task, id)));
            await ScanAsync("Putaway", "Location", S.BinCode(bin), task, id);
            return id;
        }

        public Task<HttpResponseMessage> ConfirmPutawayAsync((Guid Id, JsonElement Json, string Lot) task, Guid to, string? scanRef, string? deviation = null,
            string? language = null)
        {
            var body = S.P.ConfirmBody(5m, to, deviation);
            if (scanRef is not null) body["scanRef"] = scanRef;
            return S.Send(HttpMethod.Post, $"/api/warehouse/putaway-tasks/{task.Id:D}/confirmations", body, (string)body["idempotencyKey"]!,
                PutawayScenario.ETagOf(task.Json), S.P.Supervisor, null, language);
        }

        public List<BsonDocument> PutawayConfirmations(Guid task) => S.P.TaskEvents(task.ToString("D")).Where(e => e["Kind"].AsString == "ConfirmationRecorded").ToList();

        // ── count ──

        public async Task<(Guid CountId, List<JsonElement> Lines)> CountAsync(bool blind, params Guid[] bins)
        {
            var count = await S.ReleasedCountAsync(blind, bins);
            var id = CountId(count);
            return (id, await LinesAsync(id));
        }

        public async Task<List<JsonElement>> LinesAsync(Guid countId)
            => (await BarcodeScenario.Expect(S.GetAsync($"/api/warehouse/cycle-counts/{countId:D}/lines?pageSize=200", Counter), 200))
                .GetProperty("items").EnumerateArray().ToList();

        public async Task<Guid> CountSessionAsync(Guid countId, Guid bin, string productRaw, string? lineRef, Guid? session = null)
        {
            var id = session ?? Guid.NewGuid();
            await ScanAsync("Count", "Location", S.BinCode(bin), countId, id, lineRef);
            await ScanAsync("Count", "Product", productRaw, countId, id, lineRef);
            return id;
        }

        public Task<HttpResponseMessage> RecordAsync(Guid countId, JsonElement line, string? scanRef, string quantity = "4", string? language = null)
        {
            var key = BarcodeScenario.NewKey();
            var body = new Dictionary<string, object?> { ["idempotencyKey"] = key, ["countedQuantity"] = quantity };
            if (scanRef is not null) body["scanRef"] = scanRef;
            return S.Send(HttpMethod.Post, $"/api/warehouse/cycle-counts/{countId:D}/lines/{line.GetProperty("lineId").GetString()}/count", body, key,
                BarcodeScenario.ETag(line), Counter, null, language);
        }

        public Task<HttpResponseMessage> AddLineAsync(Guid countId, Guid bin, Guid lotId, string? scanRef)
        {
            var key = BarcodeScenario.NewKey();
            var body = new Dictionary<string, object?>
            {
                ["idempotencyKey"] = key, ["locationId"] = bin.ToString("D"),
                ["item"] = new Dictionary<string, object?> { ["itemId"] = S.P.Item.ToString("D"), ["skuId"] = S.P.Sku.ToString("D"), ["skuLevel"] = "Lsku" },
                ["countedQuantity"] = "2", ["lotId"] = lotId.ToString("D")
            };
            if (scanRef is not null) body["scanRef"] = scanRef;
            return S.Send(HttpMethod.Post, $"/api/warehouse/cycle-counts/{countId:D}/lines", body, key, null, Counter);
        }

        public static JsonElement LineOf(IEnumerable<JsonElement> lines, Guid lotId) => lines.Single(l => l.GetProperty("lotId").GetString() == lotId.ToString("D"));
    }

    private static async Task<string> Code(Task<HttpResponseMessage> call, int status) => await BarcodeScenario.ErrorCode(call, status);

    // ── AC-41: setting off ───────────────────────────────────────────────────────────────────────────────

    /// <summary>S-41: the gate run on every confirmation → the opaque scanRef / no scanRef cases (and MOD-0178's "SCAN-0001" tests) are red.</summary>
    [Fact]
    public async Task AC41_setting_off_and_no_prefix_the_four_confirmations_behave_as_before_and_bind_nothing()
    {
        var w = await World.CreateAsync(_factory);
        var lot = w.S.RegisterLot("LOT-OFF1", InDays(400));
        await w.S.ReceiveAsync(4m, lot, w.S.P.A01);
        var (countId, lines) = await w.CountAsync(blind: false, w.S.P.A01);
        var found = w.S.RegisterLot("LOT-OFF2", InDays(400));

        var a = await w.PutawayTaskAsync(w.S.P.A01);
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(a, w.S.P.A01, null), 201);
        var b = await w.PutawayTaskAsync(w.S.P.A01);
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(b, w.S.P.A01, "SCAN-0001"), 201);
        await BarcodeScenario.Expect(w.RecordAsync(countId, Assert.Single(lines), "SCAN-0001"), 200);
        await BarcodeScenario.Expect(w.AddLineAsync(countId, w.S.P.A01, found, null), 201);

        Assert.Empty(w.Bindings());
    }

    // ── AC-41 (a) / AC-42 / AC-43: the putaway path ──────────────────────────────────────────────────────

    /// <summary>S-41b: the prefix check removed → in a setting-off warehouse the prefixed refusals below are 201, red.</summary>
    [Fact]
    public async Task AC41a_putaway_a_prefixed_scanRef_is_checked_whatever_the_setting_unknown_foreign_malformed_consumed_then_valid()
    {
        var w = await World.CreateAsync(_factory);
        var task = await w.PutawayTaskAsync(w.S.P.A01);

        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(Guid.NewGuid())), 422));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, "scan-session:abc"), 422));
        // another user's session of the same task
        var foreign = Guid.NewGuid();
        await w.ScanAsync("Putaway", "Product", BarcodeScenario.Gs1(lot: task.Lot), task.Id, foreign, token: w.S.Worker);
        await w.ScanAsync("Putaway", "Location", w.S.BinCode(w.S.P.A01), task.Id, foreign, token: w.S.Worker);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(foreign)), 422));
        Assert.Empty(w.PutawayConfirmations(task.Id));

        var session = await w.PutawaySessionAsync(task.Id, task.Lot, w.S.P.A01);
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(session)), 201);
        var binding = w.Binding(session);
        Assert.Equal(("MOD-0178", "PutawayConfirmation", task.Id.ToString("D"), w.S.P.A01.ToString("D"), w.S.User.ToString("D")),
            (binding["Module"].AsString, binding["TargetKind"].ToString(), binding["TargetId"].ToString(), binding["LocationId"].ToString(), binding["ConsumedBy"].ToString()));
        Assert.Equal(2, binding["ScanIds"].AsBsonArray.Count);

        // the same session again (another task) → consumed
        var other = await w.PutawayTaskAsync(w.S.P.A01);
        await w.PutawaySessionAsync(other.Id, other.Lot, w.S.P.A01, session);
        Assert.Equal("BARCODE_SESSION_CONSUMED", await Code(w.ConfirmPutawayAsync(other, w.S.P.A01, Ref(session)), 422));
        Assert.Empty(w.PutawayConfirmations(other.Id));
    }

    /// <summary>S-42a: the Location step dropped from the required steps → the product-only session is 201, red.</summary>
    [Fact]
    public async Task AC42_putaway_in_a_scan_required_warehouse_needs_a_session_with_product_and_bin_and_binds_it_with_the_confirmation()
    {
        var w = await World.CreateAsync(_factory);
        await w.RequireScanAsync(w.S.Warehouse);
        var task = await w.PutawayTaskAsync(w.S.P.A01);

        Assert.Equal("BARCODE_SESSION_REQUIRED", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, null), 422));
        Assert.Equal("BARCODE_SESSION_REQUIRED", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, "   "), 422));
        // CCC-79: an unprefixed scanRef in a scan-required warehouse is not a session
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, "SCAN-0001"), 422));

        var productOnly = Guid.NewGuid();
        await w.ScanAsync("Putaway", "Product", BarcodeScenario.Gs1(lot: task.Lot), task.Id, productOnly);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(productOnly)), 422));
        Assert.Empty(w.PutawayConfirmations(task.Id));
        Assert.Empty(w.Bindings());

        var session = await w.PutawaySessionAsync(task.Id, task.Lot, w.S.P.A01);
        var done = await BarcodeScenario.Expect(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(session)), 201);
        Assert.Equal(Ref(session), PutawayScenario.Confirmation(done, 1).GetProperty("scanRef").GetString());
        Assert.Equal(task.Id.ToString("D"), w.Binding(session)["TargetId"].ToString());
        // the binding is no MOD-0182 command: the confirmation's own central record covers it
        Assert.Empty(w.S.CentralRows("ScanSessionBinding"));
    }

    /// <summary>S-42b: the binding written outside the confirmation's transaction → after the abort the binding stays, red.</summary>
    [Fact]
    public async Task AC42_the_binding_commits_with_the_confirmation_an_aborted_confirmation_leaves_none_and_the_session_stays_usable()
    {
        var w = await World.CreateAsync(_factory);
        var task = await w.PutawayTaskAsync(w.S.P.A01);
        var session = await w.PutawaySessionAsync(task.Id, task.Lot, w.S.P.A01);

        _factory.AfterSessionConsume[w.S.Tenant] = () => throw new InvalidOperationException("abort after the binding (test)");
        try
        {
            using var failed = await w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(session));
            Assert.Equal(500, (int)failed.StatusCode);
        }
        finally
        {
            _factory.AfterSessionConsume.TryRemove(w.S.Tenant, out _);
        }

        Assert.Empty(w.Bindings());
        Assert.Empty(w.PutawayConfirmations(task.Id));
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(session)), 201);
        w.Binding(session);
    }

    /// <summary>S-43: the unique SessionId index removed → both concurrent confirmations commit, red.</summary>
    [Fact]
    public async Task AC43_of_two_concurrent_confirmations_with_one_session_exactly_one_commits_the_other_is_CONSUMED()
    {
        var w = await World.CreateAsync(_factory);
        var first = await w.PutawayTaskAsync(w.S.P.A01);
        var second = await w.PutawayTaskAsync(w.S.P.A01);
        var session = await w.PutawaySessionAsync(first.Id, first.Lot, w.S.P.A01);
        await w.PutawaySessionAsync(second.Id, second.Lot, w.S.P.A01, session);

        // both requests pass the check and meet before the binding write, inside their transactions
        var arrived = 0;
        var both = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _factory.BeforeSessionConsume[w.S.Tenant] = async () =>
        {
            if (Interlocked.Increment(ref arrived) == 2) both.TrySetResult();
            if (Volatile.Read(ref arrived) <= 2) await both.Task.WaitAsync(TimeSpan.FromSeconds(30));
        };
        HttpResponseMessage[] answers;
        try
        {
            answers = await Task.WhenAll(w.ConfirmPutawayAsync(first, w.S.P.A01, Ref(session)), w.ConfirmPutawayAsync(second, w.S.P.A01, Ref(session)));
        }
        finally
        {
            _factory.BeforeSessionConsume.TryRemove(w.S.Tenant, out _);
        }

        var statuses = answers.Select(a => (int)a.StatusCode).OrderBy(x => x).ToArray();
        Assert.Equal([201, 422], statuses);
        var refused = answers.Single(a => (int)a.StatusCode == 422);
        Assert.Contains("BARCODE_SESSION_CONSUMED", await refused.Content.ReadAsStringAsync());
        Assert.Single(w.Bindings());
        Assert.Equal(1, w.PutawayConfirmations(first.Id).Count + w.PutawayConfirmations(second.Id).Count);
        foreach (var a in answers) a.Dispose();
    }

    // ── AC-42 (b), W-3: the server's deviation reason ────────────────────────────────────────────────────

    private static async Task<Guid> OverriddenBinSessionAsync(World w, (Guid Id, JsonElement Json, string Lot) task)
    {
        var session = Guid.NewGuid();
        await w.ScanAsync("Putaway", "Product", BarcodeScenario.Gs1(lot: task.Lot), task.Id, session);
        var wrong = await w.ScanAsync("Putaway", "Location", w.S.BinCode(w.S.P.B01), task.Id, session);
        Assert.Equal("WRONG_LOCATION", Reason(wrong));
        await BarcodeScenario.Expect(w.S.OverrideRaw(w.Device, ScanId(wrong), token: w.Scanner), 201);
        return session;
    }

    private static string StoredDeviation(World w, Guid task)
        => Assert.Single(w.PutawayConfirmations(task))["Data"]["deviationReason"].AsString;

    /// <summary>S-42c: the client's reason preferred → the stored reason is the client's text, red. S-W3: the request language ignored → tr / ar / zh red.</summary>
    [Fact]
    public async Task AC42b_W3_an_overridden_wrong_bin_makes_the_server_write_the_reason_in_the_request_language_ignoring_the_clients()
    {
        var w = await World.CreateAsync(_factory);
        await w.S.PinSetAsync();
        var expected = new Dictionary<string, string>
        {
            ["tr"] = "Sorumlu onayı — Mehmet Sorumlu, ", ["en"] = "Supervisor approval — Mehmet Sorumlu, ",
            ["ar"] = "موافقة المشرف — Mehmet Sorumlu، ", ["zh"] = "主管批准 — Mehmet Sorumlu，"
        };
        foreach (var (language, prefix) in expected)
        {
            var task = await w.PutawayTaskAsync(w.S.P.A01);
            var session = await OverriddenBinSessionAsync(w, task);
            // the client's reason (and none at all) is ignored: the supervisor approval is the reason
            await BarcodeScenario.Expect(w.ConfirmPutawayAsync(task, w.S.P.B01, Ref(session), language == "tr" ? "Musterinin kendi gerekcesi 123" : null, language), 201);
            var reason = StoredDeviation(w, task.Id);
            Assert.StartsWith(prefix, reason);
            Assert.Matches(@"\d{4}-\d{2}-\d{2} \d{2}:\d{2} UTC$", reason);
            Assert.InRange(reason.Length, 10, 1000);
        }

        // no override, no session: the reason rule is MOD-0178's as before (400 REASON_REQUIRED)
        var plain = await w.PutawayTaskAsync(w.S.P.A01);
        Assert.Equal("REASON_REQUIRED", await Code(w.ConfirmPutawayAsync(plain, w.S.P.B01, null), 400));
    }

    // ── AC-44: whose, which, when ────────────────────────────────────────────────────────────────────────

    /// <summary>S-44: the user filter removed → the other user's session is 201, red. S-W2: the age check removed → the old session is 201, red.</summary>
    [Fact]
    public async Task AC44_W2_another_users_or_another_tasks_session_a_rejected_or_open_warning_step_and_an_old_session_are_refused()
    {
        var w = await World.CreateAsync(_factory);
        await w.S.PinSetAsync();
        var task = await w.PutawayTaskAsync(w.S.P.A01);

        // another task's session
        var otherTask = await w.PutawayTaskAsync(w.S.P.A01);
        var ofOther = await w.PutawaySessionAsync(otherTask.Id, otherTask.Lot, w.S.P.A01);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(ofOther)), 422));

        // the bin step's last event Rejected (a bin outside the putaway targets)
        var rejected = await w.PutawaySessionAsync(task.Id, task.Lot, w.S.P.A01);
        var refusedBin = await w.ScanAsync("Putaway", "Location", "NO-SUCH-BIN", task.Id, rejected);
        Assert.Equal("Rejected", Outcome(refusedBin));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(rejected)), 422));

        // a WRONG_LOCATION warning nobody overrode
        var open = Guid.NewGuid();
        await w.ScanAsync("Putaway", "Product", BarcodeScenario.Gs1(lot: task.Lot), task.Id, open);
        await w.ScanAsync("Putaway", "Location", w.S.BinCode(w.S.P.B01), task.Id, open);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.B01, Ref(open), PutawayScenario.Reason), 422));

        // too old (W-2): the newest own event is older than ScanSessionMaxMinutes (30); a fresh scan renews the session
        var old = await w.PutawaySessionAsync(task.Id, task.Lot, w.S.P.A01);
        _factory.BarcodeClock.Advance(TimeSpan.FromMinutes(31));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(old)), 422));
        await w.ScanAsync("Putaway", "Location", w.S.BinCode(w.S.P.A01), task.Id, old);
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(old)), 201);

        // a race leftover (r3 F-11): another user's rejected event in MY valid session — the scan endpoint refuses a foreign session, so only
        // a race can leave one; it is staged as stored and neither validates nor invalidates
        await w.ScanAsync("Putaway", "Location", w.S.BinCode(w.S.P.A01), otherTask.Id, ofOther);
        var leftover = w.S.Scans().Last(e => e["SessionId"].ToString() == ofOther.ToString("D")).DeepClone().AsBsonDocument;
        leftover["_id"] = Guid.NewGuid().ToString("D");
        leftover["UserId"] = w.S.WorkerId.ToString("D");
        leftover["Outcome"] = "Rejected";
        leftover["ReasonCode"] = "UNKNOWN_BARCODE";
        leftover["IdempotencyKey"] = BarcodeScenario.NewKey();
        w.S.Factory.Collection(BarcodeCollections.ScanEvents).InsertOne(leftover);
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(otherTask, w.S.P.A01, Ref(ofOther)), 201);
        Assert.Equal(2, w.Bindings().Count);
    }

    /// <summary>
    /// AC-44 (c), bin equality (r6 F-1) — five cases, each refused WITHOUT consuming the session, and the control confirmation with the same
    /// session then 201. S-44b: bin equality removed → the five refusals are 201, red.
    /// </summary>
    [Fact]
    public async Task AC44c_the_confirmations_bin_must_be_the_bin_the_session_read_five_cases_and_the_session_is_not_consumed()
    {
        var w = await World.CreateAsync(_factory);
        await w.S.PinSetAsync();

        // 1. putaway planned to A-01, A-01 read, confirmed to B-01 with a reason → 422 before the reason rule
        var planned = await w.PutawayTaskAsync(w.S.P.A01);
        var readA = await w.PutawaySessionAsync(planned.Id, planned.Lot, w.S.P.A01);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(planned, w.S.P.B01, Ref(readA), PutawayScenario.Reason), 422));
        // the 422 precedes 400 REASON_REQUIRED
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(planned, w.S.P.B01, Ref(readA)), 422));
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(planned, w.S.P.A01, Ref(readA)), 201);

        // 2. putaway without a suggestion: A-01 read, confirmed to B-01
        var free = await w.PutawayTaskAsync(null);
        var readFree = await w.PutawaySessionAsync(free.Id, free.Lot, w.S.P.A01);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(free, w.S.P.B01, Ref(readFree)), 422));
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(free, w.S.P.A01, Ref(readFree)), 201);

        // 3. putaway: B-01 read and overridden, confirmed to the planned A-01
        var overridden = await w.PutawayTaskAsync(w.S.P.A01);
        var readB = await OverriddenBinSessionAsync(w, overridden);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(overridden, w.S.P.A01, Ref(readB)), 422));
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(overridden, w.S.P.B01, Ref(readB)), 201);

        // 4. count entry: the line is on A-01, B-01 was read
        var lot = w.S.RegisterLot("LOT-BIN4", InDays(400));
        await w.S.ReceiveAsync(4m, lot, w.S.P.A01);
        var (countId, lines) = await w.CountAsync(false, w.S.P.A01, w.S.P.B01);
        var line = World.LineOf(lines, lot);
        var lineRef = line.GetProperty("lineId").GetString();
        var wrongBin = await w.CountSessionAsync(countId, w.S.P.B01, BarcodeScenario.Gs1(lot: "LOT-BIN4"), lineRef);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.RecordAsync(countId, line, Ref(wrongBin)), 422));
        await w.ScanAsync("Count", "Location", w.S.BinCode(w.S.P.A01), countId, wrongBin, lineRef);
        await BarcodeScenario.Expect(w.RecordAsync(countId, line, Ref(wrongBin)), 200);

        // 5. found line: the request names A-01, B-01 was read
        var foundLot = w.S.RegisterLot("LOT-BIN5", InDays(400));
        var foundSession = await w.CountSessionAsync(countId, w.S.P.B01, BarcodeScenario.Gs1(lot: "LOT-BIN5"), null);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.AddLineAsync(countId, w.S.P.A01, foundLot, Ref(foundSession)), 422));
        await BarcodeScenario.Expect(w.AddLineAsync(countId, w.S.P.B01, foundLot, Ref(foundSession)), 201);

        Assert.Equal(5, w.Bindings().Count);
    }

    /// <summary>
    /// AC-44 (d), r9 F-5: a SKU without a master-data GTIN — the product step's Warning PRODUCT_NOT_VERIFIABLE is taken in the putaway, the pick
    /// and the count path; a logistics label (a GS1 string without a product identifier) is Rejected and the confirmation 422.
    /// S-44c: the PRODUCT_NOT_VERIFIABLE exception removed → the putaway and pick cases are 422, red.
    /// </summary>
    [Fact]
    public async Task AC44d_a_gtinless_sku_warning_is_taken_on_three_paths_a_logistics_label_is_not()
    {
        var w = await World.CreateAsync(_factory, gtin: null);
        await w.RequireScanAsync(w.S.Warehouse);

        var task = await w.PutawayTaskAsync(w.S.P.A01);
        var session = Guid.NewGuid();
        var warning = await w.ScanAsync("Putaway", "Product", BarcodeScenario.Gs1(lot: task.Lot), task.Id, session);
        Assert.Equal(("Warning", "PRODUCT_NOT_VERIFIABLE"), (Outcome(warning), Reason(warning)));
        await w.ScanAsync("Putaway", "Location", w.S.BinCode(w.S.P.A01), task.Id, session);
        await BarcodeScenario.Expect(w.ConfirmPutawayAsync(task, w.S.P.A01, Ref(session)), 201);

        var labelTask = await w.PutawayTaskAsync(w.S.P.A01);
        var label = Guid.NewGuid();
        var labelScan = await w.ScanAsync("Putaway", "Product", BarcodeScenario.Gs1(gtin: null, lot: labelTask.Lot), labelTask.Id, label);
        Assert.Equal(("Rejected", "PRODUCT_NOT_VERIFIABLE"), (Outcome(labelScan), Reason(labelScan)));
        await w.ScanAsync("Putaway", "Location", w.S.BinCode(w.S.P.A01), labelTask.Id, label);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.ConfirmPutawayAsync(labelTask, w.S.P.A01, Ref(label)), 422));

        // the count path: the count reads what is on the shelf — the GTIN-less product scan is taken
        var lot = w.S.RegisterLot("LOT-NG4", InDays(400));
        await w.S.ReceiveAsync(4m, lot, w.S.P.B01);
        var (countId, lines) = await w.CountAsync(false, w.S.P.B01);
        var line = Assert.Single(lines);
        var countSession = await w.CountSessionAsync(countId, w.S.P.B01, BarcodeScenario.Gs1(lot: "LOT-NG4"), line.GetProperty("lineId").GetString());
        await BarcodeScenario.Expect(w.RecordAsync(countId, line, Ref(countSession)), 200);
    }

    // ── the pick path ────────────────────────────────────────────────────────────────────────────────────

    private async Task<(World W, OutboundFlow F, JsonElement Task, string LotNumber)> PickWorldAsync(string? gtin = BarcodeScenario.Gtin)
    {
        var os = new OutboundScenario(_factory);
        await os.ReadyAsync();
        var f = new OutboundFlow(os);
        var w = await World.OnAsync(_factory, os.P, gtin);
        // the lot registered with MOD-0174's identity key (what the scan's lot lookup reads)
        var number = "LOT-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var lotId = w.S.RegisterLot(number, InDays(400));
        await os.ReceiveAsync(30, os.A01, lotId.ToString("D"));
        var outbound = await os.CreatedAsync(os.Line(10));
        var task = Assert.Single(await f.PickTasksAsync(OutboundScenario.Id(outbound)));
        return (w, f, task, number);
    }

    private static Task<HttpResponseMessage> ConfirmPickAsync(World w, OutboundFlow f, JsonElement task, string? scanRef)
    {
        var extra = new Dictionary<string, object?>();
        if (scanRef is not null) extra["scanRef"] = scanRef;
        return f.ConfirmAsync(PutawayScenario.TaskId(task), 10m, PutawayScenario.ETagOf(task), extra: extra);
    }

    private static async Task<Guid> PickSessionAsync(World w, JsonElement task, string lot, Guid bin, Guid? session = null, string? gtin = BarcodeScenario.Gtin)
    {
        var id = session ?? Guid.NewGuid();
        var taskId = TaskId(task);
        var location = await w.ScanAsync("Pick", "Location", w.S.BinCode(bin), taskId, id);
        var product = await w.ScanAsync("Pick", "Product", BarcodeScenario.Gs1(gtin: gtin ?? BarcodeScenario.Gtin, lot: lot), taskId, id);
        Assert.True(Outcome(location) == "Accepted", location.GetRawText());
        Assert.True((Outcome(product), Reason(product)) == (gtin is null ? ("Warning", "PRODUCT_NOT_VERIFIABLE") : ("Accepted", null)), product.GetRawText());
        return id;
    }

    /// <summary>S-41b on the pick path; S-42a (the bin step) on the pick path.</summary>
    [Fact]
    public async Task AC41a_AC42_pick_prefixed_refusals_then_required_then_valid_binds_with_the_source_bin()
    {
        var (w, f, task, lot) = await PickWorldAsync();
        var taskId = TaskId(task);

        // setting off, prefixed
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(ConfirmPickAsync(w, f, task, Ref(Guid.NewGuid())), 422));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(ConfirmPickAsync(w, f, task, "scan-session:abc"), 422));
        var wrongBin = Guid.NewGuid();
        var refused = await w.ScanAsync("Pick", "Location", w.S.BinCode(w.S.P.B01), taskId, wrongBin);
        Assert.Equal("Rejected", Outcome(refused));
        await w.ScanAsync("Pick", "Product", BarcodeScenario.Gs1(lot: lot), taskId, wrongBin);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(ConfirmPickAsync(w, f, task, Ref(wrongBin)), 422));

        // scan-required
        await w.RequireScanAsync(w.S.Warehouse);
        Assert.Equal("BARCODE_SESSION_REQUIRED", await Code(ConfirmPickAsync(w, f, task, null), 422));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(ConfirmPickAsync(w, f, task, "SCAN-0001"), 422));
        var productOnly = Guid.NewGuid();
        await w.ScanAsync("Pick", "Product", BarcodeScenario.Gs1(lot: lot), taskId, productOnly);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(ConfirmPickAsync(w, f, task, Ref(productOnly)), 422));
        Assert.Equal(0, w.S.P.TaskEvents(taskId.ToString("D")).Count(e => e["Kind"].AsString == "ConfirmationRecorded"));

        var session = await PickSessionAsync(w, task, lot, w.S.P.A01);
        await BarcodeScenario.Expect(ConfirmPickAsync(w, f, task, Ref(session)), 201);
        var binding = w.Binding(session);
        Assert.Equal(("PickConfirmation", w.S.P.A01.ToString("D")), (binding["TargetKind"].ToString(), binding["LocationId"].ToString()));
    }

    /// <summary>AC-44 (d) on the pick path: the GTIN-less warning is taken. S-44c → 422, red.</summary>
    [Fact]
    public async Task AC44d_pick_a_gtinless_sku_warning_is_taken()
    {
        var (w, f, task, lot) = await PickWorldAsync(gtin: null);
        var session = await PickSessionAsync(w, task, lot, w.S.P.A01, gtin: null);
        Assert.Contains(w.S.Scans(), e => e["SessionId"].ToString() == session.ToString("D") && e["ReasonCode"].ToString() == "PRODUCT_NOT_VERIFIABLE");
        await BarcodeScenario.Expect(ConfirmPickAsync(w, f, task, Ref(session)), 201);
    }

    // ── the count paths (AC-41 (a), AC-42, AC-45, AC-66 (d)) ────────────────────────────────────────────

    /// <summary>S-45: the MOD-0181 gate call removed → the count refusals are 200 / 201, red. S-41b on the two count paths.</summary>
    [Fact]
    public async Task AC41a_AC42_AC45_count_entry_and_found_line_follow_the_same_rules_and_bind_with_the_count()
    {
        var w = await World.CreateAsync(_factory);
        var lot1 = w.S.RegisterLot("LOT-C1", InDays(400));
        var lot2 = w.S.RegisterLot("LOT-C2", InDays(400));
        await w.S.ReceiveAsync(4m, lot1, w.S.P.A01);
        await w.S.ReceiveAsync(4m, lot2, w.S.P.A01);
        var (countId, lines) = await w.CountAsync(true, w.S.P.A01);
        var line1 = World.LineOf(lines, lot1);
        var line2 = World.LineOf(lines, lot2);
        var found = w.S.RegisterLot("LOT-C3", InDays(400));

        // setting off, prefixed
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.RecordAsync(countId, line1, Ref(Guid.NewGuid())), 422));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.RecordAsync(countId, line1, "scan-session:abc"), 422));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.AddLineAsync(countId, w.S.P.A01, found, Ref(Guid.NewGuid())), 422));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.AddLineAsync(countId, w.S.P.A01, found, "scan-session:abc"), 422));

        // scan-required
        await w.RequireScanAsync(w.S.Warehouse);
        Assert.Equal("BARCODE_SESSION_REQUIRED", await Code(w.RecordAsync(countId, line1, null), 422));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.RecordAsync(countId, line1, "SCAN-0001"), 422));
        Assert.Equal("BARCODE_SESSION_REQUIRED", await Code(w.AddLineAsync(countId, w.S.P.A01, found, null), 422));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.AddLineAsync(countId, w.S.P.A01, found, "SCAN-0001"), 422));

        // another line's session (lineRef of line 1, entry on line 2); another user's session
        var ofLine1 = await w.CountSessionAsync(countId, w.S.P.A01, BarcodeScenario.Gs1(lot: "LOT-C1"), line1.GetProperty("lineId").GetString());
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.RecordAsync(countId, line2, Ref(ofLine1)), 422));
        var foreign = Guid.NewGuid();
        await w.ScanAsync("Count", "Location", w.S.BinCode(w.S.P.A01), countId, foreign, token: w.S.Worker);
        await w.ScanAsync("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-C2"), countId, foreign, token: w.S.Worker);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.RecordAsync(countId, line2, Ref(foreign)), 422));

        // valid: the blind answer is the blind answer (no expected quantity)
        var entered = await BarcodeScenario.Expect(w.RecordAsync(countId, line1, Ref(ofLine1)), 200);
        Assert.False(entered.TryGetProperty("expectedQuantity", out _));
        var binding = w.Binding(ofLine1);
        Assert.Equal(("MOD-0181", "CountEntry", countId.ToString("D"), line1.GetProperty("lineId").GetString()),
            (binding["Module"].AsString, binding["TargetKind"].ToString(), binding["TargetId"].ToString(), binding["LineRef"].AsString));

        var foundSession = await w.CountSessionAsync(countId, w.S.P.A01, BarcodeScenario.Gs1(lot: "LOT-C3"), null);
        await BarcodeScenario.Expect(w.AddLineAsync(countId, w.S.P.A01, found, Ref(foundSession)), 201);
        Assert.Equal("CountFoundLine", w.Binding(foundSession)["TargetKind"].ToString());

        // consumed
        var line2Now = World.LineOf(await w.LinesAsync(countId), lot2);
        Assert.Equal("BARCODE_SESSION_CONSUMED", await Code(w.RecordAsync(countId, line2Now, Ref(ofLine1)), 422));
    }

    /// <summary>
    /// AC-45 / AC-66 (d) (r8, r9 F-4): in a count an expired / recalled lot's warning is taken (entry 200); a session whose product step ended
    /// in SERIAL_DUPLICATE or LOT_DATA_MISMATCH is not (422). S-45b: the Count warning exception removed → the expired / recalled entries are
    /// 422, red.
    /// </summary>
    [Fact]
    public async Task AC45_AC66d_count_expired_or_recalled_warning_is_taken_serial_duplicate_and_lot_mismatch_are_not()
    {
        var w = await World.CreateAsync(_factory);
        await w.RequireScanAsync(w.S.Warehouse);
        var lots = w.S.Factory.Database.GetCollection<Lot>(TraceCollections.Lots);
        var expired = w.S.RegisterLot("LOT-E1", InDays(400));
        var recalled = w.S.RegisterLot("LOT-E2", InDays(400));
        var serial = w.S.RegisterLot("LOT-E3", InDays(400));
        await w.S.ReceiveAsync(4m, expired, w.S.P.A01);
        await w.S.ReceiveAsync(4m, recalled, w.S.P.A01);
        await w.S.ReceiveAsync(4m, serial, w.S.P.A01);
        var (countId, lines) = await w.CountAsync(false, w.S.P.A01);
        lots.UpdateOne(l => l.Id == expired, Builders<Lot>.Update.Set(l => l.ExpiryDate, InDays(-1)));
        lots.UpdateOne(l => l.Id == serial, Builders<Lot>.Update.Set(l => l.ExpiryDate, InDays(-1)));
        w.S.P.Recall(recalled.ToString("D"));

        var expiredLine = World.LineOf(lines, expired);
        var expiredSession = await w.CountSessionAsync(countId, w.S.P.A01, BarcodeScenario.Gs1(lot: "LOT-E1"), expiredLine.GetProperty("lineId").GetString());
        Assert.Contains(w.S.Scans(), e => e["SessionId"].ToString() == expiredSession.ToString("D") && e["ReasonCode"].ToString() == "LOT_EXPIRED");
        await BarcodeScenario.Expect(w.RecordAsync(countId, expiredLine, Ref(expiredSession)), 200);

        var recalledLine = World.LineOf(lines, recalled);
        var recalledSession = await w.CountSessionAsync(countId, w.S.P.A01, BarcodeScenario.Gs1(lot: "LOT-E2"), recalledLine.GetProperty("lineId").GetString());
        Assert.Contains(w.S.Scans(), e => e["SessionId"].ToString() == recalledSession.ToString("D") && e["ReasonCode"].ToString() == "LOT_RECALLED");
        await BarcodeScenario.Expect(w.RecordAsync(countId, recalledLine, Ref(recalledSession)), 200);

        // the same serial twice in the session after the expiry warning: SERIAL_DUPLICATE is the product step's last event
        var serialLine = World.LineOf(lines, serial);
        var lineRef = serialLine.GetProperty("lineId").GetString();
        var duplicate = await w.CountSessionAsync(countId, w.S.P.A01, BarcodeScenario.Gs1(lot: "LOT-E3", serial: "SN-D3-01"), lineRef);
        var second = await w.ScanAsync("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-E3", serial: "SN-D3-01"), countId, duplicate, lineRef);
        Assert.Equal("SERIAL_DUPLICATE", Reason(second));
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.RecordAsync(countId, serialLine, Ref(duplicate)), 422));

        // the code's expiry differs from the record: Rejected LOT_DATA_MISMATCH is the last event
        var mismatch = await w.CountSessionAsync(countId, w.S.P.A01,
            BarcodeScenario.Gs1(lot: "LOT-E3", expiryYyMmDd: InDays(30).ToString("yyMMdd", CultureInfo.InvariantCulture)), lineRef);
        Assert.Equal("BARCODE_SESSION_INVALID", await Code(w.RecordAsync(countId, serialLine, Ref(mismatch)), 422));
        Assert.Equal(2, w.Bindings().Count);
    }
}
