using System.Net;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-2 — the eligibility read is CLOSED: a binding (and its supplier account) is written only for a
/// complete 200 whose three conditions hold. Every other answer of the contract twin maps to its refusal and leaves
/// ZERO documents in <c>supplierActorBindings</c> and <c>users</c> (WP §2 mapping table, one case per row).
///
/// <para>Real path: HTTP → controller → handler → the production <c>SupplierEligibilityClient</c> → real socket → twin
/// (bodies from <c>supplier.openapi.yaml</c>).</para>
/// <para>Sabotage (production): map a timeout to "eligible" or skip the call → the 503 cases go red.
/// Sabotage (twin): serve the 404 in the non-contract <c>Errors[]</c> shape → the two 404 → 422 cases go red, because
/// the reader keeps to the contract's <c>error.code</c> and answers 503.</para>
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class CreateEligibilityFailClosedTests(SupplierBindingTestHost host)
{
    private const string Unavailable = "SUPPLIER_BINDING_ELIGIBILITY_UNAVAILABLE";

    [Fact]
    public async Task Not_eligible_for_transactions_is_422_NOT_ACTIVE()
    {
        var response = await AttemptAsync(code =>
            host.Twin.EligibleExcept(code, "SUP-10000001", body => body["eligibleForTransactions"] = false));

        await AssertRefusedAsync(response, HttpStatusCode.UnprocessableEntity, "SUPPLIER_NOT_ELIGIBLE", reason: "NOT_ACTIVE");
    }

    [Fact]
    public async Task The_contract_example_itself_a_blocked_supplier_is_422_NOT_ACTIVE()
    {
        // The file's own 200 example, unchanged: status Blocked, eligibleForTransactions false.
        var response = await AttemptAsync(code =>
            host.Twin.Answers(code, ProcurementContractTwin.Ok(SupplierEligibilityContract.EligibilityExample())));

        await AssertRefusedAsync(response, HttpStatusCode.UnprocessableEntity, "SUPPLIER_NOT_ELIGIBLE", reason: "NOT_ACTIVE");
    }

    [Fact]
    public async Task Procurement_404_UNKNOWN_SUPPLIER_is_422_supplier_unknown()
    {
        var response = await AttemptAsync(code => host.Twin.UnknownSupplier(code));
        await AssertRefusedAsync(response, HttpStatusCode.UnprocessableEntity, "SUPPLIER_BINDING_SUPPLIER_UNKNOWN");
    }

    [Fact]
    public async Task Procurement_404_UNKNOWN_LEGAL_ENTITY_is_422_supplier_unknown()
    {
        var response = await AttemptAsync(code => host.Twin.UnknownLegalEntity(code));
        await AssertRefusedAsync(response, HttpStatusCode.UnprocessableEntity, "SUPPLIER_BINDING_SUPPLIER_UNKNOWN");
    }

    [Fact]
    public async Task Procurement_403_with_the_contract_body_is_403_eligibility_forbidden()
    {
        var response = await AttemptAsync(code => host.Twin.Forbidden(code));
        await AssertRefusedAsync(response, HttpStatusCode.Forbidden, "SUPPLIER_BINDING_ELIGIBILITY_FORBIDDEN");
    }

    [Fact]
    public async Task Procurement_403_without_a_body_is_403_eligibility_forbidden()
    {
        // CT proposal row (the pack is silent): Procurement's own permission refusal carries no guaranteed body.
        var response = await AttemptAsync(code => host.Twin.Answers(code, new ProcurementContractTwin.Answer(StatusCodes.Status403Forbidden, null)));
        await AssertRefusedAsync(response, HttpStatusCode.Forbidden, "SUPPLIER_BINDING_ELIGIBILITY_FORBIDDEN");
    }

    [Fact]
    public async Task Procurement_503_DEPENDENCY_UNAVAILABLE_is_503()
    {
        var response = await AttemptAsync(code => host.Twin.DependencyUnavailable(code));
        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Theory]
    [InlineData(500)]
    [InlineData(502)]
    [InlineData(504)]
    public async Task Procurement_5xx_is_503(int status)
    {
        var response = await AttemptAsync(code => host.Twin.Answers(code, new ProcurementContractTwin.Answer(status, null)));
        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_timeout_is_503_never_eligible()
    {
        // The host's client waits one second; the twin answers "eligible" after three.
        var response = await AttemptAsync(code => host.Twin.Answers(code,
            ProcurementContractTwin.Ok(ProcurementContractTwin.EligibleBody("SUP-10000002", null)) with { Delay = TimeSpan.FromSeconds(3) }));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_connection_failure_is_503()
    {
        var response = await AttemptAsync(code => host.Twin.Answers(code,
            new ProcurementContractTwin.Answer(StatusCodes.Status200OK, null, AbortConnection: true)));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Theory]
    [InlineData("LEGACY-0042")]
    [InlineData("sup-10000003")] // the prefix is exact
    [InlineData("")]
    public async Task A_200_whose_supplierId_is_not_a_canonical_SUP_code_is_503(string supplierId)
    {
        var response = await AttemptAsync(code =>
            host.Twin.EligibleExcept(code, "SUP-IGNORED", body => body["supplierId"] = supplierId));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    public static IEnumerable<object[]> RequiredMembers() =>
        SupplierEligibilityContract.EligibilityRequiredMembers.Select(member => new object[] { member });

    [Theory]
    [MemberData(nameof(RequiredMembers))]
    public async Task A_200_missing_a_required_member_of_the_contract_is_503(string member)
    {
        var response = await AttemptAsync(code =>
            host.Twin.EligibleExcept(code, "SUP-10000004", body => Assert.True(body.Remove(member), $"the contract example has no '{member}'")));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_200_that_says_the_relationship_does_not_exist_is_503()
    {
        // CT proposal row: the contract says relationshipExists is always true on this endpoint.
        var response = await AttemptAsync(code =>
            host.Twin.EligibleExcept(code, "SUP-10000005", body => body["relationshipExists"] = false));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_200_that_is_not_json_is_503()
    {
        var response = await AttemptAsync(code => host.Twin.Answers(code, new ProcurementContractTwin.Answer(StatusCodes.Status200OK, "<html>ok</html>")));
        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_404_without_a_body_is_503_not_supplier_unknown()
    {
        // CT proposal row: a 404 that names no contract code (no such route at the Gateway) is not "unknown supplier".
        var response = await AttemptAsync(code => host.Twin.Answers(code, new ProcurementContractTwin.Answer(StatusCodes.Status404NotFound, null)));
        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_404_in_the_non_contract_Errors_shape_is_503_not_supplier_unknown()
    {
        // The reader reads error.code and nothing else: today's Procurement envelope ({ errors: [...] }) carries no code
        // it recognises. MOD-0140 conforms to the contract; the reader is not bent to the envelope.
        var envelope = new JsonObject
        {
            ["isSuccessful"] = false,
            ["statusCode"] = 404,
            ["errors"] = new JsonArray("UNKNOWN_SUPPLIER")
        };
        var response = await AttemptAsync(code => host.Twin.Answers(code, new ProcurementContractTwin.Answer(StatusCodes.Status404NotFound, envelope.ToJsonString())));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_404_with_another_contract_code_is_503()
    {
        var body = SupplierEligibilityContract.UnknownSupplier();
        body["error"]!["code"] = "SOMETHING_ELSE";
        var response = await AttemptAsync(code => host.Twin.Answers(code, new ProcurementContractTwin.Answer(StatusCodes.Status404NotFound, body.ToJsonString())));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task Procurement_401_is_503()
    {
        // CT proposal row: the administrator's token was valid here; a 401 there is a deployment fault, not a verdict.
        var response = await AttemptAsync(code => host.Twin.Answers(code, new ProcurementContractTwin.Answer(StatusCodes.Status401Unauthorized, null)));
        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_redirect_is_503_and_is_not_followed()
    {
        var response = await AttemptAsync(code => host.Twin.Answers(code, new ProcurementContractTwin.Answer(StatusCodes.Status302Found, null)));
        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    // ── one attempt: a fresh tenant, a fresh code the twin answers as configured; the counts prove "zero writes" ──

    private Guid _tenantId;

    private async Task<HttpResponseMessage> AttemptAsync(Action<string> configureTwin)
    {
        _tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(_tenantId, SupplierBindingTestHost.Manage);
        var code = "CASE-" + Guid.NewGuid().ToString("N")[..10];
        configureTwin(code);

        using var client = host.Client(token, _tenantId);
        var response = await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code);

        // The call was really made (a skipped call would also "write nothing" for the wrong reason).
        Assert.NotEmpty(host.Twin.RequestsFor(code));
        return response;
    }

    private async Task AssertRefusedAsync(HttpResponseMessage response, HttpStatusCode status, string code, string? reason = null)
    {
        var body = await SupplierBindingTestHost.JsonAsync(response);
        Assert.True(response.StatusCode == status, $"expected {(int)status}, got {(int)response.StatusCode}: {body}");
        Assert.Equal(code, SupplierBindingTestHost.ErrorCode(body));
        if (reason is not null)
        {
            Assert.Equal(reason, SupplierBindingTestHost.ErrorParam(body, "reason"));
        }

        // Zero writes: no binding, and no account beyond the administrator the test seeded.
        Assert.Equal(0, await host.BindingCountAsync(_tenantId));
        Assert.Equal(1, await host.AccountCountAsync(_tenantId));
        // Nothing reached the audit trail either: the attempt row is written only when a write is about to happen.
        Assert.Empty(await host.AuditRowsOfAsync(_tenantId));
    }
}
