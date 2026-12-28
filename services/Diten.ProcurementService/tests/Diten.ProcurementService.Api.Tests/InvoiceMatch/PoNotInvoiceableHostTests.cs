using System.Net;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// MOD-0143 DL-7 — owner decisions H-5 and J-2 on the real host + real Mongo: an order that is <c>Draft</c>, <c>Closed</c> or
/// <c>Cancelled</c> (a rejected order is <c>Cancelled</c> too — one stored value) is not invoiceable. Capture (AC-X11) and
/// match (AC-X12) answer 422 <c>PO_NOT_INVOICEABLE</c> and write nothing; a resolution (AC-X14) answers it for <c>approve</c>
/// and <c>tolerance-override</c>, while <c>reject</c> stays open. The order of the checks and the tenant / company scope of the
/// order read are measured too. Known limit (pack §8, §20 :428): nothing locks the order between its read and the write.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class PoNotInvoiceableHostTests(ProcurementMongoReplicaSet mongo) : InvoiceMatchDl7HostTestsBase(mongo)
{
    private const string NotInvoiceableCode = "PO_NOT_INVOICEABLE";

    // ═════════════════════════════════════════════════════════════════════════════════════════════════ AC-X11 capture

    [Theory]
    [MemberData(nameof(NotInvoiceable))]
    public async Task ACX11_capture_against_a_not_invoiceable_order_is_422_and_writes_nothing(PoStatus status)
    {
        var supplier = await SeedSupplier();
        await SeedOrder("PO-X11", status, supplierId: supplier);

        await AssertRefused(await PostCapture(ClerkA(), CaptureBody(supplier, "PO-X11"), Next("cap")), HttpStatusCode.UnprocessableEntity, NotInvoiceableCode);

        Assert.Empty(await InvoicesOfCompany());
        Assert.Empty(await OutboxRows());
    }

    [Theory]
    [MemberData(nameof(Invoiceable))]
    public async Task ACX11_capture_against_an_invoiceable_order_is_201(PoStatus status)
    {
        var supplier = await SeedSupplier();
        await SeedOrder("PO-X11-OK", status, supplierId: supplier);

        var created = await Data(await PostCapture(ClerkA(), CaptureBody(supplier, "PO-X11-OK"), Next("cap")), HttpStatusCode.Created);

        Assert.Equal("Captured", created.GetProperty("status").GetString());
        Assert.Single(await InvoicesOfCompany());
    }

    [Theory]
    [MemberData(nameof(NotInvoiceable))]
    public async Task ACX11_order_of_the_checks_unknown_item_404_then_the_order_rule_before_currency_and_duplicate(PoStatus status)
    {
        var supplier = await SeedSupplier();
        await SeedOrder("PO-ORD", PoStatus.Approved, supplierId: supplier);
        var number = Next("N");
        var earlier = await Data(await PostCapture(ClerkA(), CaptureBody(supplier, "PO-ORD", number), "cap-before"), HttpStatusCode.Created);
        await SetOrderStatus("PO-ORD", status);

        // an unknown item is still 404 — the reference checks come first
        await AssertRefused(await PostCapture(ClerkA(), CaptureBody(supplier, "PO-ORD", item: SwitchableProductReferenceValidator.Unknown), Next("cap")),
            HttpStatusCode.NotFound, "UNKNOWN_REFERENCE");
        // another currency: the order rule answers, not CURRENCY_MISMATCH
        await AssertRefused(await PostCapture(ClerkA(), CaptureBody(supplier, "PO-ORD", currency: "EUR"), Next("cap")),
            HttpStatusCode.UnprocessableEntity, NotInvoiceableCode);
        // the same number again: the order rule answers, not 409 DUPLICATE_INVOICE
        await AssertRefused(await PostCapture(ClerkA(), CaptureBody(supplier, "PO-ORD", number), Next("cap")),
            HttpStatusCode.UnprocessableEntity, NotInvoiceableCode);
        // the replay of a capture made before the order closed answers the stored invoice
        var replay = await Data(await PostCapture(ClerkA(), CaptureBody(supplier, "PO-ORD", number), "cap-before"), HttpStatusCode.Created);
        Assert.Equal(earlier.GetProperty("invoiceId").GetString(), replay.GetProperty("invoiceId").GetString());

        Assert.Single(await InvoicesOfCompany());
    }

    [Fact]
    public async Task ACX11_another_company_or_tenant_closed_order_with_the_same_code_does_not_trigger_the_rule_it_is_404()
    {
        var supplier = await SeedSupplier();
        await SeedOrder("PO-SHARED", PoStatus.Closed, company: OtherCompany, supplierId: supplier);
        await SeedOrder("PO-SHARED", PoStatus.Closed, tenant: OtherTenant, supplierId: supplier);

        await AssertRefused(await PostCapture(ClerkA(), CaptureBody(supplier, "PO-SHARED"), Next("cap")), HttpStatusCode.NotFound, "UNKNOWN_REFERENCE");
        Assert.Empty(await InvoicesOfCompany());
    }

    // ═════════════════════════════════════════════════════════════════════════════════════════════════ AC-X12 match

    [Theory]
    [MemberData(nameof(NotInvoiceable))]
    public async Task ACX12_match_of_a_captured_invoice_against_a_not_invoiceable_order_is_422_and_writes_nothing(PoStatus status)
    {
        await SeedOrder("PO-M1", status);
        var invoice = await SeedInvoice("PO-M1");

        await AssertRefused(await PostMatch(ClerkA(), invoice.InvoiceId, Next("m")), HttpStatusCode.UnprocessableEntity, NotInvoiceableCode);

        var after = await StoredInvoice(invoice.InvoiceId);
        Assert.Equal(InvoiceStatus.Captured, after.Status);
        Assert.Null(after.LastMatchResult);
        Assert.Null(after.MatchIdempotencyKey);
        Assert.Equal(invoice.Version, after.Version);
        Assert.Empty(await StoredExceptions(invoice.InvoiceId));   // no exception opened
        Assert.Empty(await OutboxRows());
    }

    [Theory]
    [MemberData(nameof(NotInvoiceable))]
    public async Task ACX12_rematch_of_an_exception_invoice_against_a_not_invoiceable_order_keeps_the_open_exception(PoStatus status)
    {
        await SeedOrder("PO-M2", status);
        var (invoice, exception) = await SeedOpenException("PO-M2");

        await AssertRefused(await PostMatch(ClerkA(), invoice.InvoiceId, Next("m")), HttpStatusCode.UnprocessableEntity, NotInvoiceableCode);

        var after = await StoredInvoice(invoice.InvoiceId);
        Assert.Equal(InvoiceStatus.Exception, after.Status);
        Assert.Equal(InvoiceMatchResult.Exception, after.LastMatchResult);
        Assert.Equal(exception.ExceptionId, after.ExceptionId);
        Assert.Null(after.MatchIdempotencyKey);
        Assert.Equal(invoice.Version, after.Version);
        var only = Assert.Single(await StoredExceptions(invoice.InvoiceId));
        Assert.Equal(MatchExceptionStatus.Open, only.Status);              // the earlier Open exception is not closed
        Assert.Equal(exception.Version, only.Version);
        Assert.Empty(await OutboxRows());
    }

    [Theory]
    [MemberData(nameof(NotInvoiceable))]
    public async Task ACX12_order_of_the_checks_state_409_replay_404_and_403_come_first_and_a_deleted_order_is_NoPo(PoStatus status)
    {
        // a matched / cleared invoice: today's state gate (409) answers first
        await SeedOrder("PO-M3", status);
        var matched = await SeedInvoice("PO-M3", InvoiceStatus.Matched);
        var cleared = await SeedInvoice("PO-M3", InvoiceStatus.ClearedForPayment);
        await AssertRefused(await PostMatch(ClerkA(), matched.InvoiceId, Next("m")), HttpStatusCode.Conflict, "INVALID_STATE");
        await AssertRefused(await PostMatch(ClerkA(), cleared.InvoiceId, Next("m")), HttpStatusCode.Conflict, "INVALID_STATE");

        // the replay of a match made while the order was approved answers the stored outcome
        await SeedOrder("PO-M4", PoStatus.Approved);
        var invoice = await SeedInvoice("PO-M4");
        var first = await Data(await PostMatch(ClerkA(), invoice.InvoiceId, "m-before"));
        await SetOrderStatus("PO-M4", status);
        var replay = await Data(await PostMatch(ClerkA(), invoice.InvoiceId, "m-before"));
        Assert.Equal(first.GetProperty("result").GetString(), replay.GetProperty("result").GetString());
        Assert.Equal(first.GetProperty("exceptionId").GetString(), replay.GetProperty("exceptionId").GetString());

        // no such invoice → 404; no match permission → 403
        await AssertRefused(await PostMatch(ClerkA(), "INV-NONE", Next("m")), HttpStatusCode.NotFound, "NOT_FOUND");
        var waiting = await SeedInvoice("PO-M3");
        Assert.Equal(HttpStatusCode.Forbidden, (await PostMatch(ClerkA(Read), waiting.InvoiceId, Next("m"))).StatusCode);

        // a deleted order is "no order": today's NoPo exception, not 422
        await SeedOrder("PO-M5", status);
        var orphan = await SeedInvoice("PO-M5");
        await DeleteOrder("PO-M5");
        var outcome = await Data(await PostMatch(ClerkA(), orphan.InvoiceId, Next("m")));
        Assert.Equal("Exception", outcome.GetProperty("result").GetString());
        Assert.Equal(MatchExceptionReason.NoPo, Assert.Single(await StoredExceptions(orphan.InvoiceId)).ReasonCode);
    }

    [Fact]
    public async Task ACX12_a_captured_invoice_on_a_draft_order_is_422_until_the_order_is_approved()
    {
        // an invoice captured before DL-7 against a Draft order (written to the store)
        await SeedOrder("PO-DRAFT", PoStatus.Draft);
        var invoice = await SeedInvoice("PO-DRAFT");

        await AssertRefused(await PostMatch(ClerkA(), invoice.InvoiceId, Next("m")), HttpStatusCode.UnprocessableEntity, NotInvoiceableCode);

        await SetOrderStatus("PO-DRAFT", PoStatus.Approved);
        var outcome = await Data(await PostMatch(ClerkA(), invoice.InvoiceId, Next("m")));
        Assert.Equal("Exception", outcome.GetProperty("result").GetString());     // today's result: no receipt yet
        Assert.Equal(MatchExceptionReason.NoReceipt, Assert.Single(await StoredExceptions(invoice.InvoiceId)).ReasonCode);
    }

    [Fact]
    public async Task ACX12_another_company_or_tenant_closed_order_with_the_same_code_does_not_trigger_the_rule_it_is_NoPo()
    {
        await SeedOrder("PO-SHARED", PoStatus.Closed, company: OtherCompany);
        await SeedOrder("PO-SHARED", PoStatus.Closed, tenant: OtherTenant);
        var invoice = await SeedInvoice("PO-SHARED");

        var outcome = await Data(await PostMatch(ClerkA(), invoice.InvoiceId, Next("m")));

        Assert.Equal("Exception", outcome.GetProperty("result").GetString());
        Assert.Equal(MatchExceptionReason.NoPo, Assert.Single(await StoredExceptions(invoice.InvoiceId)).ReasonCode);
    }

    // ═════════════════════════════════════════════════════════════════════════════════════════════════ AC-X14 resolve

    [Theory]
    [MemberData(nameof(NotInvoiceable))]
    public async Task ACX14_approve_and_tolerance_override_are_422_and_write_nothing_reject_is_200(PoStatus status)
    {
        await SeedOrder("PO-R1", status);
        foreach (var decision in new[] { "approve", "tolerance-override" })
        {
            var (invoice, exception) = await SeedOpenException("PO-R1");

            await AssertRefused(await PostResolve(ClerkB(), exception.ExceptionId, decision, Next("r")), HttpStatusCode.UnprocessableEntity, NotInvoiceableCode);

            var stored = await StoredException(exception.ExceptionId);
            Assert.Equal(MatchExceptionStatus.Open, stored.Status);
            Assert.Null(stored.ResolutionDecision);
            Assert.Null(stored.ResolvedBy);
            Assert.Null(stored.ResolveIdempotencyKey);
            Assert.Equal(exception.Version, stored.Version);
            var after = await StoredInvoice(invoice.InvoiceId);
            Assert.Equal(InvoiceStatus.Exception, after.Status);
            Assert.Equal(invoice.Version, after.Version);
        }

        Assert.Empty(await OutboxRows());

        var (rejected, toReject) = await SeedOpenException("PO-R1");
        var outcome = await Data(await PostResolve(ClerkB(), toReject.ExceptionId, "reject", Next("r")));
        Assert.Equal("Exception", outcome.GetProperty("result").GetString());
        Assert.Equal(InvoiceStatus.Rejected, (await StoredInvoice(rejected.InvoiceId)).Status);
        Assert.Equal(MatchExceptionStatus.Resolved, (await StoredException(toReject.ExceptionId)).Status);
    }

    [Theory]
    [MemberData(nameof(Invoiceable))]
    public async Task ACX14_against_an_invoiceable_order_the_three_decisions_work_as_today(PoStatus status)
    {
        await SeedOrder("PO-R2", status);
        foreach (var (decision, invoiceStatus) in new[]
                 {
                     ("approve", InvoiceStatus.ClearedForPayment),
                     ("tolerance-override", InvoiceStatus.MatchedWithinTolerance),
                     ("reject", InvoiceStatus.Rejected)
                 })
        {
            var (invoice, exception) = await SeedOpenException("PO-R2");
            await Data(await PostResolve(ClerkB(), exception.ExceptionId, decision, Next("r")));
            Assert.Equal(invoiceStatus, (await StoredInvoice(invoice.InvoiceId)).Status);
        }
    }

    [Theory]
    [MemberData(nameof(NotInvoiceable))]
    public async Task ACX14_order_of_the_checks_409_and_validation_first_replay_200_and_a_deleted_order_has_no_rule(PoStatus status)
    {
        // resolved before the order closed: a new decision is 409, the replay of the approval is 200
        await SeedOrder("PO-R3", PoStatus.Approved);
        var (invoice, exception) = await SeedOpenException("PO-R3");
        await Data(await PostResolve(ClerkB(), exception.ExceptionId, "approve", "r-before"));
        await SetOrderStatus("PO-R3", status);
        await AssertRefused(await PostResolve(ClerkB(), exception.ExceptionId, "approve", Next("r")), HttpStatusCode.Conflict, "INVALID_STATE");
        var replay = await Data(await PostResolve(ClerkB(), exception.ExceptionId, "approve", "r-before"));
        Assert.Equal("MatchedWithinTolerance", replay.GetProperty("result").GetString());
        Assert.Equal(InvoiceStatus.ClearedForPayment, (await StoredInvoice(invoice.InvoiceId)).Status);

        // an invalid decision on a closed order: today's decision validation answers (the request validator's 400 on the real
        // host — the pack's AC-X14 names 422 VALIDATION_FAILED, the handler's own answer behind it), never PO_NOT_INVOICEABLE
        var (_, open) = await SeedOpenException("PO-R3");
        var invalid = await PostResolve(ClerkB(), open.ExceptionId, "pay-now", Next("r"));
        var invalidText = await invalid.Content.ReadAsStringAsync();
        Assert.True(invalid.StatusCode == HttpStatusCode.BadRequest, $"expected today's 400, got {(int)invalid.StatusCode} {invalidText}");
        Assert.DoesNotContain(NotInvoiceableCode, invalidText, StringComparison.Ordinal);
        Assert.Equal(MatchExceptionStatus.Open, (await StoredException(open.ExceptionId)).Status);

        // a deleted order: the rule does not apply, approve is 200
        await SeedOrder("PO-R4", status);
        var (deletedOrderInvoice, deletedOrderException) = await SeedOpenException("PO-R4");
        await DeleteOrder("PO-R4");
        await Data(await PostResolve(ClerkB(), deletedOrderException.ExceptionId, "approve", Next("r")));
        Assert.Equal(InvoiceStatus.ClearedForPayment, (await StoredInvoice(deletedOrderInvoice.InvoiceId)).Status);
    }

    [Fact]
    public async Task ACX14_another_company_or_tenant_closed_order_with_the_same_code_does_not_trigger_the_rule()
    {
        await SeedOrder("PO-SHARED", PoStatus.Closed, company: OtherCompany);
        await SeedOrder("PO-SHARED", PoStatus.Cancelled, tenant: OtherTenant);
        var (invoice, exception) = await SeedOpenException("PO-SHARED");

        await Data(await PostResolve(ClerkB(), exception.ExceptionId, "approve", Next("r")));

        Assert.Equal(InvoiceStatus.ClearedForPayment, (await StoredInvoice(invoice.InvoiceId)).Status);
    }

    [Fact]
    public async Task ACX14_another_company_or_tenant_cannot_resolve_the_exception_it_is_404()
    {
        await SeedOrder("PO-R5", PoStatus.Approved);
        var (_, exception) = await SeedOpenException("PO-R5");

        await AssertRefused(await PostResolve(Stranger(Tenant, OtherCompany), exception.ExceptionId, "approve", Next("r")), HttpStatusCode.NotFound, "NOT_FOUND");
        await AssertRefused(await PostResolve(Stranger(OtherTenant, Company), exception.ExceptionId, "approve", Next("r")), HttpStatusCode.NotFound, "NOT_FOUND");
        Assert.Equal(MatchExceptionStatus.Open, (await StoredException(exception.ExceptionId)).Status);
    }
}
