using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.ProcurementService.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// MOD-0143 DL-6 — the REAL Procurement host (<c>Program.cs</c>: DI, pipeline, permission check, tenant middleware, BL-501)
/// over the test replica set, with one seam: the match tolerance policy (<see cref="SwitchableTolerancePolicy"/>; zero by
/// default like production — the within-tolerance case of AC-X7 is set up with a fake policy, no number in the match code).
/// A twin of <c>ProcurementApiFactory</c> (which is sealed and has no service seam).
/// </summary>
public sealed class InvoiceMatchApiFactory(ProcurementMongoReplicaSet mongo, SwitchableTolerancePolicy policy) : WebApplicationFactory<Program>
{
    private const string Issuer = "procurement-invoice-match-tests";
    private static readonly string Secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private Dictionary<string, string?> Settings => new()
    {
        ["Mongo:ConnectionString"] = mongo.ConnectionString,
        ["Mongo:DatabaseName"] = ProcurementMongoReplicaSet.DatabaseName,
        ["JwtSettings:Secret"] = Secret,
        ["JwtSettings:Issuer"] = Issuer,
        ["JwtSettings:Audience"] = Issuer,
        ["Inventory:Mode"] = "Mock",
        ["CentralAudit:DispatcherEnabled"] = "false",
        ["PlatformRegistration:InternalApiKey"] = "",
        ["PlatformRegistration:BaseUrl"] = "",
        ["TenantResolution:DevBypassEnabled"] = "false"
    };

    public IMongoDatabase Database => mongo.Client.GetDatabase(ProcurementMongoReplicaSet.DatabaseName);

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(c => c.AddInMemoryCollection(Settings));
        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(Settings));
        builder.ConfigureTestServices(services => services.Replace(ServiceDescriptor.Singleton<IMatchTolerancePolicy>(policy)));
    }

    public HttpClient ClientFor(Guid tenant, Guid company, Guid user, string name, params string[] permissions)
    {
        var claims = new List<Claim> { new("tenant_id", tenant.ToString()), new("sub", user.ToString()), new("name", name) };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(Issuer, Issuer, claims, expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)));

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenant.ToString());
        client.DefaultRequestHeaders.Add("X-Legal-Entity-Id", company.ToString());
        return client;
    }
}

/// <summary>The tolerance seam of <see cref="InvoiceMatchApiFactory"/>: zero tolerance unless a test widens it.</summary>
public sealed class SwitchableTolerancePolicy : IMatchTolerancePolicy
{
    public decimal Quantity { get; set; }

    public Task<MatchToleranceProfile> ResolveAsync(string? toleranceProfileId, CancellationToken cancellationToken = default)
        => Task.FromResult(new MatchToleranceProfile(toleranceProfileId ?? "TEST", Quantity, 0m, 0m));
}

/// <summary>
/// MOD-0143 DL-6 on the real host + real Mongo (a real replica set, so the match transaction is real): AC-X2 (Y-2 — a
/// re-match closes every earlier <c>Open</c> exception of the invoice as <c>superseded</c>, and only those), AC-X3 (one
/// transaction — a write that does not take leaves nothing), AC-X4 (R-5 / Q-3 — one central-audit row per successful match,
/// none for a refusal or a replay) and AC-X7 (D-04 — a clean or within-tolerance match is <c>ClearedForPayment</c>).
/// Orders, receipts and invoices are seeded straight into the stores (invoice capture is not what DL-6 changes).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class InvoiceRematchHostTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    private const string Match = "procurement.invoice-match.match";
    private const string Read = "procurement.invoice-match.read";
    private const string Item = "b1f2c3d4-0000-0000-0000-000000000001";
    private const string PoId = "PO-DL6";
    private const string MatcherName = "Dl6 Matcher";
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _company = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();
    private readonly SwitchableTolerancePolicy _policy = new();
    private InvoiceMatchApiFactory _factory = null!;

    public async Task InitializeAsync()
    {
        var database = await mongo.FreshDatabaseAsync();
        _factory = new InvoiceMatchApiFactory(mongo, _policy);
        _ = _factory.Server;
        await DropDefectiveResolveKeyIndexAsync(database);
    }

    /// <summary>
    /// KNOWN DEFECT (pre-existing on <c>origin/main</c>, reported with DL-6, not fixed here — outside the slice's paths):
    /// <c>ux_tenant_le_resolvekey</c> is a UNIQUE compound index declared <c>Sparse</c>, but a compound sparse index still
    /// indexes every document that has <c>TenantId</c>, and the driver writes <c>ResolveIdempotencyKey: null</c> — so one
    /// company can hold only ONE exception without a resolve key (measured on <c>a778a32a9</c>: the second invoice's match to
    /// <c>Exception</c> answers 500 DuplicateKey). DL-6's rules (one closed + one new <c>Open</c>; orphans) need more than one
    /// such exception, so these tests remove that one index once the host has created it (the host's index initializer runs
    /// once at start-up) and measure DL-6 itself. Every other index stays as production creates it.
    /// </summary>
    private async Task DropDefectiveResolveKeyIndexAsync(IMongoDatabase database)
    {
        var exceptions = database.GetCollection<MatchException>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName);
        for (var attempt = 0; attempt < 300; attempt++)
        {
            var names = (await (await exceptions.Indexes.ListAsync()).ToListAsync()).Select(i => i["name"].AsString).ToList();
            if (names.Contains("ux_tenant_le_resolvekey"))
            {
                await exceptions.Indexes.DropOneAsync("ux_tenant_le_resolvekey");
                return;
            }

            await Task.Delay(100);
        }

        throw new TimeoutException("The host did not create the match-exception indexes.");
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();
        return Task.CompletedTask;
    }

    // ── store access ───────────────────────────────────────────────────────────────────────────────────────────────

    private IMongoCollection<Invoice> Invoices => _factory.Database.GetCollection<Invoice>(InvoiceMatchIndexConfiguration.InvoiceCollectionName);

    private IMongoCollection<MatchException> Exceptions =>
        _factory.Database.GetCollection<MatchException>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName);

    private IMongoCollection<CentralAuditOutboxRecord> Outbox =>
        _factory.Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName);

    private async Task<List<CentralAuditOutboxRecord>> OutboxRows() => await Outbox.Find(r => r.TenantId == _tenant).ToListAsync();

    private async Task<Invoice> StoredInvoice(string invoiceId, Guid? tenant = null, Guid? company = null)
    {
        var t = tenant ?? _tenant;
        var c = company ?? _company;
        return await Invoices.Find(x => x.TenantId == t && x.LegalEntityId == c && x.InvoiceId == invoiceId).SingleAsync();
    }

    private async Task<List<MatchException>> StoredExceptions(string invoiceId, Guid? tenant = null, Guid? company = null)
    {
        var t = tenant ?? _tenant;
        var c = company ?? _company;
        return await Exceptions.Find(x => x.TenantId == t && x.LegalEntityId == c && x.InvoiceId == invoiceId).SortBy(x => x.CreatedAt).ToListAsync();
    }

    private async Task<MatchException> StoredException(string exceptionId, Guid tenant, Guid company) =>
        await Exceptions.Find(x => x.TenantId == tenant && x.LegalEntityId == company && x.ExceptionId == exceptionId).SingleAsync();

    // ── seeding ────────────────────────────────────────────────────────────────────────────────────────────────────

    private async Task SeedOrder(Guid? tenant = null, Guid? company = null) =>
        await _factory.Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName).InsertOneAsync(new PurchaseOrder
        {
            PoId = PoId,
            SupplierId = "SUP-DL6",
            Currency = "TRY",
            Status = PoStatus.Approved,
            Lines = [new PoLine { PoLineId = "POL-1", ItemId = Item, Quantity = "100", UnitPrice = "10", LineAmount = "1000" }],
            TenantId = tenant ?? _tenant,
            LegalEntityId = company ?? _company
        });

    private async Task SeedReceipt(string quantity = "100") =>
        await _factory.Database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName).InsertOneAsync(new GoodsReceipt
        {
            GrnId = "GRN-DL6-" + Guid.NewGuid().ToString("N")[..6],
            PoId = PoId,
            WarehouseId = "wh-01",
            Status = GrnStatus.Posted,
            Lines = [new GrnLine { PoLineId = "POL-1", ItemId = Item, Quantity = quantity }],
            TenantId = _tenant,
            LegalEntityId = _company
        });

    /// <summary>A captured invoice (100 × 10 against the order's line), or one in <paramref name="status"/> pointing at <paramref name="exceptionId"/>.</summary>
    private async Task SeedInvoice(string invoiceId, Guid? tenant = null, Guid? company = null, string quantity = "100",
        InvoiceStatus status = InvoiceStatus.Captured, string? exceptionId = null)
    {
        var amount = (decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) * 10m).ToString(System.Globalization.CultureInfo.InvariantCulture);
        await Invoices.InsertOneAsync(new Invoice
        {
            InvoiceId = invoiceId,
            SupplierId = "SUP-DL6",
            PoId = PoId,
            InvoiceNumber = "N-" + invoiceId,
            IdempotencyKey = "capture-" + invoiceId,                     // the Web always sends one (a keyless capture meets the same index defect)
            Currency = "TRY",
            Status = status,
            Lines = [new InvoiceLine { PoLineId = "POL-1", ItemId = Item, Quantity = quantity, UnitPrice = "10", LineAmount = amount }],
            TotalAmount = amount,
            ExceptionId = exceptionId,
            LastMatchResult = status == InvoiceStatus.Exception ? InvoiceMatchResult.Exception : null,
            TenantId = tenant ?? _tenant,
            LegalEntityId = company ?? _company
        });
    }

    private async Task SeedOpenException(string exceptionId, string invoiceId, Guid? tenant = null, Guid? company = null) =>
        await Exceptions.InsertOneAsync(new MatchException
        {
            ExceptionId = exceptionId,
            InvoiceId = invoiceId,
            PoId = PoId,
            ReasonCode = MatchExceptionReason.NoReceipt,
            Status = MatchExceptionStatus.Open,
            TenantId = tenant ?? _tenant,
            LegalEntityId = company ?? _company
        });

    // ── HTTP ───────────────────────────────────────────────────────────────────────────────────────────────────────

    private HttpClient Matcher(params string[] permissions) =>
        _factory.ClientFor(_tenant, _company, _user, MatcherName, permissions.Length == 0 ? [Match, Read] : permissions);

    private static async Task<HttpResponseMessage> PostMatch(HttpClient client, string invoiceId, string? key = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/invoice-match/invoices/{invoiceId}/match") { Content = JsonContent.Create(new { }) };
        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> Data(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>(Web)).GetProperty("data");
    }

    private static async Task AssertInvalidState(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("INVALID_STATE", (await response.Content.ReadFromJsonAsync<JsonElement>(Web)).GetProperty("errors")[0].GetString());
    }

    /// <summary>The invoice first matched without a receipt → Exception (NoReceipt), its one Open exception returned.</summary>
    private async Task<MatchException> FirstMatchToException(string invoiceId, string? key = null)
    {
        var first = await Data(await PostMatch(Matcher(), invoiceId, key));
        Assert.Equal("Exception", first.GetProperty("result").GetString());
        return Assert.Single(await StoredExceptions(invoiceId), e => e.Status == MatchExceptionStatus.Open);
    }

    // ── AC-X2 (Y-2) + AC-X7 (D-04) + AC-X4 (R-5) ───────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ACX2_ACX7_rematch_to_a_clean_match_supersedes_every_open_exception_of_the_invoice_and_clears_it_for_payment()
    {
        await SeedOrder();
        await SeedInvoice("INV-1");
        var earlier = await FirstMatchToException("INV-1");
        // an orphan: an earlier attempt whose invoice write fell — an Open exception the invoice does not point at
        await SeedOpenException("EXC-ORPHAN", "INV-1");
        // untouched neighbours: another invoice of this company, and the SAME invoice code in another company and another tenant
        await SeedInvoice("INV-2");
        await SeedOpenException("EXC-OTHER-INVOICE", "INV-2");
        var otherCompany = Guid.NewGuid();
        var otherTenant = Guid.NewGuid();
        await SeedOpenException("EXC-OTHER-COMPANY", "INV-1", company: otherCompany);
        await SeedOpenException("EXC-OTHER-TENANT", "INV-1", tenant: otherTenant);

        await SeedReceipt();
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);
        var outcome = await Data(await PostMatch(Matcher(), "INV-1"));

        Assert.Equal("Matched", outcome.GetProperty("result").GetString());
        Assert.Equal(JsonValueKind.Null, outcome.GetProperty("exceptionId").ValueKind);
        var invoice = await StoredInvoice("INV-1");
        Assert.Equal(InvoiceStatus.ClearedForPayment, invoice.Status);              // D-04
        Assert.Equal(InvoiceMatchResult.Matched, invoice.LastMatchResult);          // the result is kept apart from the flag
        Assert.Null(invoice.ExceptionId);

        var mine = await StoredExceptions("INV-1");
        Assert.Equal(2, mine.Count);
        Assert.DoesNotContain(mine, e => e.Status == MatchExceptionStatus.Open);    // Open of the invoice: 0
        Assert.All(mine, e =>
        {
            Assert.Equal(MatchExceptionStatus.Resolved, e.Status);
            Assert.Equal(MatchExceptionResolution.Superseded, e.ResolutionDecision);
            Assert.Equal(MatcherName, e.ResolvedBy);
            Assert.True(e.ResolvedAt >= before);
            Assert.Null(e.ResolutionNote);
            Assert.Null(e.ResolveIdempotencyKey);
        });
        Assert.Contains(mine, e => e.ExceptionId == earlier.ExceptionId);
        Assert.Contains(mine, e => e.ExceptionId == "EXC-ORPHAN");

        Assert.Equal(MatchExceptionStatus.Open, (await StoredException("EXC-OTHER-INVOICE", _tenant, _company)).Status);
        Assert.Equal(MatchExceptionStatus.Open, (await StoredException("EXC-OTHER-COMPANY", _tenant, otherCompany)).Status);
        Assert.Equal(MatchExceptionStatus.Open, (await StoredException("EXC-OTHER-TENANT", otherTenant, _company)).Status);

        // the default queue (status=Open) no longer shows the invoice; the Resolved filter does
        var open = await Data(await Matcher().GetAsync("/api/invoice-match/exceptions?start=0&length=50&status=Open"));
        Assert.DoesNotContain(open.GetProperty("items").EnumerateArray(), r => r.GetProperty("invoiceId").GetString() == "INV-1");
        var resolved = await Data(await Matcher().GetAsync("/api/invoice-match/exceptions?start=0&length=50&status=Resolved"));
        Assert.Equal(2, resolved.GetProperty("items").EnumerateArray().Count(r => r.GetProperty("invoiceId").GetString() == "INV-1"));

        // AC-X4: one row per successful match — the first match (Exception) and this one
        var rows = await OutboxRows();
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row =>
        {
            Assert.Equal("RunThreeWayMatchCommand", row.RequestType);
            Assert.Equal(("MasterData", "LifecycleTransition", "Invoice", "procurement-invoice-match"), (row.Category, row.Operation, row.EntityType, row.SourceModule));
            Assert.Equal(invoice.Id, row.EntityId);
            Assert.Equal(_user, row.ActorId);
            Assert.Equal(_company, row.CompanyId);
            Assert.True(row.WrittenInCommandTransaction);
            Assert.Equal(CentralAuditOutboxStatus.Pending, row.Status);
        });
    }

    [Fact]
    public async Task ACX2_rematch_that_is_again_an_exception_closes_the_earlier_one_and_leaves_exactly_one_new_open()
    {
        await SeedOrder();
        await SeedInvoice("INV-3");
        var earlier = await FirstMatchToException("INV-3");

        var again = await Data(await PostMatch(Matcher(), "INV-3"));

        Assert.Equal("Exception", again.GetProperty("result").GetString());
        var all = await StoredExceptions("INV-3");
        Assert.Equal(2, all.Count);
        var closed = Assert.Single(all, e => e.ExceptionId == earlier.ExceptionId);
        Assert.Equal(MatchExceptionStatus.Resolved, closed.Status);
        Assert.Equal(MatchExceptionResolution.Superseded, closed.ResolutionDecision);
        var open = Assert.Single(all, e => e.Status == MatchExceptionStatus.Open);
        Assert.Equal(again.GetProperty("exceptionId").GetString(), open.ExceptionId);
        var invoice = await StoredInvoice("INV-3");
        Assert.Equal(InvoiceStatus.Exception, invoice.Status);                       // D-04 does not apply to Exception
        Assert.Equal(open.ExceptionId, invoice.ExceptionId);
        Assert.Equal(2, (await OutboxRows()).Count);
    }

    [Fact]
    public async Task ACX7_a_within_tolerance_match_is_cleared_for_payment_and_keeps_its_result()
    {
        await SeedOrder();
        await SeedReceipt();
        await SeedInvoice("INV-4", quantity: "101");                                  // 1 unit over the receipt
        _policy.Quantity = 5m;                                                         // a fake policy, no number in the match code

        var outcome = await Data(await PostMatch(Matcher(), "INV-4"));

        Assert.Equal("MatchedWithinTolerance", outcome.GetProperty("result").GetString());
        var invoice = await StoredInvoice("INV-4");
        Assert.Equal(InvoiceStatus.ClearedForPayment, invoice.Status);
        Assert.Equal(InvoiceMatchResult.MatchedWithinTolerance, invoice.LastMatchResult);
        Assert.Empty(await StoredExceptions("INV-4"));
        Assert.Single(await OutboxRows());
    }

    [Fact]
    public async Task ACX2_ACX4_ACX7_a_replay_closes_nothing_and_files_no_row_and_a_cleared_invoice_cannot_be_matched_again()
    {
        await SeedOrder();
        await SeedInvoice("INV-5");
        var first = await FirstMatchToException("INV-5", key: "m-1");
        await SeedOpenException("EXC-LATE-ORPHAN", "INV-5");                          // appears after the first match

        var replay = await Data(await PostMatch(Matcher(), "INV-5", "m-1"));

        Assert.Equal(first.ExceptionId, replay.GetProperty("exceptionId").GetString()); // the stored outcome
        Assert.All(await StoredExceptions("INV-5"), e => Assert.Equal(MatchExceptionStatus.Open, e.Status));
        Assert.Single(await OutboxRows());                                            // the replay filed nothing

        await SeedReceipt();
        Assert.Equal("Matched", (await Data(await PostMatch(Matcher(), "INV-5", "m-2"))).GetProperty("result").GetString());
        var cleared = await StoredInvoice("INV-5");
        Assert.Equal(InvoiceStatus.ClearedForPayment, cleared.Status);
        Assert.Equal(2, (await OutboxRows()).Count);

        // the same key again: the stored outcome, the status is not written a second time, no row
        Assert.Equal("Matched", (await Data(await PostMatch(Matcher(), "INV-5", "m-2"))).GetProperty("result").GetString());
        Assert.Equal(cleared.Version, (await StoredInvoice("INV-5")).Version);
        // a new match of a ClearedForPayment invoice: today's state gate
        await AssertInvalidState(await PostMatch(Matcher(), "INV-5", "m-3"));
        Assert.Equal(2, (await OutboxRows()).Count);
    }

    [Fact]
    public async Task ACX4_a_refused_match_files_no_row()
    {
        await SeedOrder();
        await SeedReceipt();
        await SeedInvoice("INV-6");

        Assert.Equal(HttpStatusCode.Forbidden, (await PostMatch(Matcher(Read), "INV-6")).StatusCode);       // 403 — no match permission
        Assert.Equal(HttpStatusCode.NotFound, (await PostMatch(Matcher(), "INV-NONE")).StatusCode);        // 404
        Assert.Equal(HttpStatusCode.NotFound,                                                              // another company's invoice: 404
            (await PostMatch(_factory.ClientFor(_tenant, Guid.NewGuid(), _user, MatcherName, Match), "INV-6")).StatusCode);
        Assert.Empty(await OutboxRows());

        Assert.Equal("Matched", (await Data(await PostMatch(Matcher(), "INV-6"))).GetProperty("result").GetString());
        await AssertInvalidState(await PostMatch(Matcher(), "INV-6"));                                     // 409 — state gate
        Assert.Single(await OutboxRows());
    }

    // ── AC-X3 (+ AC-X7 last part): one transaction ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ACX3_when_the_invoice_write_fails_the_old_open_exception_stays_and_nothing_else_is_written()
    {
        await SeedOrder();
        await SeedInvoice("INV-7");
        var earlier = await FirstMatchToException("INV-7");
        var before = await StoredInvoice("INV-7");
        var rowsBefore = (await OutboxRows()).Count;

        // a real failure of the invoice write: a collection validator that refuses any newer version of THIS invoice
        await _factory.Database.RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "collMod", InvoiceMatchIndexConfiguration.InvoiceCollectionName },
            { "validator", new BsonDocument("$or", new BsonArray
                {
                    new BsonDocument("InvoiceId", new BsonDocument("$ne", "INV-7")),
                    new BsonDocument("Version", new BsonDocument("$lte", before.Version))
                }) },
            { "validationAction", "error" }
        });
        await SeedReceipt();                                                         // the re-match would now be a clean match

        await AssertInvalidState(await PostMatch(Matcher(), "INV-7"));

        var still = Assert.Single(await StoredExceptions("INV-7"));                   // no new exception
        Assert.Equal(earlier.ExceptionId, still.ExceptionId);
        Assert.Equal(MatchExceptionStatus.Open, still.Status);                        // the old one is still Open
        Assert.Null(still.ResolutionDecision);
        Assert.Equal(earlier.Version, still.Version);
        var after = await StoredInvoice("INV-7");
        Assert.Equal(before.Version, after.Version);                                  // the invoice did not change
        Assert.Equal(InvoiceStatus.Exception, after.Status);                          // (AC-X7) not ClearedForPayment
        Assert.Equal(before.ExceptionId, after.ExceptionId);
        Assert.Equal(rowsBefore, (await OutboxRows()).Count);                          // no central record
    }

    [Fact]
    public async Task ACX3_ACX7_when_the_audit_row_cannot_be_written_the_match_is_not_written_either()
    {
        await SeedOrder();
        await SeedReceipt();
        await SeedInvoice("INV-8");
        await SeedOpenException("EXC-ORPHAN-8", "INV-8");
        var before = await StoredInvoice("INV-8");

        // a real failure of the outbox insert: a unique index every new row would violate
        await Outbox.InsertOneAsync(new CentralAuditOutboxRecord { Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), SourceService = "Diten.ProcurementService" });
        await Outbox.Indexes.CreateOneAsync(new CreateIndexModel<CentralAuditOutboxRecord>(
            Builders<CentralAuditOutboxRecord>.IndexKeys.Ascending(x => x.SourceService), new CreateIndexOptions { Name = "ux_test_block", Unique = true }));

        await AssertInvalidState(await PostMatch(Matcher(), "INV-8"));

        var after = await StoredInvoice("INV-8");
        Assert.Equal(InvoiceStatus.Captured, after.Status);                            // the invoice stays in its previous state
        Assert.Null(after.LastMatchResult);
        Assert.Equal(before.Version, after.Version);
        Assert.Equal(MatchExceptionStatus.Open, Assert.Single(await StoredExceptions("INV-8")).Status);
        Assert.Empty(await OutboxRows());

        await Outbox.Indexes.DropOneAsync("ux_test_block");
        Assert.Equal("Matched", (await Data(await PostMatch(Matcher(), "INV-8"))).GetProperty("result").GetString());
        Assert.Equal(InvoiceStatus.ClearedForPayment, (await StoredInvoice("INV-8")).Status);
        Assert.Equal(MatchExceptionStatus.Resolved, Assert.Single(await StoredExceptions("INV-8")).Status);
    }

    [Fact]
    public async Task ACX3_a_version_conflict_on_the_invoice_writes_nothing()
    {
        await SeedOrder();
        await SeedInvoice("INV-9");
        await SeedOpenException("EXC-9", "INV-9");
        var stale = await StoredInvoice("INV-9");
        // someone else wrote the invoice in between
        await Invoices.UpdateOneAsync(x => x.Id == stale.Id, Builders<Invoice>.Update.Inc(x => x.Version, 1));

        var repository = new Persistence.Repositories.InvoiceMatchRepository(_factory.Database, new FixedTenant(_tenant, _company));
        stale.Status = InvoiceStatus.ClearedForPayment;
        var written = await repository.SaveMatchAsync(stale, stale.Version, new MatchException { ExceptionId = "EXC-NEW", InvoiceId = "INV-9" },
            "someone", DateTimeOffset.UtcNow);

        Assert.False(written);
        var only = Assert.Single(await StoredExceptions("INV-9"));
        Assert.Equal("EXC-9", only.ExceptionId);
        Assert.Equal(MatchExceptionStatus.Open, only.Status);
        Assert.Equal(InvoiceStatus.Captured, (await StoredInvoice("INV-9")).Status);
    }

    private sealed class FixedTenant(Guid tenant, Guid company) : ITenantContext
    {
        public Guid TenantId => tenant;
        public Guid LegalEntityId => company;
        public bool IsResolved => true;
        public bool IsPlatformContext => false;
        public Guid? TargetTenantId => null;
        public void SetTenant(Guid tenantId, Guid legalEntityId) => throw new NotSupportedException();
        public void SetPlatformContext(Guid targetTenantId, Guid legalEntityId) => throw new NotSupportedException();
    }
}
