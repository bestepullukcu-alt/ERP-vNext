using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>AC-77 — submitting is refused by the command itself, and a request in the wrong form is 400 in our own form.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftSubmitTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_draft_submit";

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);
    private readonly Guid _tenant = Guid.NewGuid();

    [Fact]
    public async Task A_valid_submission_is_409_and_changes_nothing()
    {
        var caller = Caller();
        var (id, etag) = await caller.OpenAsync();
        var before = await Db.DocumentAsync(HcmCollections.DraftSessions, id);

        var answer = await caller.SendAsync(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/submit", new { idempotencyKey = "s" }, etag);

        Assert.Equal(HttpStatusCode.Conflict, answer.Status);
        Assert.Equal(["mod0251_lifecycle_activation_not_enabled"], answer.Errors);
        Assert.Equal(before, await Db.DocumentAsync(HcmCollections.DraftSessions, id));
        Assert.Equal(1, await Db.CountAsync(HcmCollections.ChangeHistory, _tenant));
    }

    public static TheoryData<string, string, string?> WrongForms => new()
    {
        { "submit", """{"idempotencyKey":"s"}""", null },
        { "submit", """{"idempotencyKey":""}""", "\"1\"" },
        { "submit", """{"eTag":"x"}""", "\"1\"" },
        { "submit", """{"idempotencyKey": GİZLİ""", "\"1\"" },
        { "submit", "", "\"1\"" },
        { "edit", """{"idempotencyKey":"p","dateOfBirth":"GİZLİ"}""", "\"1\"" },
        { "edit", """{"idempotencyKey":"p","legalEntityId":"GİZLİ"}""", "\"1\"" },
        { "edit", """{"idempotencyKey":"p","legalFirstName":"Yapay"}""", null },
        { "edit", """{"idempotencyKey":"p","workEmail":"GİZLİ"}""", "\"1\"" },
        { "edit", """{"idempotencyKey":"p","mobilePhone":"GİZLİ"}""", "\"1\"" },
        { "edit", """{"idempotencyKey":"p","workerType":"GİZLİ"}""", "\"1\"" },
        { "open", "{}", null },
        { "open", "GİZLİ", null }
    };

    [Theory]
    [MemberData(nameof(WrongForms))]
    public async Task A_request_in_the_wrong_form_is_400_in_our_own_form(string action, string body, string? ifMatch)
    {
        var caller = Caller();
        var (id, _) = await caller.OpenAsync();

        var answer = action switch
        {
            "submit" => await caller.SendAsync(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/submit", body, ifMatch),
            "edit" => await caller.SendAsync(HttpMethod.Patch, HcmDrafts.PathOf(id), body, ifMatch),
            _ => await caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, body)
        };

        Assert.True(answer.Status == HttpStatusCode.BadRequest, answer.Body);
        Assert.Equal("application/json", answer.MediaType);
        Assert.False(answer.Json.GetProperty("isSuccessful").GetBoolean());
        Assert.NotEmpty(answer.Errors);
        foreach (var foreign in new[] { "GİZLİ", "traceId", "JSON", "$.", "LineNumber", "System.", "tools.ietf.org" })
        {
            Assert.DoesNotContain(foreign, answer.Body, StringComparison.OrdinalIgnoreCase);
        }

        Assert.DoesNotContain("GİZLİ", _service.Logs.Text, StringComparison.Ordinal);
        Assert.Single(await Db.AuditRowsAsync(_tenant));
        Assert.Equal(1, await Db.CountAsync(HcmCollections.DraftSessions, _tenant));
        Assert.Equal(1, await Db.CountAsync(HcmCollections.ChangeHistory, _tenant));
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private HcmCaller Caller() => _service.Caller(_tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission, HcmDrafts.SubmitPermission);
}
