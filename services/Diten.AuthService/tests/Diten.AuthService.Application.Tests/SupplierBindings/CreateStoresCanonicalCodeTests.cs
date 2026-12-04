using System.Net;
using System.Net.Http.Json;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-1 (owner decision M2) — a binding stores the CANONICAL <c>SUP-</c> code the eligibility read
/// answered, never the code the administrator typed (legacy code or supplier master id). Status Active, Revision 1,
/// tenant from the token. Real Api, real handler, real eligibility client against the contract twin, real Mongo.
/// Sabotage: store the requested code in the handler → the three "stores the canonical code" cases go red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class CreateStoresCanonicalCodeTests(SupplierBindingTestHost host)
{
    [Theory]
    [InlineData("legacy")]
    [InlineData("uuid")]
    [InlineData("canonical")]
    public async Task The_binding_stores_the_answers_canonical_code_whatever_code_was_typed(string typed)
    {
        var tenantId = Guid.NewGuid();
        var legalEntityId = Guid.NewGuid();
        var (actorId, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var masterId = Guid.NewGuid();
        var canonical = "SUP-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var requested = typed switch
        {
            "legacy" => "OLD-" + Guid.NewGuid().ToString("N")[..6],
            "uuid" => masterId.ToString("D"),
            _ => canonical
        };
        host.Twin.Eligible(requested, canonical, masterId);

        using var client = host.Client(token, tenantId);
        var response = await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), legalEntityId, requested);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await SupplierBindingTestHost.JsonAsync(response)).GetProperty("data").GetProperty("binding");
        Assert.Equal(canonical, data.GetProperty("supplierCode").GetString());

        var stored = await host.Bindings.Find(x => x.Id == data.GetProperty("id").GetGuid()).SingleAsync();
        Assert.Equal(canonical, stored.SupplierCode);
        Assert.Equal(masterId, stored.SupplierMasterId);
        Assert.Equal(SupplierActorBindingStatus.Active, stored.Status);
        Assert.Equal(1, stored.Revision);
        Assert.Equal(tenantId, stored.TenantId);
        Assert.Equal(legalEntityId, stored.LegalEntityId);
        Assert.Equal(actorId, stored.BoundBy);
        Assert.False(stored.IsDeleted);

        // The read was made as the administrator, for the binding's legal entity.
        var read = Assert.Single(host.Twin.RequestsFor(requested));
        Assert.Equal("Bearer " + token, read.Authorization);
        Assert.Equal(legalEntityId.ToString("D"), read.LegalEntityId);
    }

    [Fact]
    public async Task The_tenant_is_the_tokens_never_a_value_in_the_body()
    {
        var tenantId = Guid.NewGuid();
        var otherTenant = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (requested, _) = host.EligibleSupplier();

        using var client = host.Client(token, tenantId);
        var response = await client.PostAsJsonAsync("api/users/supplier-bindings", new
        {
            email = SupplierBindingTestHost.NewEmail(),
            firstName = "Ada",
            lastName = "Tedarik",
            legalEntityId = Guid.NewGuid(),
            supplierCode = requested,
            tenantId = otherTenant // not a member of the request: ignored
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(1, await host.BindingCountAsync(tenantId));
        Assert.Equal(0, await host.BindingCountAsync(otherTenant));
        Assert.Equal(0, await host.AccountCountAsync(otherTenant));
    }

    [Fact]
    public void A_binding_refuses_a_code_that_is_not_canonical()
    {
        // The entity itself: no caller can store a non-canonical code.
        Assert.Throws<ArgumentException>(() => new SupplierActorBinding(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "OLD-17", null, Guid.NewGuid(), DateTime.UtcNow));
    }
}
