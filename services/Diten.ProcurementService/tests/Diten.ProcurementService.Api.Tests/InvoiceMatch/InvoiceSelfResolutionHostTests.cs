using System.Net;
using System.Text.Json;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// MOD-0143 DL-7 — owner decision D-03 (segregation of duties, AC-X8) on the real host + real Mongo with two users of the same
/// company and the same permissions: A captures the invoice through the API (the host writes A's user id into the internal
/// <c>CapturedBy</c>), a real match turns it into an exception (no receipt yet), and A may not resolve it — any decision, also as a
/// tenant administrator — while B may. An invoice without <c>CapturedBy</c> (captured before DL-7) is free to resolve (H-3).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class InvoiceSelfResolutionHostTests(ProcurementMongoReplicaSet mongo) : InvoiceMatchDl7HostTestsBase(mongo)
{
    private const string SelfResolutionCode = "INVOICE_SELF_RESOLUTION_FORBIDDEN";

    /// <summary>A captures an invoice against an Approved order and matches it: an Open NoReceipt exception of A's invoice.</summary>
    private async Task<(string InvoiceId, string ExceptionId, string PoId)> CapturedByAToException(string captureKey = "cap-a")
    {
        var supplier = await SeedSupplier();
        var poId = Next("PO");
        await SeedOrder(poId, PoStatus.Approved, supplierId: supplier);
        var created = await Data(await PostCapture(ClerkA(), CaptureBody(supplier, poId), captureKey), HttpStatusCode.Created);
        var invoiceId = created.GetProperty("invoiceId").GetString()!;
        var outcome = await Data(await PostMatch(ClerkA(), invoiceId, Next("m")));
        Assert.Equal("Exception", outcome.GetProperty("result").GetString());
        return (invoiceId, outcome.GetProperty("exceptionId").GetString()!, poId);
    }

    [Theory]
    [InlineData("approve")]
    [InlineData("reject")]
    [InlineData("tolerance-override")]
    public async Task ACX8_the_user_who_captured_the_invoice_cannot_resolve_its_exception_with_any_decision(string decision)
    {
        var (invoiceId, exceptionId, _) = await CapturedByAToException();
        var invoiceBefore = await StoredInvoice(invoiceId);
        var exceptionBefore = await StoredException(exceptionId);
        var rowsBefore = (await OutboxRows()).Count;

        await AssertRefused(await PostResolve(ClerkA(), exceptionId, decision, Next("r")), HttpStatusCode.Forbidden, SelfResolutionCode);

        var exception = await StoredException(exceptionId);
        Assert.Equal(MatchExceptionStatus.Open, exception.Status);
        Assert.Null(exception.ResolutionDecision);
        Assert.Null(exception.ResolvedBy);
        Assert.Equal(exceptionBefore.Version, exception.Version);
        var invoice = await StoredInvoice(invoiceId);
        Assert.Equal(InvoiceStatus.Exception, invoice.Status);
        Assert.Equal(invoiceBefore.Version, invoice.Version);
        Assert.Equal(rowsBefore, (await OutboxRows()).Count);            // no audit row for the refusal

        // B — same company, same permissions — resolves it
        await Data(await PostResolve(ClerkB(), exceptionId, decision, Next("r")));
        Assert.Equal(MatchExceptionStatus.Resolved, (await StoredException(exceptionId)).Status);
    }

    [Fact]
    public async Task ACX8_a_tenant_administrator_with_every_permission_who_captured_the_invoice_is_refused_too()
    {
        var (_, exceptionId, _) = await CapturedByAToException();
        var admin = Factory.ClientFor(Tenant, Company, UserA, "Clerk A as admin", true, Create, Match, Resolve, Read,
            "procurement.invoice-match.delete", "procurement.invoice-match.bulk-delete");

        await AssertRefused(await PostResolve(admin, exceptionId, "approve", Next("r")), HttpStatusCode.Forbidden, SelfResolutionCode);
        Assert.Equal(MatchExceptionStatus.Open, (await StoredException(exceptionId)).Status);
    }

    [Fact]
    public async Task ACX8_H3_an_invoice_without_CapturedBy_captured_before_DL7_is_free_to_resolve()
    {
        await SeedOrder("PO-OLD", PoStatus.Approved);
        var (invoice, exception) = await SeedOpenException("PO-OLD");
        Assert.Null(invoice.CapturedBy);

        await Data(await PostResolve(ClerkA(), exception.ExceptionId, "approve", Next("r")));

        Assert.Equal(MatchExceptionStatus.Resolved, (await StoredException(exception.ExceptionId)).Status);
        Assert.Equal(InvoiceStatus.ClearedForPayment, (await StoredInvoice(invoice.InvoiceId)).Status);
    }

    [Fact]
    public async Task ACX8_order_of_the_checks_403_permission_404_missing_then_the_rule_before_409_and_before_the_replay()
    {
        // no resolve permission + an exception that does not exist → the permission check answers (403, no body code)
        Assert.Equal(HttpStatusCode.Forbidden, (await PostResolve(ClerkA(Read), "EXC-NONE", "approve", Next("r"))).StatusCode);
        // permitted A + an exception that does not exist → 404
        await AssertRefused(await PostResolve(ClerkA(), "EXC-NONE", "approve", Next("r")), HttpStatusCode.NotFound, "NOT_FOUND");

        // B resolves A's exception with key k; A then asks for the Resolved exception — with a new key (would be 409) and with
        // the same key (would be the replay): both are the segregation-of-duties 403
        var (_, exceptionId, _) = await CapturedByAToException();
        await Data(await PostResolve(ClerkB(), exceptionId, "reject", "r-b"));
        await AssertRefused(await PostResolve(ClerkA(), exceptionId, "approve", Next("r")), HttpStatusCode.Forbidden, SelfResolutionCode);
        await AssertRefused(await PostResolve(ClerkA(), exceptionId, "reject", "r-b"), HttpStatusCode.Forbidden, SelfResolutionCode);
        // B's own replay is still today's stored outcome
        await Data(await PostResolve(ClerkB(), exceptionId, "reject", "r-b"));
    }

    [Theory]
    [MemberData(nameof(NotInvoiceable))]
    public async Task ACX14_order_own_invoice_with_a_not_invoiceable_order_is_the_segregation_403_not_422(PoStatus status)
    {
        var (_, exceptionId, poId) = await CapturedByAToException();
        await SetOrderStatus(poId, status);

        await AssertRefused(await PostResolve(ClerkA(), exceptionId, "approve", Next("r")), HttpStatusCode.Forbidden, SelfResolutionCode);
        await AssertRefused(await PostResolve(ClerkB(), exceptionId, "approve", Next("r")), HttpStatusCode.UnprocessableEntity, "PO_NOT_INVOICEABLE");
    }

    [Fact]
    public async Task ACX8_CapturedBy_is_the_capturers_user_id_kept_by_a_replay_and_never_in_a_response()
    {
        var supplier = await SeedSupplier();
        await SeedOrder("PO-CB", PoStatus.Approved, supplierId: supplier);
        var body = CaptureBody(supplier, "PO-CB");

        var createdResponse = await PostCapture(ClerkA(), body, "cap-cb");
        var createdText = await createdResponse.Content.ReadAsStringAsync();
        var created = await Data(createdResponse, HttpStatusCode.Created);
        var invoiceId = created.GetProperty("invoiceId").GetString()!;
        Assert.Equal(UserA.ToString(), (await StoredInvoice(invoiceId)).CapturedBy);

        // the same key again, this time by B: the stored invoice comes back, CapturedBy is not rewritten
        var replay = await Data(await PostCapture(ClerkB(), body, "cap-cb"), HttpStatusCode.Created);
        Assert.Equal(invoiceId, replay.GetProperty("invoiceId").GetString());
        Assert.Equal(UserA.ToString(), (await StoredInvoice(invoiceId)).CapturedBy);
        Assert.Single(await InvoicesOfCompany());

        // an internal field: not in the capture response, the read, the list or the match outcome
        var read = await (await ClerkA().GetAsync($"/api/invoice-match/invoices/{invoiceId}")).Content.ReadAsStringAsync();
        var list = await (await ClerkA().GetAsync("/api/invoice-match/invoices")).Content.ReadAsStringAsync();
        var match = await (await PostMatch(ClerkA(), invoiceId, Next("m"))).Content.ReadAsStringAsync();
        foreach (var text in new[] { createdText, read, list, match })
        {
            Assert.DoesNotContain("capturedBy", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(UserA.ToString(), text, StringComparison.OrdinalIgnoreCase);
        }

        Assert.Equal(JsonValueKind.Object, created.ValueKind);
    }

    [Fact]
    public async Task ACX8_another_company_or_tenant_cannot_resolve_it_404()
    {
        var (_, exceptionId, _) = await CapturedByAToException();

        await AssertRefused(await PostResolve(Stranger(Tenant, OtherCompany), exceptionId, "approve", Next("r")), HttpStatusCode.NotFound, "NOT_FOUND");
        await AssertRefused(await PostResolve(Stranger(OtherTenant, Company), exceptionId, "approve", Next("r")), HttpStatusCode.NotFound, "NOT_FOUND");
        Assert.Equal(MatchExceptionStatus.Open, (await StoredException(exceptionId)).Status);
    }
}
