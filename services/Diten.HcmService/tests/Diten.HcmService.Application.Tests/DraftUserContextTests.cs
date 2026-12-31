using System.Net;
using System.Security.Claims;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>Ek-4 — the owner is the user of the signed token, and a token that names no usable user opens nothing.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftUserContextTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_draft_user";

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);
    private readonly Guid _tenant = Guid.NewGuid();

    [Fact]
    public async Task The_owner_is_the_subject_of_the_token()
    {
        var user = Guid.NewGuid();
        var (id, _) = await _service.Caller(_tenant, user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).OpenAsync();

        var stored = await Db.DocumentAsync(HcmCollections.DraftSessions, id);
        Assert.Equal(user.ToString("D"), stored!["OwnerUserId"].AsString);
        Assert.Equal(user.ToString("D"), stored["CreatedBy"].AsString);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task A_token_without_a_usable_user_is_refused_on_every_draft_endpoint(string? subject)
    {
        var (id, etag) = await _service.Caller(_tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).OpenAsync();
        List<Claim> claims =
        [
            new("tenant_id", _tenant.ToString("D")),
            new("permission", HcmDrafts.DraftPermission),
            new("permission", HcmDrafts.WidePermission)
        ];
        if (subject is not null)
        {
            claims.Add(new Claim("sub", subject));
        }

        var caller = new HcmCaller(_service.CreateClient(), HcmTestToken.Create(_service.SigningKey, claims));

        HcmResult[] answers =
        [
            await caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" }),
            await caller.PatchAsync(id, etag, new { idempotencyKey = "p", legalFirstName = "Yapay" }),
            await caller.GetAsync(HcmDrafts.PathOf(id))
        ];

        Assert.All(answers, answer =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, answer.Status);
            Assert.False(answer.Json.GetProperty("isSuccessful").GetBoolean());
        });
        Assert.Equal(1, await Db.CountAsync(HcmCollections.DraftSessions, _tenant));
        Assert.Single(await Db.AuditRowsAsync(_tenant));
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);
}
