using System.Net;
using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.CentralAudit;

/// <summary>AC-2 — a record, its history and its audit row are stored together or not at all.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class TransactionAtomicityTests(HcmReplicaSetFixture mongo)
{
    private const string Database = "hcm_atomicity";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task When_the_audit_row_cannot_be_written_nothing_is(bool refusalsFailToo)
    {
        await using var working = new HcmApiFactory(mongo.ConnectionString, Database);
        await using var failing = new HcmApiFactory(mongo.ConnectionString, Database)
            .WithServices(services => services.AddScoped<ICentralAuditOutboxStore>(provider =>
                new FailingOutboxStore(provider.GetRequiredService<IMongoDatabase>(), refusalsFailToo)));
        var database = mongo.Client.GetDatabase(Database);
        var (tenant, user) = (Guid.NewGuid(), Guid.NewGuid());

        var create = await failing.Caller(tenant, user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission)
            .SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" });

        AssertUnexpected(create);
        Assert.Equal(0, await database.CountAsync(HcmCollections.DraftSessions, tenant));
        Assert.Equal(0, await database.CountAsync(HcmCollections.ChangeHistory, tenant));
        var rows = await database.AuditRowsAsync(tenant);
        Assert.DoesNotContain(rows, row => row.IsSuccess());
        Assert.Equal(refusalsFailToo ? 0 : 1, rows.Count);
        Assert.All(rows, row => row.AssertRefusal("hcm.employee-draft.created", "Failed", "HCM_UNEXPECTED"));

        // The same for a change of a draft that is there.
        var (id, etag) = await working.Caller(tenant, user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).OpenAsync();
        var before = await database.DocumentAsync(HcmCollections.DraftSessions, id);
        AssertUnexpected(await failing.Caller(tenant, user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission)
            .PatchAsync(id, etag, new { idempotencyKey = "p", legalFirstName = "Yapay" }));
        Assert.Equal(before, await database.DocumentAsync(HcmCollections.DraftSessions, id));
        Assert.Equal(1, await database.CountAsync(HcmCollections.ChangeHistory, tenant));
        Assert.Single(await database.AuditRowsAsync(tenant), row => row.IsSuccess());
    }

    private static void AssertUnexpected(HcmResult answer)
    {
        Assert.Equal(HttpStatusCode.InternalServerError, answer.Status);
        Assert.Equal(["HCM_UNEXPECTED"], answer.Errors);
    }
}
