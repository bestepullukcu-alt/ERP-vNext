using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.Tenancy;

/// <summary>AC-1 — the tenant comes from the signed token, and nothing of another tenant can be reached.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class TenantResolutionHttpTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_tenant_resolution";

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();

    [Fact]
    public async Task A_header_that_contradicts_the_token_is_refused_as_problem_json()
    {
        var answer = await Caller(_tenant).SendAsync(
            HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" }, headerTenant: Guid.NewGuid());

        Assert.Equal(HttpStatusCode.BadRequest, answer.Status);
        Assert.Equal("application/problem+json", answer.MediaType);
        Assert.Equal(0, await Db.CountAsync(HcmCollections.DraftSessions, _tenant));
    }

    [Theory]
    [InlineData("not-a-tenant")]
    [InlineData("{own}", "{other}")]
    [InlineData("{own}", "not-a-tenant")]
    [InlineData("{own},{other}")]
    public async Task A_header_that_does_not_name_only_the_tenant_of_the_token_is_refused(params string[] header)
    {
        var values = header
            .Select(value => value.Replace("{own}", _tenant.ToString("D")).Replace("{other}", Guid.NewGuid().ToString("D")))
            .ToArray();

        var answer = await Caller(_tenant).SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" }, headerTenants: values);

        Assert.True(answer.Status == HttpStatusCode.BadRequest, answer.Body);
        Assert.Equal("application/problem+json", answer.MediaType);
        Assert.Equal(0, await Db.CountAsync(HcmCollections.DraftSessions, _tenant));
    }

    [Fact]
    public async Task A_header_that_names_the_tenant_of_the_token_is_accepted()
    {
        var answer = await Caller(_tenant).SendAsync(
            HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" }, headerTenant: _tenant);

        Assert.True(answer.Status == HttpStatusCode.Created, answer.Body);
    }

    [Fact]
    public async Task Without_a_header_the_token_names_the_tenant()
    {
        var (id, _) = await Caller(_tenant).OpenAsync();

        Assert.Equal(_tenant.ToString("D"), (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!["TenantId"].AsString);
    }

    [Fact]
    public async Task A_header_alone_names_no_tenant()
    {
        var token = HcmTestToken.Create(_service.SigningKey,
        [
            new("sub", _user.ToString("D")),
            new("permission", HcmDrafts.DraftPermission),
            new("permission", HcmDrafts.WidePermission),
            new("permission", "mod0251.employee.search"),
            new("permission", "mod0251.employee.read-tenant-wide")
        ]);
        var caller = new HcmCaller(_service.CreateClient(), token);

        var draft = await caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" }, headerTenant: _tenant);
        var list = await caller.GetAsync("/api/v1/hcm/employees", _tenant);

        Assert.Equal(HttpStatusCode.BadRequest, draft.Status);
        Assert.False(draft.Json.GetProperty("isSuccessful").GetBoolean());
        Assert.Equal(HttpStatusCode.BadRequest, list.Status);
        Assert.Equal(0, await Db.CountAsync(HcmCollections.DraftSessions, _tenant));
    }

    /// <summary>The caller is the same user in both tenants; otherwise the ownership check would hide a missing tenant filter.</summary>
    [Fact]
    public async Task A_draft_of_another_tenant_is_not_found_even_for_the_same_user()
    {
        var (id, etag) = await Caller(Guid.NewGuid()).OpenAsync();
        var stranger = Caller(_tenant);

        var read = await stranger.GetAsync(HcmDrafts.PathOf(id));
        var edit = await stranger.PatchAsync(id, etag, new { idempotencyKey = "p", legalFirstName = "Yapay" });
        var missing = await stranger.GetAsync(HcmDrafts.PathOf(Guid.NewGuid()));

        Assert.Equal(HttpStatusCode.NotFound, read.Status);
        Assert.Equal(HttpStatusCode.NotFound, edit.Status);
        Assert.Equal(missing.Body, read.Body);
        Assert.Equal(1, (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!["Version"].AsInt32);
    }

    [Fact]
    public async Task An_employee_of_another_tenant_is_not_found()
    {
        var (owner, employee) = (Guid.NewGuid(), Guid.NewGuid());
        await Db.GetCollection<BsonDocument>(HcmCollections.Employees).InsertOneAsync(new BsonDocument
        {
            { "_id", employee.ToString("D") },
            { "TenantId", owner.ToString("D") },
            { "PersonId", Guid.NewGuid().ToString("D") },
            { "EmployeeNumber", "E-1" },
            { "LegalFirstName", "Yapay" },
            { "LegalLastName", "Kişi" },
            { "IsDeleted", false },
            { "Version", 1 }
        });

        Assert.Equal(HttpStatusCode.OK, (await Caller(owner).GetAsync($"/api/v1/hcm/employees/{employee:D}")).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await Caller(_tenant).GetAsync($"/api/v1/hcm/employees/{employee:D}")).Status);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private HcmCaller Caller(Guid tenant)
        => _service.Caller(tenant, _user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission, "mod0251.employee.search", "mod0251.employee.view",
            "mod0251.employee.read-tenant-wide");
}
