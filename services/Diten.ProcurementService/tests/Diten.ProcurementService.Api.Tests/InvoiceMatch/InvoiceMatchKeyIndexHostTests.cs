using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// MOD-0143 F-1 on a real replica set. The compound unique indexes <c>ux_tenant_le_resolvekey</c> (match_exceptions) and
/// <c>ux_tenant_le_idempotencykey</c> (invoices) used to be <c>Sparse</c>: a compound sparse index still indexes documents
/// whose key is <c>null</c> (TenantId exists), so one company could hold only ONE document without a key. They are now
/// partial (<c>{ key: { $type: "string" } }</c>): keyless documents coexist, a filled key stays unique per tenant + company,
/// and an old database is migrated at start-up (drop the legacy definition, create the new one; no document is deleted).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class InvoiceMatchKeyIndexHostTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    private const string Match = "procurement.invoice-match.match";
    private const string Read = "procurement.invoice-match.read";
    private const string Item = "b1f2c3d4-0000-0000-0000-000000000002";
    private const string PoId = "PO-F1";

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _company = Guid.NewGuid();
    private readonly SwitchableTolerancePolicy _policy = new();
    private IMongoDatabase _database = null!;
    private InvoiceMatchApiFactory? _factory;

    public async Task InitializeAsync() => _database = await mongo.FreshDatabaseAsync();

    public Task DisposeAsync()
    {
        _factory?.Dispose();
        return Task.CompletedTask;
    }

    private IMongoCollection<Invoice> Invoices => _database.GetCollection<Invoice>(InvoiceMatchIndexConfiguration.InvoiceCollectionName);

    private IMongoCollection<MatchException> Exceptions =>
        _database.GetCollection<MatchException>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName);

    private async Task StartHostAsync()
    {
        _factory = new InvoiceMatchApiFactory(mongo, _policy);
        _ = _factory.Server;
        // The index initializer is a background service: wait for ITS task, not for an index to show up in listIndexes
        // (documents written while the unique build is still running would abort it).
        var initializer = _factory.Services.GetServices<IHostedService>().OfType<MongoIndexInitializerHostedService>().Single();
        await initializer.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(60));
    }

    private static MatchException NewException(Guid tenant, Guid company, string id, string? resolveKey = null) => new()
    {
        ExceptionId = id,
        InvoiceId = "INV-" + id,
        PoId = PoId,
        ReasonCode = MatchExceptionReason.NoReceipt,
        Status = MatchExceptionStatus.Open,
        ResolveIdempotencyKey = resolveKey,
        TenantId = tenant,
        LegalEntityId = company
    };

    private static Invoice NewInvoice(Guid tenant, Guid company, string id, string? key = null) => new()
    {
        InvoiceId = id,
        SupplierId = "SUP-F1",
        PoId = PoId,
        InvoiceNumber = "N-" + id,
        IdempotencyKey = key,
        Currency = "TRY",
        Status = InvoiceStatus.Captured,
        Lines = [new InvoiceLine { PoLineId = "POL-1", ItemId = Item, Quantity = "100", UnitPrice = "10", LineAmount = "1000" }],
        TotalAmount = "1000",
        TenantId = tenant,
        LegalEntityId = company
    };

    private static async Task AssertDuplicateKey(Func<Task> write)
    {
        var failure = await Assert.ThrowsAsync<MongoWriteException>(write);
        Assert.Equal(ServerErrorCategory.DuplicateKey, failure.WriteError.Category);
    }

    private static async Task<BsonDocument> IndexAsync<T>(IMongoCollection<T> collection, string name) =>
        (await (await collection.Indexes.ListAsync()).ToListAsync()).Single(i => i["name"].AsString == name);

    // ── the host's own indexes ─────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task F1_the_host_creates_both_key_indexes_as_unique_partial_string_indexes_not_sparse()
    {
        await StartHostAsync();

        foreach (var (index, key) in new[]
                 {
                     (await IndexAsync(Exceptions, InvoiceMatchIndexConfiguration.ResolveKeyIndexName), "ResolveIdempotencyKey"),
                     (await IndexAsync(Invoices, InvoiceMatchIndexConfiguration.IdempotencyKeyIndexName), "IdempotencyKey")
                 })
        {
            Assert.True(index["unique"].AsBoolean);
            Assert.False(index.Contains("sparse"));
            Assert.Equal(new BsonDocument(key, new BsonDocument("$type", (int)BsonType.String)), index["partialFilterExpression"].AsBsonDocument);
        }
    }

    [Fact]
    public async Task F1_two_exceptions_without_a_resolve_key_coexist_in_one_company_and_a_filled_key_stays_unique()
    {
        await StartHostAsync();
        var otherCompany = Guid.NewGuid();

        await Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-1"));
        await Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-2"));                 // no key: was DuplicateKey
        await Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-3"));
        Assert.Equal(3, await Exceptions.CountDocumentsAsync(x => x.TenantId == _tenant && x.ResolveIdempotencyKey == null));

        await Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-K1", "resolve-1"));
        await AssertDuplicateKey(() => Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-K2", "resolve-1")));
        // the same key elsewhere is a different (tenant, company) — allowed
        await Exceptions.InsertOneAsync(NewException(_tenant, otherCompany, "EXC-K3", "resolve-1"));
        await Exceptions.InsertOneAsync(NewException(Guid.NewGuid(), _company, "EXC-K4", "resolve-1"));
    }

    [Fact]
    public async Task F1_two_invoices_without_an_idempotency_key_coexist_in_one_company_and_a_filled_key_stays_unique()
    {
        await StartHostAsync();
        var otherCompany = Guid.NewGuid();

        await Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-A"));
        await Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-B"));                     // no key: was DuplicateKey

        await Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-C", "capture-1"));
        await AssertDuplicateKey(() => Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-D", "capture-1")));
        await Invoices.InsertOneAsync(NewInvoice(_tenant, otherCompany, "INV-E", "capture-1"));
    }

    // ── the 409 mapping must not hide F-1 ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task F1_two_invoices_of_one_company_both_match_to_an_exception_and_neither_answers_409()
    {
        await StartHostAsync();
        await _database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName).InsertOneAsync(new PurchaseOrder
        {
            PoId = PoId,
            SupplierId = "SUP-F1",
            Currency = "TRY",
            Status = PoStatus.Approved,
            Lines = [new PoLine { PoLineId = "POL-1", ItemId = Item, Quantity = "100", UnitPrice = "10", LineAmount = "1000" }],
            TenantId = _tenant,
            LegalEntityId = _company
        });
        await Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-M1", "capture-m1"));
        await Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-M2", "capture-m2"));
        using var client = _factory!.ClientFor(_tenant, _company, Guid.NewGuid(), "F1 Matcher", Match, Read);

        // No receipt exists: each match files its own Open exception, none with a resolve key.
        foreach (var invoice in new[] { "INV-M1", "INV-M2" })
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/invoice-match/invoices/{invoice}/match") { Content = JsonContent.Create(new { }) };
            var response = await client.SendAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var data = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("data");
            Assert.Equal("Exception", data.GetProperty("result").GetString());
        }

        var open = await Exceptions.Find(x => x.TenantId == _tenant && x.LegalEntityId == _company && x.Status == MatchExceptionStatus.Open).ToListAsync();
        Assert.Equal(2, open.Count);
        Assert.All(open, e => Assert.Null(e.ResolveIdempotencyKey));
    }

    // ── start-up migration of an old database ──────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task F1_host_start_up_replaces_the_legacy_sparse_definitions_and_keeps_every_document()
    {
        // an old database: the legacy sparse definitions, with one keyless document in each collection
        await Invoices.Indexes.CreateOneAsync(new CreateIndexModel<Invoice>(
            Builders<Invoice>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.IdempotencyKey),
            new CreateIndexOptions { Name = InvoiceMatchIndexConfiguration.IdempotencyKeyIndexName, Unique = true, Sparse = true }));
        await Exceptions.Indexes.CreateOneAsync(new CreateIndexModel<MatchException>(
            Builders<MatchException>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.ResolveIdempotencyKey),
            new CreateIndexOptions { Name = InvoiceMatchIndexConfiguration.ResolveKeyIndexName, Unique = true, Sparse = true }));
        await Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-OLD"));
        await Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-OLD"));
        await AssertDuplicateKey(() => Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-OLD-2")));   // the defect, reproduced
        await AssertDuplicateKey(() => Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-OLD-2")));

        await StartHostAsync();                                                                          // would stay on the legacy index (or conflict) without the migration

        Assert.Equal(1, await Invoices.CountDocumentsAsync(x => x.InvoiceId == "INV-OLD"));
        Assert.Equal(1, await Exceptions.CountDocumentsAsync(x => x.ExceptionId == "EXC-OLD"));
        foreach (var index in new[]
                 {
                     await IndexAsync(Exceptions, InvoiceMatchIndexConfiguration.ResolveKeyIndexName),
                     await IndexAsync(Invoices, InvoiceMatchIndexConfiguration.IdempotencyKeyIndexName)
                 })
        {
            Assert.True(index["unique"].AsBoolean);
            Assert.False(index.Contains("sparse"));
            Assert.True(index.Contains("partialFilterExpression"));
        }

        await Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-NEW"));                       // a second keyless one now fits
        await Invoices.InsertOneAsync(NewInvoice(_tenant, _company, "INV-NEW"));
        await Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-K1", "resolve-1"));
        await AssertDuplicateKey(() => Exceptions.InsertOneAsync(NewException(_tenant, _company, "EXC-K2", "resolve-1")));
    }
}
