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
using Diten.ProcurementService.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// MOD-0143 DL-7 — the REAL Procurement host (<c>Program.cs</c>: DI, pipeline, permission check, tenant middleware, BL-501)
/// over the test replica set, with two seams and nothing else replaced: the match tolerance policy (zero, like production) and
/// the product-master seam (<see cref="SwitchableProductReferenceValidator"/> — permissive like production unless a test names an
/// unknown item, so the "unknown item → 404 before the order rule" order of AC-X11 is measurable on the host). A twin of
/// <c>InvoiceMatchApiFactory</c> (DL-6), which has no product seam.
/// </summary>
public sealed class InvoiceMatchDl7ApiFactory(ProcurementMongoReplicaSet mongo, SwitchableProductReferenceValidator products) : WebApplicationFactory<Program>
{
    private const string Issuer = "procurement-invoice-match-dl7-tests";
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
        builder.ConfigureTestServices(services => services.Replace(ServiceDescriptor.Singleton<IProductReferenceValidator>(products)));
    }

    public HttpClient ClientFor(Guid tenant, Guid company, Guid user, string name, bool superAdmin, params string[] permissions)
    {
        var claims = new List<Claim> { new("tenant_id", tenant.ToString()), new("sub", user.ToString()), new("name", name) };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        if (superAdmin)
        {
            claims.Add(new Claim(ClaimTypes.Role, "SuperAdmin"));
        }

        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(Issuer, Issuer, claims, expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)));

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenant.ToString());
        client.DefaultRequestHeaders.Add("X-Legal-Entity-Id", company.ToString());
        return client;
    }
}

/// <summary>The product-master seam of <see cref="InvoiceMatchDl7ApiFactory"/>: every item is known (production default) except <see cref="Unknown"/>.</summary>
public sealed class SwitchableProductReferenceValidator : IProductReferenceValidator
{
    public const string Unknown = "ITEM-UNKNOWN";

    public Task<IReadOnlyList<string>> GetUnknownItemIdsAsync(IReadOnlyList<string> itemIds, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<string>>(itemIds.Where(i => i == Unknown).ToList());
}

/// <summary>
/// The shared set-up of the DL-7 host tests: one tenant + company, the stranger company and tenant, store access, seeding
/// helpers and the HTTP calls of capture, match and resolve. Orders are written to <c>purchase_orders</c> directly with the
/// status the case needs (MOD-0141 DL-9 is not needed); the central audit is measured by counting <c>central_audit_outbox</c>.
/// </summary>
public abstract class InvoiceMatchDl7HostTestsBase(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    protected const string Create = "procurement.invoice-match.create";
    protected const string Match = "procurement.invoice-match.match";
    protected const string Resolve = "procurement.invoice-match.resolve-exception";
    protected const string Read = "procurement.invoice-match.read";
    protected const string Item = "ITEM-1";
    protected static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    /// <summary>Every order status an invoice may NOT be captured, matched or cleared against (J-2: Draft too).</summary>
    public static TheoryData<PoStatus> NotInvoiceable => new() { PoStatus.Closed, PoStatus.Cancelled, PoStatus.Draft };

    /// <summary>Every order status an invoice may be captured, matched and cleared against.</summary>
    public static TheoryData<PoStatus> Invoiceable => new() { PoStatus.Approved, PoStatus.PartiallyReceived, PoStatus.Received };

    protected readonly Guid Tenant = Guid.NewGuid();
    protected readonly Guid Company = Guid.NewGuid();
    protected readonly Guid OtherTenant = Guid.NewGuid();
    protected readonly Guid OtherCompany = Guid.NewGuid();
    protected readonly Guid UserA = Guid.NewGuid();
    protected readonly Guid UserB = Guid.NewGuid();
    protected InvoiceMatchDl7ApiFactory Factory = null!;
    private int _sequence;

    public async Task InitializeAsync()
    {
        await mongo.FreshDatabaseAsync();
        Factory = new InvoiceMatchDl7ApiFactory(mongo, new SwitchableProductReferenceValidator());
        _ = Factory.Server;
        var initializer = Factory.Services.GetServices<IHostedService>().OfType<MongoIndexInitializerHostedService>().Single();
        await initializer.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(60));
    }

    public Task DisposeAsync()
    {
        Factory.Dispose();
        return Task.CompletedTask;
    }

    protected string Next(string prefix) => $"{prefix}-{Interlocked.Increment(ref _sequence):D4}";

    // ── store access ───────────────────────────────────────────────────────────────────────────────────────────────

    protected IMongoCollection<Invoice> Invoices => Factory.Database.GetCollection<Invoice>(InvoiceMatchIndexConfiguration.InvoiceCollectionName);

    protected IMongoCollection<MatchException> Exceptions =>
        Factory.Database.GetCollection<MatchException>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName);

    protected IMongoCollection<PurchaseOrder> Orders =>
        Factory.Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName);

    protected IMongoCollection<CentralAuditOutboxRecord> Outbox =>
        Factory.Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName);

    protected async Task<List<CentralAuditOutboxRecord>> OutboxRows() => await Outbox.Find(r => r.TenantId == Tenant).ToListAsync();

    protected async Task<List<Invoice>> InvoicesOfCompany() =>
        await Invoices.Find(x => x.TenantId == Tenant && x.LegalEntityId == Company).ToListAsync();

    protected async Task<Invoice> StoredInvoice(string invoiceId) =>
        await Invoices.Find(x => x.TenantId == Tenant && x.LegalEntityId == Company && x.InvoiceId == invoiceId).SingleAsync();

    protected async Task<MatchException> StoredException(string exceptionId) =>
        await Exceptions.Find(x => x.TenantId == Tenant && x.LegalEntityId == Company && x.ExceptionId == exceptionId).SingleAsync();

    protected async Task<List<MatchException>> StoredExceptions(string invoiceId) =>
        await Exceptions.Find(x => x.TenantId == Tenant && x.LegalEntityId == Company && x.InvoiceId == invoiceId).ToListAsync();

    // ── seeding ────────────────────────────────────────────────────────────────────────────────────────────────────

    protected async Task<string> SeedSupplier(Guid? tenant = null, Guid? company = null)
    {
        var code = Next("SUP");
        await Factory.Database.GetCollection<Supplier>(SupplierIndexConfiguration.CollectionName).InsertOneAsync(new Supplier
        {
            SupplierId = code,
            Name = "DL-7 Supplier " + code,
            Status = SupplierStatus.Active,
            TenantId = tenant ?? Tenant,
            LegalEntityId = company ?? Company
        });
        return code;
    }

    protected async Task SeedOrder(string poId, PoStatus status, Guid? tenant = null, Guid? company = null, string supplierId = "SUP-SEEDED",
        bool deleted = false) =>
        await Orders.InsertOneAsync(new PurchaseOrder
        {
            PoId = poId,
            SupplierId = supplierId,
            Currency = "TRY",
            Status = status,
            Lines = [new PoLine { PoLineId = "POL-1", ItemId = Item, Quantity = "1", UomId = "EA", UnitPrice = "10", LineAmount = "10" }],
            TotalAmount = "10",
            IsDeleted = deleted,
            DeletedAt = deleted ? DateTimeOffset.UtcNow : null,
            TenantId = tenant ?? Tenant,
            LegalEntityId = company ?? Company
        });

    protected async Task SetOrderStatus(string poId, PoStatus status) =>
        await Orders.UpdateOneAsync(x => x.TenantId == Tenant && x.LegalEntityId == Company && x.PoId == poId,
            Builders<PurchaseOrder>.Update.Set(x => x.Status, status));

    protected async Task DeleteOrder(string poId) =>
        await Orders.UpdateOneAsync(x => x.TenantId == Tenant && x.LegalEntityId == Company && x.PoId == poId,
            Builders<PurchaseOrder>.Update.Set(x => x.IsDeleted, true).Set(x => x.DeletedAt, DateTimeOffset.UtcNow));

    /// <summary>An invoice written to the store (1 × 10 against the order's line), in <paramref name="status"/>; <paramref name="capturedBy"/> empty = captured before DL-7.</summary>
    protected async Task<Invoice> SeedInvoice(string poId, InvoiceStatus status = InvoiceStatus.Captured, string? exceptionId = null, string? capturedBy = null)
    {
        var invoice = new Invoice
        {
            InvoiceId = Next("INV"),
            SupplierId = "SUP-SEEDED",
            PoId = poId,
            InvoiceNumber = Next("N"),
            Currency = "TRY",
            Status = status,
            Lines = [new InvoiceLine { PoLineId = "POL-1", ItemId = Item, Quantity = "1", UnitPrice = "10", LineAmount = "10" }],
            TotalAmount = "10",
            ExceptionId = exceptionId,
            CapturedBy = capturedBy,
            LastMatchResult = status == InvoiceStatus.Exception ? InvoiceMatchResult.Exception : null,
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Invoices.InsertOneAsync(invoice);
        return invoice;
    }

    /// <summary>An invoice in <c>Exception</c> with its <c>Open</c> exception, both written to the store.</summary>
    protected async Task<(Invoice Invoice, MatchException Exception)> SeedOpenException(string poId, string? capturedBy = null)
    {
        var exceptionId = Next("EXC");
        var invoice = await SeedInvoice(poId, InvoiceStatus.Exception, exceptionId, capturedBy);
        var exception = new MatchException
        {
            ExceptionId = exceptionId,
            InvoiceId = invoice.InvoiceId,
            PoId = poId,
            ReasonCode = MatchExceptionReason.NoReceipt,
            Status = MatchExceptionStatus.Open,
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Exceptions.InsertOneAsync(exception);
        return (invoice, exception);
    }

    // ── HTTP ───────────────────────────────────────────────────────────────────────────────────────────────────────

    protected HttpClient As(Guid user, string name, params string[] permissions) =>
        Factory.ClientFor(Tenant, Company, user, name, false, permissions.Length == 0 ? [Create, Match, Resolve, Read] : permissions);

    protected HttpClient ClerkA(params string[] permissions) => As(UserA, "Clerk A", permissions);

    protected HttpClient ClerkB(params string[] permissions) => As(UserB, "Clerk B", permissions);

    protected HttpClient Stranger(Guid tenant, Guid company) =>
        Factory.ClientFor(tenant, company, Guid.NewGuid(), "Stranger", false, Create, Match, Resolve, Read);

    protected object CaptureBody(string supplierId, string poId, string? number = null, string currency = "TRY", string item = Item) => new
    {
        supplierId,
        poId,
        invoiceNumber = number ?? Next("N"),
        currency,
        lines = new[] { new { poLineId = "POL-1", itemId = item, quantity = "1", unitPrice = "10" } }
    };

    protected static async Task<HttpResponseMessage> Post(HttpClient client, string path, object body, string? key = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body, body.GetType(), options: Web) };
        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        return await client.SendAsync(request);
    }

    protected static Task<HttpResponseMessage> PostCapture(HttpClient client, object body, string? key = null) =>
        Post(client, "/api/invoice-match/invoices", body, key);

    protected static Task<HttpResponseMessage> PostMatch(HttpClient client, string invoiceId, string? key = null) =>
        Post(client, $"/api/invoice-match/invoices/{invoiceId}/match", new { }, key);

    protected static Task<HttpResponseMessage> PostResolve(HttpClient client, string exceptionId, string decision, string? key = null) =>
        Post(client, $"/api/invoice-match/exceptions/{exceptionId}/resolve", new { decision, note = "a note that must not reach the audit row" }, key);

    protected static async Task<JsonElement> Data(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"expected {(int)expected}, got {(int)response.StatusCode} {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("data");
    }

    /// <summary>The response is <paramref name="expected"/> with the one error <paramref name="code"/>.</summary>
    protected static async Task AssertRefused(HttpResponseMessage response, HttpStatusCode expected, string code)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"expected {(int)expected} {code}, got {(int)response.StatusCode} {text}");
        Assert.Equal(code, JsonDocument.Parse(text).RootElement.GetProperty("errors")[0].GetString());
    }
}
