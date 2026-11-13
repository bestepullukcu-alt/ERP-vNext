using System.Diagnostics;
using System.Text.Json;
using Diten.InventoryService.Domain.Traceability.Entities;
using Diten.InventoryService.Domain.Warehouse.Enums;
using Diten.InventoryService.Persistence.Barcode;
using Diten.InventoryService.Persistence.Traceability;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.Barcode.BarcodeScanFixtures;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-1 — the scan event API through the REAL host against real MOD-0178 putaway tasks, real MOD-0181 counts and real MOD-0174
/// lots (pack §8.3, §8.4; AC-5, AC-7, AC-9 … AC-17, AC-28 … AC-30). A scan RESULT is always HTTP 201; the outcome is in the body. Every
/// answer is checked against the closed SCAN-BUNDLE draft schema — an <c>expected*</c> member or a quantity would be a contract violation.
/// </summary>
public sealed class BarcodeScanTests : IClassFixture<BarcodeApiFactory>
{
    /// <summary>AC-29: the p95 bound of 200 consecutive scans, in milliseconds (S-29 lowers it to show the bound bites).</summary>
    private const double ScanP95LimitMs = 500;

    private const string OtherGtin = "08699512340414";
    private readonly BarcodeApiFactory _factory;

    public BarcodeScanTests(BarcodeApiFactory factory) => _factory = factory;

    private static DateTimeOffset InDays(int days) => new(DateTime.UtcNow.Date.AddDays(days), TimeSpan.Zero);

    // ── AC-10, AC-11 ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Putaway_scans_are_compared_with_the_tasks_product_lot_and_suggested_bin()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lot = s.RegisterLot("LOT-A1", InDays(400));
        s.RegisterLot("LOT-B2", InDays(400));
        var task = TaskId(await s.PutawayTaskAsync(lot, s.P.A01));
        var session = Guid.NewGuid();
        Dictionary<string, object?> Body(string step, string raw) => s.ScanBody("Putaway", step, raw, task, session);

        // the right product and lot, read from a raw GS1 string with a serial behind a GS separator — stored UNCHANGED
        var raw = BarcodeScenario.Gs1(lot: "LOT-A1", serial: "SN0001");
        var product = await s.ScanAsync(device, Body("Product", raw));
        Assert.Equal("Accepted", Outcome(product));
        Assert.Null(Reason(product));
        Assert.Equal("Gs1", product.GetProperty("parsed").GetProperty("kind").GetString());
        Assert.Equal(BarcodeScenario.Gtin, product.GetProperty("parsed").GetProperty("gtin").GetString());
        Assert.Equal("LOT-A1", product.GetProperty("parsed").GetProperty("lot").GetString());
        Assert.Equal(lot.ToString("D"), product.GetProperty("resolved").GetProperty("lotId").GetString());
        Assert.Equal(s.P.Sku.ToString("D"), product.GetProperty("resolved").GetProperty("skuId").GetString());
        Assert.Contains(BarcodeScenario.Gs, raw);
        Assert.Equal(raw, Assert.Single(s.Scans(), e => e["_id"].ToString() == ScanId(product))["RawValue"].AsString);

        // the suggested bin is accepted; another bin MOD-0178 would take is the ONE overridable result of v1
        var suggested = await s.ScanAsync(device, Body("Location", s.BinCode(s.P.A01)));
        Assert.Equal("Accepted", Outcome(suggested));
        Assert.Equal(s.P.A01.ToString("D"), suggested.GetProperty("resolved").GetProperty("locationId").GetString());
        var other = await s.ScanAsync(device, Body("Location", s.BinCode(s.P.B01)));
        Assert.Equal(("Warning", "WRONG_LOCATION", true), (Outcome(other), Reason(other), Overridable(other)));

        // a bin MOD-0178's target rules refuse (the receiving bin, also the task's source) is rejected and can not be overridden
        var refused = await s.ScanAsync(device, Body("Location", s.BinCode(s.P.R01)));
        Assert.Equal(("Rejected", "WRONG_LOCATION", false), (Outcome(refused), Reason(refused), Overridable(refused)));

        // another lot is rejected in every context and never overridable (Q-3); another product is the wrong product
        var otherLot = await s.ScanAsync(device, Body("Product", BarcodeScenario.Gs1(lot: "LOT-B2")));
        Assert.Equal(("Rejected", "DIFFERENT_LOT", false), (Outcome(otherLot), Reason(otherLot), Overridable(otherLot)));
        var otherProduct = await s.ScanAsync(device, Body("Product", BarcodeScenario.Gs1(OtherGtin, "LOT-A1")));
        Assert.Equal(("Rejected", "WRONG_PRODUCT", false), (Outcome(otherProduct), Reason(otherProduct), Overridable(otherProduct)));

        // a plain lot barcode on the Lot step resolves inside the task's SKU; an unknown code does not resolve
        var lotOnly = await s.ScanAsync(device, Body("Lot", "lot-a1"));
        Assert.Equal("Accepted", Outcome(lotOnly));
        Assert.Equal("Plain", lotOnly.GetProperty("parsed").GetProperty("kind").GetString());
        var unknown = await s.ScanAsync(device, Body("Location", "YOK-999"));
        Assert.Equal(("Rejected", "UNKNOWN_BARCODE"), (Outcome(unknown), Reason(unknown)));

        // every scan is one insert-only event and one central record; the scans also are the device's sign of life
        Assert.Equal(8, s.Scans().Count);
        Assert.Equal(8, s.CentralRows("RecordScanCommand").Count);
        Assert.All(s.Scans(), e => Assert.Equal(0, e["Version"].AsInt32));
        Assert.True((await s.DeviceAsync(device.Id)).TryGetProperty("lastSeenAt", out _));
    }

    [Fact]
    public async Task A_putaway_task_without_a_suggestion_accepts_a_bin_the_target_rules_take_and_rejects_any_other()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var task = TaskId(await s.PutawayTaskAsync(s.RegisterLot("LOT-NS", InDays(400)), null));

        var fine = await s.ScanAsync(device, s.ScanBody("Putaway", "Location", s.BinCode(s.P.A01), task));
        Assert.Equal(("Accepted", false), (Outcome(fine), Overridable(fine)));

        // without a suggestion there is no overridable warning: the refused bin is rejected for good
        var refused = await s.ScanAsync(device, s.ScanBody("Putaway", "Location", s.BinCode(s.P.R01), task));
        Assert.Equal(("Rejected", "WRONG_LOCATION", false), (Outcome(refused), Reason(refused), Overridable(refused)));
    }

    [Fact]
    public async Task A_product_without_a_master_gtin_is_a_warning_and_a_label_without_a_product_identifier_is_never_accepted()
    {
        var s = new BarcodeScenario(_factory, gtin: null);
        var device = await s.ActiveDeviceAsync();
        var lot = s.RegisterLot("LOT-NG", InDays(400));
        var task = TaskId(await s.PutawayTaskAsync(lot, s.P.A01));

        // (01) was read but the SKU has no GTIN in the master data: information, not overridable
        var warning = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-NG"), task));
        Assert.Equal(("Warning", "PRODUCT_NOT_VERIFIABLE", false), (Outcome(warning), Reason(warning), Overridable(warning)));

        // a GS1 string with the expected lot but NO product identifier: rejected with the same code — never accepted
        var label = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(gtin: null, lot: "LOT-NG"), task), token: s.Worker);
        Assert.Equal(("Rejected", "PRODUCT_NOT_VERIFIABLE", false), (Outcome(label), Reason(label), Overridable(label)));
    }

    // ── AC-13 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_recalled_lot_an_expired_lot_and_a_code_whose_expiry_differs_from_the_record_are_rejected_and_never_overridable()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lots = s.Factory.Database.GetCollection<Lot>(TraceCollections.Lots);

        var recalled = s.RegisterLot("LOT-RC", InDays(400));
        var recalledTask = TaskId(await s.PutawayTaskAsync(recalled, s.P.A01));
        s.P.Recall(recalled.ToString("D"));
        var a = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-RC"), recalledTask));
        Assert.Equal(("Rejected", "LOT_RECALLED", false), (Outcome(a), Reason(a), Overridable(a)));

        var expired = s.RegisterLot("LOT-EX", InDays(400));
        var expiredTask = TaskId(await s.PutawayTaskAsync(expired, s.P.A01));
        lots.UpdateOne(l => l.Id == expired, Builders<Lot>.Update.Set(l => l.ExpiryDate, InDays(-1)));
        var b = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-EX"), expiredTask));
        Assert.Equal(("Rejected", "LOT_EXPIRED", false), (Outcome(b), Reason(b), Overridable(b)));

        var dated = s.RegisterLot("LOT-DT", new DateTimeOffset(2031, 6, 30, 0, 0, 0, TimeSpan.Zero));
        var datedTask = TaskId(await s.PutawayTaskAsync(dated, s.P.A01));
        var same = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-DT", expiryYyMmDd: "310630"), datedTask));
        Assert.Equal("Accepted", Outcome(same));
        Assert.Equal("2031-06-30", same.GetProperty("parsed").GetProperty("expiry").GetString());
        var c = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-DT", expiryYyMmDd: "310531"), datedTask));
        Assert.Equal(("Rejected", "LOT_DATA_MISMATCH", false), (Outcome(c), Reason(c), Overridable(c)));
    }

    // ── AC-12, AC-15 ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Pick_scans_reject_another_bin_and_another_lot_and_none_is_overridable()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lot = s.RegisterLot("LOT-PK", InDays(400));
        s.RegisterLot("LOT-PX", InDays(400));
        var task = s.SeedPickTask(lot, s.P.A01);
        var session = Guid.NewGuid();
        Dictionary<string, object?> Body(string step, string raw) => s.ScanBody("Pick", step, raw, task, session);

        Assert.Equal("Accepted", Outcome(await s.ScanAsync(device, Body("Location", s.BinCode(s.P.A01)))));
        var bin = await BarcodeScenario.Expect(s.ScanRaw(device, Body("Location", s.BinCode(s.P.B01)), language: "tr"), 201);
        Assert.Equal(("Rejected", "WRONG_LOCATION", false), (Outcome(bin), Reason(bin), Overridable(bin)));
        Assert.Contains("Sorumluya", bin.GetProperty("message").GetString(), StringComparison.Ordinal);
        var otherLot = await s.ScanAsync(device, Body("Product", BarcodeScenario.Gs1(lot: "LOT-PX")));
        Assert.Equal(("Rejected", "DIFFERENT_LOT", false), (Outcome(otherLot), Reason(otherLot), Overridable(otherLot)));
        Assert.Equal("Accepted", Outcome(await s.ScanAsync(device, Body("Product", BarcodeScenario.Gs1(lot: "LOT-PK")))));

        // AC-15: the same serial a second time in the session is a warning that cannot be overridden; another session starts fresh
        Assert.Equal("Accepted", Outcome(await s.ScanAsync(device, Body("Serial", "SN-778899"))));
        var again = await s.ScanAsync(device, Body("Serial", "sn-778899"));
        Assert.Equal(("Warning", "SERIAL_DUPLICATE", false), (Outcome(again), Reason(again), Overridable(again)));
        Assert.Equal("Accepted", Outcome(await s.ScanAsync(device, s.ScanBody("Pick", "Serial", "SN-778899", task))));

        // a finished task is a closed context; a step that is not the context's is a shape error
        var done = s.SeedPickTask(lot, s.P.A01, WarehouseTaskStatus.Completed);
        var closed = await s.ScanAsync(device, s.ScanBody("Pick", "Location", s.BinCode(s.P.A01), done));
        Assert.Equal(("Rejected", "CONTEXT_CLOSED"), (Outcome(closed), Reason(closed)));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.ScanRaw(device, s.ScanBody("Putaway", "Serial", "X1", task)), 400));

        // Pack: the outbound's picked allocation is this lot — another lot is rejected
        var outbound = s.SeedPickedOutbound(lot);
        Assert.Equal("Accepted", Outcome(await s.ScanAsync(device, s.ScanBody("Pack", "Product", BarcodeScenario.Gs1(lot: "LOT-PK"), outbound))));
        var packed = await s.ScanAsync(device, s.ScanBody("Pack", "Product", BarcodeScenario.Gs1(lot: "LOT-PX"), outbound));
        Assert.Equal(("Rejected", "DIFFERENT_LOT", false), (Outcome(packed), Reason(packed), Overridable(packed)));
    }

    // ── AC-14, AC-16 ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_blind_count_scan_gives_no_expected_value_and_a_query_hides_every_quantity_a_blind_bin_takes_part_in()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lot = s.RegisterLot("LOT-CN", InDays(400));
        s.RegisterLot("LOT-FS", InDays(400));
        await s.ReceiveAsync(7m, lot, s.P.A01);
        await s.ReceiveAsync(3m, lot, s.P.B01);

        // "what is this?" before any count: the bin's and the lot's buckets with their quantities
        var binBefore = await s.ScanAsync(device, s.ScanBody("Query", "Location", s.BinCode(s.P.A01)));
        Assert.Equal("7.000", Assert.Single(binBefore.GetProperty("query").GetProperty("buckets").EnumerateArray()).GetProperty("quantity").GetString());
        var lotBefore = await s.ScanAsync(device, s.ScanBody("Query", "Lot", "LOT-CN"));
        Assert.Equal("Lot", lotBefore.GetProperty("query").GetProperty("kind").GetString());
        Assert.Equal("10.000", Assert.Single(lotBefore.GetProperty("query").GetProperty("buckets").EnumerateArray()).GetProperty("quantity").GetString());
        Assert.False(lotBefore.GetProperty("query").GetProperty("recalled").GetBoolean());

        // a BLIND count of bin A-01 only, through MOD-0181's own endpoints
        var count = await s.ReleasedCountAsync(blind: true, s.P.A01);
        var session = Guid.NewGuid();
        Dictionary<string, object?> Body(string step, string raw) => s.ScanBody("Count", step, raw, CountId(count), session);

        Assert.Equal("Accepted", Outcome(await s.ScanAsync(device, Body("Location", s.BinCode(s.P.A01)))));
        var outside = await s.ScanAsync(device, Body("Location", s.BinCode(s.P.B01)));
        Assert.Equal(("Rejected", "WRONG_LOCATION", false), (Outcome(outside), Reason(outside), Overridable(outside)));
        var onLine = await s.ScanAsync(device, Body("Product", BarcodeScenario.Gs1(lot: "LOT-CN")));
        Assert.Equal("Accepted", Outcome(onLine));
        Assert.False(onLine.TryGetProperty("foundStock", out _));
        var found = await s.ScanAsync(device, Body("Product", BarcodeScenario.Gs1(lot: "LOT-FS")));
        Assert.Equal("Accepted", Outcome(found));
        Assert.True(found.GetProperty("foundStock").GetBoolean());

        // AC-14: no answer and no stored event of the count carries an expected value or a quantity
        foreach (var answer in new[] { onLine, found, outside })
        {
            Assert.DoesNotContain("expected", answer.GetRawText(), StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("quantity", answer.GetRawText(), StringComparison.OrdinalIgnoreCase);
        }

        Assert.All(s.Scans(), e =>
        {
            Assert.DoesNotContain("Expected", e.ToJson(), StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("7.000", e["ResponseBody"].AsString, StringComparison.Ordinal);
        });

        // AC-16: the blind bin shows no quantity …
        var binBlind = await s.ScanAsync(device, s.ScanBody("Query", "Location", s.BinCode(s.P.A01)));
        Assert.True(binBlind.GetProperty("query").GetProperty("quantitiesHidden").GetBoolean());
        Assert.False(binBlind.GetProperty("query").TryGetProperty("buckets", out _));
        // … and the lot's warehouse total is hidden WHOLLY (the open bin is not left out to show the other 3)
        var lotBlind = await s.ScanAsync(device, s.ScanBody("Query", "Lot", "LOT-CN"));
        Assert.Equal("BLIND_COUNT_OPEN", lotBlind.GetProperty("query").GetProperty("hiddenReason").GetString());
        Assert.False(lotBlind.GetProperty("query").TryGetProperty("buckets", out _));
        Assert.DoesNotContain("3.000", lotBlind.GetRawText(), StringComparison.Ordinal);
        // a bin that is not counted keeps its quantity
        var binB = await s.ScanAsync(device, s.ScanBody("Query", "Location", s.BinCode(s.P.B01)));
        Assert.Equal("3.000", Assert.Single(binB.GetProperty("query").GetProperty("buckets").EnumerateArray()).GetProperty("quantity").GetString());

        // the count ends → the same queries show the quantities again
        await s.CancelCountAsync(count);
        var lotAfter = await s.ScanAsync(device, s.ScanBody("Query", "Lot", "LOT-CN"));
        Assert.Equal("10.000", Assert.Single(lotAfter.GetProperty("query").GetProperty("buckets").EnumerateArray()).GetProperty("quantity").GetString());
        Assert.False(lotAfter.GetProperty("query").TryGetProperty("quantitiesHidden", out _));
        var ended = await s.ScanAsync(device, Body("Location", s.BinCode(s.P.A01)));
        Assert.Equal(("Rejected", "CONTEXT_CLOSED"), (Outcome(ended), Reason(ended)));
    }

    // ── CT FIX-01: owner decision 2026-11-13 — a count takes an expired / recalled lot with a warning ─────

    [Fact]
    public async Task FIX01_a_count_takes_an_expired_or_recalled_lot_with_a_warning_and_a_pick_still_rejects_it()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lots = s.Factory.Database.GetCollection<Lot>(TraceCollections.Lots);
        var expired = s.RegisterLot("LOT-CX", InDays(400));
        var recalled = s.RegisterLot("LOT-CR", InDays(400));
        await s.ReceiveAsync(4m, expired, s.P.A01);
        var count = await s.ReleasedCountAsync(blind: false, s.P.A01);
        lots.UpdateOne(l => l.Id == expired, Builders<Lot>.Update.Set(l => l.ExpiryDate, InDays(-1)));
        s.P.Recall(recalled.ToString("D"));
        var session = Guid.NewGuid();

        // Count: the scan is TAKEN (not rejected) and carries the code as a warning; it cannot be overridden
        var onLine = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-CX"), CountId(count), session));
        Assert.Equal(("Warning", "LOT_EXPIRED", false), (Outcome(onLine), Reason(onLine), Overridable(onLine)));
        Assert.False(onLine.TryGetProperty("foundStock", out _));
        Assert.Equal(expired.ToString("D"), onLine.GetProperty("resolved").GetProperty("lotId").GetString());
        // a recalled lot that is on no line: taken with the warning AND marked as found stock
        var found = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-CR"), CountId(count), session));
        Assert.Equal(("Warning", "LOT_RECALLED", false), (Outcome(found), Reason(found), Overridable(found)));
        Assert.True(found.GetProperty("foundStock").GetBoolean());

        // Pick (and Putaway, Pack): the same lots are rejected as before
        var pickExpired = await s.ScanAsync(device, s.ScanBody("Pick", "Product", BarcodeScenario.Gs1(lot: "LOT-CX"), s.SeedPickTask(expired, s.P.A01)));
        Assert.Equal(("Rejected", "LOT_EXPIRED", false), (Outcome(pickExpired), Reason(pickExpired), Overridable(pickExpired)));
        var pickRecalled = await s.ScanAsync(device, s.ScanBody("Pick", "Product", BarcodeScenario.Gs1(lot: "LOT-CR"), s.SeedPickTask(recalled, s.P.A01)));
        Assert.Equal(("Rejected", "LOT_RECALLED", false), (Outcome(pickRecalled), Reason(pickRecalled), Overridable(pickRecalled)));
        var packed = await s.ScanAsync(device, s.ScanBody("Pack", "Product", BarcodeScenario.Gs1(lot: "LOT-CX"), s.SeedPickedOutbound(expired)));
        Assert.Equal(("Rejected", "LOT_EXPIRED"), (Outcome(packed), Reason(packed)));
    }

    // ── CT FIX-01 (6): owner decision 2026-11-13 — skuName is the SKU's own name ──────────────────────────

    [Fact]
    public async Task FIX01_the_resolved_sku_name_is_the_skus_own_name_not_the_products()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lot = s.RegisterLot("LOT-NM", InDays(400));
        var task = TaskId(await s.PutawayTaskAsync(lot, s.P.A01));

        // no SKU name published: the member is not written (the product's name is not a stand-in)
        _factory.Products.SetDisplay(s.P.Item, "ITM-0182", "Parasetamol");
        var unnamed = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-NM"), task));
        Assert.Equal("Accepted", Outcome(unnamed));
        Assert.False(unnamed.GetProperty("resolved").TryGetProperty("skuName", out _));

        // the SKU has its own name, different from the product's
        _factory.Products.SetDisplay(s.P.Sku, "SKU-0182-20", "Parasetamol 500 mg 20 tablet");
        var named = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-NM"), task));
        Assert.Equal("Parasetamol 500 mg 20 tablet", named.GetProperty("resolved").GetProperty("skuName").GetString());
        Assert.Equal("SKU-0182-20", named.GetProperty("resolved").GetProperty("skuCode").GetString());
        // … and it is what the event keeps
        var stored = Assert.Single(s.Scans(), e => e["_id"].ToString() == ScanId(named));
        Assert.Equal("Parasetamol 500 mg 20 tablet", stored["Resolved"]["SkuName"].AsString);
    }

    // ── AC-7 ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task The_device_gate_refuses_an_unknown_device_or_a_wrong_key_and_writes_a_pending_or_blocked_devices_scan_as_rejected()
    {
        var s = new BarcodeScenario(_factory);
        var active = await s.ActiveDeviceAsync();
        var body = s.ScanBody("Query", "Location", s.BinCode(s.P.A01));

        // no header, an unknown device, a wrong key: 403 and NOTHING is written
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(s.ScanRaw(null, body), 403));
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(s.ScanRaw(active with { Id = Guid.NewGuid().ToString("D") }, body), 403));
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(s.ScanRaw(active with { Key = Application.Features.Barcode.Services.BarcodeSecrets.New() }, body), 403));
        // the gate answers before the shape: a broken body from an unknown device is still 403
        Assert.Equal("BARCODE_DEVICE_KEY_INVALID", await BarcodeScenario.ErrorCode(
            s.Send(HttpMethod.Post, "/api/warehouse/barcode/scans", new { nope = true }, "k-12345678", null, s.Worker, active with { Key = "x" }), 403));
        Assert.Empty(s.Scans());
        Assert.Empty(s.CentralRows("RecordScanCommand"));

        // a Pending device's scan IS written — rejected
        var pending = await s.RegisteredAsync();
        var p = await s.ScanAsync(pending, body);
        Assert.Equal(("Rejected", "DEVICE_PENDING", false), (Outcome(p), Reason(p), Overridable(p)));

        // a device bound to another warehouse
        var elsewhere = await s.ActiveDeviceAsync(s.Warehouse2);
        var w = await s.ScanAsync(elsewhere, body);
        Assert.Equal(("Rejected", "DEVICE_WRONG_WAREHOUSE"), (Outcome(w), Reason(w)));

        // a Blocked device's scan is written too — rejected, with the reason
        Assert.Equal("Accepted", Outcome(await s.ScanAsync(active, body)));
        await s.BlockAsync(active);
        var b = await s.ScanAsync(active, body);
        Assert.Equal(("Rejected", "DEVICE_BLOCKED"), (Outcome(b), Reason(b)));

        Assert.Equal(4, s.Scans().Count);
        Assert.Equal(4, s.CentralRows("RecordScanCommand").Count);
    }

    // ── AC-9 ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_scan_replay_returns_the_first_answer_before_the_device_state_and_a_session_belongs_to_its_first_user()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var task = TaskId(await s.PutawayTaskAsync(s.RegisterLot("LOT-ID", InDays(400)), s.P.A01));
        var session = Guid.NewGuid();
        var body = s.ScanBody("Putaway", "Location", s.BinCode(s.P.A01), task, session);
        var key = BarcodeScenario.NewKey();

        var first = await s.ScanAsync(device, body, key);
        var transactions = 0;
        _factory.BeforeBarcodeTransaction[s.Tenant] = () =>
        {
            Interlocked.Increment(ref transactions);
            return Task.CompletedTask;
        };
        var replay = await s.ScanAsync(device, body, key);
        Assert.Equal(0, transactions); // the key answered before anything was written
        Assert.Equal(ScanId(first), ScanId(replay));
        Assert.Equal(first.GetRawText(), replay.GetRawText());
        Assert.Single(s.Scans());
        Assert.Single(s.CentralRows("RecordScanCommand"));

        // a replay in another language: the same event, the message in the language of THIS request (CT decision 2026-11-13)
        var turkish = await BarcodeScenario.Expect(s.ScanRaw(device, body, key, language: "tr"), 201);
        Assert.Equal(ScanId(first), ScanId(turkish));
        Assert.Equal("Kabul edildi.", turkish.GetProperty("message").GetString());
        Assert.Equal("Accepted.", first.GetProperty("message").GetString());

        // the same key with another body is refused; the key is per user
        var other = new Dictionary<string, object?>(body) { ["rawValue"] = s.BinCode(s.P.B01) };
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await BarcodeScenario.ErrorCode(s.ScanRaw(device, other, key), 400));

        // the device is blocked AFTER the first request: the replay is still the first answer — no DEVICE_BLOCKED event is written
        await s.BlockAsync(device);
        transactions = 0;
        var afterBlock = await s.ScanAsync(device, body, key);
        Assert.Equal(first.GetRawText(), afterBlock.GetRawText());
        Assert.Equal(0, transactions); // the key answers BEFORE the device's state: no rejected event is even attempted
        _factory.BeforeBarcodeTransaction.TryRemove(s.Tenant, out _);
        Assert.Single(s.Scans());
        Assert.DoesNotContain(s.Scans(), e => e["ReasonCode"] == "DEVICE_BLOCKED");

        // another user may not write into the worker's session
        var second = await s.ActiveDeviceAsync();
        var intruder = s.TokenFor(Guid.NewGuid(), [BarcodeScenario.ScansCreate], "Baska Kullanici");
        Assert.Equal("BARCODE_SESSION_INVALID", await BarcodeScenario.ErrorCode(s.ScanRaw(second, body, token: intruder), 422));
        Assert.Single(s.Scans());
        // the owner still can
        Assert.Equal("Accepted", Outcome(await s.ScanAsync(second, body)));
    }

    // ── AC-5, AC-4 (context), AC-10 (unreadable), AC-17 ───────────────────────────────────────────────────

    [Fact]
    public async Task Scope_members_are_refused_another_companys_work_does_not_exist_and_a_manual_entry_needs_its_reason()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var task = TaskId(await s.PutawayTaskAsync(s.RegisterLot("LOT-SC", InDays(400)), s.P.A01));
        var body = s.ScanBody("Putaway", "Location", s.BinCode(s.P.A01), task);

        // AC-5: tenantId / legalEntityId in the body (also nested) or in the query → 400, nothing written
        var scoped = await BarcodeScenario.Expect(s.ScanRaw(device, new(body) { ["tenantId"] = s.Tenant.ToString("D") }), 400);
        Assert.Equal("INVALID_REQUEST", scoped.GetProperty("error").GetProperty("code").GetString());
        Assert.Contains("the scope comes from the token", scoped.GetProperty("error").GetProperty("message").GetString(), StringComparison.Ordinal);
        var nested = new Dictionary<string, object?>(body)
        {
            ["context"] = new Dictionary<string, object?> { ["kind"] = "Putaway", ["step"] = "Location", ["refId"] = task.ToString("D"), ["legalEntityId"] = s.LegalEntity.ToString("D") }
        };
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.ScanRaw(device, nested), 400));
        using (var query = await s.GetAsync($"/api/warehouse/barcode/scan-events?warehouseId={s.Warehouse:D}&tenantId={s.Tenant:D}")) Assert.Equal(400, (int)query.StatusCode);
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(
            s.Post("/api/warehouse/barcode/devices", new(s.DeviceBody()) { ["legalEntityId"] = s.LegalEntity.ToString("D") }), 400));

        // an unknown work, a work of another warehouse and ANOTHER TENANT's task: 404, no event
        Assert.Equal("BARCODE_CONTEXT_NOT_FOUND", await BarcodeScenario.ErrorCode(s.ScanRaw(device, s.ScanBody("Putaway", "Location", "X", Guid.NewGuid())), 404));
        Assert.Equal("BARCODE_CONTEXT_NOT_FOUND", await BarcodeScenario.ErrorCode(
            s.ScanRaw(device, s.ScanBody("Putaway", "Location", "X", task, warehouse: s.Warehouse2)), 404));
        var foreign = new BarcodeScenario(_factory);
        var foreignTask = TaskId(await foreign.PutawayTaskAsync(foreign.RegisterLot("LOT-FR", InDays(400)), foreign.P.A01));
        Assert.Equal("BARCODE_CONTEXT_NOT_FOUND", await BarcodeScenario.ErrorCode(s.ScanRaw(device, s.ScanBody("Putaway", "Location", "X", foreignTask)), 404));
        // … and another COMPANY's task of the same tenant
        var otherCompany = Guid.NewGuid();
        var companyTask = s.SeedPickTask(Guid.NewGuid(), s.P.A01, legalEntity: otherCompany);
        Assert.Equal("BARCODE_CONTEXT_NOT_FOUND", await BarcodeScenario.ErrorCode(s.ScanRaw(device, s.ScanBody("Pick", "Location", "X", companyTask)), 404));
        // a Query's warehouse that is unknown or another company's: 422 UNKNOWN_LOCATION (CT decision 2026-11-13) — no event
        Assert.Equal("UNKNOWN_LOCATION", await BarcodeScenario.ErrorCode(s.ScanRaw(device, s.ScanBody("Query", "Location", "X", warehouse: Guid.NewGuid())), 422));
        Assert.Equal("UNKNOWN_LOCATION", await BarcodeScenario.ErrorCode(s.ScanRaw(device, s.ScanBody("Query", "Location", "X", warehouse: foreign.Warehouse)), 422));
        // a path id that is not a uuid matches no operation: 404 (the body is recorded for the draft)
        using (var malformed = await s.GetAsync("/api/warehouse/barcode/devices/not-a-uuid"))
        {
            Assert.Equal(404, (int)malformed.StatusCode);
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "mod0182-dl1-nonguid-404.txt"), await malformed.Content.ReadAsStringAsync());
        }

        Assert.Empty(s.Scans());

        // AC-10: a GS1-shaped value the parser refuses is a rejected UNREADABLE scan; the raw value is kept as it came
        var broken = "]d2" + "99ABC" + BarcodeScenario.Gs;
        var unreadable = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", broken, task));
        Assert.Equal(("Rejected", "UNREADABLE"), (Outcome(unreadable), Reason(unreadable)));
        Assert.Equal(broken, Assert.Single(s.Scans())["RawValue"].AsString);
        // any other control character is a shape error
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.ScanRaw(device, s.ScanBody("Putaway", "Product", "AB\u0007CD", task)), 400));

        // AC-17: a typed-in value needs a reason; Other needs an explanation; then it is verified like any scan
        var manual = s.ScanBody("Putaway", "Location", s.BinCode(s.P.A01), task, source: "Manual");
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.ScanRaw(device, manual), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(
            s.ScanRaw(device, new(manual) { ["manual"] = new Dictionary<string, object?> { ["reasonCode"] = "Other" } }), 400));
        var typed = await s.ScanAsync(device, new(manual) { ["manual"] = new Dictionary<string, object?> { ["reasonCode"] = "DamagedBarcode" } });
        Assert.Equal("Accepted", Outcome(typed));

        // the monitor: the manual event is marked, the list is one warehouse's, the cards count at read time
        var list = await BarcodeScenario.Expect(s.GetAsync($"/api/warehouse/barcode/scan-events?warehouseId={s.Warehouse:D}&manual=true"), 200);
        var row = Assert.Single(list.GetProperty("items").EnumerateArray());
        Assert.Equal("DamagedBarcode", row.GetProperty("manual").GetProperty("reasonCode").GetString());
        Assert.Equal("Ayse Calisan", row.GetProperty("userName").GetString());
        var detail = await BarcodeScenario.Expect(s.GetAsync($"/api/warehouse/barcode/scan-events/{ScanId(typed)}"), 200);
        Assert.Empty(detail.GetProperty("overrideAttempts").EnumerateArray());
        var cards = await BarcodeScenario.Expect(s.GetAsync($"/api/warehouse/barcode/scan-events/dashboard?warehouseId={s.Warehouse:D}"), 200);
        Assert.Equal((2, 1, 1), (cards.GetProperty("scanCount").GetInt32(), cards.GetProperty("rejectedCount").GetInt32(), cards.GetProperty("manualCount").GetInt32()));
        Assert.Equal(50.0m, cards.GetProperty("rejectRatePercent").GetDecimal());
        Assert.Equal("UNREADABLE", cards.GetProperty("topRejectReason").GetString());
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.GetAsync("/api/warehouse/barcode/scan-events"), 400));
        Assert.Equal("BARCODE_SCAN_NOT_FOUND", await BarcodeScenario.ErrorCode(foreign.GetAsync($"/api/warehouse/barcode/scan-events/{ScanId(typed)}"), 404));
    }

    // ── AC-28 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("en", "Unknown barcode.")]
    [InlineData("tr-TR,tr;q=0.9", "Bilinmeyen barkod.")]
    [InlineData("fr", "Code-barres inconnu.")]
    [InlineData("es", "Código de barras desconocido.")]
    [InlineData("zh-CN", "未知条码。")]
    [InlineData("ar", "رمز شريطي غير معروف.")]
    [InlineData("ru", "Неизвестный штрихкод.")]
    [InlineData("de", "Unknown barcode.")]
    public async Task The_scan_message_follows_the_accept_language_in_seven_languages_and_falls_back_to_english(string language, string expected)
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();

        var scan = await BarcodeScenario.Expect(s.ScanRaw(device, s.ScanBody("Query", "Location", "YOK-1"), language: language), 201);

        Assert.Equal(expected, scan.GetProperty("message").GetString());
    }

    [Fact]
    public async Task An_http_error_message_follows_the_accept_language()
    {
        var s = new BarcodeScenario(_factory);

        var tr = await BarcodeScenario.Expect(s.GetAsync($"/api/warehouse/barcode/devices/{Guid.NewGuid():D}", language: "tr"), 404);
        var en = await BarcodeScenario.Expect(s.GetAsync($"/api/warehouse/barcode/devices/{Guid.NewGuid():D}"), 404);

        Assert.Equal("Cihaz bulunamadı.", tr.GetProperty("error").GetProperty("message").GetString());
        Assert.Equal("Device not found.", en.GetProperty("error").GetProperty("message").GetString());
    }

    // ── AC-30 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_dependency_that_cannot_be_read_is_503_with_no_event_and_no_central_record()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lot = s.RegisterLot("LOT-DN", InDays(400));
        var task = TaskId(await s.PutawayTaskAsync(lot, s.P.A01));

        // MOD-0178 / LOCATION reads are down
        _factory.ContextDown[s.Tenant] = true;
        try
        {
            Assert.Equal("BARCODE_INVENTORY_UNAVAILABLE", await BarcodeScenario.ErrorCode(s.ScanRaw(device, s.ScanBody("Putaway", "Location", s.BinCode(s.P.A01), task)), 503));
        }
        finally
        {
            _factory.ContextDown.TryRemove(s.Tenant, out _);
        }

        // PRODUCT-MASTER is down (the SKU's GTIN cannot be read)
        _factory.Skus.MarkUnavailable(s.P.Sku);
        Assert.Equal("BARCODE_INVENTORY_UNAVAILABLE", await BarcodeScenario.ErrorCode(
            s.ScanRaw(device, s.ScanBody("Putaway", "Product", BarcodeScenario.Gs1(lot: "LOT-DN"), task)), 503));

        Assert.Empty(s.Scans());
        Assert.Empty(s.CentralRows("RecordScanCommand"));
    }

    // ── AC-29 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Two_hundred_consecutive_scans_stay_under_the_p95_bound()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var task = TaskId(await s.PutawayTaskAsync(s.RegisterLot("LOT-PF", InDays(400)), s.P.A01));
        var code = s.BinCode(s.P.A01);
        for (var i = 0; i < 10; i++) await s.ScanAsync(device, s.ScanBody("Putaway", "Location", code, task)); // warm-up, not measured

        var timings = new List<double>(200);
        for (var i = 0; i < 200; i++)
        {
            var body = s.ScanBody("Putaway", "Location", code, task);
            var watch = Stopwatch.StartNew();
            await s.ScanAsync(device, body);
            timings.Add(watch.Elapsed.TotalMilliseconds);
        }

        timings.Sort();
        var p95 = timings[(int)Math.Ceiling(timings.Count * 0.95) - 1];
        BarcodePerformance.LastScanP95Ms = p95;
        File.WriteAllText(Path.Combine(Path.GetTempPath(), "mod0182-dl1-scan-p95.txt"), $"p95={p95:F1} ms; median={timings[100]:F1} ms; max={timings[^1]:F1} ms; n={timings.Count}");
        Assert.True(p95 <= ScanP95LimitMs, $"POST /barcode/scans p95 = {p95:F1} ms over 200 scans (limit {ScanP95LimitMs} ms; median {timings[100]:F1} ms)");
        Assert.Equal(210, s.Scans().Count);
    }
}

/// <summary>The AC-29 measurement, kept for the acceptance record (the test writes it to the test output through its assertion message).</summary>
public static class BarcodePerformance
{
    public static double LastScanP95Ms { get; set; }
}
