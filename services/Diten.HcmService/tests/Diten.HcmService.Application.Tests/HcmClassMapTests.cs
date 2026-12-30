using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>What the records look like in the store, read back as raw documents.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class HcmClassMapTests(HcmReplicaSetFixture mongo)
{
    private readonly IEmployeeFieldProtector _protector = HcmTestKeys.Protector();

    [Fact]
    public async Task Draft_round_trips_its_days_and_stores_ids_and_state_as_text()
    {
        await using var provider = Provider();
        using var scope = provider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IEmployeeDraftSessionRepository>();
        var draft = new EmployeeDraftSession
        {
            TenantId = Guid.NewGuid(),
            OwnerUserId = Guid.NewGuid(),
            LegalEntityId = Guid.NewGuid(),
            PlannedStartDate = new DateOnly(2027, 1, 31),
            ContractEndDate = new DateOnly(2028, 2, 29),
            CreatedBy = Guid.NewGuid()
        };
        await AddAsync(scope, draft);

        var raw = await RawAsync(HcmCollections.DraftSessions, draft.Id);
        Assert.Equal(draft.TenantId.ToString("D"), raw["TenantId"].AsString);
        Assert.Equal(draft.OwnerUserId.ToString("D"), raw["OwnerUserId"].AsString);
        Assert.Equal(draft.LegalEntityId.Value.ToString("D"), raw["LegalEntityId"].AsString);
        Assert.Equal(draft.CreatedBy.Value.ToString("D"), raw["CreatedBy"].AsString);
        Assert.Equal("Draft", raw["RequestStatus"].AsString);
        Assert.True(raw["LinkedPersonId"].IsBsonNull);
        Assert.False(raw.Contains("_t"));
        Assert.False(raw.Contains("ETag"));

        var loaded = await repository.GetByIdAsync(draft.TenantId, draft.Id, CancellationToken.None);
        Assert.Equal(new DateOnly(2027, 1, 31), loaded!.PlannedStartDate);
        Assert.Equal(new DateOnly(2028, 2, 29), loaded.ContractEndDate);
        Assert.Null(loaded.ProbationEndDate);
        Assert.Equal(draft.LegalEntityId, loaded.LegalEntityId);
    }

    [Fact]
    public async Task Sensitive_values_are_stored_only_encrypted()
    {
        await using var provider = Provider();
        using var scope = provider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IEmployeeDraftSessionRepository>();
        var draft = new EmployeeDraftSession { TenantId = Guid.NewGuid() };
        var record = EmployeeProtectedRecord.Draft(draft.TenantId, draft.Id);
        var values = new EmployeeSensitiveValues(new DateOnly(1990, 3, 12), "yapay@example.test", "+90 555 000 00 00");
        draft.ReplaceSensitiveValues(values, _protector.Seal(record, values));
        await AddAsync(scope, draft);

        var raw = await RawAsync(HcmCollections.DraftSessions, draft.Id);
        Assert.False(raw.Contains("DateOfBirth"));
        Assert.False(raw.Contains("PersonalEmail"));
        Assert.False(raw.Contains("MobilePhone"));
        Assert.DoesNotContain("yapay@example.test", raw.ToJson(), StringComparison.Ordinal);
        Assert.DoesNotContain("555 000", raw.ToJson(), StringComparison.Ordinal);

        // The store hands the record out unopened: a state change does not need the keys.
        var loaded = await repository.GetByIdAsync(draft.TenantId, draft.Id, CancellationToken.None);
        Assert.Null(loaded!.DateOfBirth);
        Assert.Equal(values, _protector.Open(record, loaded.Protected));
    }

    /// <summary>The shape the service wrote before this change, with every field it no longer knows.</summary>
    [Fact]
    public async Task Older_draft_with_fields_the_class_no_longer_knows_is_still_readable()
    {
        await using var provider = Provider();
        using var scope = provider.CreateScope();
        var (tenant, id) = (Guid.NewGuid(), Guid.NewGuid());
        await Raw(HcmCollections.DraftSessions).InsertOneAsync(new BsonDocument
        {
            { "_id", id.ToString("D") },
            { "TenantId", tenant.ToString("D") },
            { "DraftSchemaVersion", "employee-create-wizard.v1" },
            { "CurrentStep", "draft" },
            { "Steps", new BsonDocument("profile", new BsonDocument("StepCode", "profile")) },
            { "StepStatuses", new BsonDocument("draft", "created") },
            { "ReviewState", "not_reviewed" },
            { "ReviewBlockingReasons", new BsonArray() },
            { "CreateIdempotencyKeyHash", "older" },
            { "OperationIdempotencyKeyHashes", new BsonArray { "older" } },
            { "ExpiresAt", new BsonArray { 638000000000000000L, 0 } },
            { "CreatedAt", new BsonArray { 638000000000000000L, 0 } },
            { "UpdatedAt", new BsonArray { 638000000000000000L, 0 } },
            { "Version", 3 },
            { "ETag", "\"3\"" },
            { "IsDeleted", false },
            { "DeletedAt", BsonNull.Value }
        });

        var loaded = await scope.ServiceProvider.GetRequiredService<IEmployeeDraftSessionRepository>()
            .GetByIdAsync(tenant, id, CancellationToken.None);

        Assert.NotNull(loaded);
        Assert.Equal(Guid.Empty, loaded.OwnerUserId);
        Assert.Equal("\"3\"", loaded.ETag);
    }

    private static Task AddAsync(IServiceScope scope, EmployeeDraftSession draft)
        => scope.ServiceProvider.GetRequiredService<IHcmUnitOfWork>().ExecuteAsync(
            async (_, token) =>
            {
                await scope.ServiceProvider.GetRequiredService<IEmployeeDraftSessionRepository>().AddAsync(draft, token);
                return true;
            },
            CancellationToken.None);

    private ServiceProvider Provider()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:ConnectionString"] = mongo.ConnectionString,
                ["Mongo:DatabaseName"] = "hcm_class_maps"
            })
            .Build();
        return new ServiceCollection().AddPersistence(configuration).BuildServiceProvider();
    }

    private IMongoCollection<BsonDocument> Raw(string collection)
        => mongo.Client.GetDatabase("hcm_class_maps").GetCollection<BsonDocument>(collection);

    private async Task<BsonDocument> RawAsync(string collection, Guid id)
        => await Raw(collection).Find(new BsonDocument("_id", id.ToString("D"))).SingleAsync();
}
