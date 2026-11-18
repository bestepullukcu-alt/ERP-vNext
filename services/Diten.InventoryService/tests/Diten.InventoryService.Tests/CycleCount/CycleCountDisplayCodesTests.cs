using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using Diten.InventoryService.Domain.Traceability.Entities;
using Diten.InventoryService.Persistence;
using Diten.InventoryService.Persistence.Traceability;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.CycleCounting.CycleCountScenario;

namespace Diten.InventoryService.Tests.CycleCounting;

/// <summary>
/// MOD-0181-FU01 DL-1 (contract 1.2.0) — the four display members of a count line (<c>locationCode</c>, <c>skuCode</c>, <c>skuName</c>,
/// <c>lotNumber</c>) over the REAL host, the REAL ledger and the frozen contract: written once when the line is opened (release AC-1, found line
/// AC-2, recount AC-3), left out when the source has no value (AC-4), with no extra PRODUCT-MASTER call and in ONE snapshot transaction (AC-5),
/// independent of the blind rule (AC-6) and of the request's language (AC-7), for a caller holding only <c>counts.read</c> (AC-11), absent from the
/// timeline (AC-12) and kept by every later write of the line (AC-16).
/// </summary>
public sealed class CycleCountDisplayCodesTests(CycleCountApiFactory factory) : IClassFixture<CycleCountApiFactory>
{
    private const string SkuName = "Parasetamol 500 mg · 20 tablet (İlaç)";

    private static readonly string[] DisplayMembers = ["locationCode", "skuCode", "skuName", "lotNumber"];

    /// <summary>The five members the blind rule hides (pack §2.3 rule 1) — the adjustment's quantity is the fifth.</summary>
    private static readonly string[] BlindMembers = ["expectedQuantity", "movementsSinceSnapshot", "expectedAtCount", "varianceQuantity"];

    private sealed record Shown(string? LocationCode, string? SkuCode, string? SkuName, string? LotNumber);

    private static string? Text(JsonElement e, string name) => e.TryGetProperty(name, out var v) ? v.GetString() : null;

    private static Shown Of(JsonElement line) => new(Text(line, "locationCode"), Text(line, "skuCode"), Text(line, "skuName"), Text(line, "lotNumber"));

    private static string SkuCodeOf(Guid sku) => "SKU-" + sku.ToString("N")[..8].ToUpperInvariant();

    /// <summary>A world whose main SKU has a published code and name; with <paramref name="lotControlled"/> also a lot registered for it.</summary>
    private (CycleCountScenario S, string? Lot) World(bool lotControlled = true)
    {
        var s = new CycleCountScenario(factory, lotControlled);
        factory.Products.SetDisplay(s.Inventory.Sku, SkuCodeOf(s.Inventory.Sku), SkuName);
        return (s, lotControlled ? s.RegisterLot(s.Inventory.Item, s.Inventory.Sku) : null);
    }

    private static string BinCode(CycleCountScenario s, Guid bin)
        => s.Stored(InventoryCollections.Locations).Single(l => l["_id"].AsString == bin.ToString("D"))["Code"].AsString;

    private static string LotNumber(CycleCountScenario s, string lotId)
        => s.Factory.Database.GetCollection<Lot>(TraceCollections.Lots).Find(Builders<Lot>.Filter.Eq(l => l.Id, Guid.Parse(lotId))).Single().LotNumber;

    private static Shown Expected(CycleCountScenario s, Guid bin, string? lot)
        => new(BinCode(s, bin), SkuCodeOf(s.Inventory.Sku), SkuName, lot is null ? null : LotNumber(s, lot));

    private static Guid Bin(JsonElement line) => Guid.Parse(line.GetProperty("locationId").GetString()!);

    private static async Task<JsonElement> VarianceLineAsync(CycleCountScenario s, string lineId)
        => (await Expect(s.GetAsync($"/api/warehouse/count-variances/{lineId}", s.ApproverToken), 200)).GetProperty("line");

    /// <summary>The master data moves on after the line was opened — the line must not follow it (Q-1 = A: written once).</summary>
    private void ChangeMasterData(CycleCountScenario s, string? lot, params Guid[] bins)
    {
        factory.Products.SetDisplay(s.Inventory.Sku, "CHANGED-CODE", "Changed name");
        foreach (var bin in bins)
        {
            factory.Collection(InventoryCollections.Locations).UpdateOne(new BsonDocument("_id", bin.ToString("D")),
                new BsonDocument("$set", new BsonDocument("Code", "CHG-" + Guid.NewGuid().ToString("N")[..8])));
        }

        if (lot is not null)
        {
            s.Factory.Database.GetCollection<Lot>(TraceCollections.Lots).UpdateOne(Builders<Lot>.Filter.Eq(l => l.Id, Guid.Parse(lot)),
                Builders<Lot>.Update.Set(l => l.LotNumber, "CHANGED-LOT"));
        }
    }

    /// <summary>Every line of the count (and, once a variance is written, its <c>getCountVariance</c> line) still shows what was written first.</summary>
    private static async Task AssertKeptAsync(CycleCountScenario s, string countId, IReadOnlyDictionary<string, Shown> first, bool variance)
    {
        var lines = await s.LinesAsync(countId, s.ApproverToken);
        Assert.Equal(first.Count, lines.Count);
        foreach (var line in lines)
        {
            Assert.Equal(first[LineId(line)], Of(line));
            if (variance) Assert.Equal(first[LineId(line)], Of(await VarianceLineAsync(s, LineId(line))));
        }
    }

    // ── AC-1, AC-5 (one snapshot transaction) ────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC1_AC5_release_writes_the_four_display_members_once_in_one_snapshot_transaction_and_the_variance_line_carries_them()
    {
        var (s, lot) = World();
        await s.ReceiveAsync(5, s.BinA, lot: lot);
        await s.ReceiveAsync(3, s.BinB, lot: lot);
        var count = await s.CreatedAsync(s.Form(scope: [s.BinA, s.BinB]));
        var expected = new Dictionary<Guid, Shown> { [s.BinA] = Expected(s, s.BinA, lot), [s.BinB] = Expected(s, s.BinB, lot) };
        var probeCalls = 0;
        factory.AfterBalanceRead[s.Tenant] = () =>
        {
            Interlocked.Increment(ref probeCalls);
            return Task.CompletedTask;
        };
        try
        {
            await s.ReleasedAsync(count);
        }
        finally
        {
            factory.AfterBalanceRead.TryRemove(s.Tenant, out _);
        }

        // AC-5 (r4, F-10): a stocked, lot-controlled release over several bins still opens ONE snapshot transaction
        Assert.Equal(1, probeCalls);

        var lines = await s.LinesAsync(Id(count));
        Assert.Equal(2, lines.Count);
        Assert.All(lines, l => Assert.Equal("Snapshot", l.GetProperty("origin").GetString()));
        Assert.All(lines, l => Assert.Equal(expected[Bin(l)], Of(l)));
        Assert.All(lines, l => Assert.Equal(lot, l.GetProperty("lotId").GetString())); // the id stays authoritative

        // written once: the master data changes, the lines do not
        ChangeMasterData(s, lot, s.BinA, s.BinB);
        Assert.All(await s.LinesAsync(Id(count)), l => Assert.Equal(expected[Bin(l)], Of(l)));

        // the same members in getCountVariance's line
        foreach (var line in lines) await s.CountedAsync(Id(count), line, 4);
        await s.SubmittedAsync(Id(count));
        foreach (var line in lines) Assert.Equal(expected[Bin(line)], Of(await VarianceLineAsync(s, LineId(line))));
    }

    // ── AC-2, AC-5 (found line), AC-12 ───────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC2_AC5_AC12_a_found_line_carries_the_four_members_from_the_reads_it_already_makes_and_the_timeline_carries_none()
    {
        var (s, lot) = World();
        await s.ReceiveAsync(5, s.BinA, lot: lot);
        var released = await s.ReleasedAsync(await s.CreatedAsync(s.Form(scope: [s.BinA, s.BinB])));
        var expected = Expected(s, s.BinB, lot);
        var callsBefore = factory.Products.GetSkuCalls(s.Inventory.Sku);

        var found = await Expect(s.AddLineAsync(Id(released), s.FoundLine(s.BinB, quantity: 2, lot: lot)), 201);

        Assert.Equal(1, factory.Products.GetSkuCalls(s.Inventory.Sku) - callsBefore); // AC-5: no extra PRODUCT-MASTER call for the code / name
        Assert.Equal("Found", found.GetProperty("origin").GetString());
        Assert.Equal(expected, Of(found));
        Assert.Equal(LotNumber(s, lot!), found.GetProperty("lotNumber").GetString()); // the number of the lot the lot check read

        ChangeMasterData(s, lot, s.BinB);
        var listed = (await s.LinesAsync(Id(released))).Single(l => LineId(l) == LineId(found));
        Assert.Equal(expected, Of(listed));

        // AC-12: Released and LineAdded carry none of the four members
        var events = s.Events(Id(released));
        foreach (var kind in new[] { "Released", "LineAdded" })
        {
            var data = events.Single(e => e["Kind"].AsString == kind)["Data"].AsBsonDocument.Names.ToList();
            Assert.DoesNotContain(data, n => DisplayMembers.Contains(n, StringComparer.OrdinalIgnoreCase));
        }
    }

    // ── AC-3 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC3_a_recount_line_copies_the_four_members_from_its_source_line()
    {
        var (s, lot) = World();
        await s.ReceiveAsync(5, s.BinA, lot: lot);
        var expected = Expected(s, s.BinA, lot);
        var released = await s.ReleasedAsync(await s.CreatedAsync());
        var countId = Id(released);
        await s.CountedAsync(countId, Assert.Single(await s.LinesAsync(countId)), 6);
        var submitted = await s.SubmittedAsync(countId);
        var source = Assert.Single(await s.LinesAsync(countId, s.ApproverToken));
        Assert.Equal(expected, Of(source));

        // the source's evidence, not today's master data
        ChangeMasterData(s, lot, s.BinA);
        var recount = await Expect(s.RecountAsync(countId, ETag(submitted), [LineId(source)]), 201);

        var line = Assert.Single(await s.LinesAsync(Id(recount), s.ApproverToken));
        Assert.Equal("Recount", line.GetProperty("origin").GetString());
        Assert.Equal(LineId(source), line.GetProperty("recountOfLineId").GetString());
        Assert.Equal(expected, Of(line));
        Assert.Equal(expected, Of(Assert.Single(await s.LinesAsync(countId, s.ApproverToken)))); // the source keeps them too
    }

    // ── AC-4 ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>(d): a member that is present is real text — trimmed, not empty, never an id.</summary>
    private static void AssertNoPlaceholder(JsonElement line)
    {
        foreach (var name in DisplayMembers)
        {
            if (!line.TryGetProperty(name, out var value)) continue;
            Assert.Equal(JsonValueKind.String, value.ValueKind);
            var text = value.GetString()!;
            Assert.False(string.IsNullOrWhiteSpace(text), name + " is blank");
            Assert.Equal(text.Trim(), text);
            Assert.False(Guid.TryParse(text, out _), name + " is an id: " + text);
        }
    }

    [Theory]
    [InlineData(false)] // PRODUCT-MASTER states neither canonicalCode nor name
    [InlineData(true)]  // … or states them blank
    public async Task AC4_a_no_SKU_code_or_name_from_PRODUCT_MASTER_leaves_the_members_out_and_the_release_and_the_found_line_succeed(bool blank)
    {
        var s = new CycleCountScenario(factory);
        var other = s.AddSku();
        if (blank)
        {
            factory.Products.SetDisplay(s.Inventory.Sku, "   ", " ");
            factory.Products.SetDisplay(other.Sku, " ", "  ");
        }

        await s.ReceiveAsync(5, s.BinA);
        var released = await s.ReleasedAsync(await s.CreatedAsync(s.Form(scope: [s.BinA, s.BinB])));

        var line = Assert.Single(await s.LinesAsync(Id(released)));
        Assert.False(line.TryGetProperty("skuCode", out _));
        Assert.False(line.TryGetProperty("skuName", out _));
        Assert.False(line.TryGetProperty("lotNumber", out _)); // no lot, no number
        Assert.Equal(BinCode(s, s.BinA), line.GetProperty("locationCode").GetString());
        AssertNoPlaceholder(line);

        var found = await Expect(s.AddLineAsync(Id(released), s.FoundLine(s.BinB, other, 1)), 201);
        Assert.False(found.TryGetProperty("skuCode", out _));
        Assert.False(found.TryGetProperty("skuName", out _));
        Assert.Equal(BinCode(s, s.BinB), found.GetProperty("locationCode").GetString());
        AssertNoPlaceholder(found);
    }

    [Fact]
    public async Task AC4_b_a_registered_form_lot_id_without_a_lot_record_has_no_lotNumber_and_the_line_is_written()
    {
        var (s, lot) = World();
        await s.ReceiveAsync(5, s.BinA, lot: lot);
        s.Factory.Database.GetCollection<Lot>(TraceCollections.Lots).DeleteOne(Builders<Lot>.Filter.Eq(l => l.Id, Guid.Parse(lot!)));

        var released = await s.ReleasedAsync(await s.CreatedAsync());

        var line = Assert.Single(await s.LinesAsync(Id(released)));
        Assert.Equal(lot, line.GetProperty("lotId").GetString());
        Assert.False(line.TryGetProperty("lotNumber", out _));
        Assert.Equal(Expected(s, s.BinA, null), Of(line));
        AssertNoPlaceholder(line);
    }

    [Fact]
    public async Task AC4_c_a_typed_lot_text_is_the_lotNumber_as_it_is()
    {
        var (s, _) = World();
        await s.ReceiveAsync(5, s.BinA, lot: "LOT-A1");

        var released = await s.ReleasedAsync(await s.CreatedAsync());

        var line = Assert.Single(await s.LinesAsync(Id(released)));
        Assert.Equal("LOT-A1", line.GetProperty("lotId").GetString());
        Assert.Equal("LOT-A1", line.GetProperty("lotNumber").GetString());
        AssertNoPlaceholder(line);
    }

    // ── AC-5 (call count) ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC5_a_release_of_N_SKUs_calls_getSku_N_times_as_before_the_display_members()
    {
        var s = new CycleCountScenario(factory);
        var skus = new[] { (s.Inventory.Item, s.Inventory.Sku), s.AddSku(), s.AddSku() };
        foreach (var sku in skus)
        {
            factory.Products.SetDisplay(sku.Sku, SkuCodeOf(sku.Sku), SkuName);
            await s.ReceiveAsync(2, s.BinA, sku);
            await s.ReceiveAsync(1, s.BinB, sku);
        }

        var before = skus.ToDictionary(k => k.Sku, k => factory.Products.GetSkuCalls(k.Sku));
        var released = await s.ReleasedAsync(await s.CreatedAsync(s.Form(scope: [s.BinA, s.BinB])));

        Assert.Equal(6, (await s.LinesAsync(Id(released))).Count);
        Assert.All(skus, k => Assert.Equal(1, factory.Products.GetSkuCalls(k.Sku) - before[k.Sku])); // one call per SKU: N = 3 in all
        Assert.Equal(skus.Length, skus.Sum(k => factory.Products.GetSkuCalls(k.Sku) - before[k.Sku]));
        Assert.All(await s.LinesAsync(Id(released)), l => Assert.Equal(SkuCodeOf(Guid.Parse(l.GetProperty("item").GetProperty("skuId").GetString()!)), Text(l, "skuCode")));
    }

    // ── AC-6, AC-11 ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC6_AC11_a_blind_count_shows_the_four_members_and_none_of_the_blind_ones_to_a_caller_with_counts_read_only()
    {
        var (s, lot) = World();
        await s.ReceiveAsync(10, s.BinA, lot: lot);
        var expected = Expected(s, s.BinA, lot);
        var sayan = s.TokenFor(Guid.NewGuid(), Read); // AC-11: only cycle-count.counts.read — no variance key, no master-data key
        var released = await s.ReleasedAsync(await s.CreatedAsync(s.Form(blind: true)));
        var countId = Id(released);

        void AssertBlind(JsonElement line)
        {
            Assert.Equal(expected, Of(line));
            Assert.All(BlindMembers, name => Assert.False(line.TryGetProperty(name, out _), name + " is shown"));
            Assert.False(line.TryGetProperty("adjustment", out var a) && a.TryGetProperty("quantity", out _));
        }

        AssertBlind(Assert.Single(await s.LinesAsync(countId, sayan)));
        await s.CountedAsync(countId, Assert.Single(await s.LinesAsync(countId)), 7);
        await s.SubmittedAsync(countId);

        // after submit: still nothing of the expected quantity for the caller without variances.read — and still the four members
        AssertBlind(Assert.Single(await s.LinesAsync(countId, sayan)));
        var approver = Assert.Single(await s.LinesAsync(countId, s.ApproverToken));
        Assert.Equal(expected, Of(approver));
        Assert.All(BlindMembers, name => Assert.True(approver.TryGetProperty(name, out _), name + " is hidden from the approver"));
    }

    [Fact]
    public async Task AC6_a_count_that_is_not_blind_shows_both_the_four_members_and_the_expected_quantity()
    {
        var (s, lot) = World();
        await s.ReceiveAsync(10, s.BinA, lot: lot);
        var released = await s.ReleasedAsync(await s.CreatedAsync());

        var line = Assert.Single(await s.LinesAsync(Id(released), s.TokenFor(Guid.NewGuid(), Read)));
        Assert.Equal(Expected(s, s.BinA, lot), Of(line));
        Assert.True(line.TryGetProperty("expectedQuantity", out _));
    }

    // ── AC-7 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC7_skuName_is_the_PRODUCT_MASTER_name_as_it_is_whatever_the_request_language()
    {
        var (s, lot) = World();
        await s.ReceiveAsync(5, s.BinA, lot: lot);
        var released = await s.ReleasedAsync(await s.CreatedAsync());
        using var http = factory.CreateDefaultClient(new CycleCountContractHandler());

        // the request's language is stated both ways a service could learn it — the Accept-Language header and the caller's ambient culture —
        // so the verdict never rests on this machine's own culture
        var (culture, uiCulture) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            foreach (var (language, ambient) in new[] { ("tr", "tr-TR"), ("ar", "ar-SA"), ("ar-SA,ar;q=0.9,en;q=0.5", "ar-SA"), ("zh", "zh-CN"), (string.Empty, "en-US") })
            {
                CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(ambient);
                using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/warehouse/cycle-counts/{Id(released)}/lines");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", s.Token);
                if (language.Length > 0) request.Headers.TryAddWithoutValidation("Accept-Language", language);
                var line = Assert.Single((await Expect(http.SendAsync(request), 200)).GetProperty("items").EnumerateArray().ToList());
                Assert.Equal(SkuName, line.GetProperty("skuName").GetString());
                Assert.Equal(Expected(s, s.BinA, lot), Of(line));
            }
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (culture, uiCulture);
        }
    }

    // ── AC-16 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC16_entry_submit_approve_reject_and_recount_keep_the_four_members_of_every_line()
    {
        var (s, lot) = World();
        var binC = s.Node();
        foreach (var bin in new[] { s.BinA, s.BinB, binC }) await s.ReceiveAsync(10, bin, lot: lot);
        var released = await s.ReleasedAsync(await s.CreatedAsync(s.Form(scope: [s.BinA, s.BinB, binC])));
        var countId = Id(released);
        var opened = await s.LinesAsync(countId);
        var first = opened.ToDictionary(LineId, l => Expected(s, Bin(l), lot));
        await AssertKeptAsync(s, countId, first, variance: false);
        ChangeMasterData(s, lot, s.BinA, s.BinB, binC);

        // entry (each answer and the list after it)
        foreach (var (line, quantity) in opened.Zip([9m, 12m, 8m]))
        {
            Assert.Equal(first[LineId(line)], Of(await s.CountedAsync(countId, line, quantity)));
            await AssertKeptAsync(s, countId, first, variance: false);
        }

        // a second entry on a line already counted
        var again = (await s.LinesAsync(countId)).Single(l => Bin(l) == s.BinA);
        Assert.Equal(first[LineId(again)], Of(await s.CountedAsync(countId, again, 9)));

        // submit
        var submitted = await s.SubmittedAsync(countId);
        await AssertKeptAsync(s, countId, first, variance: true);
        var lines = await s.LinesAsync(countId, s.ApproverToken);

        // approve, reject, recount — each on its own line
        Assert.Equal(first[LineId(LineOf(lines, s.BinA))], Of(await Expect(s.ApproveAsync(LineOf(lines, s.BinA)), 200)));
        await AssertKeptAsync(s, countId, first, variance: true);
        Assert.Equal(first[LineId(LineOf(lines, s.BinB))], Of(await Expect(s.RejectAsync(LineOf(lines, s.BinB)), 200)));
        await AssertKeptAsync(s, countId, first, variance: true);
        var recount = await Expect(s.RecountAsync(countId, ETag(await s.CurrentAsync(countId)), [LineId(LineOf(lines, binC))]), 201);
        await AssertKeptAsync(s, countId, first, variance: true);
        Assert.Equal(first[LineId(LineOf(lines, binC))], Of(Assert.Single(await s.LinesAsync(Id(recount), s.ApproverToken))));
        Assert.Equal("Submitted", submitted.GetProperty("status").GetString());
    }

    [Fact]
    public async Task AC16_a_Pending_correction_and_its_retry_keep_the_four_members()
    {
        var (s, lot) = World();
        var (countId, line) = await s.SubmittedLineAsync(10, 7, lot: lot);
        var first = new Dictionary<string, Shown> { [LineId(line)] = Expected(s, s.BinA, lot) };
        await AssertKeptAsync(s, countId, first, variance: true);
        ChangeMasterData(s, lot, s.BinA);

        factory.PosterFault[s.Tenant] = CountPosterFault.Status503;
        Assert.Equal("COUNT_INVENTORY_UNAVAILABLE", await ErrorCode(s.ApproveAsync(line), 503));
        var pending = await s.LineAsync(countId, LineId(line));
        Assert.Equal("Pending", pending.GetProperty("adjustment").GetProperty("status").GetString());
        await AssertKeptAsync(s, countId, first, variance: true);

        var retried = await Expect(s.RetryAsync(pending), 200);
        Assert.Equal("Posted", retried.GetProperty("adjustment").GetProperty("status").GetString());
        Assert.Equal(first[LineId(line)], Of(retried));
        await AssertKeptAsync(s, countId, first, variance: true);
    }

    [Fact]
    public async Task AC16_an_IntegrityError_and_its_resolution_keep_the_display_members()
    {
        var (s, _) = World(lotControlled: false);
        var (countId, line) = await s.SubmittedLineAsync(10, 12); // +2
        var first = new Dictionary<string, Shown> { [LineId(line)] = Expected(s, s.BinA, null) };
        ChangeMasterData(s, null, s.BinA);

        // a movement posted through MOD-0173's own endpoint under the line's key before 0181 posts: the approval meets an integrity error
        var squat = s.Inventory.Movement("COUNT_GAIN", Q(1));
        squat["idempotencyKey"] = "cycle-count:" + LineId(line);
        squat["toWarehouseId"] = s.Inventory.Warehouse;
        squat["toLocationId"] = s.BinA.ToString("D");
        squat["sourceModule"] = "MOD-0181";
        squat["sourceType"] = "CYCLE_COUNT";
        squat["sourceDocumentId"] = countId;
        squat["sourceLineId"] = LineId(line);
        squat["transactionDate"] = "2026-10-01T10:00:00Z";
        await s.Inventory.PostExpectingAsync(squat, 201);

        Assert.Equal("COUNT_ADJUSTMENT_INTEGRITY", await ErrorCode(s.ApproveAsync(line), 409));
        var integrity = await s.LineAsync(countId, LineId(line));
        Assert.Equal("IntegrityError", integrity.GetProperty("adjustment").GetProperty("status").GetString());
        await AssertKeptAsync(s, countId, first, variance: true);

        var resolved = await Expect(s.ResolveAsync(integrity, "Reject"), 200);
        Assert.Equal("Rejected", resolved.GetProperty("status").GetString());
        Assert.Equal(first[LineId(line)], Of(resolved));
        await AssertKeptAsync(s, countId, first, variance: true);
    }
}
