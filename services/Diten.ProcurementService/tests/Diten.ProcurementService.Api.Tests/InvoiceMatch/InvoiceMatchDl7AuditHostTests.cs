using System.Net;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// MOD-0143 DL-7 — owner decision R-5 (AC-X9) on the real host + real Mongo (a replica set, so the transactions are real):
/// <c>CaptureInvoiceCommand</c> files one <c>Create</c> · <c>Invoice</c> record and <c>ResolveMatchExceptionCommand</c> one
/// <c>LifecycleTransition</c> · <c>MatchException</c> record per success, written in the business write's own transaction; a refusal
/// and a replay file none; a resolution whose invoice write fails writes neither the exception nor the record; the record carries
/// no note, amount, price or <c>Idempotency-Key</c> value.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class InvoiceMatchDl7AuditHostTests(ProcurementMongoReplicaSet mongo) : InvoiceMatchDl7HostTestsBase(mongo)
{
    private const string Price = "987.65";
    private const string CaptureKey = "dl7-capture-key-7f3a";
    private const string ResolveKey = "dl7-resolve-key-91c2";

    private object PricedBody(string supplier, string poId, string? number = null) => new
    {
        supplierId = supplier,
        poId,
        invoiceNumber = number ?? Next("N"),
        currency = "TRY",
        lines = new[] { new { poLineId = "POL-1", itemId = Item, quantity = "3", unitPrice = Price } }
    };

    private async Task<List<BsonDocument>> RawOutbox() =>
        await Factory.Database.GetCollection<BsonDocument>(CentralAuditOutboxRecord.CollectionName).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();

    [Fact]
    public async Task ACX9_a_successful_capture_files_one_Create_Invoice_record_a_replay_and_refusals_none()
    {
        var supplier = await SeedSupplier();
        await SeedOrder("PO-A1", PoStatus.Approved, supplierId: supplier);
        await SeedOrder("PO-A1-CLOSED", PoStatus.Closed, supplierId: supplier);
        var number = Next("N");

        var created = await Data(await PostCapture(ClerkA(), PricedBody(supplier, "PO-A1", number), CaptureKey), HttpStatusCode.Created);
        var invoice = await StoredInvoice(created.GetProperty("invoiceId").GetString()!);

        var row = Assert.Single(await OutboxRows());
        Assert.Equal("CaptureInvoiceCommand", row.RequestType);
        Assert.Equal(("MasterData", "Create", "Invoice", "procurement-invoice-match"), (row.Category, row.Operation, row.EntityType, row.SourceModule));
        Assert.Equal(invoice.Id, row.EntityId);
        Assert.Equal(UserA, row.ActorId);
        Assert.Equal(Company, row.CompanyId);
        Assert.True(row.WrittenInCommandTransaction);
        Assert.Equal(CentralAuditOutboxStatus.Pending, row.Status);

        // replay (same key) and refusals: 422 PO_NOT_INVOICEABLE, 404 unknown order, 409 duplicate number, 403 no permission
        await Data(await PostCapture(ClerkA(), PricedBody(supplier, "PO-A1", number), CaptureKey), HttpStatusCode.Created);
        await AssertRefused(await PostCapture(ClerkA(), PricedBody(supplier, "PO-A1-CLOSED"), Next("cap")), HttpStatusCode.UnprocessableEntity, "PO_NOT_INVOICEABLE");
        await AssertRefused(await PostCapture(ClerkA(), PricedBody(supplier, "PO-NONE"), Next("cap")), HttpStatusCode.NotFound, "UNKNOWN_REFERENCE");
        await AssertRefused(await PostCapture(ClerkA(), PricedBody(supplier, "PO-A1", number), Next("cap")), HttpStatusCode.Conflict, "DUPLICATE_INVOICE");
        Assert.Equal(HttpStatusCode.Forbidden, (await PostCapture(ClerkA(Read), PricedBody(supplier, "PO-A1"), Next("cap"))).StatusCode);

        Assert.Single(await OutboxRows());
        Assert.Single(await InvoicesOfCompany());
    }

    [Fact]
    public async Task ACX9_a_successful_resolution_files_one_LifecycleTransition_MatchException_record_a_replay_and_refusals_none()
    {
        await SeedOrder("PO-A2", PoStatus.Approved);
        await SeedOrder("PO-A2-CLOSED", PoStatus.Closed);
        var (_, exception) = await SeedOpenException("PO-A2");
        var (_, own) = await SeedOpenException("PO-A2", capturedBy: UserB.ToString());
        var (_, closedOrder) = await SeedOpenException("PO-A2-CLOSED");

        await Data(await PostResolve(ClerkA(), exception.ExceptionId, "approve", ResolveKey));

        var row = Assert.Single(await OutboxRows());
        Assert.Equal("ResolveMatchExceptionCommand", row.RequestType);
        Assert.Equal(("MasterData", "LifecycleTransition", "MatchException", "procurement-invoice-match"),
            (row.Category, row.Operation, row.EntityType, row.SourceModule));
        Assert.Equal(exception.Id, row.EntityId);
        Assert.Equal(UserA, row.ActorId);
        Assert.True(row.WrittenInCommandTransaction);

        // replay (same key), 409 closed, 403 segregation of duties, 422 not invoiceable, 404 missing, 403 no permission
        await Data(await PostResolve(ClerkA(), exception.ExceptionId, "approve", ResolveKey));
        await AssertRefused(await PostResolve(ClerkA(), exception.ExceptionId, "reject", Next("r")), HttpStatusCode.Conflict, "INVALID_STATE");
        await AssertRefused(await PostResolve(ClerkB(), own.ExceptionId, "reject", Next("r")), HttpStatusCode.Forbidden, "INVOICE_SELF_RESOLUTION_FORBIDDEN");
        await AssertRefused(await PostResolve(ClerkA(), closedOrder.ExceptionId, "approve", Next("r")), HttpStatusCode.UnprocessableEntity, "PO_NOT_INVOICEABLE");
        await AssertRefused(await PostResolve(ClerkA(), "EXC-NONE", "approve", Next("r")), HttpStatusCode.NotFound, "NOT_FOUND");
        Assert.Equal(HttpStatusCode.Forbidden, (await PostResolve(ClerkA(Read), own.ExceptionId, "approve", Next("r"))).StatusCode);

        Assert.Single(await OutboxRows());
    }

    [Fact]
    public async Task ACX9_when_the_invoice_write_of_a_resolution_fails_the_exception_stays_open_and_no_record_is_written()
    {
        await SeedOrder("PO-A3", PoStatus.Approved);
        var (invoice, exception) = await SeedOpenException("PO-A3");

        // a real failure of the invoice write: a collection validator that refuses any newer version of THIS invoice
        await Factory.Database.RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "collMod", InvoiceMatchIndexConfiguration.InvoiceCollectionName },
            { "validator", new BsonDocument("$or", new BsonArray
                {
                    new BsonDocument("InvoiceId", new BsonDocument("$ne", invoice.InvoiceId)),
                    new BsonDocument("Version", new BsonDocument("$lte", invoice.Version))
                }) },
            { "validationAction", "error" }
        });

        await AssertRefused(await PostResolve(ClerkA(), exception.ExceptionId, "approve", Next("r")), HttpStatusCode.Conflict, "INVALID_STATE");

        var storedException = await StoredException(exception.ExceptionId);
        Assert.Equal(MatchExceptionStatus.Open, storedException.Status);          // the exception write was rolled back
        Assert.Null(storedException.ResolutionDecision);
        Assert.Null(storedException.ResolvedBy);
        Assert.Equal(exception.Version, storedException.Version);
        var storedInvoice = await StoredInvoice(invoice.InvoiceId);
        Assert.Equal(InvoiceStatus.Exception, storedInvoice.Status);
        Assert.Equal(invoice.Version, storedInvoice.Version);
        Assert.Empty(await OutboxRows());
    }

    [Fact]
    public async Task ACX9_the_records_carry_no_note_amount_price_or_idempotency_key()
    {
        var supplier = await SeedSupplier();
        await SeedOrder("PO-A4", PoStatus.Approved, supplierId: supplier);
        var created = await Data(await PostCapture(ClerkA(), PricedBody(supplier, "PO-A4"), CaptureKey), HttpStatusCode.Created);
        var outcome = await Data(await PostMatch(ClerkA(), created.GetProperty("invoiceId").GetString()!, Next("m")));
        await Data(await PostResolve(ClerkB(), outcome.GetProperty("exceptionId").GetString()!, "approve", ResolveKey));

        var rows = await RawOutbox();
        Assert.Equal(3, rows.Count);                                            // capture + match + resolve
        foreach (var raw in rows.Select(r => r.ToJson()))
        {
            Assert.DoesNotContain(Price, raw, StringComparison.Ordinal);
            Assert.DoesNotContain("2962.95", raw, StringComparison.Ordinal);   // the line / total amount (3 × 987.65)
            Assert.DoesNotContain(CaptureKey, raw, StringComparison.Ordinal);
            Assert.DoesNotContain(ResolveKey, raw, StringComparison.Ordinal);
            Assert.DoesNotContain("must not reach the audit row", raw, StringComparison.Ordinal);
        }
    }
}
