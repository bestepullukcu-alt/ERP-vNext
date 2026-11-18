using Diten.InventoryService.Persistence.WavePlanning;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-3 — the exception queue's collection (pack §4.4, §4.6): its two indexes exist on the real host's database, and the detection
/// key is unique per tenant + company at the STORE (the rule "the same exception is never opened twice" does not rest on a read-then-write).
/// </summary>
public sealed class WaveExceptionStoreTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveExceptionStoreTests(WaveApiFactory factory) => _factory = factory;

    private static BsonDocument Row(Guid tenant, Guid company, string subjectKey) => new()
    {
        ["_id"] = Guid.NewGuid().ToString("D"), ["TenantId"] = tenant.ToString("D"), ["LegalEntityId"] = company.ToString("D"), ["SubjectKey"] = subjectKey
    };

    [Fact]
    public void The_queue_has_the_two_indexes_of_the_pack_and_the_subject_index_is_declared_unique()
    {
        _ = _factory.Services;      // the host first: the index gate has run
        var indexes = _factory.Collection(WaveCollections.Exceptions).Indexes.List().ToList();

        var subject = Assert.Single(indexes, i => i["name"].AsString == WaveIndexConfiguration.ExceptionSubjectIndex);
        Assert.True(subject["unique"].AsBoolean);
        Assert.Equal(["TenantId", "LegalEntityId", "SubjectKey"], subject["key"].AsBsonDocument.Names);
        var queue = Assert.Single(indexes, i => i["name"].AsString == WaveIndexConfiguration.ExceptionQueueIndex);
        Assert.False(queue.Contains("unique"));
        Assert.Equal(["TenantId", "LegalEntityId", "WarehouseId", "Status", "DetectedAt"], queue["key"].AsBsonDocument.Names);
        Assert.Contains(WaveIndexConfiguration.ExceptionSubjectIndex, WaveIndexConfiguration.UniqueIndexes);
        Assert.DoesNotContain(WaveIndexConfiguration.ExceptionQueueIndex, WaveIndexConfiguration.UniqueIndexes);
        Assert.Contains(WaveCollections.Exceptions, WaveCollections.All);
    }

    [Fact]
    public void The_same_detection_key_is_stored_once_per_tenant_and_company()
    {
        _ = _factory.Services;
        var rows = _factory.Collection(WaveCollections.Exceptions);
        var (tenant, company, other) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var key = $"CutoffMissed:{Guid.NewGuid():D}";
        try
        {
            rows.InsertOne(Row(tenant, company, key));

            var twice = Assert.Throws<MongoWriteException>(() => rows.InsertOne(Row(tenant, company, key)));
            Assert.Equal(ServerErrorCategory.DuplicateKey, twice.WriteError.Category);
            Assert.Contains(WaveIndexConfiguration.ExceptionSubjectIndex, twice.WriteError.Message, StringComparison.Ordinal);

            rows.InsertOne(Row(tenant, other, key));                 // another company of the tenant: its own row
            rows.InsertOne(Row(other, company, key));                // another tenant: its own row
            rows.InsertOne(Row(tenant, company, key + ":2"));        // another subject: its own row
            Assert.Equal(4, rows.CountDocuments(new BsonDocument("SubjectKey", new BsonDocument("$in", new BsonArray { key, key + ":2" }))));
        }
        finally
        {
            rows.DeleteMany(new BsonDocument("SubjectKey", new BsonDocument("$in", new BsonArray { key, key + ":2" })));
        }
    }
}
