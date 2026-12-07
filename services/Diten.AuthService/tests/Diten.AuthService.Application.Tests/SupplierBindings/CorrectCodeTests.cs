using System.Net;
using System.Net.Http.Json;
using Diten.AuthService.Domain.Enums;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-8 (owner decision M2) — code correction: a NEW eligibility read is made for the binding's legal
/// entity, the answer's canonical code is stored (not the code typed), the revision goes up by one, a reason is
/// required; a stale revision is 409; the same canonical code is 422 <c>SUPPLIER_BINDING_CODE_UNCHANGED</c>; every
/// eligibility refusal of binding time applies again and changes nothing.
/// Sabotage: drop the revision increment from the correction → the "one revision up" case goes red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class CorrectCodeTests(SupplierBindingTestHost host)
{
    private static readonly string[] Both = [SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read];

    [Fact]
    public async Task Correcting_reads_the_eligibility_again_stores_the_new_canonical_code_and_raises_the_revision()
    {
        var world = await BoundAsync();
        var masterId = Guid.NewGuid();
        var newCanonical = "SUP-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var typed = "RENAMED-" + Guid.NewGuid().ToString("N")[..6];
        host.Twin.Eligible(typed, newCanonical, masterId);

        var response = await world.Client.PostAsJsonAsync($"api/users/supplier-bindings/{world.BindingId}/correct-code",
            new { expectedRevision = 1, supplierCode = typed, reason = "Canonical code changed after the merger." });
        var data = (await SupplierBindingTestHost.JsonAsync(response)).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(newCanonical, data.GetProperty("supplierCode").GetString());
        Assert.Equal(2, data.GetProperty("revision").GetInt32());

        var stored = await host.Bindings.Find(x => x.Id == world.BindingId).SingleAsync();
        Assert.Equal(newCanonical, stored.SupplierCode);
        Assert.Equal(masterId, stored.SupplierMasterId);
        Assert.Equal(2, stored.Revision);
        Assert.Equal(SupplierActorBindingStatus.Active, stored.Status);
        Assert.False(stored.IsDeleted);

        // A fresh read, for the binding's own legal entity, as the administrator.
        var read = Assert.Single(host.Twin.RequestsFor(typed));
        Assert.Equal(world.LegalEntityId.ToString("D"), read.LegalEntityId);
        Assert.Equal("Bearer " + world.Token, read.Authorization);

        // The next correction must name revision 2.
        var (third, thirdCanonical) = host.EligibleSupplier();
        var stale = await world.Client.PostAsJsonAsync($"api/users/supplier-bindings/{world.BindingId}/correct-code",
            new { expectedRevision = 1, supplierCode = third, reason = "stale revision" });
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_REVISION_CONFLICT", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(stale)));
        var next = await world.Client.PostAsJsonAsync($"api/users/supplier-bindings/{world.BindingId}/correct-code",
            new { expectedRevision = 2, supplierCode = third, reason = "second correction" });
        Assert.Equal(HttpStatusCode.OK, next.StatusCode);
        stored = await host.Bindings.Find(x => x.Id == world.BindingId).SingleAsync();
        Assert.Equal((thirdCanonical, 3), (stored.SupplierCode, stored.Revision));
    }

    [Fact]
    public async Task The_same_canonical_code_is_422_code_unchanged_and_the_revision_stays()
    {
        var world = await BoundAsync();
        var alias = "ALIAS-" + Guid.NewGuid().ToString("N")[..6];
        host.Twin.Eligible(alias, world.Canonical); // another way to name the same supplier

        var response = await world.Client.PostAsJsonAsync($"api/users/supplier-bindings/{world.BindingId}/correct-code",
            new { expectedRevision = 1, supplierCode = alias, reason = "nothing changed" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_CODE_UNCHANGED", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        await AssertUnchangedAsync(world);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("no")]
    public async Task A_reason_is_required(string? reason)
    {
        var world = await BoundAsync();
        var (other, _) = host.EligibleSupplier();

        var response = await world.Client.PostAsJsonAsync($"api/users/supplier-bindings/{world.BindingId}/correct-code",
            new { expectedRevision = 1, supplierCode = other, reason });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertUnchangedAsync(world);
        Assert.Empty(host.Twin.RequestsFor(other)); // refused before any outside call
    }

    [Fact]
    public async Task A_stale_revision_is_409_before_the_eligibility_is_read()
    {
        var world = await BoundAsync();
        var (other, _) = host.EligibleSupplier();

        var response = await world.Client.PostAsJsonAsync($"api/users/supplier-bindings/{world.BindingId}/correct-code",
            new { expectedRevision = 5, supplierCode = other, reason = "stale revision" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_REVISION_CONFLICT", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        await AssertUnchangedAsync(world);
        Assert.Empty(host.Twin.RequestsFor(other));
    }

    [Fact]
    public async Task The_eligibility_refusals_of_binding_time_apply_again_and_change_nothing()
    {
        var world = await BoundAsync();

        var unknown = "GONE-" + Guid.NewGuid().ToString("N")[..6];
        host.Twin.UnknownSupplier(unknown);
        await AssertRefusedAsync(world, unknown, HttpStatusCode.UnprocessableEntity, "SUPPLIER_BINDING_SUPPLIER_UNKNOWN");

        var forbidden = "DENIED-" + Guid.NewGuid().ToString("N")[..6];
        host.Twin.Forbidden(forbidden);
        await AssertRefusedAsync(world, forbidden, HttpStatusCode.Forbidden, "SUPPLIER_BINDING_ELIGIBILITY_FORBIDDEN");

        var down = "DOWN-" + Guid.NewGuid().ToString("N")[..6];
        host.Twin.DependencyUnavailable(down);
        await AssertRefusedAsync(world, down, HttpStatusCode.ServiceUnavailable, "SUPPLIER_BINDING_ELIGIBILITY_UNAVAILABLE");

        var notCanonical = "ODD-" + Guid.NewGuid().ToString("N")[..6];
        host.Twin.EligibleExcept(notCanonical, "SUP-IGNORED", body => body["supplierId"] = "ODD-1");
        await AssertRefusedAsync(world, notCanonical, HttpStatusCode.ServiceUnavailable, "SUPPLIER_BINDING_ELIGIBILITY_UNAVAILABLE");

        var blocked = "BLOCKED-" + Guid.NewGuid().ToString("N")[..6];
        host.Twin.EligibleExcept(blocked, "SUP-40000001", body => body["eligibleForTransactions"] = false);
        await AssertRefusedAsync(world, blocked, HttpStatusCode.UnprocessableEntity, "SUPPLIER_NOT_ELIGIBLE");
    }

    private sealed record World(HttpClient Client, string Token, Guid TenantId, Guid LegalEntityId, Guid BindingId, string Canonical);

    private async Task<World> BoundAsync()
    {
        var tenantId = Guid.NewGuid();
        var legalEntityId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (code, canonical) = host.EligibleSupplier();
        var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), legalEntityId, code)).GetProperty("binding").GetProperty("id").GetGuid();
        return new World(client, token, tenantId, legalEntityId, bindingId, canonical);
    }

    private async Task AssertRefusedAsync(World world, string code, HttpStatusCode status, string errorCode)
    {
        var response = await world.Client.PostAsJsonAsync($"api/users/supplier-bindings/{world.BindingId}/correct-code",
            new { expectedRevision = 1, supplierCode = code, reason = "refusal case" });
        var body = await SupplierBindingTestHost.JsonAsync(response);

        Assert.True(response.StatusCode == status, $"{code}: expected {(int)status}, got {(int)response.StatusCode}: {body}");
        Assert.Equal(errorCode, SupplierBindingTestHost.ErrorCode(body));
        await AssertUnchangedAsync(world);
    }

    private async Task AssertUnchangedAsync(World world)
    {
        var stored = await host.Bindings.Find(x => x.Id == world.BindingId).SingleAsync();
        Assert.Equal((world.Canonical, 1, SupplierActorBindingStatus.Active), (stored.SupplierCode, stored.Revision, stored.Status));
    }
}
