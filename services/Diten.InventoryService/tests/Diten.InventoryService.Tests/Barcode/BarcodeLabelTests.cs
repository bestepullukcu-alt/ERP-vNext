using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Persistence.Barcode;
using Diten.InventoryService.Tests.Expiry;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Bson;
using MongoDB.Driver;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using Xunit;
using Xunit.Abstractions;
using ZXing;
using ZXing.Common;
using ZXing.OneD;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-4 — label templates, the preview and the shelf-label print through the REAL host (Program.cs, the real MediatR pipeline with
/// the central-audit behaviour, the real Mongo store, MOD-0178's real counter and location roles): AC-47 (templates, one default per kind —
/// CT F-8), AC-48 (the preview writes nothing), AC-49 (an LBL job and a PDF whose barcode — read OUT OF THE PDF and decoded by ZXing — is the
/// bin code; CT F-2), AC-50 (reprint), AC-3 (company isolation), AC-9 (replays), CT F-3 (LotCase / Sscc are DL-5) and F-4 (the 500 limit
/// and the largest PDF). Every answer is checked against the SCAN-BUNDLE draft (§3.14 – §3.17, §4.4) by the scenario's contract handler.
/// </summary>
public sealed class BarcodeLabelTests : IClassFixture<BarcodeApiFactory>
{
    private const string Templates = "/api/warehouse/barcode/label-templates";
    private const string Previews = "/api/warehouse/barcode/label-previews";
    private const string Prints = "/api/warehouse/barcode/label-prints";

    public static readonly string[] LabelKeys =
    [
        "warehouse.barcode.label-templates.read", "warehouse.barcode.label-templates.create", "warehouse.barcode.label-templates.update",
        "warehouse.barcode.label-templates.activate", "warehouse.barcode.label-templates.deactivate", "warehouse.barcode.label-prints.read",
        "warehouse.barcode.label-prints.create"
    ];

    private readonly BarcodeApiFactory _factory;
    private readonly ITestOutputHelper _output;

    public BarcodeLabelTests(BarcodeApiFactory factory, ITestOutputHelper output)
    {
        _factory = factory;
        _output = output;
    }

    // ── helpers ───────────────────────────────────────────────────────────────────────────────────────────

    private static string Labeler(BarcodeScenario s) => s.TokenFor(s.User, LabelKeys, "Etiket Sorumlusu");

    private static Dictionary<string, object?> TemplateBody(string? name = null, string type = "Location", string size = "100x50", string[]? fields = null,
        bool? isDefault = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["name"] = name ?? "Raf " + Guid.NewGuid().ToString("N")[..8], ["labelType"] = type, ["size"] = size,
            ["humanReadableFields"] = fields ?? ["BinCode", "WarehousePath", "Role"]
        };
        if (isDefault is { } d) body["isDefault"] = d;
        return body;
    }

    private static Dictionary<string, object?> UpdateBody(JsonElement template, string? name = null, bool? isDefault = null, string[]? fields = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["name"] = name ?? template.GetProperty("name").GetString(), ["size"] = template.GetProperty("size").GetString(),
            ["humanReadableFields"] = fields ?? template.GetProperty("humanReadableFields").EnumerateArray().Select(f => f.GetString()).ToArray()
        };
        if (isDefault is { } d) body["isDefault"] = d;
        return body;
    }

    private static Dictionary<string, object?> Source(Guid location, string? scope = null)
    {
        var source = new Dictionary<string, object?> { ["locationId"] = location.ToString("D") };
        if (scope is not null) source["scope"] = scope;
        return source;
    }

    private static Dictionary<string, object?> PrintBody(string templateId, object[] sources, int? copies = null, string type = "Location")
    {
        var body = new Dictionary<string, object?> { ["labelType"] = type, ["templateId"] = templateId, ["sources"] = sources };
        if (copies is { } c) body["copies"] = c;
        return body;
    }

    private static string Id(JsonElement template) => template.GetProperty("templateId").GetString()!;

    private static string JobId(JsonElement job) => job.GetProperty("jobId").GetString()!;

    private static async Task<JsonElement> TemplateAsync(BarcodeScenario s, Dictionary<string, object?>? body = null, string? token = null)
        => await BarcodeScenario.Expect(s.Post(Templates, body ?? TemplateBody(), token: token ?? Labeler(s)), 201);

    private static Task<HttpResponseMessage> Preview(BarcodeScenario s, Dictionary<string, object?> body, string? token = null, string? language = null)
        => s.Send(HttpMethod.Post, Previews, body, null, null, token ?? Labeler(s), null, language);

    private static Task<HttpResponseMessage> Print(BarcodeScenario s, Dictionary<string, object?> body, string? key = null, string? token = null, string? language = null)
        => s.Post(Prints, body, key, null, token ?? Labeler(s), null, language);

    private static async Task<byte[]> FileAsync(BarcodeScenario s, string jobId, string? token = null)
    {
        using var response = await s.GetAsync($"{Prints}/{jobId}/file", token ?? Labeler(s));
        Assert.Equal(200, (int)response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(), response.Headers.GetValues("X-Content-SHA256").Single());
        return bytes;
    }

    /// <summary>AC-1 (DL-4): one walk through the 11 operations of draft §4.4, each answer validated by the contract handler.</summary>
    internal static async Task WalkLabelOperationsAsync(BarcodeScenario s)
    {
        // the caller has made the putaway scenario ready (A-01 is a labelable shelf)
        var template = await TemplateAsync(s);                                                                  // createLabelTemplate
        await BarcodeScenario.Expect(s.GetAsync($"{Templates}/{Id(template)}", Labeler(s)), 200);               // getLabelTemplate
        await BarcodeScenario.Expect(s.GetAsync($"{Templates}?labelType=Location&status=Active", Labeler(s)), 200); // listLabelTemplates
        template = await BarcodeScenario.Expect(s.Post($"{Templates}/{Id(template)}/update", UpdateBody(template, isDefault: true),
            ifMatch: BarcodeScenario.ETag(template), token: Labeler(s)), 200);                                  // updateLabelTemplate
        template = await BarcodeScenario.Expect(s.Post($"{Templates}/{Id(template)}/deactivate", new(),
            ifMatch: BarcodeScenario.ETag(template), token: Labeler(s)), 200);                                  // deactivateLabelTemplate
        template = await BarcodeScenario.Expect(s.Post($"{Templates}/{Id(template)}/activate", new(),
            ifMatch: BarcodeScenario.ETag(template), token: Labeler(s)), 200);                                  // activateLabelTemplate
        var body = PrintBody(Id(template), [Source(s.P.A01)]);
        await BarcodeScenario.Expect(Preview(s, body), 200);                                                    // previewLabel
        var job = await BarcodeScenario.Expect(Print(s, body), 201);                                            // createLabelPrintJob
        await BarcodeScenario.Expect(s.GetAsync($"{Prints}/{JobId(job)}", Labeler(s)), 200);                   // getLabelPrintJob
        await BarcodeScenario.Expect(s.GetAsync($"{Prints}?labelType=Location", Labeler(s)), 200);             // listLabelPrintJobs
        await FileAsync(s, JobId(job));                                                                          // getLabelPrintJobFile
    }

    private long Counters(BarcodeScenario s) => _factory.Collection("wms_number_counters").CountDocuments(new BsonDocument("TenantId", s.Tenant.ToString("D")));

    private long CounterValueSum(BarcodeScenario s)
        => _factory.Collection("wms_number_counters").Find(new BsonDocument("TenantId", s.Tenant.ToString("D"))).ToList()
            .Sum(c => c.Elements.Where(e => e.Value.IsInt32 || e.Value.IsInt64).Sum(e => e.Value.ToInt64()));

    private long CentralCount(BarcodeScenario s) => _factory.Collection("central_audit_outbox").CountDocuments(new BsonDocument("TenantId", s.Tenant.ToString("D")));

    /// <summary>Everything a label request could leave behind (AC-48): jobs, files, request records, counters, central records.</summary>
    private (int, int, int, long, long, long) Footprint(BarcodeScenario s)
        => (s.Stored(BarcodeCollections.LabelPrints).Count, s.Stored(BarcodeCollections.LabelFiles).Count, s.Stored(BarcodeCollections.CommandRequests).Count,
            Counters(s), CounterValueSum(s), CentralCount(s));

    /// <summary>A new storage location with <paramref name="bins"/> bins under the scenario's warehouse (LOCATION rows, seeded).</summary>
    private static (Location Storage, List<Location> Bins) SeedShelves(BarcodeScenario s, int bins)
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var storage = LocationSeed.Node(s.Tenant, s.LegalEntity, LocationType.StorageLocation, "SLX-" + suffix, s.P.Inventory.WarehouseNode,
            stockable: true); // a stockable storage location is a labelable shelf itself (draft §4.4 "düğüm kendisi rafsa o da")
        var list = Enumerable.Range(1, bins).Select(i => LocationSeed.Node(s.Tenant, s.LegalEntity, LocationType.Bin, $"X{suffix}-{i:D3}", storage)).ToList();
        LocationSeed.Insert(s.Factory.Database, [storage, .. list]);
        return (storage, list);
    }

    // ── AC-47 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC47_templates_are_created_edited_deactivated_and_activated_with_a_unique_name_and_one_default_per_kind()
    {
        var s = new BarcodeScenario(_factory);
        var token = Labeler(s);

        var first = await TemplateAsync(s, TemplateBody("Raf 100x50", isDefault: true));
        Assert.Equal("Active", first.GetProperty("status").GetString());
        Assert.True(first.GetProperty("isDefault").GetBoolean());
        Assert.Equal(1, first.GetProperty("version").GetInt32());

        // the second default of the same kind takes it over IN THE SAME TRANSACTION (the first one loses it and its version moves)
        var second = await TemplateAsync(s, TemplateBody("Raf 50x25", size: "50x25", fields: ["BinCode"], isDefault: true));
        var firstNow = await BarcodeScenario.Expect(s.GetAsync($"{Templates}/{Id(first)}", token), 200);
        Assert.False(firstNow.GetProperty("isDefault").GetBoolean());
        Assert.Equal(2, firstNow.GetProperty("version").GetInt32());
        Assert.Single(s.Stored(BarcodeCollections.LabelTemplates), t => t["IsDefault"].AsBoolean);

        // a default of another kind is its own (F-3: a LotCase template can be made in DL-4)
        var lotCase = await TemplateAsync(s, TemplateBody("Koli", type: "LotCase", fields: ["ProductName", "Lot", "Expiry"], isDefault: true));
        Assert.True(lotCase.GetProperty("isDefault").GetBoolean());
        Assert.Equal(2, s.Stored(BarcodeCollections.LabelTemplates).Count(t => t["IsDefault"].AsBoolean));

        // the name is unique in the company, whatever the case
        Assert.Equal("LABEL_TEMPLATE_NAME_TAKEN", await BarcodeScenario.ErrorCode(s.Post(Templates, TemplateBody("RAF 100X50"), token: token), 409));
        // the fields come from the kind's allowed set; 1..8, no repeat; a fixed size
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(Templates, TemplateBody(fields: ["Gtin"]), token: token), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(Templates, TemplateBody(fields: ["BinCode", "BinCode"]), token: token), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(Templates, TemplateBody(size: "80x40"), token: token), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(Templates, TemplateBody(fields: []), token: token), 400));
        // a server member in the body is refused
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(Templates, new(TemplateBody()) { ["status"] = "Inactive" }, token: token), 400));

        // edit: If-Match; a stale one is 409; the kind is checked against the STORED kind
        var stale = BarcodeScenario.ETag(first);
        Assert.Equal("BARCODE_CONFLICT", await BarcodeScenario.ErrorCode(s.Post($"{Templates}/{Id(first)}/update", UpdateBody(first), ifMatch: stale, token: token), 409));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(
            s.Post($"{Templates}/{Id(firstNow)}/update", UpdateBody(firstNow, fields: ["Lot"]), ifMatch: BarcodeScenario.ETag(firstNow), token: token), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post($"{Templates}/{Id(firstNow)}/update", UpdateBody(firstNow), token: token), 400)); // no If-Match
        var edited = await BarcodeScenario.Expect(
            s.Post($"{Templates}/{Id(firstNow)}/update", UpdateBody(firstNow, "Raf buyuk", isDefault: true), ifMatch: BarcodeScenario.ETag(firstNow), token: token), 200);
        Assert.Equal("Raf buyuk", edited.GetProperty("name").GetString());
        Assert.True(edited.GetProperty("isDefault").GetBoolean());
        var secondNow = await BarcodeScenario.Expect(s.GetAsync($"{Templates}/{Id(second)}", token), 200);
        Assert.False(secondNow.GetProperty("isDefault").GetBoolean()); // the handover again

        // deactivate: Active → Inactive and no longer the default; twice → 409 state; a default on an inactive template → 409 state
        var inactive = await BarcodeScenario.Expect(s.Post($"{Templates}/{Id(edited)}/deactivate", [], ifMatch: BarcodeScenario.ETag(edited), token: token), 200);
        Assert.Equal("Inactive", inactive.GetProperty("status").GetString());
        Assert.False(inactive.GetProperty("isDefault").GetBoolean());
        Assert.Equal("BARCODE_INVALID_STATE", await BarcodeScenario.ErrorCode(
            s.Post($"{Templates}/{Id(inactive)}/deactivate", [], ifMatch: BarcodeScenario.ETag(inactive), token: token), 409));
        Assert.Equal("BARCODE_INVALID_STATE", await BarcodeScenario.ErrorCode(
            s.Post($"{Templates}/{Id(inactive)}/update", UpdateBody(inactive, isDefault: true), ifMatch: BarcodeScenario.ETag(inactive), token: token), 409));
        var active = await BarcodeScenario.Expect(s.Post($"{Templates}/{Id(inactive)}/activate", [], ifMatch: BarcodeScenario.ETag(inactive), token: token), 200);
        Assert.Equal("Active", active.GetProperty("status").GetString());
        Assert.False(active.GetProperty("isDefault").GetBoolean()); // activation does not make a default
        Assert.Equal("BARCODE_INVALID_STATE", await BarcodeScenario.ErrorCode(
            s.Post($"{Templates}/{Id(active)}/activate", [], ifMatch: BarcodeScenario.ETag(active), token: token), 409));

        // the list (kind / status filters); nothing is ever deleted
        var list = await BarcodeScenario.Expect(s.GetAsync($"{Templates}?labelType=Location&status=Active", token), 200);
        Assert.Equal(2, list.GetProperty("total").GetInt64());
        Assert.Equal(3, s.Stored(BarcodeCollections.LabelTemplates).Count);
        Assert.All(s.Stored(BarcodeCollections.LabelTemplates), t => Assert.False(t["IsDeleted"].AsBoolean));

        // one central record per successful write; none for a refusal
        Assert.Equal(3, s.CentralRows("CreateLabelTemplateCommand").Count);
        Assert.Single(s.CentralRows("UpdateLabelTemplateCommand"));
        Assert.Single(s.CentralRows("DeactivateLabelTemplateCommand"));
        Assert.Single(s.CentralRows("ActivateLabelTemplateCommand"));
    }

    [Fact]
    public async Task AC47_F8_two_concurrent_defaults_of_one_kind_leave_exactly_one_default()
    {
        var s = new BarcodeScenario(_factory);
        var arrived = 0;
        var both = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _factory.BeforeBarcodeTransaction[s.Tenant] = async () =>
        {
            if (Interlocked.Increment(ref arrived) == 2) both.TrySetResult();
            await both.Task.WaitAsync(TimeSpan.FromSeconds(30));
        };
        try
        {
            var calls = await Task.WhenAll(s.Post(Templates, TemplateBody("Eszamanli A", isDefault: true), token: Labeler(s)),
                s.Post(Templates, TemplateBody("Eszamanli B", isDefault: true), token: Labeler(s)));
            foreach (var call in calls)
            {
                Assert.Contains((int)call.StatusCode, new[] { 201, 409 });
                call.Dispose();
            }
        }
        finally
        {
            _factory.BeforeBarcodeTransaction.TryRemove(s.Tenant, out _);
        }

        Assert.Equal(2, arrived); // both reached the transaction together
        Assert.Single(s.Stored(BarcodeCollections.LabelTemplates), t => t["IsDefault"].AsBoolean && t["Status"].AsString == "Active");
    }

    // ── AC-48 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC48_the_preview_answers_the_first_labels_png_and_lines_in_the_labels_language_and_writes_nothing()
    {
        var s = new BarcodeScenario(_factory);
        await s.P.ReadyAsync(); // the Receiving role on the zone — R-01 inherits it
        var template = await TemplateAsync(s);
        var before = Footprint(s);

        var preview = await BarcodeScenario.Expect(Preview(s, PrintBody(Id(template), [Source(s.P.Zone.Id, "Below")], copies: 3), language: "tr-TR"), 200);
        var code = s.BinCode(s.P.R01);
        Assert.Equal(code, preview.GetProperty("barcodeContent").GetString());
        Assert.Equal(code, DecodeCode128(Convert.FromBase64String(preview.GetProperty("imagePng").GetString()!)));
        Assert.Equal(3, preview.GetProperty("labelCount").GetInt32());
        Assert.Equal("tr", preview.GetProperty("language").GetString());
        var fields = preview.GetProperty("fields").EnumerateArray().ToList();
        Assert.Equal(["BinCode", "WarehousePath", "Role"], fields.Select(f => f.GetProperty("field").GetString()));
        Assert.Equal(["Raf kodu", "Depo / bölge", "Rol"], fields.Select(f => f.GetProperty("label").GetString()));
        Assert.Equal(code, fields[0].GetProperty("value").GetString());
        Assert.Equal($"{s.P.Inventory.WarehouseNode.Code} / {s.P.Inventory.StorageNode.Code} / {s.P.Zone.Code}", fields[1].GetProperty("value").GetString());
        Assert.Equal("Mal kabul", fields[2].GetProperty("value").GetString());

        // the explicit language wins over Accept-Language
        var english = await BarcodeScenario.Expect(Preview(s, new(PrintBody(Id(template), [Source(s.P.R01)])) { ["language"] = "en" }, language: "tr"), 200);
        Assert.Equal("Receiving", english.GetProperty("fields")[2].GetProperty("value").GetString());

        // nothing at all was written: no job, no file, no request record, no counter, no central record
        Assert.Equal(before, Footprint(s));

        // the preview needs label-prints.create
        using var denied = await Preview(s, PrintBody(Id(template), [Source(s.P.R01)]), s.TokenFor(s.User, ["warehouse.barcode.label-prints.read"]));
        Assert.Equal(403, (int)denied.StatusCode);
    }

    // ── AC-49 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC49_a_shelf_label_print_stores_an_LBL_job_and_a_pdf_whose_barcodes_decode_to_the_bin_codes()
    {
        var s = new BarcodeScenario(_factory);
        await s.P.ReadyAsync();
        var token = Labeler(s);
        var template = await TemplateAsync(s, TemplateBody(size: "100x50"));
        var centralBefore = CentralCount(s);

        // A-01 by itself + every shelf below the Receiving zone (R-01), twice each; A-01 named twice is printed once per copy
        var job = await BarcodeScenario.Expect(Print(s, PrintBody(Id(template), [Source(s.P.A01), Source(s.P.Zone.Id, "Below"), Source(s.P.A01, "Single")], copies: 2)), 201);
        Assert.Matches("^GMG-LBL-\\d{6}$", job.GetProperty("number").GetString());
        Assert.Equal(4, job.GetProperty("labelCount").GetInt32());
        Assert.Equal(template.GetProperty("version").GetInt32(), job.GetProperty("templateVersion").GetInt32());
        Assert.False(job.GetProperty("isReprint").GetBoolean());
        Assert.Equal([1, 1, 1], job.GetProperty("sources").EnumerateArray().Select(x => x.GetProperty("binCount").GetInt32()));

        var pdf = await FileAsync(s, JobId(job));
        Assert.Equal(job.GetProperty("fileSha256").GetString(), Convert.ToHexString(SHA256.HashData(pdf)).ToLowerInvariant());
        Assert.Equal(job.GetProperty("fileSize").GetInt64(), pdf.LongLength);
        var stored = Assert.Single(s.Stored(BarcodeCollections.LabelFiles));
        Assert.Equal(pdf, stored["Content"].AsByteArray);

        // F-2: the barcode is read OUT OF THE PDF (the embedded image of every page) and decoded — the bin code, in code order, copies together
        var pages = LabelPdf.Pages(pdf);
        var a = s.BinCode(s.P.A01);
        var r = s.BinCode(s.P.R01);
        var expected = new[] { a, r }.Order(StringComparer.Ordinal).SelectMany(c => new[] { c, c }).ToList();
        Assert.Equal(expected, pages.Select(p => p.Barcode));
        Assert.All(pages, p =>
        {
            Assert.Equal(100, p.WidthMm, 1);
            Assert.Equal(50, p.HeightMm, 1);
        });
        var text = ExpiryEvidenceTests.PdfText.Read(pdf).Text;
        Assert.Contains(a, text);
        Assert.Contains(s.P.Inventory.WarehouseNode.Code, text);

        // the job reads back; the list shows it; one central record
        var read = await BarcodeScenario.Expect(s.GetAsync($"{Prints}/{JobId(job)}", token), 200);
        Assert.Equal(job.GetProperty("number").GetString(), read.GetProperty("number").GetString());
        var list = await BarcodeScenario.Expect(s.GetAsync($"{Prints}?reprint=false", token), 200);
        Assert.Equal(1, list.GetProperty("total").GetInt64());
        Assert.Single(s.CentralRows("CreateLabelPrintJobCommand"));
        Assert.Equal(centralBefore + 1, CentralCount(s));

        // a source that is not a labelable shelf (the zone itself, Single) and an unknown location are 422 LABEL_SOURCE_INVALID
        Assert.Equal("NotALabelableBin", await Reason(Print(s, PrintBody(Id(template), [Source(s.P.Zone.Id)]))));
        Assert.Equal("LocationNotFound", await Reason(Print(s, PrintBody(Id(template), [Source(Guid.NewGuid())]))));
        var empty = s.P.W.Node(LocationType.Zone);
        Assert.Equal("NoBinsBelow", await Reason(Print(s, PrintBody(Id(template), [Source(empty.Id, "Below")]))));
        // an inactive template cannot print
        var off = await BarcodeScenario.Expect(s.Post($"{Templates}/{Id(template)}/deactivate", [], ifMatch: BarcodeScenario.ETag(template), token: token), 200);
        Assert.Equal("TemplateInactive", await Reason(Print(s, PrintBody(Id(off), [Source(s.P.A01)]))));
        Assert.Single(s.Stored(BarcodeCollections.LabelPrints)); // the refusals wrote nothing
    }

    private static async Task<string> Reason(Task<HttpResponseMessage> call)
    {
        var error = (await BarcodeScenario.Expect(call, 422)).GetProperty("error");
        Assert.Equal("LABEL_SOURCE_INVALID", error.GetProperty("code").GetString());
        return error.GetProperty("details").GetProperty("reason").GetString()!;
    }

    // ── AC-50 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC50_a_reprint_needs_a_reason_names_an_earlier_job_of_the_same_kind_and_is_marked_in_the_list()
    {
        var s = new BarcodeScenario(_factory);
        var token = Labeler(s);
        var template = await TemplateAsync(s);
        var original = await BarcodeScenario.Expect(Print(s, PrintBody(Id(template), [Source(s.P.A01)])), 201);
        Dictionary<string, object?> Reprint(string? reason, string? note = null, string? of = null)
        {
            var body = new Dictionary<string, object?>(PrintBody(Id(template), [Source(s.P.A01)])) { ["isReprint"] = true, ["reprintOfJobId"] = of ?? JobId(original) };
            if (reason is not null) body["reprintReasonCode"] = reason;
            if (note is not null) body["reprintNote"] = note;
            return body;
        }

        var before = s.Stored(BarcodeCollections.LabelPrints).Count;
        Assert.Equal("LABEL_REPRINT_REASON_REQUIRED", await BarcodeScenario.ErrorCode(Print(s, Reprint(null)), 422));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(Print(s, Reprint("Other")), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(Print(s, Reprint("Other", "kisa")), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(Print(s, Reprint("Smudged")), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(Print(s, new(Reprint("Damaged")) { ["reprintOfJobId"] = null }), 400));
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(Print(s, new(PrintBody(Id(template), [Source(s.P.A01)])) { ["reprintReasonCode"] = "Lost" }), 400));
        Assert.Equal("ReprintOfNotFound", await Reason(Print(s, Reprint("Damaged", of: Guid.NewGuid().ToString("D")))));
        Assert.Equal(before, s.Stored(BarcodeCollections.LabelPrints).Count);

        var reprint = await BarcodeScenario.Expect(Print(s, Reprint("Other", "Etiket yirtildi, raf A yeniden")), 201);
        Assert.True(reprint.GetProperty("isReprint").GetBoolean());
        Assert.Equal(JobId(original), reprint.GetProperty("reprintOfJobId").GetString());
        Assert.Equal(original.GetProperty("number").GetString(), reprint.GetProperty("reprintOfNumber").GetString());
        Assert.Equal("Other", reprint.GetProperty("reprintReasonCode").GetString());
        Assert.NotEqual(original.GetProperty("number").GetString(), reprint.GetProperty("number").GetString());

        // F-6: a reprint of a reprint is allowed
        var again = await BarcodeScenario.Expect(Print(s, Reprint("PrinterError", of: JobId(reprint))), 201);
        Assert.Equal(reprint.GetProperty("number").GetString(), again.GetProperty("reprintOfNumber").GetString());

        // the list's reprint filter (the "reprint" badge)
        var reprints = await BarcodeScenario.Expect(s.GetAsync($"{Prints}?reprint=true", token), 200);
        Assert.Equal(2, reprints.GetProperty("total").GetInt64());
        Assert.All(reprints.GetProperty("items").EnumerateArray(), j => Assert.True(j.GetProperty("isReprint").GetBoolean()));
    }

    // ── AC-3: another company sees nothing ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC3_another_company_or_tenant_finds_no_template_job_file_or_source_of_this_one()
    {
        var s = new BarcodeScenario(_factory);
        var other = new BarcodeScenario(_factory, "GMB");
        var template = await TemplateAsync(s);
        var job = await BarcodeScenario.Expect(Print(s, PrintBody(Id(template), [Source(s.P.A01)])), 201);
        var foreignLe = s.TokenFor(s.User, LabelKeys, legalEntity: other.LegalEntity);
        var foreignTenant = other.TokenFor(other.User, LabelKeys);

        foreach (var token in new[] { foreignLe, foreignTenant })
        {
            Assert.Equal("LABEL_TEMPLATE_NOT_FOUND", await BarcodeScenario.ErrorCode(s.GetAsync($"{Templates}/{Id(template)}", token), 404));
            Assert.Equal("LABEL_PRINT_NOT_FOUND", await BarcodeScenario.ErrorCode(s.GetAsync($"{Prints}/{JobId(job)}", token), 404));
            Assert.Equal("LABEL_PRINT_NOT_FOUND", await BarcodeScenario.ErrorCode(s.GetAsync($"{Prints}/{JobId(job)}/file", token), 404));
            Assert.Equal("LABEL_TEMPLATE_NOT_FOUND", await BarcodeScenario.ErrorCode(
                s.Post($"{Templates}/{Id(template)}/update", UpdateBody(template), ifMatch: BarcodeScenario.ETag(template), token: token), 404));
        }

        // the other company's own template cannot print this company's shelf, nor reprint this company's job
        var theirs = await TemplateAsync(other);
        Assert.Equal("LocationNotFound", await Reason(Print(other, PrintBody(Id(theirs), [Source(s.P.A01)]))));
        Assert.Equal("TemplateNotFound", await Reason(Print(other, PrintBody(Id(template), [Source(other.P.A01)]))));
        var reprint = new Dictionary<string, object?>(PrintBody(Id(theirs), [Source(other.P.A01)]))
            { ["isReprint"] = true, ["reprintOfJobId"] = JobId(job), ["reprintReasonCode"] = "Lost" };
        Assert.Equal("ReprintOfNotFound", await Reason(Print(other, reprint)));
        var theirList = await BarcodeScenario.Expect(other.GetAsync(Prints, Labeler(other)), 200);
        Assert.Equal(0, theirList.GetProperty("total").GetInt64());

        // a scope member in the body — nested in a source too — is 400
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(Print(s, new(PrintBody(Id(template), [Source(s.P.A01)])) { ["tenantId"] = s.Tenant }), 400));
        var nested = new Dictionary<string, object?>(Source(s.P.A01)) { ["legalEntityId"] = s.LegalEntity };
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(Print(s, PrintBody(Id(template), [nested])), 400));
    }

    // ── AC-9: the command idempotency store ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC9_a_replayed_template_or_print_answers_the_first_answer_and_writes_nothing_more()
    {
        var s = new BarcodeScenario(_factory);
        var token = Labeler(s);
        var key = BarcodeScenario.NewKey();
        var body = TemplateBody("Tekrar");
        var first = await BarcodeScenario.Expect(s.Post(Templates, body, key, token: token), 201);
        var replay = await BarcodeScenario.Expect(s.Post(Templates, body, key, token: token), 201);
        Assert.Equal(first.GetRawText(), replay.GetRawText());
        Assert.Single(s.Stored(BarcodeCollections.LabelTemplates));
        Assert.Single(s.CentralRows("CreateLabelTemplateCommand"));
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await BarcodeScenario.ErrorCode(s.Post(Templates, TemplateBody("Baska"), key, token: token), 400));

        // a successful edit's replay with its now-stale If-Match is the first answer, not a 409
        var editKey = BarcodeScenario.NewKey();
        var edit = UpdateBody(first, "Tekrar 2");
        var edited = await BarcodeScenario.Expect(s.Post($"{Templates}/{Id(first)}/update", edit, editKey, BarcodeScenario.ETag(first), token), 200);
        var editReplay = await BarcodeScenario.Expect(s.Post($"{Templates}/{Id(first)}/update", edit, editKey, BarcodeScenario.ETag(first), token), 200);
        Assert.Equal(edited.GetRawText(), editReplay.GetRawText());
        Assert.Single(s.CentralRows("UpdateLabelTemplateCommand"));

        // a print replay: the same job — no second job, file, number or central record
        var printKey = BarcodeScenario.NewKey();
        var print = PrintBody(Id(first), [Source(s.P.A01)]);
        var job = await BarcodeScenario.Expect(Print(s, print, printKey), 201);
        var counter = CounterValueSum(s);
        var jobReplay = await BarcodeScenario.Expect(Print(s, print, printKey), 201);
        Assert.Equal(job.GetRawText(), jobReplay.GetRawText());
        Assert.Single(s.Stored(BarcodeCollections.LabelPrints));
        Assert.Single(s.Stored(BarcodeCollections.LabelFiles));
        Assert.Equal(counter, CounterValueSum(s));
        Assert.Single(s.CentralRows("CreateLabelPrintJobCommand"));
    }

    // ── CT F-3, F-4 ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task F3_lot_case_and_sscc_labels_are_previewed_and_printed_from_DL5_on()
    {
        var s = new BarcodeScenario(_factory);
        var lotCase = await TemplateAsync(s, TemplateBody(type: "LotCase", fields: ["ProductName", "Lot"]));
        var sscc = await TemplateAsync(s, TemplateBody(type: "Sscc", fields: ["Sscc", "ShipToCity"]));
        Assert.Equal("TypeNotInThisSlice", await Reason(Preview(s, PrintBody(Id(lotCase), [Source(s.P.A01)], type: "LotCase"))));
        Assert.Equal("TypeNotInThisSlice", await Reason(Print(s, PrintBody(Id(sscc), [Source(s.P.A01)], type: "Sscc"))));
        // a Location print with a template of another kind
        Assert.Equal("TemplateTypeMismatch", await Reason(Print(s, PrintBody(Id(lotCase), [Source(s.P.A01)]))));
        Assert.Empty(s.Stored(BarcodeCollections.LabelPrints));
    }

    [Fact]
    public async Task F4_five_hundred_labels_print_as_one_pdf_and_one_more_is_refused()
    {
        var s = new BarcodeScenario(_factory);
        var (storage, bins) = SeedShelves(s, 499); // + the storage location itself = 500 labelable shelves
        var template = await TemplateAsync(s, TemplateBody(size: "100x150"));

        Assert.Equal("TooManyLabels", await Reason(Preview(s, PrintBody(Id(template), [Source(storage.Id, "Below")], copies: 2))));
        Assert.Equal("TooManyLabels", await Reason(Print(s, PrintBody(Id(template), [Source(storage.Id, "Below"), Source(s.P.A01)]))));

        var job = await BarcodeScenario.Expect(Print(s, PrintBody(Id(template), [Source(storage.Id, "Below")])), 201);
        Assert.Equal(500, job.GetProperty("labelCount").GetInt32());
        var pdf = await FileAsync(s, JobId(job));
        _output.WriteLine($"F-4: 500 labels 100x150 → PDF {pdf.LongLength} bytes");
        Assert.True(pdf.LongLength < 15L * 1024 * 1024, $"the PDF is {pdf.LongLength} bytes");
        var pages = LabelPdf.Pages(pdf);
        Assert.Equal(500, pages.Count);
        Assert.Equal(bins.Select(b => b.Code).Append(storage.Code).Order(StringComparer.Ordinal).Take(3), pages.Take(3).Select(p => p.Barcode));
    }

    // ── WP-0182-DL4-FIX-01 (KK-12, RR-1 = B): the preview and the PDF in ONE drawn language; nosniff ──────────

    private static readonly string[] Drawable = ["en", "tr", "fr", "es", "ru"];

    /// <summary>Letters and digits only — the minimal test PDF reader keeps no layout (the MOD-0176 pattern).</summary>
    private static string Letters(string text) => System.Text.RegularExpressions.Regex.Replace(text, @"[^\p{L}\p{N}]", string.Empty);

    [Fact]
    public async Task FIX01_T1a_every_language_previews_and_prints_in_one_drawn_language_and_zh_or_ar_is_english_in_both()
    {
        var s = new BarcodeScenario(_factory);
        await s.P.ReadyAsync(); // R-01 inherits the Receiving role: the Role line is a word that changes with the language
        var template = await TemplateAsync(s, TemplateBody(fields: ["BinCode", "WarehousePath", "Role"]));
        foreach (var lang in Diten.InventoryService.Application.Features.Barcode.Services.BarcodeText.Languages)
        {
            var expected = Drawable.Contains(lang) ? lang : "en";
            var body = new Dictionary<string, object?>(PrintBody(Id(template), [Source(s.P.R01)])) { ["language"] = lang };

            var preview = await BarcodeScenario.Expect(Preview(s, body), 200);
            Assert.Equal(lang, preview.GetProperty("language").GetString());
            Assert.Equal(expected, preview.GetProperty("pdfLanguage").GetString());
            var fields = preview.GetProperty("fields").EnumerateArray().ToList();
            Assert.Equal(["BinCode", "WarehousePath", "Role"], fields.Select(f => f.GetProperty("field").GetString()));

            var job = await BarcodeScenario.Expect(Print(s, body), 201);
            Assert.Equal(lang, job.GetProperty("language").GetString());
            Assert.Equal(preview.GetProperty("pdfLanguage").GetString(), job.GetProperty("pdfLanguage").GetString());
            var read = await BarcodeScenario.Expect(s.GetAsync($"{Prints}/{JobId(job)}", Labeler(s)), 200);
            Assert.Equal(expected, read.GetProperty("pdfLanguage").GetString());

            // the PDF itself (its text, read out of the bytes): every line the preview shows is drawn on the label — the same words
            var pdf = Letters(ExpiryEvidenceTests.PdfText.Read(await FileAsync(s, JobId(job))).Text);
            foreach (var field in fields)
                Assert.True(pdf.Contains(Letters(field.GetProperty("value").GetString()!), StringComparison.Ordinal),
                    $"{lang}: the preview's {field.GetProperty("field").GetString()} line '{field.GetProperty("value").GetString()}' is not on the PDF ({pdf})");
            var role = fields[2].GetProperty("value").GetString()!;
            var english = Diten.InventoryService.Application.Features.Barcode.Services.BarcodeText.Of("en", "Label.Role.Receiving");
            var asked = Diten.InventoryService.Application.Features.Barcode.Services.BarcodeText.Of(lang, "Label.Role.Receiving");
            if (expected == lang)
            {
                Assert.Equal(asked, role);
            }
            else
            {
                // zh / ar: the preview shows what the PDF draws — English — and the asked language's word is on neither
                Assert.Equal(english, role);
                Assert.NotEqual(english, asked);
                Assert.DoesNotContain(Letters(asked), pdf, StringComparison.Ordinal);
                Assert.Equal(Diten.InventoryService.Application.Features.Barcode.Services.BarcodeText.Of("en", "Label.Field.Role"), fields[2].GetProperty("label").GetString());
            }

            var stored = Assert.Single(s.Stored(BarcodeCollections.LabelPrints), d => d["Number"].AsString == job.GetProperty("number").GetString());
            Assert.Equal(expected, stored["PdfLanguage"].AsString);
            Assert.Equal(lang, stored["Language"].AsString);
        }
    }

    [Fact]
    public async Task FIX01_T1c_the_draft_requires_pdfLanguage_on_the_preview_and_the_job()
    {
        // the closed schemas name the member as required: an answer without it is a contract violation
        var preview = new System.Text.Json.Nodes.JsonObject
        {
            ["labelType"] = "Location", ["templateId"] = "11111111-1111-1111-1111-111111111111", ["templateVersion"] = 1, ["size"] = "100x50",
            ["labelCount"] = 1, ["barcodeContent"] = "A-01", ["imagePng"] = "iVBORw0KGgo" + new string('A', 120), ["fields"] = new System.Text.Json.Nodes.JsonArray(),
            ["language"] = "zh", ["contractVersion"] = "v1"
        };
        Assert.Contains(BarcodeDraftContract.Validate(BarcodeDraftContract.LabelPreview, preview.ToJsonString()), e => e.Contains("pdfLanguage", StringComparison.Ordinal));
        preview["pdfLanguage"] = "en";
        Assert.Empty(BarcodeDraftContract.Validate(BarcodeDraftContract.LabelPreview, preview.ToJsonString()));

        // and the real answers (through the scenario's contract handler) carry it
        var s = new BarcodeScenario(_factory);
        var template = await TemplateAsync(s);
        var body = new Dictionary<string, object?>(PrintBody(Id(template), [Source(s.P.A01)])) { ["language"] = "ar" };
        Assert.Equal("en", (await BarcodeScenario.Expect(Preview(s, body), 200)).GetProperty("pdfLanguage").GetString());
        var job = await BarcodeScenario.Expect(Print(s, body), 201);
        Assert.Equal("en", job.GetProperty("pdfLanguage").GetString());
        var list = await BarcodeScenario.Expect(s.GetAsync(Prints, Labeler(s)), 200);
        Assert.All(list.GetProperty("items").EnumerateArray(), j => Assert.Equal("en", j.GetProperty("pdfLanguage").GetString()));
    }

    [Fact]
    public async Task FIX01_T1d_a_job_stored_before_pdfLanguage_reads_it_by_the_DL4_rule()
    {
        var s = new BarcodeScenario(_factory);
        var template = await TemplateAsync(s);
        var jobs = new Dictionary<string, string>();
        foreach (var lang in new[] { "zh", "ar", "tr", "ru" })
        {
            var job = await BarcodeScenario.Expect(Print(s, new Dictionary<string, object?>(PrintBody(Id(template), [Source(s.P.A01)])) { ["language"] = lang }), 201);
            jobs[lang] = JobId(job);
            // the job as DL-4 (4b4704dd0) stored it: no PdfLanguage member at all
            var unset = _factory.Collection(BarcodeCollections.LabelPrints).UpdateOne(
                new BsonDocument { ["TenantId"] = s.Tenant.ToString("D"), ["Number"] = job.GetProperty("number").GetString() },
                new BsonDocument("$unset", new BsonDocument("PdfLanguage", "")));
            Assert.Equal(1, unset.ModifiedCount);
        }

        Assert.All(s.Stored(BarcodeCollections.LabelPrints), d => Assert.False(d.Contains("PdfLanguage")));
        foreach (var (lang, expected) in new[] { ("zh", "en"), ("ar", "en"), ("tr", "tr"), ("ru", "ru") })
        {
            var read = await BarcodeScenario.Expect(s.GetAsync($"{Prints}/{jobs[lang]}", Labeler(s)), 200);
            Assert.Equal(lang, read.GetProperty("language").GetString());
            Assert.Equal(expected, read.GetProperty("pdfLanguage").GetString());
        }

        var list = await BarcodeScenario.Expect(s.GetAsync(Prints, Labeler(s)), 200);
        Assert.Equal(["en", "en", "tr", "ru"], list.GetProperty("items").EnumerateArray()
            .Select(j => (j.GetProperty("language").GetString(), j.GetProperty("pdfLanguage").GetString()))
            .OrderBy(x => Array.IndexOf(new[] { "zh", "ar", "tr", "ru" }, x.Item1)).Select(x => x.Item2));

        // the one derivation, language by language (the entity as an old document deserialises: PdfLanguage null)
        foreach (var lang in Diten.InventoryService.Application.Features.Barcode.Services.BarcodeText.Languages)
        {
            var old = new Diten.InventoryService.Domain.Barcode.Entities.LabelPrintJob { Language = lang };
            Assert.Equal(lang is "zh" or "ar" ? "en" : lang, Diten.InventoryService.Application.Features.LabelPrints.LabelPrintReads.PdfLanguageOf(old));
            var stored = new Diten.InventoryService.Domain.Barcode.Entities.LabelPrintJob { Language = lang, PdfLanguage = "fr" };
            Assert.Equal("fr", Diten.InventoryService.Application.Features.LabelPrints.LabelPrintReads.PdfLanguageOf(stored)); // a stored value wins
        }
    }

    [Fact]
    public async Task FIX01_T2b_the_pdf_is_served_with_nosniff_and_its_hash_and_another_company_gets_a_404_without_pdf_bytes()
    {
        var s = new BarcodeScenario(_factory);
        var other = new BarcodeScenario(_factory, "GMB");
        var template = await TemplateAsync(s);
        var job = await BarcodeScenario.Expect(Print(s, PrintBody(Id(template), [Source(s.P.A01)])), 201);

        using (var response = await s.GetAsync($"{Prints}/{JobId(job)}/file", Labeler(s)))
        {
            Assert.Equal(200, (int)response.StatusCode);
            Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
            Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
            var bytes = await response.Content.ReadAsByteArrayAsync();
            Assert.Equal(job.GetProperty("fileSha256").GetString(), response.Headers.GetValues("X-Content-SHA256").Single());
            Assert.Equal(job.GetProperty("fileSha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
        }

        foreach (var token in new[] { s.TokenFor(s.User, LabelKeys, legalEntity: other.LegalEntity), other.TokenFor(other.User, LabelKeys) })
        {
            using var response = await s.GetAsync($"{Prints}/{JobId(job)}/file", token);
            Assert.Equal(404, (int)response.StatusCode);
            Assert.NotEqual("application/pdf", response.Content.Headers.ContentType?.MediaType);
            var bytes = await response.Content.ReadAsByteArrayAsync();
            Assert.False(bytes.AsSpan().StartsWith("%PDF"u8), "a 404 carries PDF bytes");
            Assert.False(response.Headers.Contains("X-Content-SHA256"));
            Assert.Equal("LABEL_PRINT_NOT_FOUND", JsonDocument.Parse(bytes).RootElement.GetProperty("error").GetProperty("code").GetString());
        }
    }

    // ── the PNG / PDF readers of the test (independent of the production renderer) ───────────────────────

    /// <summary>The Code 128 symbol of a greyscale PNG, read by ZXing's own reader.</summary>
    private static string DecodeCode128(byte[] png)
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
        return LabelPdf.Decode(grey, width, height);
    }

    /// <summary>
    /// Reads a label PDF back: every page's size and the barcode IMAGE embedded in it (the image XObject's decoded samples — grey or RGB), decoded
    /// by ZXing's Code 128 reader. What is measured is the PDF itself, not the string handed to the renderer (CT F-2).
    /// </summary>
    internal static class LabelPdf
    {
        public sealed record Page(double WidthMm, double HeightMm, string Barcode);

        public static IReadOnlyList<Page> Pages(byte[] pdf)
        {
            using var stream = new MemoryStream(pdf);
            var document = PdfReader.Open(stream, PdfDocumentOpenMode.Import);
            var pages = new List<Page>();
            foreach (var page in document.Pages)
            {
                var xobjects = page.Resources.Elements.GetDictionary("/XObject");
                Assert.NotNull(xobjects);
                var images = xobjects!.Elements.Values.Select(v => (v as PdfReference)?.Value as PdfDictionary)
                    .Where(d => d is not null && d.Elements.GetName("/Subtype") == "/Image").Select(d => d!).ToList();
                var image = Assert.Single(images);
                var width = image.Elements.GetInteger("/Width");
                var height = image.Elements.GetInteger("/Height");
                var samples = image.Stream.UnfilteredValue;
                var channels = samples.Length / (width * height);
                Assert.True(channels is 1 or 3, $"unexpected image layout: {samples.Length} bytes for {width}x{height}");
                var grey = channels == 1 ? samples : Enumerable.Range(0, width * height).Select(i => samples[i * 3]).ToArray();
                pages.Add(new Page(page.Width.Millimeter, page.Height.Millimeter, Decode(grey, width, height)));
            }

            return pages;
        }

        public static string Decode(byte[] grey, int width, int height)
        {
            var source = new RGBLuminanceSource(grey, width, height, RGBLuminanceSource.BitmapFormat.Gray8);
            var hints = new Dictionary<DecodeHintType, object> { [DecodeHintType.TRY_HARDER] = true };
            var result = new Code128Reader().decode(new BinaryBitmap(new GlobalHistogramBinarizer(source)), hints);
            Assert.True(result is not null, $"the image ({width}x{height}) does not decode as Code 128");
            return result!.Text;
        }
    }
}
