using System.Diagnostics;
using Diten.CrmService.Application.Tests.CentralAudit;
using Diten.CrmService.Application.Tests.Commercial;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Persistence.Repositories;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using Xunit;
using PlannedVisitEntity = Diten.CrmService.Domain.Entities.PlannedVisit;
using VisitReportEntity = Diten.CrmService.Domain.Entities.VisitReport;

namespace Diten.CrmService.Application.Tests.PlannedVisit;

/// <summary>
/// WP-VW-W4-FIX-g (F-1) — <c>scripts/golive/fix-g-rollback.js</c> AS IT IS, on documents the PRODUCTION repositories and class
/// maps wrote to a test-owned mongod: the dry run writes nothing; the apply removes the two fields of every tenant and nothing
/// else; after it a short visit's document has the element names of a full one (what a strict older version can read).
/// </summary>
public sealed class VwW4FixGRollbackTests
{
    [Fact]
    public async Task FixG_F1_the_rollback_script_counts_dry_and_removes_only_the_two_fields_on_apply()
    {
        using var mongo = new FixGMongo();
        // a database without visits (the wrong one) never says "0 left": the script stops
        var empty = mongo.Rollback(apply: "YES");
        Assert.NotEqual(0, empty.Exit);
        Assert.DoesNotContain("kalan yeni alan", empty.Output);

        Guid tenant = Guid.NewGuid(), other = Guid.NewGuid();
        var full = await mongo.PlanAsync(tenant, null);
        var light = await mongo.PlanAsync(tenant, PlannedVisitDepths.Light);
        await mongo.PlanAsync(other, PlannedVisitDepths.Light);
        await mongo.PlanAsync(tenant, PlannedVisitDepths.Light, deleted: true); // the older version reads by tenant: a deleted row goes too
        await mongo.ReportAsync(tenant, full.Id, (bool?)null);
        var shortReport = await mongo.ReportAsync(tenant, light.Id, true, null, false);
        await mongo.ReportAsync(other, Guid.NewGuid(), false);
        await mongo.ReportAsync(tenant, Guid.NewGuid()); // no section
        var before = mongo.Everything();

        var dry = mongo.Rollback(apply: null);
        Assert.True(dry.Exit == 0, dry.Error);
        Assert.Contains("KURU ÇALIŞMA", dry.Output);
        Assert.Contains("toplam ziyaret: 4", dry.Output);
        Assert.Contains("alan silinecek: planned_visits.VisitDepth = 3", dry.Output);
        Assert.Contains("alan silinecek: visit_reports.ProductSections.Presented = 2", dry.Output);
        Assert.Contains("kalan yeni alan: 5", dry.Output);
        Assert.Equal(before, mongo.Everything());
        Assert.Equal(before, mongo.Rollback(apply: "yes") is { Exit: 0 } ? mongo.Everything() : null); // only the exact YES writes

        var applied = mongo.Rollback(apply: "YES");
        Assert.True(applied.Exit == 0, applied.Error);
        Assert.Contains("alan siliniyor: planned_visits.VisitDepth = 3", applied.Output);
        Assert.Contains("kalan yeni alan: 0", applied.Output);
        Assert.DoesNotContain("KURU", applied.Output);

        // nothing but the two fields went
        var expected = before.Select(BsonDocument.Parse).Select(d =>
        {
            d.Remove("VisitDepth");
            if (d.TryGetValue("ProductSections", out var sections)) foreach (var s in sections.AsBsonArray) s.AsBsonDocument.Remove("Presented");
            return d.ToJson();
        });
        Assert.Equal(expected, mongo.Everything().Select(BsonDocument.Parse).Select(d => d.ToJson()));
        var plans = mongo.Raw(PlannedVisitRepository.CollectionName);
        Assert.Single(plans.Select(d => string.Join(",", d.Names)).Distinct());
        Assert.Equal("full", PlannedVisitDepths.Of((await mongo.Plans.GetByIdAsync(tenant, light.Id, default))!));
        Assert.All((await mongo.Reports.GetByIdAsync(tenant, shortReport.Id, default))!.ProductSections, s => Assert.Null(s.Presented));

        // again: nothing left to do
        var again = mongo.Rollback(apply: "YES");
        Assert.True(again.Exit == 0, again.Error);
        Assert.Contains("alan siliniyor: planned_visits.VisitDepth = 0", again.Output);
        Assert.Contains("kalan yeni alan: 0", again.Output);
    }
}

/// <summary>A test-owned mongod with the production class maps and the two repositories FIX-g writes through.</summary>
internal sealed class FixGMongo : IDisposable
{
    private readonly DisposableCrmMongod _server = new();
    private readonly IMongoDatabase _db;

    public FixGMongo()
    {
        Persistence.DependencyInjection.EnsureClassMapsForTests();
        _db = new MongoClient(_server.ConnectionString).GetDatabase("fix_g_" + Guid.NewGuid().ToString("N"));
        Plans = new PlannedVisitRepository(_db);
        Reports = new VisitReportRepository(_db);
    }

    public PlannedVisitRepository Plans { get; }

    public VisitReportRepository Reports { get; }

    public async Task<PlannedVisitEntity> PlanAsync(Guid tenant, string? depth, bool deleted = false)
    {
        var plan = new PlannedVisitEntity
        {
            TenantId = tenant, VisitCode = "PV", TargetType = PlannedVisitTargetType.Contact, TargetId = Guid.NewGuid(), PlannedDate = new DateOnly(2026, 12, 29),
            Resource = new PlannedVisitResourceRef { ResourceId = "rep-1" }, PlanStatus = PlannedVisitStatus.Planned, VisitDepth = depth, IsDeleted = deleted
        };
        await Plans.InsertAsync(plan, default);
        return plan;
    }

    public async Task<VisitReportEntity> ReportAsync(Guid tenant, Guid plan, params bool?[] presented)
    {
        var report = new VisitReportEntity
        {
            TenantId = tenant, PlannedVisitId = plan, SchemaVersion = 2, ReportKind = "doctor",
            ProductSections = presented.Select(p => new VisitReportProductSection { ProductId = Guid.NewGuid(), Presented = p }).ToList()
        };
        await Reports.InsertAsync(report, default);
        return report;
    }

    public List<BsonDocument> Raw(string collection) => _db.GetCollection<BsonDocument>(collection).Find(FilterDefinition<BsonDocument>.Empty).ToList();

    public string[] Everything() => new[] { PlannedVisitRepository.CollectionName, VisitReportRepository.CollectionName }
        .SelectMany(Raw).Select(d => d.ToJson(new JsonWriterSettings { OutputMode = JsonOutputMode.CanonicalExtendedJson })).ToArray();

    // The script runs in node with a small `db`: every call is one line of extended JSON answered by the driver here. mongosh is not run.
    private const string Shim = """
        const fs = require('fs');
        let rest = '';
        const line = () => {
          while (rest.indexOf('\n') < 0) { const b = Buffer.alloc(65536); const n = fs.readSync(0, b, 0, b.length, null); if (!n) throw new Error('closed'); rest += b.toString('utf8', 0, n); }
          const at = rest.indexOf('\n'); const text = rest.slice(0, at); rest = rest.slice(at + 1); return JSON.parse(text);
        };
        const send = m => fs.writeSync(1, JSON.stringify(m) + '\n');
        const call = (op, c, f, u) => { send({ op, c, f, u: u || {} }); return line().value; };
        globalThis.print = text => send({ op: 'print', text: String(text) });
        globalThis.db = { getCollection: c => ({ countDocuments: f => call('count', c, f), updateMany: (f, u) => call('update', c, f, u) }) };
        require('vm').runInThisContext(fs.readFileSync(process.argv[2], 'utf8'), { filename: process.argv[2] });
        """;

    public (int Exit, string Output, string Error) Rollback(string? apply)
    {
        var folder = new DirectoryInfo(CrmSourceTree.ApplicationRoot());
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "scripts", "golive", "fix-g-rollback.js"))) folder = folder.Parent;
        Assert.NotNull(folder);
        var shim = Path.Combine(Path.GetTempPath(), $"fix-g-shim-{Guid.NewGuid():N}.js");
        File.WriteAllText(shim, Shim);
        try
        {
            var utf8 = new System.Text.UTF8Encoding(false);
            var start = new ProcessStartInfo("node")
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardInputEncoding = utf8, StandardOutputEncoding = utf8, StandardErrorEncoding = utf8
            };
            start.ArgumentList.Add(shim);
            start.ArgumentList.Add(Path.Combine(folder.FullName, "scripts", "golive", "fix-g-rollback.js"));
            start.Environment.Remove("FIXG_APPLY");
            if (apply is not null) start.Environment["FIXG_APPLY"] = apply;

            using var process = Process.Start(start) ?? throw new InvalidOperationException("node did not start.");
            var error = process.StandardError.ReadToEndAsync();
            var output = new System.Text.StringBuilder();
            while (process.StandardOutput.ReadLine() is { } text)
            {
                var message = BsonDocument.Parse(text);
                if (message["op"] == "print")
                {
                    output.AppendLine(message["text"].AsString);
                    continue;
                }

                var rows = _db.GetCollection<BsonDocument>(message["c"].AsString);
                var filter = message["f"].AsBsonDocument;
                var value = message["op"] == "count" ? rows.CountDocuments(filter) : rows.UpdateMany(filter, message["u"].AsBsonDocument).ModifiedCount;
                process.StandardInput.WriteLine($$"""{"value":{{value}}}""");
                process.StandardInput.Flush();
            }

            process.WaitForExit();
            return (process.ExitCode, output.ToString(), error.GetAwaiter().GetResult());
        }
        finally
        {
            File.Delete(shim);
        }
    }

    public void Dispose() => _server.Dispose();
}
