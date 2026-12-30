using Diten.BuildingBlocks.CentralAudit;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>The central audit rows of one tenant as raw documents.</summary>
internal static class HcmOutbox
{
    /// <summary>The order the documents were stored in. Not their time: the clock of a virtual machine can be set back between two.</summary>
    public static BsonDocument InsertOrder => new("$natural", 1);

    public static async Task<List<BsonDocument>> AuditRowsAsync(this IMongoDatabase database, Guid tenantId)
        => await database.GetCollection<BsonDocument>(CentralAuditOutboxRecord.CollectionName)
            .Find(new BsonDocument("TenantId", tenantId.ToString("D")))
            .Sort(InsertOrder)
            .ToListAsync();

    /// <summary>One row says that the command of this name was refused or failed, and why.</summary>
    public static void AssertRefusal(this BsonDocument row, string eventName, string outcome, string reason)
    {
        Assert.Equal(eventName, row["EventName"].AsString);
        Assert.Equal(outcome, row["Outcome"].AsString);
        Assert.Equal(reason, row["FailureReason"].AsString);
        Assert.True(row["EntityId"].IsBsonNull);
    }

    public static bool IsSuccess(this BsonDocument row) => !row.TryGetValue("Outcome", out var outcome) || outcome.IsBsonNull;
}
