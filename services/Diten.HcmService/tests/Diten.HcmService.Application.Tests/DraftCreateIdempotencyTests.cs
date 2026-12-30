using System.Net;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>AC-5 — a double click opens one draft, also when both requests are inside the service at the same moment.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftCreateIdempotencyTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_create_idempotency";

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);

    [Fact]
    public async Task Concurrent_requests_with_one_key_open_one_draft_with_one_history_row()
    {
        // The race is repeated: one round can be won before the other request has even started.
        for (var round = 0; round < 10; round++)
        {
            var tenant = Guid.NewGuid();
            var caller = _service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);

            var answers = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ =>
                caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "double-click" })));

            Assert.All(answers, answer => Assert.True(answer.Json.GetProperty("isSuccessful").GetBoolean(), answer.Body));
            Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Created], answers.Select(answer => answer.Status).Order());
            Assert.Single(answers.Select(answer => answer.Data.GetProperty("draftSessionId").GetGuid()).Distinct());
            Assert.Equal(1, await Db.CountAsync(HcmCollections.DraftSessions, tenant));
            Assert.Equal(1, await Db.CountAsync(HcmCollections.ChangeHistory, tenant));
            Assert.Single(await Db.AuditRowsAsync(tenant));
        }
    }

    [Fact]
    public async Task Only_the_digest_of_the_key_is_stored_and_an_edit_may_use_the_same_key()
    {
        var caller = _service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await caller.OpenAsync("one-and-the-same");

        var stored = (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!;
        Assert.Equal(IdempotencyKeyHash.Compute("one-and-the-same"), stored["CreateIdempotencyKeyHash"].AsString);
        Assert.DoesNotContain("one-and-the-same", stored.ToString(), StringComparison.Ordinal);

        var edited = await caller.PatchAsync(id, etag, new { idempotencyKey = "one-and-the-same", legalFirstName = "Yapay" });
        Assert.Equal("Yapay", edited.Data.GetProperty("legalFirstName").GetString());
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);
}
