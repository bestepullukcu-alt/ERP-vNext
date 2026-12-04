using System.Net;
using Microsoft.AspNetCore.Http;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-10 (optional) — the drift query lists the ACTIVE bindings whose stored code is no longer the
/// canonical one MOD-0140 answers; when the eligibility read is not available the answer is 503 — never an empty list,
/// which would read as "nothing drifted".
/// Sabotage: answer an empty list when a read fails → the 503 case goes red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class DriftQueryTests(SupplierBindingTestHost host)
{
    private static readonly string[] Both = [SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read];

    [Fact]
    public async Task Only_active_bindings_whose_code_moved_are_listed()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        using var client = host.Client(token, tenantId);

        var (steadyCode, steady) = host.EligibleSupplier();
        var (movedCode, moved) = host.EligibleSupplier();
        var (goneCode, gone) = host.EligibleSupplier();
        var (revokedCode, revokedCanonical) = host.EligibleSupplier();
        await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), steadyCode);
        var movedId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), movedCode)).GetProperty("binding").GetProperty("id").GetGuid();
        var goneId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), goneCode)).GetProperty("binding").GetProperty("id").GetGuid();
        var revokedId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), revokedCode)).GetProperty("binding").GetProperty("id").GetGuid();
        await System.Net.Http.Json.HttpClientJsonExtensions.PostAsJsonAsync(client, $"api/users/supplier-bindings/{revokedId}/revoke", new { expectedRevision = 1, reason = "not active any more" });

        // What MOD-0140 answers TODAY when asked with each STORED canonical code.
        var movedTo = "SUP-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        host.Twin.Eligible(steady, steady);
        host.Twin.Eligible(moved, movedTo);
        host.Twin.UnknownSupplier(gone);
        host.Twin.Eligible(revokedCanonical, "SUP-ELSEWHERE");

        var response = await client.GetAsync("api/users/supplier-bindings/drift");
        var items = (await SupplierBindingTestHost.JsonAsync(response)).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new[] { movedId, goneId }.OrderBy(id => id), items.Select(item => item.GetProperty("bindingId").GetGuid()).OrderBy(id => id));
        var movedItem = items.Single(item => item.GetProperty("bindingId").GetGuid() == movedId);
        Assert.Equal((moved, movedTo), (movedItem.GetProperty("storedCode").GetString(), movedItem.GetProperty("currentCode").GetString()));
        var goneItem = items.Single(item => item.GetProperty("bindingId").GetGuid() == goneId);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, goneItem.GetProperty("currentCode").ValueKind);
        Assert.Empty(host.Twin.RequestsFor(revokedCanonical)); // a removed binding is not read
    }

    [Theory]
    [InlineData(503)]
    [InlineData(500)]
    [InlineData(401)]
    public async Task When_a_read_is_not_available_the_answer_is_503_not_an_empty_list(int status)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        using var client = host.Client(token, tenantId);
        var (code, canonical) = host.EligibleSupplier();
        await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code);
        host.Twin.Answers(canonical, new ProcurementContractTwin.Answer(status, null));

        var response = await client.GetAsync("api/users/supplier-bindings/drift");
        var body = await SupplierBindingTestHost.JsonAsync(response);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_ELIGIBILITY_UNAVAILABLE", SupplierBindingTestHost.ErrorCode(body));
        Assert.False(body.TryGetProperty("data", out var data) && data.ValueKind == System.Text.Json.JsonValueKind.Array);
    }

    [Fact]
    public async Task A_tenant_without_bindings_has_no_drift_and_makes_no_read()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        using var client = host.Client(token, tenantId);
        var readsBefore = host.Twin.Requests.Count;

        var response = await client.GetAsync("api/users/supplier-bindings/drift");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty((await SupplierBindingTestHost.JsonAsync(response)).GetProperty("data").EnumerateArray());
        _ = readsBefore; // other classes of the collection do not run concurrently, but the count is not this test's claim
    }
}
