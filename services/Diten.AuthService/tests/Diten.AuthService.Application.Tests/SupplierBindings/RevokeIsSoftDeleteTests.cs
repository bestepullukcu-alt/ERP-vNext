using System.Net;
using System.Net.Http.Json;
using Diten.AuthService.Domain.Enums;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-7 — removal is a SOFT delete: the document stays, with <c>IsDeleted</c>, <c>DeletedAt</c>, status
/// Revoked, one revision up and the reason; it leaves the default list, its history stays readable, and the person can
/// be bound again later. A reason is required; a stale revision is 409 and changes nothing.
/// Sabotage: make the repository delete the document (<c>DeleteOneAsync</c>) → the "document stays" cases go red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class RevokeIsSoftDeleteTests(SupplierBindingTestHost host)
{
    private static readonly string[] Both = [SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read];

    [Fact]
    public async Task Revoking_keeps_the_document_marks_it_deleted_and_revoked_and_raises_the_revision()
    {
        var tenantId = Guid.NewGuid();
        var legalEntityId = Guid.NewGuid();
        var (actorId, token) = await host.ActorAsync(tenantId, Both);
        var (code, canonical) = host.EligibleSupplier();
        var email = SupplierBindingTestHost.NewEmail();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, email, legalEntityId, code)).GetProperty("binding").GetProperty("id").GetGuid();

        var before = DateTime.UtcNow.AddSeconds(-1);
        var response = await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/revoke",
            new { expectedRevision = 1, reason = "  Contract ended.  " });
        var data = (await SupplierBindingTestHost.JsonAsync(response)).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Revoked", data.GetProperty("status").GetString());
        Assert.Equal(2, data.GetProperty("revision").GetInt32());

        // The document is still there — not physically deleted.
        var stored = await host.Bindings.Find(x => x.Id == bindingId).SingleAsync();
        Assert.True(stored.IsDeleted);
        Assert.NotNull(stored.DeletedAt);
        Assert.InRange(stored.DeletedAt!.Value.UtcDateTime, before, DateTime.UtcNow.AddSeconds(1));
        Assert.Equal(SupplierActorBindingStatus.Revoked, stored.Status);
        Assert.Equal(2, stored.Revision);
        Assert.Equal("Contract ended.", stored.RevokeReason);
        Assert.Equal(actorId, stored.RevokedBy);
        Assert.NotNull(stored.RevokedAt);
        Assert.Equal(canonical, stored.SupplierCode);
        Assert.Equal(1, await host.BindingCountAsync(tenantId));

        // It leaves the default list, and is listed when asked for.
        var active = (await SupplierBindingTestHost.JsonAsync(await client.GetAsync("api/users/supplier-bindings"))).GetProperty("data");
        Assert.Equal(0, active.GetProperty("total").GetInt64());
        var revoked = (await SupplierBindingTestHost.JsonAsync(await client.GetAsync("api/users/supplier-bindings?status=Revoked"))).GetProperty("data");
        Assert.Equal(bindingId, Assert.Single(revoked.GetProperty("items").EnumerateArray().ToArray()).GetProperty("id").GetGuid());

        // Its history is still readable.
        var history = await client.GetAsync($"api/users/supplier-bindings/{bindingId}/history");
        Assert.Equal(HttpStatusCode.OK, history.StatusCode);
        var events = (await SupplierBindingTestHost.JsonAsync(history)).GetProperty("data").EnumerateArray()
            .Select(entry => entry.GetProperty("eventName").GetString()).ToArray();
        Assert.Equal(new[] { "auth.supplier-binding.created", "auth.supplier-binding.revoked" }, events);

        // A removed binding is gone for the commands: the same 404 as an id that never existed.
        var again = await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/revoke", new { expectedRevision = 2, reason = "again" });
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);

        // The key is free again: the same person can be bound in the same legal entity (a new binding, revision 1).
        var rebound = await host.CreateBindingAsync(client, email, legalEntityId, code);
        Assert.NotEqual(bindingId, rebound.GetProperty("binding").GetProperty("id").GetGuid());
        Assert.False(rebound.GetProperty("accountCreated").GetBoolean());
        Assert.Equal(2, await host.BindingCountAsync(tenantId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ab")]
    public async Task A_reason_is_required(string? reason)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (code, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();

        var response = await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/revoke", new { expectedRevision = 1, reason });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var stored = await host.Bindings.Find(x => x.Id == bindingId).SingleAsync();
        Assert.Equal((SupplierActorBindingStatus.Active, 1, false), (stored.Status, stored.Revision, stored.IsDeleted));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(7)]
    public async Task A_stale_revision_is_409_and_changes_nothing(int expectedRevision)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (code, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();

        var response = await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/revoke", new { expectedRevision, reason = "stale" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_REVISION_CONFLICT", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        var stored = await host.Bindings.Find(x => x.Id == bindingId).SingleAsync();
        Assert.Equal((SupplierActorBindingStatus.Active, 1, false), (stored.Status, stored.Revision, stored.IsDeleted));
    }

    [Fact]
    public async Task Of_two_concurrent_removals_one_wins_and_the_revision_goes_up_once()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (code, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("id").GetGuid();

        var statuses = await Task.WhenAll(Enumerable.Range(0, 3).Select(_ => Task.Run(async () =>
        {
            using var racer = host.Client(token, tenantId);
            return (await racer.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/revoke", new { expectedRevision = 1, reason = "race" })).StatusCode;
        })));

        Assert.Equal(1, statuses.Count(status => status == HttpStatusCode.OK));
        Assert.All(statuses.Where(status => status != HttpStatusCode.OK),
            status => Assert.Contains(status, new[] { HttpStatusCode.Conflict, HttpStatusCode.NotFound }));
        Assert.Equal(2, (await host.Bindings.Find(x => x.Id == bindingId).SingleAsync()).Revision);
    }
}
