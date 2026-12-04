using System.Net;
using Diten.ProcurementService.Api.Controllers;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// WP-PROC-COMMON-01 DL-3 = MOD-0143 DL-4 on the REAL host (<c>Suppliers:Model = PerLegalEntity</c>, MOD-0143 §16 F-6
/// set-up: supplier and order written to the store, invoice captured through the API, the exception produced by a real
/// match or written to the store) + real Mongo: AC-D1 permission matrix, AC-D2 tenant and company isolation (invoice:
/// read, list, match, delete, bulk delete → 404 / not listed; exception: not in the queue, resolve → 404), AC-D3 soft delete.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class InvoiceMatchHostTests(ProcurementMongoReplicaSet mongo) : ProcurementHostTestsBase(mongo)
{
    private const string Invoices = InvoiceMatchIndexConfiguration.InvoiceCollectionName;
    private const string Exceptions = InvoiceMatchIndexConfiguration.MatchExceptionCollectionName;

    protected override Type[] Controllers => [typeof(InvoiceMatchController)];

    protected override IReadOnlyList<HostEndpoint> Endpoints =>
    [
        new("GET", "api/invoice-match/invoices", "procurement.invoice-match.read", async () =>
        {
            await SeedInvoiceAsync();
            return new HostCall("/api/invoice-match/invoices", null, HttpStatusCode.OK);
        }),
        new("GET", "api/invoice-match/invoices/{invoiceId}", "procurement.invoice-match.read", async () =>
            new HostCall($"/api/invoice-match/invoices/{(await SeedInvoiceAsync()).InvoiceId}", null, HttpStatusCode.OK)),
        new("POST", "api/invoice-match/invoices", "procurement.invoice-match.create", async () =>
            new HostCall("/api/invoice-match/invoices", await NewBodyAsync(), HttpStatusCode.Created, Next("inv-key"))),
        new("POST", "api/invoice-match/invoices/{invoiceId}/match", "procurement.invoice-match.match", async () =>
            new HostCall($"/api/invoice-match/invoices/{(await SeedInvoiceAsync()).InvoiceId}/match", new { }, HttpStatusCode.OK, Next("match-key"))),
        new("GET", "api/invoice-match/exceptions", "procurement.invoice-match.read", async () =>
        {
            await SeedExceptionAsync();
            return new HostCall("/api/invoice-match/exceptions", null, HttpStatusCode.OK);
        }),
        new("GET", "api/invoice-match/exceptions/export", "procurement.invoice-match.read", async () =>
        {
            await SeedExceptionAsync();
            return new HostCall("/api/invoice-match/exceptions/export?format=csv", null, HttpStatusCode.OK);
        }),
        new("POST", "api/invoice-match/exceptions/{exceptionId}/resolve", "procurement.invoice-match.resolve-exception", async () =>
            new HostCall($"/api/invoice-match/exceptions/{(await SeedExceptionAsync()).Exception.ExceptionId}/resolve",
                new { decision = "approve", note = "host test" }, HttpStatusCode.OK, Next("resolve-key"))),
        new("DELETE", "api/invoice-match/invoices/{invoiceId}", "procurement.invoice-match.delete", async () =>
            new HostCall($"/api/invoice-match/invoices/{(await SeedInvoiceAsync()).InvoiceId}", null, HttpStatusCode.OK)),
        new("DELETE", "api/invoice-match/invoices/bulk", "procurement.invoice-match.bulk-delete", async () =>
            new HostCall("/api/invoice-match/invoices/bulk", new[] { (await SeedInvoiceAsync()).InvoiceId }, HttpStatusCode.OK))
    ];

    /// <summary>A capture body over a known, Active supplier and an order of the owner's company in TRY.</summary>
    private async Task<object> NewBodyAsync()
    {
        var supplierId = await SeedSupplierAsync();
        var poId = Next("PO");
        await Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName).InsertOneAsync(new PurchaseOrder
        {
            PoId = poId,
            SupplierId = supplierId,
            Status = PoStatus.Approved,
            Currency = "TRY",
            Lines = [new PoLine { PoLineId = "POL-1", ItemId = "ITEM-1", Quantity = "1", UomId = "EA", UnitPrice = "10", LineAmount = "10" }],
            TotalAmount = "10",
            TenantId = Tenant,
            LegalEntityId = Company
        });
        return new
        {
            supplierId,
            poId,
            invoiceNumber = Next("INV-NO"),
            currency = "TRY",
            lines = new[] { new { poLineId = "POL-1", itemId = "ITEM-1", quantity = "1", unitPrice = "10" } }
        };
    }

    /// <summary>A Captured invoice written to the store (its order does not exist: a match on it ends in a NoPo exception).</summary>
    private async Task<Invoice> SeedInvoiceAsync(InvoiceStatus status = InvoiceStatus.Captured)
    {
        var entity = new Invoice
        {
            InvoiceId = Next("INV"),
            SupplierId = "SUP-SEEDED",
            PoId = "PO-NOT-HERE",
            InvoiceNumber = Next("INV-NO"),
            Currency = "TRY",
            Status = status,
            Lines = [new InvoiceLine { ItemId = "ITEM-1", Quantity = "1", UnitPrice = "10", LineAmount = "10" }],
            TotalAmount = "10",
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<Invoice>(Invoices).InsertOneAsync(entity);
        return entity;
    }

    /// <summary>An Open exception on an invoice in Exception status, both written to the store.</summary>
    private async Task<(Invoice Invoice, MatchException Exception)> SeedExceptionAsync()
    {
        var invoice = await SeedInvoiceAsync(InvoiceStatus.Exception);
        var exception = new MatchException
        {
            ExceptionId = Next("EXC"),
            InvoiceId = invoice.InvoiceId,
            PoId = invoice.PoId,
            ReasonCode = MatchExceptionReason.NoPo,
            Status = MatchExceptionStatus.Open,
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<MatchException>(Exceptions).InsertOneAsync(exception);
        await Database.GetCollection<Invoice>(Invoices).UpdateOneAsync(x => x.Id == invoice.Id, Builders<Invoice>.Update.Set(x => x.ExceptionId, exception.ExceptionId));
        return (await StoredAsync<Invoice>(Invoices, invoice.Id), exception);
    }

    // ===================================================================================================== AC-D2
    [Fact]
    public async Task Another_tenant_and_another_company_get_404_see_nothing_in_the_lists_and_change_nothing()
    {
        // the invoice is captured through the API and its exception comes from a real match (NoPo: the order is gone)
        var owner = Operator();
        var captured = await Data(await Send(owner, "POST", "/api/invoice-match/invoices", await NewBodyAsync(), Next("inv-key")), HttpStatusCode.Created);
        var matchedCode = captured.GetProperty("invoiceId").GetString()!;
        await Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName)
            .UpdateManyAsync(x => x.TenantId == Tenant, Builders<PurchaseOrder>.Update.Set(x => x.IsDeleted, true).Set(x => x.DeletedAt, DateTimeOffset.UtcNow));
        var outcome = await Data(await Send(owner, "POST", $"/api/invoice-match/invoices/{matchedCode}/match", new { }, Next("match-key")));
        var exceptionCode = outcome.GetProperty("exceptionId").GetString()!;
        var exception = await Database.GetCollection<MatchException>(Exceptions).Find(x => x.ExceptionId == exceptionCode).SingleAsync();
        var withException = await Database.GetCollection<Invoice>(Invoices).Find(x => x.InvoiceId == matchedCode).SingleAsync();
        var invoice = await SeedInvoiceAsync();

        foreach (var (who, client) in Strangers())
        {
            foreach (var code in new[] { invoice.InvoiceId, matchedCode })
            {
                await AssertStatus(await client.GetAsync($"/api/invoice-match/invoices/{code}"), HttpStatusCode.NotFound, $"{who} read {code}");
                Assert.DoesNotContain(code, await ListCodes(await client.GetAsync("/api/invoice-match/invoices"), "invoiceId"));
            }

            await AssertStatus(await Send(client, "POST", $"/api/invoice-match/invoices/{invoice.InvoiceId}/match", new { }, Next("match-key")),
                HttpStatusCode.NotFound, $"{who} match");
            await AssertStatus(await Send(client, "DELETE", $"/api/invoice-match/invoices/{invoice.InvoiceId}"), HttpStatusCode.NotFound, $"{who} delete");
            Assert.Equal(0, (await Data(await Send(client, "DELETE", "/api/invoice-match/invoices/bulk", new[] { invoice.InvoiceId }))).GetInt32());

            Assert.Equal((false, false), await Listed(client, "/api/invoice-match/exceptions", "exceptionId", exceptionCode));
            await AssertStatus(await Send(client, "POST", $"/api/invoice-match/exceptions/{exceptionCode}/resolve", new { decision = "approve" }, Next("resolve-key")),
                HttpStatusCode.NotFound, $"{who} resolve");

            await AssertUntouchedAsync(Invoices, invoice);
            await AssertUntouchedAsync(Invoices, withException);
            await AssertUntouchedAsync(Exceptions, exception);
            Assert.Equal(MatchExceptionStatus.Open, (await StoredAsync<MatchException>(Exceptions, exception.Id)).Status);
            Assert.Equal(InvoiceStatus.Captured, (await StoredAsync<Invoice>(Invoices, invoice.Id)).Status);
        }

        await AssertStatus(await owner.GetAsync($"/api/invoice-match/invoices/{invoice.InvoiceId}"), HttpStatusCode.OK, "owner read");
        Assert.Equal((true, true), await Listed(owner, "/api/invoice-match/exceptions", "exceptionId", exceptionCode));
    }

    [Fact]
    public async Task Another_tenants_or_companys_supplier_and_order_are_unknown_to_the_capture()
    {
        foreach (var (tenant, company) in new[] { (OtherTenant, Company), (Tenant, OtherCompany) })
        {
            var foreignSupplier = await SeedSupplierAsync(tenant, company);
            var body = new
            {
                supplierId = foreignSupplier,
                poId = "PO-ANY",
                invoiceNumber = Next("INV-NO"),
                currency = "TRY",
                lines = new[] { new { itemId = "ITEM-1", quantity = "1", unitPrice = "10" } }
            };
            await AssertStatus(await Send(Operator(), "POST", "/api/invoice-match/invoices", body, Next("inv-key")), HttpStatusCode.NotFound, "foreign supplier");
        }

        Assert.Equal(0, await Database.GetCollection<Invoice>(Invoices).CountDocumentsAsync(FilterDefinition<Invoice>.Empty));
    }

    // ===================================================================================================== AC-D3
    [Fact]
    public async Task Delete_and_bulk_delete_are_soft_the_invoice_leaves_the_list_and_the_read_but_stays_in_the_collection()
    {
        var owner = Operator();
        var created = await Data(await Send(owner, "POST", "/api/invoice-match/invoices", await NewBodyAsync(), Next("inv-key")), HttpStatusCode.Created);
        var first = created.GetProperty("invoiceId").GetString()!;
        var firstId = (await Database.GetCollection<Invoice>(Invoices).Find(x => x.InvoiceId == first).SingleAsync()).Id;
        var second = await SeedInvoiceAsync();
        var third = await SeedInvoiceAsync();

        await AssertStatus(await Send(owner, "DELETE", $"/api/invoice-match/invoices/{first}"), HttpStatusCode.OK, "delete");
        Assert.Equal(2, (await Data(await Send(owner, "DELETE", "/api/invoice-match/invoices/bulk", new[] { second.InvoiceId, third.InvoiceId }))).GetInt32());

        foreach (var (code, id) in new[] { (first, firstId), (second.InvoiceId, second.Id), (third.InvoiceId, third.Id) })
        {
            await AssertStatus(await owner.GetAsync($"/api/invoice-match/invoices/{code}"), HttpStatusCode.NotFound, $"read deleted {code}");
            Assert.DoesNotContain(code, await ListCodes(await owner.GetAsync("/api/invoice-match/invoices"), "invoiceId"));
            await AssertSoftDeletedAsync<Invoice>(Invoices, id);
        }

        await AssertStatus(await Send(owner, "DELETE", $"/api/invoice-match/invoices/{first}"), HttpStatusCode.NotFound, "delete again");
    }
}
