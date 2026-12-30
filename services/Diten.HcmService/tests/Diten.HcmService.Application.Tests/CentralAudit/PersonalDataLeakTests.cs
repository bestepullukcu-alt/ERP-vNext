using System.Net;
using System.Security.Claims;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.CentralAudit;

/// <summary>AC-4 — neither the audit rows nor the log hold anything about the person, on success or on refusal.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class PersonalDataLeakTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_personal_data";

    private static readonly Dictionary<string, object?> Person = new()
    {
        ["legalFirstName"] = "Yapayad",
        ["legalLastName"] = "Yapaysoyad",
        ["preferredName"] = "Yapaykısa",
        ["dateOfBirth"] = "1987-11-23",
        ["workEmail"] = "yapay.is@example.test",
        ["personalEmail"] = "yapay.ozel@example.test",
        ["mobilePhone"] = "+90 555 010 20 30"
    };

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);
    private readonly Guid _tenant = Guid.NewGuid();

    [Fact]
    public async Task Rows_and_log_of_successes_and_refusals_hold_no_value()
    {
        var caller = _service.Caller(_tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission, HcmDrafts.SubmitPermission);
        var (id, etag) = await caller.OpenAsync("gizli-anahtar");
        Dictionary<string, object?> Body(string key) => new(Person) { ["idempotencyKey"] = key };

        var saved = await caller.PatchAsync(id, etag, Body("gizli-anahtar-2"));
        Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);
        Assert.Equal(HttpStatusCode.Conflict, (await caller.PatchAsync(id, etag, Body("gizli-anahtar-3"))).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await _service.Caller(_tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).PatchAsync(id, etag, Body("p"))).Status);
        Assert.Equal(HttpStatusCode.Conflict, (await caller.SendAsync(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/submit", new { idempotencyKey = "s" }, etag)).Status);

        var rows = await Db.AuditRowsAsync(_tenant);
        Assert.Equal(5, rows.Count);
        Assert.All(rows, row => Assert.StartsWith("hcm.employee-draft.", row["EventName"].AsString, StringComparison.Ordinal));
        AssertHoldsNoValue(string.Join('\n', rows.Select(row => row.ToJson())));
        AssertHoldsNoValue(_service.Logs.Text);
    }

    [Fact]
    public async Task A_name_that_was_searched_is_not_in_the_log()
    {
        var answer = await _service.Caller(_tenant, null, "mod0251.employee.search", "mod0251.employee.read-tenant-wide").GetAsync("/api/v1/hcm/employees?search=Yapayad");

        Assert.Equal(HttpStatusCode.OK, answer.Status);
        AssertHoldsNoValue(_service.Logs.Text);
    }

    [Fact]
    public async Task The_name_in_the_token_does_not_become_the_name_of_the_actor()
    {
        var user = Guid.NewGuid();
        var caller = new HcmCaller(_service.CreateClient(), HcmTestToken.Create(_service.SigningKey,
        [
            new Claim("sub", user.ToString("D")),
            new Claim("tenant_id", _tenant.ToString("D")),
            new Claim("name", "Yapayad Yapaysoyad"),
            new Claim("given_name", "Yapayad"),
            new Claim("family_name", "Yapaysoyad"),
            new Claim("permission", HcmDrafts.DraftPermission),
            new Claim("permission", HcmDrafts.WidePermission)
        ]));

        await caller.OpenAsync();

        var row = Assert.Single(await Db.AuditRowsAsync(_tenant));
        Assert.Equal(user.ToString("D"), row["ActorId"].AsString);
        Assert.True(!row.TryGetValue("ActorDisplayName", out var name) || name.IsBsonNull);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private static void AssertHoldsNoValue(string text)
    {
        foreach (var value in Person.Values.Cast<string>().Append("gizli-anahtar"))
        {
            Assert.DoesNotContain(value, text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(Uri.EscapeDataString(value), text, StringComparison.OrdinalIgnoreCase);
        }
    }
}
