using System.Net;
using System.Net.Http.Json;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-4 — tenant isolation over HTTP. With tenant B's token, tenant A's binding answers 404 on the
/// single read, the history, the removal and the code correction — the SAME body as an id that never existed — and
/// nothing of A changes; B's list holds only B's bindings.
/// Sabotage: take the TenantId clause out of the repository's read → the four 404 cases go red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class SupplierBindingTenantIsolationHttpTests(SupplierBindingTestHost host)
{
    private static readonly string[] Both = [SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read];

    [Fact]
    public async Task Another_tenants_binding_is_404_everywhere_with_the_body_of_a_missing_one_and_is_not_changed()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var (_, tokenA) = await host.ActorAsync(tenantA, Both);
        var (_, tokenB) = await host.ActorAsync(tenantB, Both);
        var (code, canonical) = host.EligibleSupplier();
        var (otherCode, _) = host.EligibleSupplier();

        using var clientA = host.Client(tokenA, tenantA);
        var created = await host.CreateBindingAsync(clientA, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code);
        var bindingId = created.GetProperty("binding").GetProperty("id").GetGuid();
        var missingId = Guid.NewGuid();

        using var clientB = host.Client(tokenB, tenantB);
        var requests = new (string Name, Func<Guid, Task<HttpResponseMessage>> Send)[]
        {
            ("single", id => clientB.GetAsync($"api/users/supplier-bindings/{id}")),
            ("history", id => clientB.GetAsync($"api/users/supplier-bindings/{id}/history")),
            ("revoke", id => clientB.PostAsJsonAsync($"api/users/supplier-bindings/{id}/revoke", new { expectedRevision = 1, reason = "cross tenant" })),
            ("correct-code", id => clientB.PostAsJsonAsync($"api/users/supplier-bindings/{id}/correct-code",
                new { expectedRevision = 1, supplierCode = otherCode, reason = "cross tenant" }))
        };

        foreach (var (name, send) in requests)
        {
            var foreign = await send(bindingId);
            var missing = await send(missingId);

            Assert.True(foreign.StatusCode == HttpStatusCode.NotFound, $"{name}: another tenant's binding answered {(int)foreign.StatusCode}");
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
            Assert.Equal(await missing.Content.ReadAsStringAsync(), await foreign.Content.ReadAsStringAsync());
        }

        // A's binding is exactly as it was.
        var stored = await host.Bindings.Find(x => x.Id == bindingId).SingleAsync();
        Assert.Equal((tenantA, canonical, 1, false), (stored.TenantId, stored.SupplierCode, stored.Revision, stored.IsDeleted));

        // A itself still reads it.
        Assert.Equal(HttpStatusCode.OK, (await clientA.GetAsync($"api/users/supplier-bindings/{bindingId}")).StatusCode);
    }

    [Fact]
    public async Task The_list_holds_only_the_callers_tenant()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var (_, tokenA) = await host.ActorAsync(tenantA, Both);
        var (_, tokenB) = await host.ActorAsync(tenantB, Both);
        var (code, _) = host.EligibleSupplier();

        using var clientA = host.Client(tokenA, tenantA);
        using var clientB = host.Client(tokenB, tenantB);
        var ofA = (await host.CreateBindingAsync(clientA, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();
        var ofB = (await host.CreateBindingAsync(clientB, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();

        var listB = (await SupplierBindingTestHost.JsonAsync(await clientB.GetAsync("api/users/supplier-bindings?status=All"))).GetProperty("data");

        var ids = listB.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("id").GetGuid()).ToArray();
        Assert.Equal(new[] { ofB }, ids);
        Assert.DoesNotContain(ofA, ids);
        Assert.Equal(1, listB.GetProperty("total").GetInt64());
    }

    [Fact]
    public async Task A_tenant_header_that_contradicts_the_token_is_refused_before_anything_is_read()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var (_, tokenB) = await host.ActorAsync(tenantB, Both);

        // Tenant B's token, tenant A's header: the service's tenant resolution refuses the contradiction.
        using var client = host.Client(tokenB, tenantA);
        var response = await client.GetAsync("api/users/supplier-bindings");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
