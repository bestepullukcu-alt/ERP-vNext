using Diten.InventoryService.Domain.Traceability.Entities;
using Diten.InventoryService.Persistence.Traceability;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.Barcode.BarcodeScanFixtures;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-3 — r9 F-4 (owner decision 2026-11-14, <c>222446efe</c>; pack §8.3, §8.4; AC-66 (a)–(c)) through the REAL <c>POST /barcode/scans</c>:
/// in a COUNT the expired / recalled lot warning no longer ends the evaluation — the code-vs-record expiry check and the serial check still
/// run and their code replaces the warning. Putaway / Pick / Pack keep the binding order (the lot gate rejects first). The gate side of
/// AC-66 (d) is in <c>BarcodeSessionGateTests</c>.
/// </summary>
public sealed class BarcodeCountWarningTests : IClassFixture<BarcodeApiFactory>
{
    private readonly BarcodeApiFactory _factory;

    public BarcodeCountWarningTests(BarcodeApiFactory factory) => _factory = factory;

    private static DateTimeOffset InDays(int days) => new(DateTime.UtcNow.Date.AddDays(days), TimeSpan.Zero);

    private static string YyMmDd(DateTimeOffset date) => date.ToString("yyMMdd", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>S-66a: the early return on a Count warning (ScanVerifier, the DL-1 form) → LOT_EXPIRED / LOT_RECALLED come back, red.</summary>
    [Fact]
    public async Task AC66a_a_count_warning_lot_whose_code_expiry_differs_from_the_record_is_rejected_LOT_DATA_MISMATCH()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lots = s.Factory.Database.GetCollection<Lot>(TraceCollections.Lots);
        var expired = s.RegisterLot("LOT-M1", InDays(400));
        var recalled = s.RegisterLot("LOT-M2", InDays(400));
        await s.ReceiveAsync(4m, expired, s.P.A01);
        await s.ReceiveAsync(4m, recalled, s.P.A01);
        var count = await s.ReleasedCountAsync(blind: false, s.P.A01);
        lots.UpdateOne(l => l.Id == expired, Builders<Lot>.Update.Set(l => l.ExpiryDate, InDays(-1)));
        s.P.Recall(recalled.ToString("D"));
        var session = Guid.NewGuid();

        // the code says another expiry than the record: the mismatch replaces the warning; no found-stock mark
        var a = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-M1", expiryYyMmDd: YyMmDd(InDays(30))), CountId(count), session));
        Assert.Equal(("Rejected", "LOT_DATA_MISMATCH", false), (Outcome(a), Reason(a), Overridable(a)));
        Assert.False(a.TryGetProperty("foundStock", out _));
        var b = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-M2", expiryYyMmDd: YyMmDd(InDays(10))), CountId(count), session));
        Assert.Equal(("Rejected", "LOT_DATA_MISMATCH", false), (Outcome(b), Reason(b), Overridable(b)));
        Assert.False(b.TryGetProperty("foundStock", out _));

        // (c) the code's expiry EQUALS the record: the warning stays as it was (r8)
        var same = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-M1", expiryYyMmDd: YyMmDd(InDays(-1))), CountId(count), session));
        Assert.Equal(("Warning", "LOT_EXPIRED", false), (Outcome(same), Reason(same), Overridable(same)));
        var sameRecalled = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-M2", expiryYyMmDd: YyMmDd(InDays(400))), CountId(count), session));
        Assert.Equal(("Warning", "LOT_RECALLED", false), (Outcome(sameRecalled), Reason(sameRecalled), Overridable(sameRecalled)));
    }

    /// <summary>S-66a and S-66b: the serial check skipped while the warning stands → the second scan stays LOT_EXPIRED, red.</summary>
    [Fact]
    public async Task AC66b_a_serial_scanned_twice_in_a_count_session_after_the_expiry_warning_is_SERIAL_DUPLICATE_and_not_counted()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lots = s.Factory.Database.GetCollection<Lot>(TraceCollections.Lots);
        var expired = s.RegisterLot("LOT-S1", InDays(400));
        await s.ReceiveAsync(4m, expired, s.P.A01);
        var count = await s.ReleasedCountAsync(blind: false, s.P.A01);
        lots.UpdateOne(l => l.Id == expired, Builders<Lot>.Update.Set(l => l.ExpiryDate, InDays(-1)));
        var session = Guid.NewGuid();

        var first = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-S1", serial: "SN-66B-01"), CountId(count), session));
        Assert.Equal(("Warning", "LOT_EXPIRED"), (Outcome(first), Reason(first)));
        var second = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-S1", serial: "SN-66B-01"), CountId(count), session));
        Assert.Equal(("Warning", "SERIAL_DUPLICATE", false), (Outcome(second), Reason(second), Overridable(second)));
        Assert.False(second.TryGetProperty("foundStock", out _));
        // another serial in the same session is the warning again; the same serial in another session starts fresh
        var other = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-S1", serial: "SN-66B-02"), CountId(count), session));
        Assert.Equal(("Warning", "LOT_EXPIRED"), (Outcome(other), Reason(other)));
        var fresh = await s.ScanAsync(device, s.ScanBody("Count", "Product", BarcodeScenario.Gs1(lot: "LOT-S1", serial: "SN-66B-01"), CountId(count)));
        Assert.Equal(("Warning", "LOT_EXPIRED"), (Outcome(fresh), Reason(fresh)));
    }

    /// <summary>The order outside Count is unchanged (AC-13): an expired lot whose code expiry also differs is still Rejected LOT_EXPIRED.</summary>
    [Fact]
    public async Task AC66_putaway_and_pick_keep_the_lot_gate_order_expired_before_mismatch()
    {
        var s = new BarcodeScenario(_factory);
        var device = await s.ActiveDeviceAsync();
        var lots = s.Factory.Database.GetCollection<Lot>(TraceCollections.Lots);
        var expired = s.RegisterLot("LOT-O1", InDays(400));
        var putaway = TaskId(await s.PutawayTaskAsync(expired, s.P.A01));
        lots.UpdateOne(l => l.Id == expired, Builders<Lot>.Update.Set(l => l.ExpiryDate, InDays(-1)));
        var raw = BarcodeScenario.Gs1(lot: "LOT-O1", expiryYyMmDd: YyMmDd(InDays(30)));

        var a = await s.ScanAsync(device, s.ScanBody("Putaway", "Product", raw, putaway));
        Assert.Equal(("Rejected", "LOT_EXPIRED"), (Outcome(a), Reason(a)));
        var b = await s.ScanAsync(device, s.ScanBody("Pick", "Product", raw, s.SeedPickTask(expired, s.P.A01)));
        Assert.Equal(("Rejected", "LOT_EXPIRED"), (Outcome(b), Reason(b)));
    }
}
