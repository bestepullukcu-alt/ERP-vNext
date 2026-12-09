using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Persistence;
using MongoDB.Driver;
using Xunit;
using Xunit.Abstractions;
using static Diten.SafetyStockService.Read.Tests.ConflictEndToEndHttpTests;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// WP-MOD0191-DL1-TEST-GAPS G-1 (AC-S01, PP-1 condition 1) — "no foreign writer" contract test. Every r1 and DL-2 command
/// (policy create / submit / approve / revise / reject; manual quantity create / submit / approve / activate) and the reads
/// run through the real host (T-6 guarded) on a database of their own, then:
/// (a) the collections in that database are a subset of the collections the service's own
///     <see cref="SafetyStockMongoContext"/> declares (read by reflection from its <c>IMongoCollection</c> properties, not a
///     fixed list), and every declared collection is module-owned (no stock balance, forecast, MRP proposal or purchase
///     order store);
/// (b) every outgoing HTTP request of every named client is a GET to the MDM company check or the Product Master SKU read.
///     There is no inventory client today, so the pack's "inventory access is availability read only" is measured as
///     "no inventory request at all".
/// </summary>
public sealed class ForeignWriterContractTests(ITestOutputHelper output)
{
    private const string Database = "DitenERPTests_Dl1ForeignWriter";
    private static readonly Regex OwnedName = new("^(mod0191_|safety_stock_|manual_quantity_)[a-z0-9_]+$");
    private static readonly Regex ForeignRecord =
        new("(inventory|balance|availability|forecast|demand|mrp|proposal|purchase|order|requisition)");
    private static readonly Regex MdmPath = new(@"^/api/mdm/legal-entities/[0-9a-f-]{36}/lookup-validation$");
    private static readonly Regex ProductMasterPath = new(@"^/api/product-master/skus/[0-9a-f-]{36}$");

    [Fact]
    public async Task AC_S01_EveryCommand_WritesOnlyOwnCollections_AndCallsOnlyMdmAndProductMasterWithGet()
    {
        var context = PolicyMutationMongoTests.Context(Database);
        await context.Client.DropDatabaseAsync(Database);
        using var host = new Dl1GapHost(new ManualClock(new DateTimeOffset(2026, 10, 20, 12, 0, 0, TimeSpan.Zero)), context);
        var actors = Actors.New();

        var policy = await ApprovedPolicyAsync(host, actors);
        var record = await CreateQuantityAsync(host, actors, policy);
        Assert.Equal(HttpStatusCode.OK, await Transition(host, actors.AuthorToken, actors, policy, record.Id, "submit", 1));
        Assert.Equal(HttpStatusCode.OK, await Transition(host, actors.ReviewerToken, actors, policy, record.Id, "approve", 2));
        Assert.Equal(HttpStatusCode.OK, await Transition(host, actors.AuthorToken, actors, policy, record.Id, "activate", 3));
        var effective = await host.SendAsync(HttpMethod.Get, $"{Dl1GapHost.Route}/manual-quantities/effective" +
            $"?skuId={actors.Sku:D}&warehouseId={actors.Warehouse:D}&asOf=2026-10-21", actors.ReviewerToken, actors.Company);
        Assert.Equal(HttpStatusCode.OK, effective.Status);
        Assert.Equal(HttpStatusCode.OK, (await host.SendAsync(HttpMethod.Get, Dl1GapHost.Route, actors.ReviewerToken, actors.Company)).Status);
        Assert.Equal(HttpStatusCode.OK, (await host.SendAsync(HttpMethod.Get,
            $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions/{policy.RevisionId:D}", actors.ReviewerToken, actors.Company)).Status);

        var revised = await host.SendAsync(HttpMethod.Post, $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions",
            actors.AuthorToken, actors.Company,
            new { sourceRevisionId = policy.RevisionId, coverageDays = 9, expectedVersion = policy.Version, reason = "Coverage change" });
        Assert.Equal(HttpStatusCode.Created, revised.Status);
        var draft = revised.Body.GetProperty("data");
        var draftRevision = draft.GetProperty("revisionId").GetGuid();
        var submitted = await host.SendAsync(HttpMethod.Post,
            $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions/{draftRevision:D}/submit", actors.AuthorToken, actors.Company,
            new { expectedVersion = draft.GetProperty("version").GetInt64() });
        Assert.Equal(HttpStatusCode.OK, submitted.Status);
        var rejected = await host.SendAsync(HttpMethod.Post,
            $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions/{draftRevision:D}/reject", actors.ReviewerToken, actors.Company,
            new { expectedVersion = submitted.Body.GetProperty("data").GetProperty("version").GetInt64(), reason = "Not justified" });
        Assert.Equal(HttpStatusCode.OK, rejected.Status);
        Assert.Equal("Rejected", rejected.Body.GetProperty("data").GetProperty("state").GetString());

        // (a) Collections written by the run ⊆ collections the service's own context declares; all of them module-owned.
        var declared = typeof(SafetyStockMongoContext).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(IMongoCollection<>))
            .Select(p => ((CollectionNamespace)p.PropertyType.GetProperty(nameof(IMongoCollection<object>.CollectionNamespace))!
                .GetValue(p.GetValue(context))!).CollectionName)
            .ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(declared);
        Assert.All(declared, name =>
        {
            Assert.Matches(OwnedName, name);
            Assert.DoesNotMatch(ForeignRecord, name);
        });
        var present = (await (await context.Client.GetDatabase(Database).ListCollectionNamesAsync()).ToListAsync())
            .Where(name => !name.StartsWith("system.", StringComparison.Ordinal)).OrderBy(name => name).ToList();
        output.WriteLine($"declared: {string.Join(", ", declared.OrderBy(n => n))}");
        output.WriteLine($"present:  {string.Join(", ", present)}");
        Assert.Contains("mod0191_policies", present);
        Assert.Contains("mod0191_manual_quantities", present);
        Assert.Empty(present.Where(name => !declared.Contains(name)));

        // (b) Outgoing requests: GET only, only the MDM company check and the Product Master SKU read.
        var calls = host.Calls.ToArray();
        foreach (var group in calls.GroupBy(c => $"{c.Method} {c.Client} {c.Uri.Host} " +
                     Regex.Replace(c.Uri.AbsolutePath, "[0-9a-f]{8}-[0-9a-f-]{27}", "{id}")))
            output.WriteLine($"outbound x{group.Count()}: {group.Key}");
        Assert.Contains(calls, c => c.Client == nameof(ILegalEntityReferenceValidator));
        Assert.Contains(calls, c => c.Client == nameof(ISkuBaseUomReader));
        Assert.All(calls, call =>
        {
            Assert.Equal("GET", call.Method);
            Assert.DoesNotMatch(ForeignRecord, call.Uri.Host + call.Uri.AbsolutePath);
            if (call.Client == nameof(ILegalEntityReferenceValidator))
            {
                Assert.Equal(Dl1GapHost.MdmHost, call.Uri.Host);
                Assert.Matches(MdmPath, call.Uri.AbsolutePath);
            }
            else
            {
                Assert.Equal(nameof(ISkuBaseUomReader), call.Client);
                Assert.Equal(Dl1GapHost.ProductMasterHost, call.Uri.Host);
                Assert.Matches(ProductMasterPath, call.Uri.AbsolutePath);
            }
        });
    }
}
