using System.Text.Json;
using Diten.CrmService.Api.Models.CRM;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.VisitReport.Handlers.QueryHandlers;
using Diten.CrmService.Application.Features.VisitReport.Queries;
using Diten.CrmService.Application.Features.VisitReport.V2;
using Diten.CrmService.Domain.Entities;
using Xunit;
using PlanAtom = Diten.CrmService.Domain.Entities.PlannedVisit;
using ReportEntity = Diten.CrmService.Domain.Entities.VisitReport;

namespace Diten.CrmService.Application.Tests.VisitWorkspace;

/// <summary>
/// WP-VW-W4-FIX-f — the pharmacy report's optional stock quantity (<c>pharmacy.stock[].quantity</c>, GSKU sales boxes,
/// 0–100 000, null = not given) on the PRODUCTION rules, handlers, wire model and Mongo class maps: the limits on a draft, a
/// submit and an amendment; optional beside the still required level; stored and read back (an old document reads null); an
/// amendment keeps the old and the new value; tenant and ownership unchanged; the same limits on a sales row's
/// <c>boxesPerMonth</c> (K-f6).
/// </summary>
public sealed partial class VwW4ReportV2Tests
{
    private static readonly Guid StockGsku = Guid.Parse("f0000000-0000-0000-0000-0000000000f1");
    private static readonly JsonSerializerOptions WireJson = new(JsonSerializerDefaults.Web); // = AddControllers()' default

    private static VisitReportV2Body PharmacyBody(int? quantity, string? level = "enough", int? boxes = null) => new(
        new VisitReportGeneral { VisitKindCode = "in_person", MetRoleCode = "pharmacist" }, null, null,
        new VisitReportPharmacy
        {
            Stock = { new VisitReportStockRow { GskuId = StockGsku, LevelCode = level, Quantity = quantity } },
            Sales = { new VisitReportSalesRow { GskuId = StockGsku, TrendCode = "up", BoxesPerMonth = boxes } }
        },
        new VisitReportSafety { AdverseEvent = false }, new VisitReportFollowUp());

    // ═══ AC-1 · the limits ═════════════════════════════════════════════════════════════════════════════════

    [Theory]
    [InlineData(-1, false)]
    [InlineData(100001, false)]
    [InlineData(0, true)]
    [InlineData(100000, true)]
    [InlineData(null, true)]
    public async Task FixF_AC1_a_stock_quantity_is_0_to_100000_or_empty_on_a_draft_a_submit_and_an_amendment(int? quantity, bool valid)
    {
        Assert.Equal(valid, VisitReportV2Rules.Shape(PharmacyBody(quantity)) is null);

        var w = new World();
        var draft = await w.Handlers().Handle(new SaveVisitReportV2DraftCommand(w.PharmacyPlan().Id, PharmacyBody(quantity), null), default);
        AssertShape(draft, valid, 201);
        Assert.Equal(valid ? 1 : 0, w.Reports.Items.Count); // a refused draft stores nothing

        var w2 = new World();
        var plan = w2.PharmacyPlan();
        AssertShape(await w2.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, PharmacyBody(quantity), null), default), valid);
        Assert.Equal(valid ? 1 : 0, w2.Reports.Items.Count);

        var w3 = new World();
        var id = (await w3.Handlers().Handle(new SubmitVisitReportV2Command(w3.PharmacyPlan().Id, PharmacyBody(7), null), default)).Data!.VisitReportId!.Value;
        AssertShape(await w3.Handlers().Handle(new AmendVisitReportV2Command(id, "Sayım düzeltildi", PharmacyBody(quantity), null), default), valid);
    }

    /// <summary>One bad row among good ones is enough.</summary>
    [Fact]
    public void FixF_AC1_every_stock_row_is_checked()
    {
        var body = PharmacyBody(5);
        body.Pharmacy!.Stock.Add(new VisitReportStockRow { GskuId = Guid.NewGuid(), LevelCode = "low" });
        Assert.Null(VisitReportV2Rules.Shape(body));
        body.Pharmacy.Stock.Add(new VisitReportStockRow { GskuId = Guid.NewGuid(), LevelCode = "low", Quantity = -1 });
        Assert.Contains("stock quantity", VisitReportV2Rules.Shape(body));
    }

    private static void AssertShape(Response<VisitReportV2SaveResultDto> response, bool valid, int? success = null)
    {
        if (valid)
        {
            Assert.True(response.IsSuccessful, string.Join(",", response.Errors ?? Array.Empty<string>()));
            if (success is { } code) Assert.Equal(code, response.StatusCode);
            return;
        }

        Assert.Equal(400, response.StatusCode);
        Assert.Contains(VisitReportV2Errors.Invalid, response.Errors!);
        Assert.Equal("report_v2_invalid", VisitReportV2Errors.Invalid);
    }

    // ═══ AC-2 · optional; the level stays required ═════════════════════════════════════════════════════════

    [Fact]
    public async Task FixF_AC2_a_client_that_never_sends_the_quantity_submits_as_before()
    {
        var w = new World();
        var plan = w.PharmacyPlan();
        // the body of an old client, as JSON on the wire: no "quantity" member at all
        var request = JsonSerializer.Deserialize<VisitReportV2Request>($$"""
            { "plannedVisitId": "{{plan.Id:D}}", "general": { "visitKindCode": "in_person", "metRoleCode": "pharmacist" },
              "pharmacy": { "stock": [{ "gskuId": "{{StockGsku:D}}", "levelCode": "enough", "nearExpiry": true, "returnIssue": false }],
                            "sales": [{ "gskuId": "{{StockGsku:D}}", "trendCode": "up" }] },
              "safety": { "adverseEvent": false } }
            """, WireJson)!;

        var ok = await w.Handlers().Handle(new SubmitVisitReportV2Command(request.PlannedVisitId, request.ToBody(), null), default);

        Assert.True(ok.IsSuccessful, string.Join(",", ok.Data?.Missing.Select(m => m.Field) ?? Array.Empty<string>()));
        Assert.Equal(201, ok.StatusCode); // the first submit creates the report …
        Assert.Equal(200, (await w.Handlers().Handle(new SubmitVisitReportV2Command(request.PlannedVisitId, request.ToBody(), null), default)).StatusCode); // … again inside the window: 200
        var row = w.Reports.Items.Single().Pharmacy!.Stock.Single();
        Assert.Equal(("enough", true, (int?)null), (row.LevelCode, row.NearExpiry, row.Quantity));
    }

    [Fact]
    public async Task FixF_AC2_a_quantity_never_stands_in_for_the_level()
    {
        var w = new World();
        var refused = await w.Handlers().Handle(new SubmitVisitReportV2Command(w.PharmacyPlan().Id, PharmacyBody(12, level: null), null), default);

        Assert.Equal(400, refused.StatusCode);
        Assert.Contains(VisitReportV2Errors.Incomplete, refused.Errors!);
        var only = Assert.Single(refused.Data!.Missing);
        Assert.Equal((VisitReportV2Sections.Pharmacy, (Guid?)StockGsku, "stock.levelCode"), (only.Section, only.ProductId, only.Field));
        Assert.Empty(w.Reports.Items);
    }

    // ═══ AC-3 · stored and read ════════════════════════════════════════════════════════════════════════════

    [Theory]
    [InlineData(24)]
    [InlineData(0)]
    [InlineData(null)]
    public async Task FixF_AC3_the_quantity_sent_is_the_quantity_read_by_the_prefill_and_the_report(int? quantity)
    {
        var w = new World();
        w.Reports.CloneOnRead = true;
        var plan = w.PharmacyPlan();
        var request = JsonSerializer.Deserialize<VisitReportV2Request>(
            JsonSerializer.Serialize(new { plannedVisitId = plan.Id, general = PharmacyBody(null).General, pharmacy = new
            {
                stock = new[] { new { gskuId = StockGsku, levelCode = "enough", quantity } },
                sales = new[] { new { gskuId = StockGsku, trendCode = "up" } }
            }, safety = new { adverseEvent = false } }, WireJson), WireJson)!;
        var id = (await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, request.ToBody(), null), default)).Data!.VisitReportId!.Value;

        // through the production Mongo class maps, as the store does
        w.Reports.Items[0] = ThroughMongo(w.Reports.Items[0], _ => { });

        Assert.Equal(quantity, QuantityOnTheWire(await PrefillAsync(w, plan), "body"));
        Assert.Equal(quantity, QuantityOnTheWire(await ReadAsync(w, id), null));
    }

    [Fact]
    public async Task FixF_AC3_a_report_stored_before_the_field_reads_null()
    {
        var w = new World();
        var plan = w.PharmacyPlan();
        var id = (await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, PharmacyBody(24), null), default)).Data!.VisitReportId!.Value;
        w.Reports.Items[0] = ThroughMongo(w.Reports.Items[0], doc =>
        {
            var row = doc["Pharmacy"]["Stock"].AsBsonArray[0].AsBsonDocument;
            Assert.Equal(24, row["Quantity"].AsInt32);
            row.Remove("Quantity"); // the shape of every document written before W4-FIX-f
        });

        Assert.Equal("enough", w.Reports.Items[0].Pharmacy!.Stock.Single().LevelCode);
        Assert.Null(QuantityOnTheWire(await PrefillAsync(w, plan), "body"));
        Assert.Null(QuantityOnTheWire(await ReadAsync(w, id), null));
    }

    private static ReportEntity ThroughMongo(ReportEntity report, Action<MongoDB.Bson.BsonDocument> edit)
    {
        Diten.CrmService.Persistence.DependencyInjection.EnsureClassMapsForTests();
        var doc = MongoDB.Bson.BsonExtensionMethods.ToBsonDocument(report);
        edit(doc);
        return MongoDB.Bson.Serialization.BsonSerializer.Deserialize<ReportEntity>(doc);
    }

    private static async Task<object> PrefillAsync(World w, PlanAtom plan)
        => (await w.Queries().Handle(new GetVisitReportV2PrefillQuery(plan.Id), default)).Data!;

    private static async Task<object> ReadAsync(World w, Guid id)
        => (await new GetVisitReportByIdHandler(w.Ctx(), w.Reports, w.Plans, w.Caller()).Handle(new GetVisitReportByIdQuery(id), default)).Data!;

    /// <summary>The answer as the client sees it: <c>[root.]pharmacy.stock[0].quantity</c> (the member must be there).</summary>
    private static int? QuantityOnTheWire(object dto, string? root)
    {
        var json = JsonSerializer.SerializeToElement(dto, dto.GetType(), WireJson);
        if (root is not null) json = json.GetProperty(root);
        var value = json.GetProperty("pharmacy").GetProperty("stock")[0].GetProperty("quantity");
        return value.ValueKind == JsonValueKind.Null ? null : value.GetInt32();
    }

    // ═══ AC-4 · the amendment ══════════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task FixF_AC4_an_amended_quantity_is_recorded_with_its_old_and_new_value()
    {
        var w = new World();
        var id = (await w.Handlers().Handle(new SubmitVisitReportV2Command(w.PharmacyPlan().Id, PharmacyBody(24), null), default)).Data!.VisitReportId!.Value;

        Assert.True((await w.Handlers().Handle(new AmendVisitReportV2Command(id, "Sayım düzeltildi", PharmacyBody(30), null), default)).IsSuccessful);

        var report = w.Reports.Items.Single();
        var change = Assert.Single(report.Amendments.Single().Changes); // nothing else changed
        Assert.Equal("pharmacy.stock", change.Path);
        Assert.Equal((24, 30), (QuantityIn(change.Old), QuantityIn(change.New)));
        Assert.Equal(30, report.Pharmacy!.Stock.Single().Quantity);

        static int QuantityIn(string? json) => JsonDocument.Parse(json!).RootElement[0].GetProperty("quantity").GetInt32();
    }

    // ═══ AC-9 · tenant and ownership, with a quantity in the body ══════════════════════════════════════════

    [Fact]
    public async Task FixF_AC9_another_tenants_visit_is_404_and_another_reps_is_403_with_a_quantity_too()
    {
        var w = new World();
        var foreign = w.PharmacyPlan();
        foreign.TenantId = Guid.NewGuid();
        Assert.Equal(404, (await w.Handlers().Handle(new SaveVisitReportV2DraftCommand(foreign.Id, PharmacyBody(12), null), default)).StatusCode);
        Assert.Equal(404, (await w.Handlers().Handle(new SubmitVisitReportV2Command(foreign.Id, PharmacyBody(12), null), default)).StatusCode);
        Assert.Equal(404, (await w.Queries().Handle(new GetVisitReportV2PrefillQuery(foreign.Id), default)).StatusCode);

        var id = (await w.Handlers().Handle(new SubmitVisitReportV2Command(w.PharmacyPlan().Id, PharmacyBody(12), null), default)).Data!.VisitReportId!.Value;
        Assert.Equal(403, (await w.Handlers().Handle(new AmendVisitReportV2Command(id, "x", PharmacyBody(13), null, "rep-2"), default)).StatusCode);
        w.Reports.Items.Single().TenantId = Guid.NewGuid();
        Assert.Equal(404, (await w.Handlers().Handle(new AmendVisitReportV2Command(id, "x", PharmacyBody(13), null), default)).StatusCode);
        Assert.Equal(12, w.Reports.Items.Single().Pharmacy!.Stock.Single().Quantity);
    }

    // ═══ AC-10 · boxes / month (K-f6) ══════════════════════════════════════════════════════════════════════

    [Theory]
    [InlineData(-1, false)]
    [InlineData(100001, false)]
    [InlineData(0, true)]
    [InlineData(100000, true)]
    [InlineData(null, true)]
    public async Task FixF_AC10_boxes_per_month_is_0_to_100000_or_empty(int? boxes, bool valid)
    {
        Assert.Equal(valid, VisitReportV2Rules.Shape(PharmacyBody(null, boxes: boxes)) is null);
        var w = new World();
        AssertShape(await w.Handlers().Handle(new SubmitVisitReportV2Command(w.PharmacyPlan().Id, PharmacyBody(null, boxes: boxes), null), default), valid);
    }
}
