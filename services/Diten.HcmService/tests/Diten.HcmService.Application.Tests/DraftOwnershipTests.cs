using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>AC-6 — a draft is read and edited only by the user who opened it.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftOwnershipTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_draft_ownership";

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);

    [Fact]
    public async Task Another_user_of_the_tenant_with_the_permission_cannot_read_or_edit()
    {
        var tenant = Guid.NewGuid();
        var owner = _service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var other = _service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await owner.OpenAsync();
        var saved = await owner.PatchAsync(id, etag, new { idempotencyKey = "p1", dateOfBirth = "1990-03-12" });
        Assert.Equal(HttpStatusCode.OK, saved.Status);
        var current = saved.Data.GetProperty("eTag").GetString();

        var read = await other.GetAsync(HcmDrafts.PathOf(id));
        var edit = await other.PatchAsync(id, current, new { idempotencyKey = "p2", legalFirstName = "Yapay" });
        var missing = await other.GetAsync(HcmDrafts.PathOf(Guid.NewGuid()));

        Assert.Equal(HttpStatusCode.NotFound, read.Status);
        Assert.Equal(HttpStatusCode.NotFound, edit.Status);
        Assert.Equal(missing.Body, read.Body);
        Assert.Equal(missing.Body, edit.Body);

        var own = await owner.GetAsync(HcmDrafts.PathOf(id));
        Assert.Equal(HttpStatusCode.OK, own.Status);
        Assert.Equal("1990-03-12", own.Data.GetProperty("dateOfBirth").GetString());
        Assert.Equal(2, own.Data.GetProperty("version").GetInt32());
    }

    [Fact]
    public async Task The_same_key_of_two_users_opens_two_drafts()
    {
        var tenant = Guid.NewGuid();
        var first = await _service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).OpenAsync("same");
        var second = await _service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).OpenAsync("same");

        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, await mongo.Client.GetDatabase(Database).CountAsync(HcmCollections.DraftSessions, tenant));
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();
}
