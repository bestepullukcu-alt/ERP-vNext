using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.InventoryService.Domain.Enums;
using Location = Diten.InventoryService.Domain.Entities.Location;
using Diten.InventoryService.Tests.Architecture;
using Diten.InventoryService.Tests.TestInfrastructure;
using Xunit;
using static Diten.InventoryService.Tests.Warehouse.LayoutWorld;
using static Diten.InventoryService.Tests.Warehouse.WarehouseScenario;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU02 DL-1 — <c>GET /api/warehouse/layout-view</c> through the REAL host (pack §8.2, §16 AC-1…AC-11, AC-14, AC-18 server row,
/// AC-39…AC-42). Each test builds its own tenant; every fixture row and node is a real document of the collections the production reader
/// reads. The sabotage each test answers is named on it (pack §24).
/// </summary>
public sealed class WarehouseLayoutViewTests : IClassFixture<LayoutViewApiFactory>
{
    private readonly LayoutViewApiFactory _factory;

    public WarehouseLayoutViewTests(LayoutViewApiFactory factory) => _factory = factory;

    // ── AC-1, AC-42 ──────────────────────────────────────────────────────────────────────────────────────

    /// <summary>AC-1: no token 401; a token without <c>warehouse.layout-view.read</c> (even with the stock key) 403 and the reader is never called (S-FU02-1 is also measured by <c>AuthorizationGuardTests</c>).</summary>
    [Fact]
    public async Task AC1_without_the_key_the_answer_is_403_and_the_reader_is_not_called()
    {
        var w = new LayoutWorld(_factory);
        Assert.Equal(401, (int)(await w.GetAsync(Query(w.Warehouse.Id), token: string.Empty)).StatusCode);
        Assert.Equal(403, (int)(await w.GetAsync(Query(w.Warehouse.Id), w.Token(StockRead, "warehouse.putaway-tasks.read"))).StatusCode);
        Assert.Equal(0, _factory.Reads(w.Tenant));

        await w.ViewAsync();
        Assert.True(_factory.Reads(w.Tenant) > 0);
    }

    /// <summary>AC-42 (S-FU02-61): 200 keyed and unkeyed, 400 and 404 all carry <c>Cache-Control: no-store</c>.</summary>
    [Fact]
    public async Task AC42_every_answer_that_reaches_the_controller_is_no_store()
    {
        var w = new LayoutWorld(_factory);
        foreach (var (query, token, status) in new[]
                 {
                     (Query(w.Warehouse.Id), w.Keyed, 200), (Query(w.Warehouse.Id), w.Unkeyed, 200),
                     ("/api/warehouse/layout-view?warehouseId=nope", w.Keyed, 400), (Query(Guid.NewGuid()), w.Keyed, 404)
                 })
        {
            using var response = await w.GetAsync(query, token);
            Assert.Equal(status, (int)response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore == true, $"{query} {status}: no Cache-Control: no-store");
        }
    }

    // ── AC-2 / AC-3 ──────────────────────────────────────────────────────────────────────────────────────

    /// <summary>AC-3: placed in §8.1 order with the parts of the code, unplaced by code (ordinal), the count equalities; an empty warehouse is 200 with zeros.</summary>
    [Fact]
    public async Task AC3_placed_in_layout_order_unplaced_by_code_and_the_counts_add_up()
    {
        var w = new LayoutWorld(_factory);
        var empty = await w.ViewAsync();
        Assert.False(empty.GetProperty("requiresScope").GetBoolean());
        Assert.Equal([0, 0, 0, 0, 0, 0], new[] { "bins", "placed", "unplaced", "occupied", "empty", "stockOnNonBin" }.Select(m => Count(empty, m)));
        Assert.Empty(empty.GetProperty("placed").EnumerateArray());

        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        var zone = w.Add(LocationType.Zone, "Z-1", sl);
        foreach (var code in new[] { "10-01-01-01", "B-01-01-01", "9-01-01-01", "A-01-02-01", "A-01-01-02", "A-01-01-01" }) w.Bin(code, zone);
        w.Bin("C-01-01-01", sl);                                          // a bin directly under the storage location
        foreach (var code in new[] { "zz-1", "A-1-01-01", "WH2-A-01-01-01" }) w.Bin(code, zone);

        var view = await w.ViewAsync();
        Assert.Equal(["A-01-01-01", "A-01-01-02", "A-01-02-01", "B-01-01-01", "C-01-01-01", "9-01-01-01", "10-01-01-01"], Codes(view, "placed"));
        Assert.Equal(["A-1-01-01", "WH2-A-01-01-01", "zz-1"], Codes(view, "unplaced"));
        Assert.Equal((10, 7, 3), (Count(view, "bins"), Count(view, "placed"), Count(view, "unplaced")));
        Assert.Equal(Count(view, "bins"), Count(view, "occupied") + Count(view, "empty"));
        var a = view.GetProperty("placed")[2];
        Assert.Equal(("A", 1, 2, 1), (a.GetProperty("aisle").GetString(), a.GetProperty("rack").GetInt32(), a.GetProperty("level").GetInt32(),
            a.GetProperty("position").GetInt32()));
        Assert.Equal(zone.Id.ToString("D"), a.GetProperty("parentId").GetString());
    }

    // ── AC-4 ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-4: occupied = a row with on-hand ≠ 0 at the bin (any stock status); occ exact; <c>qty</c> only for one SKU in one unit.
    /// S-FU02-5 (no ≠ 0 filter → the zero-only bin is occupied), S-FU02-6 (no uoms = 1 → the two-unit bin has qty), S-FU02-38 (no skus = 1 →
    /// the two-SKU bin has qty), S-FU02-56 (WarehouseId = depot instead of LocationId ∈ tree → the empty- / other-warehouse rows' bins are empty).
    /// </summary>
    [Fact]
    public async Task AC4_occupancy_comes_from_the_non_zero_rows_at_the_location()
    {
        var w = new LayoutWorld(_factory);
        var other = w.Add(LocationType.Warehouse, "WH-OTHER", w.Site);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        var oneSku = w.Bin("A-01-01-01", sl);
        var twoUnits = w.Bin("A-01-01-02", sl);
        var twoSkus = w.Bin("A-01-01-03", sl);
        var zeroOnly = w.Bin("A-01-01-04", sl);
        var noWarehouse = w.Bin("A-01-01-05", sl);
        var otherWarehouse = w.Bin("A-01-01-06", sl);
        var blocked = w.Bin("A-01-01-07", sl);
        var negative = w.Bin("A-01-01-08", sl);
        var sku = Guid.NewGuid();
        w.Balance(oneSku.Id, w.Warehouse.Id, 5m, sku, lot: "L1");
        w.Balance(oneSku.Id, w.Warehouse.Id, 3.25m, sku, lot: "L2");
        w.Balance(oneSku.Id, w.Warehouse.Id, 0m, sku, lot: "L3");            // a zero row is not a row of the bin
        var unitSku = Guid.NewGuid();
        w.Balance(twoUnits.Id, w.Warehouse.Id, 1m, unitSku, "EA");
        w.Balance(twoUnits.Id, w.Warehouse.Id, 2m, unitSku, "BOX");
        w.Balance(twoSkus.Id, w.Warehouse.Id, 1m);
        w.Balance(twoSkus.Id, w.Warehouse.Id, 4m);
        w.Balance(zeroOnly.Id, w.Warehouse.Id, 0m);
        w.Balance(noWarehouse.Id, null, 2m);
        w.Balance(otherWarehouse.Id, other.Id, 6m);
        w.Balance(blocked.Id, w.Warehouse.Id, 1m, status: StockStatus.Blocked);
        w.Balance(negative.Id, w.Warehouse.Id, -2m);                           // ≠ 0 (K-9), old data may carry it

        var view = await w.ViewAsync();
        JsonElement Bin(Location b) => Node(view, "placed", b);
        Assert.True(view.GetProperty("stockDetail").GetBoolean());

        var occ = Bin(oneSku).GetProperty("occ");
        Assert.Equal((2, 1, 2, 1, "8.250"), (occ.GetProperty("rows").GetInt32(), occ.GetProperty("skus").GetInt32(), occ.GetProperty("lots").GetInt32(),
            occ.GetProperty("uoms").GetInt32(), occ.GetProperty("qty").GetString()));
        Assert.Equal((1, 2), (Bin(twoUnits).GetProperty("occ").GetProperty("skus").GetInt32(), Bin(twoUnits).GetProperty("occ").GetProperty("uoms").GetInt32()));
        Assert.False(Has(Bin(twoUnits).GetProperty("occ"), "qty"));
        Assert.Equal((2, 1), (Bin(twoSkus).GetProperty("occ").GetProperty("skus").GetInt32(), Bin(twoSkus).GetProperty("occ").GetProperty("uoms").GetInt32()));
        Assert.False(Has(Bin(twoSkus).GetProperty("occ"), "qty"));

        Assert.False(Bin(zeroOnly).GetProperty("occupied").GetBoolean());
        Assert.False(Has(Bin(zeroOnly), "occ"));
        foreach (var b in new[] { oneSku, twoUnits, twoSkus, noWarehouse, otherWarehouse, blocked, negative })
            Assert.True(Bin(b).GetProperty("occupied").GetBoolean(), b.Code);
        Assert.Equal("-2.000", Bin(negative).GetProperty("occ").GetProperty("qty").GetString());
        Assert.Equal((7, 1), (Count(view, "occupied"), Count(view, "empty")));
        // the empty-warehouse row's bin is in the tree → not outside-tree stock (AC-4); no row of this warehouse is outside its tree
        Assert.Equal(0, Count(view, "stockOutsideTree"));
        Assert.False(view.GetProperty("hasStockOutsideTree").GetBoolean());
    }

    // ── AC-5 ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-5: stock on non-bin nodes is listed; rows of the warehouse whose location is outside the tree or empty are counted; the tree does not
    /// depend on the status — stock on an Inactive / Archived bin is NOT outside-tree stock (S-FU02-7: drop "∉ tree" → the in-tree rows count;
    /// S-FU02-57: a status filter on the tree → the Inactive / Archived bins' rows count).
    /// </summary>
    [Fact]
    public async Task AC5_non_bin_stock_is_listed_and_only_rows_outside_the_status_independent_tree_are_counted()
    {
        var w = new LayoutWorld(_factory);
        var wh2 = w.Add(LocationType.Warehouse, "WH-2", w.Site);
        var sl2 = w.Add(LocationType.StorageLocation, "SL-2", wh2);
        var foreignBin = w.Bin("G-01-01-01", sl2);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse, stockable: true);
        var zone = w.Add(LocationType.Zone, "Z-1", sl);
        var active = w.Bin("A-01-01-01", zone);
        var inactive = w.Bin("A-01-01-02", zone, LocationStatus.Inactive);
        var archived = w.Bin("A-01-01-03", zone, LocationStatus.Archived);
        w.Balance(active.Id, w.Warehouse.Id, 1m);
        w.Balance(inactive.Id, w.Warehouse.Id, 4m);
        w.Balance(archived.Id, w.Warehouse.Id, 2m);
        w.Balance(sl.Id, w.Warehouse.Id, 7m);                           // a stockable storage location
        w.Balance(w.Warehouse.Id, w.Warehouse.Id, 3m);                  // the warehouse node itself

        var inTree = await w.ViewAsync();
        Assert.Equal(0, Count(inTree, "stockOutsideTree"));
        Assert.False(inTree.GetProperty("hasStockOutsideTree").GetBoolean());
        Assert.Equal(new[] { w.Warehouse.Code, "SL-1" }.Order(StringComparer.Ordinal), Codes(inTree, "stockOnNonBin"));   // ordinal by code
        Assert.Equal(2, Count(inTree, "stockOnNonBin"));
        Assert.Equal("StorageLocation", Node(inTree, "stockOnNonBin", sl).GetProperty("type").GetString());
        Assert.Equal("7.000", Node(inTree, "stockOnNonBin", sl).GetProperty("occ").GetProperty("qty").GetString());
        Assert.Equal(["A-01-01-01"], Codes(inTree, "placed"));

        var withInactive = await w.ViewAsync(includeInactive: true);
        Assert.True(Node(withInactive, "placed", inactive).GetProperty("occupied").GetBoolean());
        Assert.DoesNotContain("A-01-01-03", Codes(withInactive, "placed"));
        Assert.Equal(0, Count(withInactive, "stockOutsideTree"));

        w.Balance(null, w.Warehouse.Id, 5m);                            // no location
        w.Balance(foreignBin.Id, w.Warehouse.Id, 1m);                   // another warehouse's bin
        w.Balance(null, w.Warehouse.Id, 0m);                            // zero — not stock
        w.Balance(null, wh2.Id, 9m);                                    // another warehouse's row
        var outside = await w.ViewAsync();
        Assert.Equal(2, Count(outside, "stockOutsideTree"));
        Assert.True(outside.GetProperty("hasStockOutsideTree").GetBoolean());
    }

    /// <summary>AC-5 (S-FU02-46): in a zone scope neither <c>counts.stockOutsideTree</c> nor <c>hasStockOutsideTree</c> exists.</summary>
    [Fact]
    public async Task AC5_a_zone_scope_has_no_outside_tree_members()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        var zone = w.Add(LocationType.Zone, "Z-1", sl);
        w.Bin("A-01-01-01", zone);
        w.Balance(null, w.Warehouse.Id, 5m);

        foreach (var token in new[] { w.Keyed, w.Unkeyed })
        {
            var view = await w.ViewAsync(zone.Id, token: token);
            Assert.False(Has(view.GetProperty("counts"), "stockOutsideTree"));
            Assert.False(Has(view, "hasStockOutsideTree"));
            Assert.Equal(1, Count(view, "bins"));
        }

        Assert.Equal(0, _factory.Reads(w.Tenant, nameof(CountingLayoutReader.TreeAsync)));
    }

    // ── AC-6 ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>AC-6 (S-FU02-8): Active by default; includeInactive adds Inactive; Archived and deleted bins never.</summary>
    [Fact]
    public async Task AC6_only_active_bins_by_default_inactive_on_request_archived_and_deleted_never()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        w.Bin("A-01-01-01", sl);
        w.Bin("A-01-01-02", sl, LocationStatus.Inactive);
        w.Bin("A-01-01-03", sl, LocationStatus.Archived);
        w.Add(LocationType.Bin, "A-01-01-04", sl, deleted: true);

        Assert.Equal(["A-01-01-01"], Codes(await w.ViewAsync(), "placed"));
        Assert.Equal(["A-01-01-01"], Codes(await w.ViewAsync(includeInactive: false), "placed"));
        var all = await w.ViewAsync(includeInactive: true);
        Assert.Equal(["A-01-01-01", "A-01-01-02"], Codes(all, "placed"));
        Assert.Equal("Inactive", all.GetProperty("placed")[1].GetProperty("status").GetString());
        Assert.Equal(2, Count(all, "bins"));
    }

    // ── AC-7 ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-7: another tenant's, another company's (same tenant), an unknown and a non-warehouse id are 404 <c>UNKNOWN_LOCATION</c> and the body
    /// names no node (S-FU02-9: drop the Location scope's TenantId / LegalEntityId; S-FU02-10: drop <c>Type = Warehouse</c>).
    /// </summary>
    [Fact]
    public async Task AC7_another_tenant_or_company_an_unknown_and_a_non_warehouse_id_are_404_without_node_data()
    {
        var owner = new LayoutWorld(_factory);
        var sl = owner.Add(LocationType.StorageLocation, "SL-SECRET", owner.Warehouse);
        var zone = owner.Add(LocationType.Zone, "Z-SECRET", sl);
        owner.Bin("A-01-01-01", zone);
        var stranger = new LayoutWorld(_factory, company: owner.Company);           // another tenant (with the same company id)
        var sibling = new LayoutWorld(_factory, tenant: owner.Tenant);              // the same tenant, another company

        foreach (var (world, id) in new[] { (stranger, owner.Warehouse.Id), (sibling, owner.Warehouse.Id), (owner, Guid.NewGuid()), (owner, zone.Id), (owner, owner.Site.Id) })
        {
            using var response = await world.GetAsync(Query(id));
            var body = await response.Content.ReadAsStringAsync();
            Assert.Equal(404, (int)response.StatusCode);
            Assert.Equal("UNKNOWN_LOCATION", JsonDocument.Parse(body).RootElement.GetProperty("error").GetProperty("code").GetString());
            foreach (var secret in new[] { owner.Warehouse.Code, "SL-SECRET", "Z-SECRET", "A-01-01-01" }) Assert.DoesNotContain(secret, body, StringComparison.Ordinal);
        }
    }

    /// <summary>AC-7: a zoneId of another warehouse (S-FU02-43), a Bin or Warehouse id as zoneId (S-FU02-44) and another company's zone are 404.</summary>
    [Fact]
    public async Task AC7_a_zone_that_is_not_a_zone_or_storage_location_of_this_warehouse_is_404()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        var zone = w.Add(LocationType.Zone, "Z-1", sl);
        var bin = w.Bin("A-01-01-01", zone);
        var wh2 = w.Add(LocationType.Warehouse, "WH-2", w.Site);
        var sl2 = w.Add(LocationType.StorageLocation, "SL-2", wh2);
        var zone2 = w.Add(LocationType.Zone, "Z-2", sl2);
        w.Bin("B-01-01-01", zone2);
        var sibling = new LayoutWorld(_factory, tenant: w.Tenant);
        var siblingZone = sibling.Add(LocationType.Zone, "Z-S", sibling.Add(LocationType.StorageLocation, "SL-S", sibling.Warehouse));

        foreach (var z in new[] { sl2.Id, zone2.Id, bin.Id, w.Warehouse.Id, wh2.Id, siblingZone.Id, Guid.NewGuid() })
            Assert.Equal("UNKNOWN_LOCATION", await ErrorCode(w.GetAsync(Query(w.Warehouse.Id, z)), 404));

        Assert.Equal("Zone", (await w.ViewAsync(zone.Id)).GetProperty("scope").GetProperty("type").GetString());
        Assert.Equal("StorageLocation", (await w.ViewAsync(sl.Id)).GetProperty("scope").GetProperty("type").GetString());
    }

    // ── AC-8 ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>AC-8 (S-FU02-11): a missing / malformed warehouseId, a malformed zoneId, an includeInactive other than true / false → 400, the reader is never called.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("?warehouseId=")]
    [InlineData("?warehouseId=not-a-uuid")]
    [InlineData("?warehouseId=1234")]
    [InlineData("?warehouseId={W}&zoneId=zone-1")]
    [InlineData("?warehouseId={W}&includeInactive=True")]
    [InlineData("?warehouseId={W}&includeInactive=1")]
    public async Task AC8_bad_parameters_are_400_invalid_request_and_the_reader_is_not_called(string query)
    {
        var w = new LayoutWorld(_factory);
        var path = "/api/warehouse/layout-view" + query.Replace("{W}", w.Warehouse.Id.ToString("D"), StringComparison.Ordinal);
        Assert.Equal("INVALID_REQUEST", await ErrorCode(w.GetAsync(path), 400));
        Assert.Equal(0, _factory.Reads(w.Tenant));
    }

    /// <summary>AC-8 (S-FU02-59): a scope key in the query (any case, both spellings) is 400 <c>INVALID_REQUEST</c>; the reader is not called.</summary>
    [Theory]
    [InlineData("legalEntityId")]
    [InlineData("tenantId")]
    [InlineData("tenant_id")]
    [InlineData("LEGAL_ENTITY_ID")]
    public async Task AC8_a_scope_key_in_the_query_is_400(string key)
    {
        var w = new LayoutWorld(_factory);
        Assert.Equal("INVALID_REQUEST", await ErrorCode(w.GetAsync(Query(w.Warehouse.Id) + $"&{key}={w.Company:D}"), 400));
        Assert.Equal(0, _factory.Reads(w.Tenant));
    }

    /// <summary>AC-8 (S-FU02-60): an <c>X-Legal-Entity-Id</c> other than the token's company is 403 <c>CROSS_LE_FORBIDDEN</c>; the reader is not called.</summary>
    [Fact]
    public async Task AC8_a_company_header_other_than_the_tokens_is_403_cross_le_forbidden()
    {
        var w = new LayoutWorld(_factory);
        Assert.Equal("CROSS_LE_FORBIDDEN", await ErrorCode(w.GetAsync(Query(w.Warehouse.Id), null,
            r => r.Headers.TryAddWithoutValidation("X-Legal-Entity-Id", Guid.NewGuid().ToString("D"))), 403));
        Assert.Equal(0, _factory.Reads(w.Tenant));
        await w.GetAsync(Query(w.Warehouse.Id), null, r => r.Headers.TryAddWithoutValidation("X-Legal-Entity-Id", w.Company.ToString("D")));
        Assert.True(_factory.Reads(w.Tenant) > 0);                                  // the matching header passes
    }

    // ── AC-10 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>AC-10 (S-FU02-13): the reader only reads (source), the feature has no command, and a call leaves every collection of the tenant as it was.</summary>
    [Fact]
    public async Task AC10_the_layout_view_writes_nothing()
    {
        var reader = Assert.Single(SourceScan.Production(), f => f.RelativePath.EndsWith("/Warehouse/WarehouseLayoutReads.cs", StringComparison.Ordinal)).Body;
        Assert.Contains(".Find(", reader);
        Assert.Contains(".Aggregate(", reader);
        Assert.Contains(".CountDocuments", reader);
        Assert.DoesNotMatch(@"\.(Insert|Update|Replace|Delete|BulkWrite|FindOneAnd|Watch|DropCollection|CreateIndex)\w*\(", reader);
        Assert.DoesNotMatch(@"\$out|\$merge|\.Out\(|\.Merge\(|\.Lookup\(", reader);
        var feature = SourceScan.Production().Where(f => f.RelativePath.Contains("/Features/WarehouseLayoutView/", StringComparison.Ordinal)).ToList();
        Assert.True(feature.Count >= 4, $"vacuous scan: {feature.Count}");
        Assert.DoesNotContain(feature, f => f.RelativePath.Contains("/Commands/", StringComparison.Ordinal) || Regex.IsMatch(f.Body, @"\w+Command\b"));

        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        w.Balance(w.Bin("A-01-01-01", sl).Id, w.Warehouse.Id, 1m);
        var before = w.Footprint();
        await w.ViewAsync();
        await w.ViewAsync(token: w.Unkeyed);
        await w.ViewAsync(sl.Id, includeInactive: true);
        Assert.Equal(before, w.Footprint());
    }

    // ── AC-11, AC-14 ─────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-11: no JSON null anywhere; ids lower-case "D"; aisle a string with its zero padding (S-FU02-52: <c>01</c> and <c>1</c> are two aisles);
    /// rack / level / position integers; qty a decimal string (S-FU02-14).
    /// </summary>
    [Fact]
    public async Task AC11_no_null_and_the_wire_types_of_the_pack()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        var padded = w.Bin("01-02-03-04", sl);
        var plain = w.Bin("1-02-03-04", sl);
        w.Bin("odd", sl);
        w.Balance(padded.Id, w.Warehouse.Id, 1.5m);

        foreach (var token in new[] { w.Keyed, w.Unkeyed })
        {
            using var response = await w.GetAsync(Query(w.Warehouse.Id), token);
            var raw = await response.Content.ReadAsStringAsync();
            Assert.Equal(200, (int)response.StatusCode);
            Assert.DoesNotContain("null", raw, StringComparison.Ordinal);
            var view = JsonDocument.Parse(raw).RootElement;
            Assert.Equal(JsonValueKind.String, view.GetProperty("asOf").ValueKind);
            Assert.Equal("v1", view.GetProperty("contractVersion").GetString());
            var p = Node(view, "placed", padded);
            Assert.Equal(JsonValueKind.String, p.GetProperty("aisle").ValueKind);
            Assert.Equal("01", p.GetProperty("aisle").GetString());
            Assert.Equal("1", Node(view, "placed", plain).GetProperty("aisle").GetString());
            foreach (var m in new[] { "rack", "level", "position" }) Assert.Equal(JsonValueKind.Number, p.GetProperty(m).ValueKind);
            Assert.Equal((2, 3, 4), (p.GetProperty("rack").GetInt32(), p.GetProperty("level").GetInt32(), p.GetProperty("position").GetInt32()));
            Assert.Matches("^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$", p.GetProperty("id").GetString()!);
            Assert.Equal(JsonValueKind.Number, view.GetProperty("counts").GetProperty("bins").ValueKind);
            if (token == w.Keyed)
            {
                Assert.Equal(JsonValueKind.String, p.GetProperty("occ").GetProperty("qty").ValueKind);
                Assert.Matches(@"^-?\d+(\.\d{1,6})?$", p.GetProperty("occ").GetProperty("qty").GetString()!);
            }

            Assert.False(Has(view, "scope"));                                    // not requested → absent, not null
        }
    }

    /// <summary>AC-14: <c>asOf</c> is the moment the read started, UTC (the host clock).</summary>
    [Fact]
    public async Task AC14_asOf_is_the_utc_moment_the_read_started()
    {
        var w = new LayoutWorld(_factory);
        var before = _factory.Clock.GetUtcNow().AddSeconds(-1);
        var view = await w.ViewAsync();
        var after = _factory.Clock.GetUtcNow().AddSeconds(1);
        var text = view.GetProperty("asOf").GetString()!;
        Assert.EndsWith("Z", text, StringComparison.Ordinal);
        var asOf = DateTimeOffset.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
        Assert.InRange(asOf, before, after);
    }

    // ── AC-18 (server row), AC-41 ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-18 server row (S-FU02-41): <c>scopes[].bins</c> counts the SUBTREE — a storage location holding a direct bin and a zone with bins counts
    /// both; the zone only its own; each equals <c>counts.bins</c> when that node is the <c>zoneId</c>.
    /// </summary>
    [Fact]
    public async Task AC18_scope_bins_count_the_subtree_and_match_the_zone_view()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        w.Bin("S-01-01-01", sl);
        var zone = w.Add(LocationType.Zone, "Z-1", sl);
        w.Bin("A-01-01-01", zone);
        w.Bin("A-01-01-02", zone);
        w.Add(LocationType.Zone, "Z-EMPTY", sl);                                    // no bin → not a scope

        var view = await w.ViewAsync();
        Assert.Equal(["SL-1", "Z-1"], Codes(view, "scopes"));
        var slScope = Node(view, "scopes", sl);
        Assert.Equal((3L, "StorageLocation", "Active"), (slScope.GetProperty("bins").GetInt64(), slScope.GetProperty("type").GetString(),
            slScope.GetProperty("status").GetString()));
        Assert.Equal(2, Node(view, "scopes", zone).GetProperty("bins").GetInt64());
        foreach (var node in new[] { sl, zone })
            Assert.Equal(Node(view, "scopes", node).GetProperty("bins").GetInt64(), Count(await w.ViewAsync(node.Id), "bins"));
    }

    /// <summary>
    /// AC-41: an Archived warehouse (S-FU02-36) and an Archived zone (S-FU02-47) are 404; an Inactive warehouse / zone is 200 with its status
    /// (S-FU02-48, S-FU02-49); <c>scopes[]</c> leaves out an Archived zone even with bins below it (S-FU02-58), keeps an Inactive one; every listed
    /// scope opens as zoneId.
    /// </summary>
    [Fact]
    public async Task AC41_archived_is_404_inactive_is_200_with_its_status_and_scopes_leave_archived_out()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        var archivedZone = w.Add(LocationType.Zone, "Z-ARCHIVED", sl, LocationStatus.Archived);
        w.Bin("A-01-01-01", archivedZone);
        var inactiveZone = w.Add(LocationType.Zone, "Z-INACTIVE", sl, LocationStatus.Inactive);
        w.Bin("B-01-01-01", inactiveZone);

        Assert.Equal("UNKNOWN_LOCATION", await ErrorCode(w.GetAsync(Query(w.Warehouse.Id, archivedZone.Id)), 404));
        var zoneView = await w.ViewAsync(inactiveZone.Id);
        Assert.Equal("Inactive", zoneView.GetProperty("scope").GetProperty("status").GetString());
        Assert.Equal("Active", zoneView.GetProperty("warehouse").GetProperty("status").GetString());

        var view = await w.ViewAsync();
        Assert.Equal(["SL-1", "Z-INACTIVE"], Codes(view, "scopes"));
        Assert.Equal("Inactive", Node(view, "scopes", inactiveZone).GetProperty("status").GetString());
        Assert.All(view.GetProperty("scopes").EnumerateArray(), s => Assert.Contains(s.GetProperty("status").GetString(), new[] { "Active", "Inactive" }));
        foreach (var s in view.GetProperty("scopes").EnumerateArray())
            await Expect(w.GetAsync(Query(w.Warehouse.Id, Guid.Parse(s.GetProperty("id").GetString()!))), 200);

        var inactiveWarehouse = w.Add(LocationType.Warehouse, "WH-INACTIVE", w.Site, LocationStatus.Inactive);
        var inactiveView = await Expect(w.GetAsync(Query(inactiveWarehouse.Id)), 200);
        Assert.Equal(("WH-INACTIVE", "Inactive"), (inactiveView.GetProperty("warehouse").GetProperty("code").GetString(),
            inactiveView.GetProperty("warehouse").GetProperty("status").GetString()));
        var archivedWarehouse = w.Add(LocationType.Warehouse, "WH-ARCHIVED", w.Site, LocationStatus.Archived);
        Assert.Equal("UNKNOWN_LOCATION", await ErrorCode(w.GetAsync(Query(archivedWarehouse.Id)), 404));
    }

    // ── AC-39, AC-40 ─────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-39: without <c>inventory.stock.read</c> the answer is 200 with <c>stockDetail: false</c>, no <c>occ</c> anywhere, no
    /// <c>counts.stockOutsideTree</c>, but <c>hasStockOutsideTree</c>; occupied / counts identical to the keyed answer (S-FU02-33: detail always on →
    /// red; S-FU02-39: the outside count written without the key → red). No query value opens the detail.
    /// </summary>
    [Fact]
    public async Task AC39_without_the_stock_key_only_occupied_and_empty_and_no_count_of_outside_stock()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse, stockable: true);
        var twoSkus = w.Bin("A-01-01-01", sl);
        var oneSku = w.Bin("A-01-01-02", sl);
        w.Bin("A-01-01-03", sl);
        w.Bin("odd-1", sl);
        w.Balance(twoSkus.Id, w.Warehouse.Id, 1m);
        w.Balance(twoSkus.Id, w.Warehouse.Id, 2m);
        w.Balance(oneSku.Id, w.Warehouse.Id, 9m, lot: "L-1");
        w.Balance(sl.Id, w.Warehouse.Id, 1m);
        w.Balance(null, w.Warehouse.Id, 3m);                                         // outside the tree

        var keyed = await w.ViewAsync();
        Assert.True(keyed.GetProperty("stockDetail").GetBoolean());
        Assert.Equal(1, Count(keyed, "stockOutsideTree"));
        Assert.Equal(2, Node(keyed, "placed", twoSkus).GetProperty("occ").GetProperty("skus").GetInt32());
        Assert.False(Has(Node(keyed, "placed", twoSkus).GetProperty("occ"), "qty"));
        Assert.Equal("9.000", Node(keyed, "placed", oneSku).GetProperty("occ").GetProperty("qty").GetString());

        using var response = await w.GetAsync(Query(w.Warehouse.Id) + "&stockDetail=true&includeStockDetail=true", w.Unkeyed);
        var raw = await response.Content.ReadAsStringAsync();
        Assert.Equal(200, (int)response.StatusCode);
        var unkeyed = JsonDocument.Parse(raw).RootElement;
        Assert.False(unkeyed.GetProperty("stockDetail").GetBoolean());
        Assert.DoesNotContain("\"occ\"", raw, StringComparison.Ordinal);
        Assert.DoesNotContain("\"qty\"", raw, StringComparison.Ordinal);
        Assert.False(Has(unkeyed.GetProperty("counts"), "stockOutsideTree"));
        Assert.True(unkeyed.GetProperty("hasStockOutsideTree").GetBoolean());
        Assert.Equal(1, _factory.Reads(w.Tenant, nameof(CountingLayoutReader.CountStockOutsideTreeAsync)));   // only the keyed call counted
        Assert.Equal(1, _factory.Reads(w.Tenant, nameof(CountingLayoutReader.HasStockOutsideTreeAsync)));     // the unkeyed call asked "any?"

        foreach (var list in new[] { "placed", "unplaced" })
            Assert.Equal(keyed.GetProperty(list).EnumerateArray().Select(b => (b.GetProperty("id").GetString(), b.GetProperty("occupied").GetBoolean())),
                unkeyed.GetProperty(list).EnumerateArray().Select(b => (b.GetProperty("id").GetString(), b.GetProperty("occupied").GetBoolean())));
        foreach (var m in new[] { "bins", "placed", "unplaced", "occupied", "empty", "stockOnNonBin" }) Assert.Equal(Count(keyed, m), Count(unkeyed, m));
        Assert.Equal(Codes(keyed, "stockOnNonBin"), Codes(unkeyed, "stockOnNonBin"));
    }

    /// <summary>
    /// AC-40: the balance branch is the caller's tenant + company — rows of another tenant / company at the same location and warehouse ids
    /// fill nothing and count nothing (S-FU02-34: drop TenantId, then LegalEntityId, from the BalanceScope; S-FU02-35: the outside-tree
    /// filter without the BalanceScope → the count and the unkeyed flag are red). The own empty-warehouse row fills its bin.
    /// </summary>
    [Fact]
    public async Task AC40_rows_of_another_tenant_or_company_fill_and_count_nothing()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        var own = w.Bin("A-01-01-01", sl);
        var foreignOnly = w.Bin("A-01-01-02", sl);
        var otherTenant = Guid.NewGuid();
        var otherCompany = Guid.NewGuid();
        w.Balance(own.Id, null, 2m);
        foreach (var (t, c) in new[] { (otherTenant, w.Company), (w.Tenant, otherCompany) })
        {
            w.Balance(foreignOnly.Id, null, 5m, tenant: t, company: c);                 // the empty-warehouse row of another scope
            w.Balance(foreignOnly.Id, w.Warehouse.Id, 5m, tenant: t, company: c);
            w.Balance(own.Id, w.Warehouse.Id, 7m, tenant: t, company: c);
            w.Balance(null, w.Warehouse.Id, 4m, tenant: t, company: c);                 // outside the tree — of another scope
        }

        var keyed = await w.ViewAsync();
        Assert.True(Node(keyed, "placed", own).GetProperty("occupied").GetBoolean());
        Assert.Equal((1, "2.000"), (Node(keyed, "placed", own).GetProperty("occ").GetProperty("rows").GetInt32(),
            Node(keyed, "placed", own).GetProperty("occ").GetProperty("qty").GetString()));
        Assert.False(Node(keyed, "placed", foreignOnly).GetProperty("occupied").GetBoolean());
        Assert.Equal((1, 1), (Count(keyed, "occupied"), Count(keyed, "empty")));
        Assert.Equal(0, Count(keyed, "stockOutsideTree"));
        Assert.False(keyed.GetProperty("hasStockOutsideTree").GetBoolean());
        var unkeyed = await w.ViewAsync(token: w.Unkeyed);
        Assert.False(unkeyed.GetProperty("hasStockOutsideTree").GetBoolean());
        Assert.False(Node(unkeyed, "placed", foreignOnly).GetProperty("occupied").GetBoolean());
    }
}

/// <summary>AC-9 on a host whose <c>MaxBins</c> is 3 (the option, not a constant).</summary>
public sealed class WarehouseLayoutViewThresholdTests : IClassFixture<SmallThresholdLayoutViewApiFactory>
{
    private readonly SmallThresholdLayoutViewApiFactory _factory;

    public WarehouseLayoutViewThresholdTests(SmallThresholdLayoutViewApiFactory factory) => _factory = factory;

    /// <summary>
    /// AC-9: above <c>MaxBins</c> → 200 <c>requiresScope: true</c>, <c>counts</c> carries only <c>bins</c> (no occupied / empty / outside-tree
    /// member — not even 0; S-FU02-40, S-FU02-45), the lists are empty, <c>scopes[]</c> is full and no bin or balance is read (S-FU02-12);
    /// the same in a zone scope; at the threshold the bins are read.
    /// </summary>
    [Fact]
    public async Task AC9_above_MaxBins_requires_a_scope_and_reads_no_bin_and_no_balance()
    {
        var w = new LayoutWorld(_factory);
        var sl = w.Add(LocationType.StorageLocation, "SL-1", w.Warehouse);
        var big = w.Add(LocationType.Zone, "Z-BIG", sl);
        foreach (var n in Enumerable.Range(1, 4)) w.Bin($"A-01-01-{n:00}", big);
        var small = w.Add(LocationType.Zone, "Z-SMALL", sl);
        foreach (var n in Enumerable.Range(1, 3)) w.Bin($"B-01-01-{n:00}", small);
        w.Balance(null, w.Warehouse.Id, 5m);

        foreach (var (zone, bins) in new[] { ((Guid?)null, 7L), (big.Id, 4L) })
        foreach (var token in new[] { w.Keyed, w.Unkeyed })
        {
            var view = await w.ViewAsync(zone, token: token);
            Assert.True(view.GetProperty("requiresScope").GetBoolean());
            Assert.Equal(["bins"], view.GetProperty("counts").EnumerateObject().Select(p => p.Name));
            Assert.Equal(bins, view.GetProperty("counts").GetProperty("bins").GetInt64());
            Assert.False(Has(view, "hasStockOutsideTree"));
            foreach (var list in new[] { "placed", "unplaced", "stockOnNonBin" }) Assert.Empty(view.GetProperty(list).EnumerateArray());
            Assert.Equal(["SL-1", "Z-BIG", "Z-SMALL"], Codes(view, "scopes"));
            Assert.Equal(zone is not null, Has(view, "scope"));
        }

        foreach (var method in new[] { nameof(CountingLayoutReader.BinsAsync), nameof(CountingLayoutReader.NonBinNodesAsync), nameof(CountingLayoutReader.OccupancyAsync),
                     nameof(CountingLayoutReader.TreeAsync), nameof(CountingLayoutReader.CountStockOutsideTreeAsync), nameof(CountingLayoutReader.HasStockOutsideTreeAsync) })
            Assert.Equal(0, _factory.Reads(w.Tenant, method));

        var atThreshold = await w.ViewAsync(small.Id);
        Assert.False(atThreshold.GetProperty("requiresScope").GetBoolean());
        Assert.Equal(3, Count(atThreshold, "placed"));
        Assert.Equal(1, _factory.Reads(w.Tenant, nameof(CountingLayoutReader.BinsAsync)));
    }
}
