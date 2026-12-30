using System.Net;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.Startup;

/// <summary>AC-79 — drafts from before the owner field do not stop the index, stay closed to everyone and are not converted.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class StartupLegacyRecordsTests(HcmReplicaSetFixture mongo)
{
    [Fact]
    public async Task Two_older_drafts_with_the_same_key_stay_and_a_new_draft_with_that_key_opens_once()
    {
        const string name = "hcm_legacy_drafts";
        var database = mongo.Client.GetDatabase(name);
        var tenant = Guid.NewGuid();
        var keyHash = IdempotencyKeyHash.Compute("same-key");
        BsonDocument[] older = [OlderDraft(tenant, keyHash), OlderDraft(tenant, keyHash)];
        await database.GetCollection<BsonDocument>(HcmCollections.DraftSessions).InsertManyAsync(older);
        await database.GetCollection<BsonDocument>(HcmCollections.Employees).InsertOneAsync(new BsonDocument
        {
            { "_id", Guid.NewGuid().ToString("D") },
            { "TenantId", tenant.ToString("D") },
            { "EmployeeNumber", "E-1" },
            { "DateOfBirth", BsonNull.Value },
            { "PersonalEmail", BsonNull.Value },
            { "Phone", BsonNull.Value },
            { "IsDeleted", false }
        });

        await using var service = new HcmApiFactory(mongo.ConnectionString, name);
        var caller = service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);

        foreach (var draft in older)
        {
            var id = Guid.Parse(draft["_id"].AsString);
            Assert.Equal(HttpStatusCode.NotFound, (await caller.GetAsync(HcmDrafts.PathOf(id))).Status);
            Assert.Equal(HttpStatusCode.NotFound, (await caller.PatchAsync(id, "\"1\"", new { idempotencyKey = "p", legalFirstName = "Yapay" })).Status);
        }

        var first = await caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "same-key" });
        var second = await caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "same-key" });

        Assert.Equal(HttpStatusCode.Created, first.Status);
        Assert.Equal(HttpStatusCode.OK, second.Status);
        Assert.Equal(first.Data.GetProperty("draftSessionId").GetGuid(), second.Data.GetProperty("draftSessionId").GetGuid());
        Assert.Equal(3, await database.CountAsync(HcmCollections.DraftSessions, tenant));
        foreach (var draft in older)
        {
            Assert.Equal(draft, await database.DocumentAsync(HcmCollections.DraftSessions, Guid.Parse(draft["_id"].AsString)));
        }
    }

    private static BsonDocument OlderDraft(Guid tenant, string keyHash)
        => new()
        {
            { "_id", Guid.NewGuid().ToString("D") },
            { "TenantId", tenant.ToString("D") },
            { "DraftSchemaVersion", "employee-create-wizard.v1" },
            { "CurrentStep", "draft" },
            { "Steps", new BsonDocument() },
            { "CreateIdempotencyKeyHash", keyHash },
            { "OperationIdempotencyKeyHashes", new BsonArray { keyHash } },
            { "Version", 1 },
            { "ETag", "\"1\"" },
            { "IsDeleted", false }
        };
}
