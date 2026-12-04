using System.Net;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 — owner decision 2026-11-17 "zarf ↔ sözleşme"
/// (<c>docs/records/decisions/2026-11/dc03-supplier-user-binding-owner-decisions-01.md</c>): the eligibility reader
/// reads MOD-0140's response envelope as Procurement serves it today (<c>Response&lt;T&gt;</c> →
/// <c>{ data, statusCode, isSuccessful, errors[] }</c>, <c>SupplierQueryHandlers.cs:86,94</c>) as well as the contract
/// shape. Each case is the contract twin serving the CONTRACT's body inside the envelope, through the real path
/// (HTTP → controller → handler → production <c>SupplierEligibilityClient</c> → real socket → twin).
///
/// <para>Sabotage (production): drop the envelope reading in <c>SupplierEligibilityClient</c> (treat every body as the
/// contract shape) → the 200 and 404 cases here go red (503 instead of 201 / 422).</para>
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class SupplierEligibilityEnvelopeTests(SupplierBindingTestHost host)
{
    private const string Unavailable = "SUPPLIER_BINDING_ELIGIBILITY_UNAVAILABLE";

    [Fact]
    public async Task An_enveloped_200_eligible_supplier_is_bound_with_the_canonical_code()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var requested = "ENV-" + Guid.NewGuid().ToString("N")[..10];
        var canonical = "SUP-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        host.Twin.Answers(requested, ProcurementContractTwin.Enveloped(StatusCodes.Status200OK, ProcurementContractTwin.EligibleBody(canonical, null)));

        using var client = host.Client(token, tenantId);
        var response = await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), requested);

        var body = await SupplierBindingTestHost.JsonAsync(response);
        Assert.True(response.StatusCode == HttpStatusCode.Created, $"expected 201, got {(int)response.StatusCode}: {body}");
        var id = body.GetProperty("data").GetProperty("binding").GetProperty("id").GetGuid();
        var stored = await host.Bindings.Find(x => x.Id == id).SingleAsync();
        Assert.Equal(canonical, stored.SupplierCode);
        Assert.Equal(tenantId, stored.TenantId);
        Assert.Single(host.Twin.RequestsFor(requested));
    }

    [Fact]
    public async Task An_enveloped_200_not_eligible_supplier_is_422_SUPPLIER_NOT_ELIGIBLE()
    {
        var response = await AttemptAsync(code =>
        {
            var data = ProcurementContractTwin.EligibleBody("SUP-20000001", null);
            data["status"] = "Blocked";
            data["eligibleForTransactions"] = false;
            host.Twin.Answers(code, ProcurementContractTwin.Enveloped(StatusCodes.Status200OK, data));
        });

        await AssertRefusedAsync(response, HttpStatusCode.UnprocessableEntity, "SUPPLIER_NOT_ELIGIBLE", reason: "NOT_ACTIVE");
    }

    [Fact]
    public async Task An_enveloped_404_UNKNOWN_SUPPLIER_is_422_supplier_unknown()
    {
        // Procurement's own failure: Response.Fail("UNKNOWN_SUPPLIER", 404) → { data: null, statusCode: 404, isSuccessful: false, errors: ["UNKNOWN_SUPPLIER"] }.
        var response = await AttemptAsync(code =>
            host.Twin.Answers(code, ProcurementContractTwin.Enveloped(StatusCodes.Status404NotFound, null, "UNKNOWN_SUPPLIER")));

        await AssertRefusedAsync(response, HttpStatusCode.UnprocessableEntity, "SUPPLIER_BINDING_SUPPLIER_UNKNOWN");
    }

    [Fact]
    public async Task An_enveloped_403_is_403_eligibility_forbidden()
    {
        var response = await AttemptAsync(code =>
            host.Twin.Answers(code, ProcurementContractTwin.Enveloped(StatusCodes.Status403Forbidden, null, "LEGAL_ENTITY_LOOKUP_FORBIDDEN")));

        await AssertRefusedAsync(response, HttpStatusCode.Forbidden, "SUPPLIER_BINDING_ELIGIBILITY_FORBIDDEN");
    }

    [Fact]
    public async Task An_enveloped_200_whose_data_is_incomplete_is_503()
    {
        var response = await AttemptAsync(code =>
        {
            var data = ProcurementContractTwin.EligibleBody("SUP-20000002", null);
            Assert.True(data.Remove("eligibleForTransactions"));
            host.Twin.Answers(code, ProcurementContractTwin.Enveloped(StatusCodes.Status200OK, data));
        });

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task An_enveloped_200_that_says_it_failed_is_503()
    {
        var response = await AttemptAsync(code =>
        {
            var answer = ProcurementContractTwin.Enveloped(StatusCodes.Status200OK, ProcurementContractTwin.EligibleBody("SUP-20000003", null));
            host.Twin.Answers(code, answer with { Body = answer.Body!.Replace("\"isSuccessful\":true", "\"isSuccessful\":false", StringComparison.Ordinal) });
        });

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task An_enveloped_200_without_data_is_503()
    {
        var response = await AttemptAsync(code =>
            host.Twin.Answers(code, ProcurementContractTwin.Enveloped(StatusCodes.Status200OK, null)));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task An_enveloped_404_with_another_code_is_503()
    {
        var response = await AttemptAsync(code =>
            host.Twin.Answers(code, ProcurementContractTwin.Enveloped(StatusCodes.Status404NotFound, null, "SOMETHING_ELSE")));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    [Fact]
    public async Task A_broken_enveloped_body_is_503()
    {
        var response = await AttemptAsync(code =>
            host.Twin.Answers(code, new ProcurementContractTwin.Answer(StatusCodes.Status200OK, """{"data":{"supplierId":"SUP-20000004","isSuccessful":true""")));

        await AssertRefusedAsync(response, HttpStatusCode.ServiceUnavailable, Unavailable);
    }

    // ── one attempt: a fresh tenant, a fresh code the twin answers as configured; the counts prove "zero writes" ──

    private Guid _tenantId;

    private async Task<HttpResponseMessage> AttemptAsync(Action<string> configureTwin)
    {
        _tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(_tenantId, SupplierBindingTestHost.Manage);
        var code = "ENV-" + Guid.NewGuid().ToString("N")[..10];
        configureTwin(code);

        using var client = host.Client(token, _tenantId);
        var response = await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code);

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

        Assert.Equal(0, await host.BindingCountAsync(_tenantId));
        Assert.Equal(1, await host.AccountCountAsync(_tenantId));
        Assert.Empty(await host.AuditRowsOfAsync(_tenantId));
    }
}
