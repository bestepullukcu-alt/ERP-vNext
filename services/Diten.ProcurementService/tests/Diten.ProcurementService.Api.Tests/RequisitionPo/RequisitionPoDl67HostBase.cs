using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// MOD-0141 DL-6 / DL-7 — the REAL Procurement host (<see cref="ProcurementApiFactory"/>: Program.cs, the [HasPermission]
/// pipeline, the tenant middleware, BL-501 with RequireEnlistment) over the test's own replica set, a fresh database per
/// test. Two users of the same company (<see cref="UserA"/>, <see cref="UserB"/>) so four eyes is measured with two real
/// tokens; another tenant and another company for isolation. Requests carry <c>If-Match</c> / <c>Idempotency-Key</c>
/// exactly as given (null = header absent); a body of <see cref="NoBody"/> sends <c>Content-Length: 0</c>.
/// </summary>
public abstract class RequisitionPoDl67HostBase(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    protected static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    /// <summary>Marker: send the request with an empty body (<c>Content-Length: 0</c>, no content type).</summary>
    protected static readonly object NoBody = new();

    protected const string Requisitions = RequisitionPoIndexConfiguration.RequisitionCollectionName;
    protected const string PurchaseOrders = RequisitionPoIndexConfiguration.PurchaseOrderCollectionName;

    protected readonly Guid Tenant = Guid.NewGuid();
    protected readonly Guid Company = Guid.NewGuid();
    protected readonly Guid OtherTenant = Guid.NewGuid();
    protected readonly Guid OtherCompany = Guid.NewGuid();
    protected readonly Guid UserA = Guid.NewGuid();
    protected readonly Guid UserB = Guid.NewGuid();
    protected ProcurementApiFactory Factory = null!;
    private int _sequence;

    protected static readonly string[] RequisitionPermissions =
    [
        "procurement.requisitions.read", "procurement.requisitions.create", "procurement.requisitions.update",
        "procurement.requisitions.delete", "procurement.requisitions.bulk-delete", "procurement.requisitions.submit",
        "procurement.requisitions.approve"
    ];

    protected static readonly string[] PurchaseOrderPermissions =
    [
        "procurement.purchase-orders.read", "procurement.purchase-orders.create", "procurement.purchase-orders.update",
        "procurement.purchase-orders.delete", "procurement.purchase-orders.bulk-delete", "procurement.purchase-orders.approve"
    ];

    protected static readonly string[] AllPermissions = [.. RequisitionPermissions, .. PurchaseOrderPermissions];

    protected IMongoDatabase Database => Factory.Database;

    public async Task InitializeAsync()
    {
        await mongo.FreshDatabaseAsync();
        Factory = new ProcurementApiFactory(mongo, "PerLegalEntity");
        _ = Factory.Server;
    }

    public Task DisposeAsync()
    {
        Factory.Dispose();
        return Task.CompletedTask;
    }

    protected string Next(string prefix) => $"{prefix}-{Interlocked.Increment(ref _sequence):D4}";

    protected HttpClient As(Guid user, params string[] permissions) => Factory.ClientFor(Tenant, Company, user, permissions);

    /// <summary>User A with every requisition and purchase-order permission.</summary>
    protected HttpClient A() => As(UserA, AllPermissions);

    /// <summary>User B (same tenant and company) with every requisition and purchase-order permission.</summary>
    protected HttpClient B() => As(UserB, AllPermissions);

    protected IEnumerable<(string Who, HttpClient Client)> Strangers()
    {
        yield return ("another tenant", Factory.ClientFor(OtherTenant, Company, Guid.NewGuid(), AllPermissions));
        yield return ("another company", Factory.ClientFor(Tenant, OtherCompany, Guid.NewGuid(), AllPermissions));
    }

    protected static async Task<HttpResponseMessage> Send(
        HttpClient client, string method, string path, object? body = null, string? ifMatch = null, string? key = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (ReferenceEquals(body, NoBody))
        {
            request.Content = new ByteArrayContent([]);
            request.Content.Headers.ContentLength = 0;
        }
        else if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: Web);
        }

        if (ifMatch is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        return await client.SendAsync(request);
    }

    protected static async Task<JsonElement> Data(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"expected {(int)expected}, got {(int)response.StatusCode} {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("data");
    }

    /// <summary>The status and (when the body has one) the first error code: <c>"409 INVALID_STATE"</c>, <c>"403"</c>.</summary>
    protected static async Task<string> Outcome(HttpResponseMessage response)
    {
        var status = ((int)response.StatusCode).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var text = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(text))
        {
            return status;
        }

        try
        {
            var root = JsonDocument.Parse(text).RootElement;
            return root.ValueKind == JsonValueKind.Object && root.TryGetProperty("errors", out var errors)
                   && errors.ValueKind == JsonValueKind.Array && errors.GetArrayLength() > 0
                ? $"{status} {errors[0].GetString()}"
                : status;
        }
        catch (JsonException)
        {
            return status;
        }
    }

    protected static async Task AssertOutcome(HttpResponseMessage response, string expected, string what)
    {
        var actual = await Outcome(response);
        Assert.True(actual == expected, $"{what}: expected {expected}, got {actual} {await response.Content.ReadAsStringAsync()}");
    }

    // ------------------------------------------------------------------------------------------------------------ seeds
    protected async Task<Requisition> SeedRequisitionAsync(
        RequisitionStatus status = RequisitionStatus.Draft, string? submittedBy = null, Guid? tenant = null, Guid? company = null,
        bool deleted = false)
    {
        var entity = new Requisition
        {
            RequisitionId = Next("REQ"),
            Status = status,
            SubmittedBy = submittedBy,
            SubmittedAt = submittedBy is null ? null : DateTimeOffset.UtcNow,
            Lines = [new RequisitionLine { ItemId = "ITEM-1", Quantity = "1", UomId = "EA" }],
            Justification = "seeded",
            TenantId = tenant ?? Tenant,
            LegalEntityId = company ?? Company,
            IsDeleted = deleted,
            DeletedAt = deleted ? DateTimeOffset.UtcNow : null
        };
        await Database.GetCollection<Requisition>(Requisitions).InsertOneAsync(entity);
        return entity;
    }

    protected async Task<PurchaseOrder> SeedPurchaseOrderAsync(
        PoStatus status = PoStatus.Draft, string? requisitionId = null, Guid? tenant = null, Guid? company = null, bool deleted = false)
    {
        var entity = new PurchaseOrder
        {
            PoId = Next("PO"),
            SupplierId = "SUP-SEEDED",
            RequisitionId = requisitionId,
            Status = status,
            Currency = "TRY",
            Lines =
            [
                new PoLine { PoLineId = "POL-KEEP", ItemId = "ITEM-1", Quantity = "1", UomId = "EA", UnitPrice = "10", LineAmount = "10" },
                new PoLine { PoLineId = "POL-DROP", ItemId = "ITEM-2", Quantity = "3", UomId = "EA", UnitPrice = "2", LineAmount = "6" }
            ],
            TotalAmount = "16",
            TenantId = tenant ?? Tenant,
            LegalEntityId = company ?? Company,
            IsDeleted = deleted,
            DeletedAt = deleted ? DateTimeOffset.UtcNow : null
        };
        await Database.GetCollection<PurchaseOrder>(PurchaseOrders).InsertOneAsync(entity);
        return entity;
    }

    protected async Task<string> SeedSupplierAsync()
    {
        var code = Next("SUP");
        await Database.GetCollection<Supplier>(SupplierIndexConfiguration.CollectionName).InsertOneAsync(new Supplier
        {
            SupplierId = code,
            Name = "DL-6 / DL-7 Host Test Supplier " + code,
            Status = SupplierStatus.Active,
            TenantId = Tenant,
            LegalEntityId = Company
        });
        return code;
    }

    protected async Task<T> StoredAsync<T>(string collection, Guid id) where T : EntityBase =>
        await Database.GetCollection<T>(collection).Find(Builders<T>.Filter.Eq(x => x.Id, id)).SingleAsync();

    protected async Task<Requisition> StoredRequisitionAsync(string requisitionId) =>
        await Database.GetCollection<Requisition>(Requisitions).Find(x => x.RequisitionId == requisitionId).SingleAsync();

    protected async Task<PurchaseOrder> StoredPurchaseOrderAsync(string poId) =>
        await Database.GetCollection<PurchaseOrder>(PurchaseOrders).Find(x => x.PoId == poId).SingleAsync();

    /// <summary>The deliverable central-audit rows of this tenant for one command type (BL-501 outbox, real Mongo).</summary>
    protected async Task<List<CentralAuditOutboxRecord>> AuditRowsAsync(string requestType) =>
        (await Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName)
            .Find(r => r.TenantId == Tenant).ToListAsync())
        .Where(r => r.Status == CentralAuditOutboxStatus.Pending && r.RequestType == requestType)
        .ToList();
}
