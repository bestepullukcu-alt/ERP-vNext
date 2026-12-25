using System.Net;
using System.Net.Http.Json;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using Diten.AuthService.Persistence.Configurations;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-3 (D5) — at most ONE active binding per tenant + legal entity + person. A second create is 409
/// <c>SUPPLIER_BINDING_EXISTS</c>; of two concurrent creates exactly one wins (the unique partial index is the last
/// word); the same person can be bound in ANOTHER legal entity of the tenant. Real replica set.
/// Sabotage: drop the index from MongoDbIndexConfigurations and the handler's probe → the concurrency cases go red
/// (two active bindings).
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class SingleActiveBindingConcurrencyTests(SupplierBindingTestHost host)
{
    [Fact]
    public async Task The_three_indexes_of_the_pack_exist_by_name_and_the_active_one_is_unique_and_partial()
    {
        using var cursor = await host.Bindings.Indexes.ListAsync();
        var indexes = (await cursor.ToListAsync()).ToDictionary(index => index["name"].AsString);

        var active = indexes[MongoDbIndexConfigurations.SupplierBindingActiveIndexName];
        Assert.Equal("ux_supplier_binding_tenant_le_user_active", MongoDbIndexConfigurations.SupplierBindingActiveIndexName);
        Assert.True(active["unique"].ToBoolean());
        Assert.Equal(new[] { "TenantId", "LegalEntityId", "UserId" }, active["key"].AsBsonDocument.Names.ToArray());
        var partial = active["partialFilterExpression"].AsBsonDocument;
        Assert.Equal((int)SupplierActorBindingStatus.Active, partial["Status"].ToInt32());
        Assert.False(partial["IsDeleted"].ToBoolean());

        Assert.Equal(new[] { "TenantId", "UserId", "Status" }, indexes["ix_supplier_binding_tenant_user"]["key"].AsBsonDocument.Names.ToArray());
        Assert.Equal(new[] { "TenantId", "SupplierCode" }, indexes["ix_supplier_binding_tenant_code"]["key"].AsBsonDocument.Names.ToArray());
    }

    [Fact]
    public async Task A_second_binding_for_the_same_person_and_legal_entity_is_409_and_writes_nothing()
    {
        var tenantId = Guid.NewGuid();
        var legalEntityId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (first, _) = host.EligibleSupplier();
        var (second, _) = host.EligibleSupplier();
        var email = SupplierBindingTestHost.NewEmail();
        using var client = host.Client(token, tenantId);

        await host.CreateBindingAsync(client, email, legalEntityId, first);
        var again = await SupplierBindingTestHost.PostCreateAsync(client, email, legalEntityId, second);

        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_EXISTS", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(again)));
        Assert.Equal(1, await host.BindingCountAsync(tenantId));
        Assert.Equal(2, await host.AccountCountAsync(tenantId)); // the administrator + the one supplier account
    }

    [Fact]
    public async Task The_same_person_can_be_bound_in_another_legal_entity_of_the_tenant()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (code, _) = host.EligibleSupplier();
        var email = SupplierBindingTestHost.NewEmail();
        using var client = host.Client(token, tenantId);

        var first = await host.CreateBindingAsync(client, email, Guid.NewGuid(), code);
        var second = await SupplierBindingTestHost.PostCreateAsync(client, email, Guid.NewGuid(), code);
        var secondBody = (await SupplierBindingTestHost.JsonAsync(second)).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.False(secondBody.GetProperty("accountCreated").GetBoolean()); // the existing supplier account is reused
        Assert.Equal(first.GetProperty("binding").GetProperty("userId").GetGuid(), secondBody.GetProperty("binding").GetProperty("userId").GetGuid());
        Assert.Equal(2, await host.BindingCountAsync(tenantId));
        Assert.Equal(2, await host.AccountCountAsync(tenantId));
    }

    [Fact]
    public async Task Of_two_concurrent_creates_for_an_existing_supplier_account_exactly_one_wins()
    {
        var tenantId = Guid.NewGuid();
        var legalEntityId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (code, _) = host.EligibleSupplier();
        var email = SupplierBindingTestHost.NewEmail();
        await host.SeedAccountAsync(tenantId, email, AccountKind.Supplier);

        var statuses = await RaceAsync(token, tenantId, email, legalEntityId, code);

        Assert.Equal(1, statuses.Count(status => status == HttpStatusCode.Created));
        Assert.Equal(statuses.Length - 1, statuses.Count(status => status == HttpStatusCode.Conflict));
        Assert.Equal(1, await ActiveCountAsync(tenantId, legalEntityId));
    }

    [Fact]
    public async Task Of_two_concurrent_creates_for_a_new_address_exactly_one_wins_and_one_account_exists()
    {
        var tenantId = Guid.NewGuid();
        var legalEntityId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (code, _) = host.EligibleSupplier();
        var email = SupplierBindingTestHost.NewEmail();

        var statuses = await RaceAsync(token, tenantId, email, legalEntityId, code);

        Assert.Equal(1, statuses.Count(status => status == HttpStatusCode.Created));
        Assert.Equal(statuses.Length - 1, statuses.Count(status => status == HttpStatusCode.Conflict));
        Assert.Equal(1, await ActiveCountAsync(tenantId, legalEntityId));
        Assert.Equal(2, await host.AccountCountAsync(tenantId)); // the administrator + ONE supplier account
    }

    [Fact]
    public async Task The_index_alone_refuses_a_second_active_binding_written_past_the_handler()
    {
        // The last line of defence, measured without the handler's probe: two documents, same key, both active.
        var tenantId = Guid.NewGuid();
        var legalEntityId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        await host.Bindings.InsertOneAsync(Binding(tenantId, legalEntityId, userId));

        var refused = await Assert.ThrowsAsync<MongoWriteException>(() => host.Bindings.InsertOneAsync(Binding(tenantId, legalEntityId, userId)));

        Assert.Equal(ServerErrorCategory.DuplicateKey, refused.WriteError.Category);
        Assert.Contains(MongoDbIndexConfigurations.SupplierBindingActiveIndexName, refused.Message, StringComparison.Ordinal);
    }

    private static SupplierActorBinding Binding(Guid tenantId, Guid legalEntityId, Guid userId) =>
        new(Guid.NewGuid(), tenantId, legalEntityId, userId, "SUP-20000001", null, Guid.NewGuid(), DateTime.UtcNow);

    private async Task<HttpStatusCode[]> RaceAsync(string token, Guid tenantId, string email, Guid legalEntityId, string code)
    {
        const int racers = 4;
        using var gate = new ManualResetEventSlim(false);
        var attempts = Enumerable.Range(0, racers).Select(_ => Task.Run(async () =>
        {
            using var client = host.Client(token, tenantId);
            gate.Wait();
            var response = await SupplierBindingTestHost.PostCreateAsync(client, email, legalEntityId, code);
            return response.StatusCode;
        })).ToArray();

        gate.Set();
        return await Task.WhenAll(attempts);
    }

    private Task<long> ActiveCountAsync(Guid tenantId, Guid legalEntityId) =>
        host.Bindings.CountDocumentsAsync(x => x.TenantId == tenantId && x.LegalEntityId == legalEntityId
                                              && x.Status == SupplierActorBindingStatus.Active && !x.IsDeleted);
}
