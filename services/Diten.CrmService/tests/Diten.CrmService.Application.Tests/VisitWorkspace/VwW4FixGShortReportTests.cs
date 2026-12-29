using System.Runtime.CompilerServices;
using System.Text.Json;
using Diten.CrmService.Api.Models.CRM;
using Diten.CrmService.Application.Features.DoctorInsights;
using Diten.CrmService.Application.Features.VisitPresentation;
using Diten.CrmService.Application.Features.VisitReport.Commands;
using Diten.CrmService.Application.Features.VisitReport.V2;
using Diten.CrmService.Application.Tests.PlannedVisit;
using Diten.CrmService.Domain.Entities;
using Xunit;
using PlanAtom = Diten.CrmService.Domain.Entities.PlannedVisit;
using ExecutionEntity = Diten.CrmService.Domain.Entities.VisitExecution;
using ReportEntity = Diten.CrmService.Domain.Entities.VisitReport;

namespace Diten.CrmService.Application.Tests.VisitWorkspace;

/// <summary>
/// WP-VW-W4-FIX-g (AC-1 pre-fill, AC-3 … AC-7, AC-12 server half, AC-14) — the SHORT report of a quick (light) visit on the
/// PRODUCTION rules, handlers and wire model: what it asks and what it does not, the depth read from the stored plan only,
/// the shape limits unchanged, no journey moved, nothing refused by the doctor insights, a full report unchanged.
/// </summary>
public sealed partial class VwW4ReportV2Tests
{
    private static readonly Guid GskuG = Guid.Parse("f0000000-0000-0000-0000-0000000000f1");

    /// <summary>A quick unplanned doctor visit: its product is an EXTRA item, as the create handler writes it.</summary>
    private static PlanAtom Light(PlanAtom plan)
    {
        plan.VisitDepth = PlannedVisitDepths.Light;
        plan.Source = PlannedVisitSource.Unplanned;
        foreach (var item in plan.ContentItems) item.Source = PlannedVisitContentItemSources.RepExtra;
        return plan;
    }

    private static VisitReportV2Body ShortDoctor(PlanAtom plan, bool? presented = true, bool? adverseEvent = false) => new(
        new VisitReportGeneral { VisitKindCode = "in_person", MetContactId = plan.ContactId, GeneralNote = "Uğradım" },
        new List<VisitReportProductSection> { new() { ProductId = ProductA, Presented = presented } },
        new VisitReportDoctorLevel(), null,
        new VisitReportSafety { AdverseEvent = adverseEvent, OffLabelRequest = false }, new VisitReportFollowUp());

    private static VisitReportV2Body ShortPharmacy(params VisitReportStockRow[] stock) => new(
        new VisitReportGeneral { VisitKindCode = "in_person", MetRoleCode = "pharmacist" }, null, null,
        new VisitReportPharmacy { Stock = stock.ToList() }, new VisitReportSafety { AdverseEvent = false }, new VisitReportFollowUp());

    private static string[] Fields(VisitReportV2SaveResultDto? result) => result!.Missing.Select(m => m.Section + "|" + m.ProductId?.ToString("D") + "|" + m.Field).ToArray();

    // ═══ AC-1 · the pre-fill says the depth and what the presentation already answered ═════════════════════════

    [Fact]
    public async Task FixG_AC1_the_prefill_says_light_and_a_timed_product_is_presented()
    {
        var w = new World();
        var plan = Light(w.DoctorPlan());
        plan.ContentItems.Add(new PlannedVisitContentItem { ProductId = ProductB, Order = 2, Source = PlannedVisitContentItemSources.RepExtra });
        w.Executions.Items.Add(new ExecutionEntity
        {
            TenantId = Tenant, PlannedVisitId = plan.Id, ResourceId = Rep, Status = VisitExecutionStatus.Finished, Kind = VisitExecutionKinds.InPerson,
            StartedAt = w.Clock.GetUtcNow().AddMinutes(-5), FinishedAt = w.Clock.GetUtcNow(),
            ProductTimings = { new VisitExecutionProductTiming { ProductId = ProductA, Seconds = 40 }, new VisitExecutionProductTiming { ProductId = ProductB, Seconds = 0 } }
        });

        var dto = (await w.Queries().Handle(new GetVisitReportV2PrefillQuery(plan.Id), default)).Data!;
        Assert.Equal("light", JsonSerializer.SerializeToElement(dto, WireJson).GetProperty("visitDepth").GetString());
        Assert.Equal(new bool?[] { true, null }, dto.Body.ProductSections!.Select(s => s.Presented)); // not timed: the rep answers

        var full = w.DoctorPlan();
        var fullDto = (await w.Queries().Handle(new GetVisitReportV2PrefillQuery(full.Id), default)).Data!;
        Assert.Equal("full", JsonSerializer.SerializeToElement(fullDto, WireJson).GetProperty("visitDepth").GetString());
        Assert.Null(fullDto.Body.ProductSections![0].Presented);
        Assert.Equal("light", (await w.Queries().Handle(new GetVisitReportV2PrefillQuery(Light(w.PharmacyPlan()).Id), default)).Data!.VisitDepth);
    }

    // ═══ AC-3 · the short doctor report ════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task FixG_AC3a_the_short_doctor_report_is_accepted_with_one_answer_per_product()
    {
        var w = new World();
        w.Mdm.Available = true; // a competitor list exists, the potential and the total are due: none of it is asked
        var plan = Light(w.DoctorPlan());
        // the client's JSON on the wire
        var request = JsonSerializer.Deserialize<VisitReportV2Request>($$"""
            { "plannedVisitId": "{{plan.Id:D}}", "general": { "visitKindCode": "in_person", "metContactId": "{{plan.ContactId:D}}", "generalNote": "Uğradım" },
              "productSections": [{ "productId": "{{ProductA:D}}", "presented": true }], "safety": { "adverseEvent": false, "offLabelRequest": false } }
            """, WireJson)!;

        var first = await w.Handlers().Handle(new SubmitVisitReportV2Command(request.PlannedVisitId, request.ToBody(), null), default);
        Assert.True(first.IsSuccessful, string.Join(",", first.Data is null ? first.Errors! : Fields(first.Data)));
        Assert.Equal(200, (await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, request.ToBody(), null), default)).StatusCode);

        var stored = ThroughMongo(w.Reports.Items.Single(), _ => { });
        Assert.Equal((VisitReportStatus.Submitted, "Uğradım"), (stored.ReportStatus, stored.General!.GeneralNote));
        Assert.True(stored.ProductSections.Single().Presented);
    }

    [Fact]
    public async Task FixG_AC3b_each_product_needs_its_presented_answer()
    {
        var w = new World();
        var plan = Light(w.DoctorPlan());
        var refused = await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, ShortDoctor(plan, presented: null), null), default);
        Assert.Equal(400, refused.StatusCode);
        Assert.Contains("report_incomplete", refused.Errors!);
        Assert.Equal(new[] { $"product|{ProductA:D}|presented" }, Fields(refused.Data));
        Assert.Empty(w.Reports.Items);

        // "not presented" is an answer
        Assert.True((await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, ShortDoctor(plan, presented: false), null), default)).IsSuccessful);
    }

    [Fact]
    public async Task FixG_AC3c_the_adverse_event_and_off_label_questions_stay_required()
    {
        var w = new World();
        var plan = Light(w.DoctorPlan());
        var refused = await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, ShortDoctor(plan, adverseEvent: null), null), default);
        Assert.Equal(400, refused.StatusCode);
        Assert.Equal(new[] { "safety||adverseEvent" }, Fields(refused.Data));

        var noNote = ShortDoctor(plan, adverseEvent: true);
        noNote.Safety!.OffLabelRequest = null;
        Assert.Equal(new[] { "safety||adverseEventNote", "safety||offLabelRequest" },
            Fields((await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, noNote, null), default)).Data));
    }

    // ═══ AC-4 · the full report is unchanged; the depth is the stored plan's ═══════════════════════════════════

    [Theory]
    [InlineData(false)] // a full unplanned visit
    [InlineData(true)]  // a planned visit
    public async Task FixG_AC4_the_short_body_is_incomplete_on_a_full_visit_and_presented_is_not_stored(bool planned)
    {
        var w = new World();
        var plan = w.DoctorPlan();
        if (!planned)
        {
            Light(plan);
            plan.VisitDepth = PlannedVisitDepths.Full;
        }

        // the client claims "light" in the JSON: no such member, the stored plan decides
        var request = JsonSerializer.Deserialize<VisitReportV2Request>($$"""
            { "plannedVisitId": "{{plan.Id:D}}", "visitDepth": "light", "light": true, "general": { "visitKindCode": "in_person", "metContactId": "{{plan.ContactId:D}}" },
              "productSections": [{ "productId": "{{ProductA:D}}", "presented": true }], "safety": { "adverseEvent": false, "offLabelRequest": false } }
            """, WireJson)!;
        var refused = await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, request.ToBody(), null), default);
        Assert.Equal(400, refused.StatusCode);
        Assert.Contains("report_incomplete", refused.Errors!);
        Assert.Contains("doctor||totalMonthlyPatients", Fields(refused.Data));
        Assert.Contains($"product|{ProductA:D}|visitSuccessCode", Fields(refused.Data));
        Assert.DoesNotContain($"product|{ProductA:D}|presented", Fields(refused.Data));

        var complete = w.Complete(plan);
        complete.ProductSections![0].Presented = true; // never stored on a full report: not by the draft, the submit or the correction
        Assert.True((await w.Handlers().Handle(new SaveVisitReportV2DraftCommand(plan.Id, complete, null), default)).IsSuccessful);
        Assert.Null(w.Reports.Items.Single().ProductSections.Single().Presented);
        complete.ProductSections[0].Presented = true;
        var sent = await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, complete, null), default);
        Assert.True(sent.IsSuccessful);
        Assert.Null(w.Reports.Items.Single().ProductSections.Single().Presented);
        var amended = w.Complete(plan);
        amended.ProductSections![0].Presented = true;
        Assert.True((await w.Handlers().Handle(new AmendVisitReportV2Command(sent.Data!.VisitReportId!.Value, "Not düzeltildi", amended, null), default)).IsSuccessful);
        Assert.Null(w.Reports.Items.Single().ProductSections.Single().Presented);
        Assert.DoesNotContain(w.Reports.Items.Single().Amendments.Single().Changes, c => c.Path.Contains("presented"));
    }

    // ═══ AC-5 · the shape limits ═══════════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task FixG_AC5_the_shape_limits_hold_on_a_short_report_too()
    {
        var w = new World();
        var plan = Light(w.DoctorPlan());
        var body = ShortDoctor(plan);
        body.ProductSections![0].Minutes = 999;
        foreach (var refused in new[]
                 {
                     await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, body, null), default),
                     await w.Handlers().Handle(new SaveVisitReportV2DraftCommand(plan.Id, body, null), default)
                 })
        {
            Assert.Equal(400, refused.StatusCode);
            Assert.Contains("report_v2_invalid", refused.Errors!);
        }

        Assert.Empty(w.Reports.Items);
    }

    // ═══ AC-6 · the short pharmacy report ══════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task FixG_AC6_the_short_pharmacy_report_asks_the_met_person_and_only_the_rows_that_are_entered()
    {
        var w = new World();
        w.Mdm.Available = true;
        w.Mdm.GskuProducts[GskuG] = ProductA; // a stocked GSKU's product HAS a competitor list
        var plan = Light(w.PharmacyPlan());

        // 1 · no row, no competitor answer: accepted
        Assert.True((await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, ShortPharmacy(), null), default)).IsSuccessful);

        // 2 · a row that is entered needs its level; the competitors are still not asked
        var row = await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, ShortPharmacy(new VisitReportStockRow { GskuId = GskuG }), null), default);
        Assert.Equal(400, row.StatusCode);
        Assert.Equal(new[] { $"pharmacy|{GskuG:D}|stock.levelCode" }, Fields(row.Data));
        Assert.True((await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id,
            ShortPharmacy(new VisitReportStockRow { GskuId = GskuG, LevelCode = "low" }), null), default)).IsSuccessful);

        // 3 · who was met and the adverse event stay required
        var empty = ShortPharmacy();
        empty.General!.MetRoleCode = null;
        empty.Safety!.AdverseEvent = null;
        Assert.Equal(new[] { "safety||adverseEvent", "general||metRoleCode" },
            Fields((await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, empty, null), default)).Data));

        // the full pharmacy visit still asks the competitors
        var full = w.PharmacyPlan();
        Assert.Contains("pharmacy||competitors", Fields((await w.Handlers().Handle(new SubmitVisitReportV2Command(full.Id,
            ShortPharmacy(new VisitReportStockRow { GskuId = GskuG, LevelCode = "low" }), null), default)).Data));
    }

    // ═══ AC-7 · no side effect it must not have ════════════════════════════════════════════════════════════════

    [Fact]
    public async Task FixG_AC7_the_short_report_moves_no_journey_and_hands_the_doctor_insights_nothing_to_write()
    {
        var w = new World();
        var plan = Light(w.DoctorPlan());
        w.Journey((null, 0), (null, 1), (null, 2));

        Assert.True((await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, ShortDoctor(plan), null), default)).IsSuccessful);

        Assert.Empty(w.Progress.Items); // the visit's products are extra items: told, no journey moved
        var section = w.Reports.Items.Single().ProductSections.Single();
        Assert.Equal((true, true), (section.Unplanned, section.Extra));
        var record = Assert.Single(w.Recorder.Records);
        Assert.Equal((plan.ContactId, (int?)null), ((Guid?)record.ContactId, record.Total));
        var product = Assert.Single(record.Products);
        Assert.Equal((ProductA, (bool?)null, (string?)null), (product.ProductId, product.NoPatients, product.ShareBucket));
        Assert.Null(product.Rows);
    }

    // ═══ AC-12 · the shared fixture, server half ═══════════════════════════════════════════════════════════════

    [Fact]
    public void FixG_AC12_the_servers_missing_answers_are_the_shared_fixtures()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(FixturePath()));
        var cases = doc.RootElement.GetProperty("cases").EnumerateArray().ToList();
        Assert.True(cases.Count >= 11);
        foreach (var c in cases)
        {
            HashSet<Guid> Ids(string name) => c.TryGetProperty(name, out var a) ? a.EnumerateArray().Select(x => x.GetGuid()).ToHashSet() : new HashSet<Guid>();
            bool Flag(string name) => c.TryGetProperty(name, out var f) && f.GetBoolean();
            var body = JsonSerializer.Deserialize<VisitReportV2Body>(c.GetProperty("body").GetRawText(), WireJson)!;
            var context = new VisitReportV2CheckContext(c.GetProperty("kind").GetString()!, Ids("planned"), Ids("due"), Flag("totalDue"),
                Ids("competitorsListed"), Flag("pharmacyCompetitorsListed"), Light: Flag("light"));

            var missing = VisitReportV2Rules.Missing(body, context)
                .Select(m => m.Section + "|" + m.ProductId?.ToString("D") + "|" + m.Field).OrderBy(x => x, StringComparer.Ordinal).ToArray();

            Assert.True(c.GetProperty("missing").EnumerateArray().Select(x => x.GetString()!).OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(missing),
                c.GetProperty("name").GetString() + " → " + string.Join(", ", missing));

            if (!c.TryGetProperty("sentSales", out var sent)) continue; // F-6 — the sales rows the sent report keeps
            if (context.Light) VisitReportV2Rules.DropUnansweredSales(body);
            Assert.Equal(sent.EnumerateArray().Select(x => x.GetGuid()), body.Pharmacy!.Sales.Select(r => r.GskuId));
        }

        Assert.Equal(3, cases.Count(c => c.TryGetProperty("sentSales", out _)));
    }

    private static string FixturePath([CallerFilePath] string here = "")
        => Path.Combine(Path.GetDirectoryName(here)!, "Fixtures", "vw-w4-fix-g-missing.json");

    // ═══ F-1 · only a short report's document carries the answer ════════════════════════════════════════════════

    [Fact]
    public async Task FixG_F1_on_a_real_mongo_a_full_report_document_has_no_presented_field()
    {
        var w = new World();
        var full = w.DoctorPlan();
        var complete = w.Complete(full);
        complete.ProductSections![0].Presented = true; // the client's claim is not stored
        Assert.True((await w.Handlers().Handle(new SubmitVisitReportV2Command(full.Id, complete, null), default)).IsSuccessful);
        var light = Light(w.DoctorPlan());
        Assert.True((await w.Handlers().Handle(new SubmitVisitReportV2Command(light.Id, ShortDoctor(light, presented: false), null), default)).IsSuccessful);

        using var mongo = new FixGMongo();
        foreach (var report in w.Reports.Items) await mongo.Reports.InsertAsync(report, default);

        MongoDB.Bson.BsonDocument Section(PlanAtom plan) => mongo.Raw("visit_reports")
            .Single(d => d["PlannedVisitId"] == plan.Id.ToString("D"))["ProductSections"].AsBsonArray.Single().AsBsonDocument;
        Assert.False(Section(full).Contains("Presented"));
        Assert.False(Section(light)["Presented"].AsBoolean); // "not presented" is an answer: it is stored
        Assert.Null((await mongo.Reports.GetByPlannedVisitIdAsync(Tenant, full.Id, default))!.ProductSections.Single().Presented);
        Assert.False((await mongo.Reports.GetByPlannedVisitIdAsync(Tenant, light.Id, default))!.ProductSections.Single().Presented);
    }

    // ═══ F-3 · the last FULL report stays the previous one ═════════════════════════════════════════════════════

    [Fact]
    public async Task FixG_F3_a_short_report_does_not_hide_the_values_of_the_full_report_before_it()
    {
        var w = new World();
        var full = w.DoctorPlan(daysAgo: 20);
        var quick = Light(w.DoctorPlan(daysAgo: 5, contactId: full.ContactId));
        var today = w.DoctorPlan(contactId: full.ContactId);
        ReportEntity Stored(PlanAtom plan, int daysAgo, VisitReportProductSection section) => new()
        {
            TenantId = Tenant, PlannedVisitId = plan.Id, SchemaVersion = 2, ReportKind = VisitReportKinds.Doctor, ReportStatus = VisitReportStatus.Submitted,
            ExecutionOutcome = VisitExecutionOutcome.Completed, ExecutedAt = w.Clock.GetUtcNow().AddDays(-daysAgo), ProductSections = { section }
        };
        w.Reports.Items.Add(Stored(full, 20, new VisitReportProductSection { ProductId = ProductA, AdoptionStageCode = "trying", ShareBucketCode = "half" }));
        w.Reports.Items.Add(Stored(quick, 5, new VisitReportProductSection { ProductId = ProductA, Presented = true }));

        var previous = (await w.Queries().Handle(new GetVisitReportV2PrefillQuery(today.Id), default)).Data!.Previous!;
        Assert.Equal(w.Reports.Items[0].Id, previous.VisitReportId);
        Assert.Equal(("trying", "half"), (previous.ProductSections.Single().AdoptionStageCode, previous.ProductSections.Single().ShareBucketCode));

        // only a quick visit before it: nothing to show
        w.Reports.Items.RemoveAt(0);
        Assert.Null((await w.Queries().Handle(new GetVisitReportV2PrefillQuery(today.Id), default)).Data!.Previous);
    }

    // ═══ F-4 · the manager's e-mail ════════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task FixG_F4_the_managers_mail_leaves_out_a_product_that_was_not_presented()
    {
        async Task<Dictionary<string, string>> ProductsOf(bool light)
        {
            var w = new World();
            var n = Wire(w);
            var plan = w.DoctorPlan();
            plan.ContentItems[0].ProductCode = "TUTU";
            plan.ContentItems.Add(new PlannedVisitContentItem { ProductId = ProductB, ProductCode = "ALM", Order = 2 });
            VisitReportV2Body body;
            if (light)
            {
                Light(plan);
                body = ShortDoctor(plan) with
                {
                    ProductSections = new List<VisitReportProductSection> { new() { ProductId = ProductA, Presented = true }, new() { ProductId = ProductB, Presented = false } }
                };
            }
            else
            {
                body = w.Complete(plan) with { ProductSections = new List<VisitReportProductSection> { Section(ProductA), Section(ProductB) } };
            }

            body.Safety!.AdverseEvent = true;
            body.Safety.AdverseEventNote = "Baş dönmesi";
            var sent = await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, body, null), default);
            Assert.True(sent.IsSuccessful, string.Join(",", sent.Data is null ? sent.Errors! : Fields(sent.Data)));
            return n.Platform.Requests.ToDictionary(r => r.EventCode, r => r.Variables["products"]);
        }

        var quick = await ProductsOf(light: true);
        Assert.Equal("TUTU", quick[VisitNotificationEvents.ReportSubmitted]);
        Assert.Equal("TUTU, ALM", quick[VisitNotificationEvents.AdverseEvent]); // the safety mail: every product of the visit
        var full = await ProductsOf(light: false);
        Assert.Equal("TUTU, ALM", full[VisitNotificationEvents.ReportSubmitted]); // no answer = as before
    }

    // ═══ F-6 · a sales row left in the draft of a short pharmacy report ════════════════════════════════════════

    [Fact]
    public async Task FixG_F6_a_left_over_sales_row_neither_blocks_the_short_report_nor_is_stored()
    {
        Guid left = Guid.NewGuid(), answered = Guid.NewGuid();
        VisitReportV2Body Body()
        {
            var body = ShortPharmacy();
            body.Pharmacy!.Sales.Add(new VisitReportSalesRow { GskuId = left, BoxesPerMonth = 4 });
            body.Pharmacy.Sales.Add(new VisitReportSalesRow { GskuId = answered, TrendCode = "up" });
            return body;
        }

        var w = new World();
        var plan = Light(w.PharmacyPlan());
        Assert.True((await w.Handlers().Handle(new SaveVisitReportV2DraftCommand(plan.Id, Body(), null), default)).IsSuccessful);
        Assert.Equal(new[] { left, answered }, w.Reports.Items.Single().Pharmacy!.Sales.Select(r => r.GskuId)); // a draft is kept as it is

        var sent = await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, Body(), null), default);
        Assert.True(sent.IsSuccessful, string.Join(",", sent.Data is null ? sent.Errors! : Fields(sent.Data)));
        Assert.Equal(new[] { answered }, w.Reports.Items.Single().Pharmacy!.Sales.Select(r => r.GskuId));

        Assert.True((await w.Handlers().Handle(new AmendVisitReportV2Command(sent.Data!.VisitReportId!.Value, "Not eklendi", Body(), null), default)).IsSuccessful);
        Assert.Equal(new[] { answered }, w.Reports.Items.Single().Pharmacy!.Sales.Select(r => r.GskuId));

        // the full pharmacy report still asks the trend
        var full = w.PharmacyPlan();
        var refused = await w.Handlers().Handle(new SubmitVisitReportV2Command(full.Id, Body(), null), default);
        Assert.Equal(new[] { $"pharmacy|{left:D}|sales.trendCode" }, Fields(refused.Data));
    }

    // ═══ AC-14 · tenant and ownership with a short body ════════════════════════════════════════════════════════

    [Fact]
    public async Task FixG_AC14_another_tenants_or_another_reps_quick_visit_is_404()
    {
        var w = new World();
        var foreign = Light(w.DoctorPlan());
        foreign.TenantId = Guid.NewGuid();
        var other = Light(w.DoctorPlan(resource: "rep-2"));
        foreach (var plan in new[] { foreign, other })
        {
            Assert.Equal(404, (await w.Handlers().Handle(new SubmitVisitReportV2Command(plan.Id, ShortDoctor(plan), null), default)).StatusCode);
            Assert.Equal(404, (await w.Handlers().Handle(new SaveVisitReportV2DraftCommand(plan.Id, ShortDoctor(plan), null), default)).StatusCode);
            Assert.Equal(404, (await w.Queries().Handle(new GetVisitReportV2PrefillQuery(plan.Id), default)).StatusCode);
        }

        Assert.Empty(w.Reports.Items);
    }
}

public sealed partial class VisitPresentationObjectionTests
{
    /// <summary>AC-1 — the presentation read says the depth: light = the presentation is optional.</summary>
    [Theory]
    [InlineData(PlannedVisitDepths.Light, "light")]
    [InlineData(PlannedVisitDepths.Full, "full")]
    [InlineData(null, "full")]
    public async Task FixG_AC1_the_presentation_read_says_the_depth_of_the_visit(string? stored, string read)
    {
        var w = new World();
        var plan = w.Plan("rep-1", PlannedVisitTargetType.Contact);
        plan.VisitDepth = stored;

        var dto = (await Read(w, "rep-1").Handle(new GetVisitPresentationQuery(plan.Id, "tr"), default)).Data!;

        Assert.Equal(read, JsonSerializer.SerializeToElement(dto, new JsonSerializerOptions(JsonSerializerDefaults.Web)).GetProperty("visitDepth").GetString());
    }
}

public sealed partial class VwW4DoctorInsightsTests
{
    /// <summary>AC-7 — the PRODUCTION recorder takes the short report (no codes, no numbers) without a refusal and writes
    /// no empty value over the doctor's record.</summary>
    [Fact]
    public async Task FixG_AC7_the_recorder_accepts_a_short_report_and_writes_nothing_empty()
    {
        var w = new World();
        var doctor = w.Doctor("Dr. Ayşe", w.NodeA);
        var body = new VisitReportV2Body(ProductSections: new List<VisitReportProductSection> { new() { ProductId = Product, Presented = true } }, Doctor: new VisitReportDoctorLevel());
        var context = new VisitReportV2CheckContext(VisitReportKinds.Doctor, new HashSet<Guid> { Product }, new HashSet<Guid> { Product }, true,
            new HashSet<Guid>(), false, new HashSet<Guid> { Product }, Light: true);
        var (profile, total, products) = VisitReportV2Service.InsightsOf(body, context);

        Assert.True((await w.Recorder().CheckFromReportAsync(Tenant, doctor, profile, total, products, default)).Ok);
        Assert.True((await w.Recorder().RecordFromReportAsync(Tenant, doctor, Guid.NewGuid(), Rep, profile, total, products, default)).Ok);

        Assert.Empty(w.Potentials.Items);
        Assert.Empty(w.PotentialHistory.Items);
        Assert.Empty(w.Profiles.Items);
        Assert.Empty(w.ProfileHistory.Items);
    }
}
