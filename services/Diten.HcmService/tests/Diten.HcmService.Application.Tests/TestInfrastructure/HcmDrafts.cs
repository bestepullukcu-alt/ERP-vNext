using System.Net;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>The draft endpoints as a caller uses them, and the stored draft as a raw document.</summary>
internal static class HcmDrafts
{
    public const string Path = "/api/v1/hcm/employees/drafts";
    public const string DraftPermission = "mod0251.employee.create_draft";
    public const string SubmitPermission = "mod0251.employee.submit";
    public const string WidePermission = "mod0251.employee.read-tenant-wide";

    public static string PathOf(Guid draftSessionId) => $"{Path}/{draftSessionId:D}";

    /// <summary>Opens a draft and returns its id and its ETag.</summary>
    public static async Task<(Guid Id, string ETag)> OpenAsync(this HcmCaller caller, string idempotencyKey = "open")
    {
        var created = await caller.SendAsync(HttpMethod.Post, Path, new { idempotencyKey });
        Assert.True(created.Status == HttpStatusCode.Created, $"{created.Status}: {created.Body}");
        return (created.Data.GetProperty("draftSessionId").GetGuid(), created.Data.GetProperty("eTag").GetString()!);
    }

    public static Task<HcmResult> PatchAsync(this HcmCaller caller, Guid draftSessionId, string? ifMatch, object body)
        => caller.SendAsync(HttpMethod.Patch, PathOf(draftSessionId), body, ifMatch);

    /// <summary>The raw document of one record; nothing when it is not there.</summary>
    public static async Task<BsonDocument?> DocumentAsync(this IMongoDatabase database, string collection, Guid id)
        => await database.GetCollection<BsonDocument>(collection)
            .Find(new BsonDocument("_id", id.ToString("D")))
            .FirstOrDefaultAsync();

    /// <summary>How many records of one tenant a collection holds.</summary>
    public static Task<long> CountAsync(this IMongoDatabase database, string collection, Guid tenantId)
        => database.GetCollection<BsonDocument>(collection)
            .CountDocumentsAsync(new BsonDocument("TenantId", tenantId.ToString("D")));
}
