using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>Ek-11 and Ek-12 — which characters a name and a submission key may not hold.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftTextRuleTests(HcmReplicaSetFixture mongo)
{
    private static readonly char[] Turning =
        ['\u061C', '\u200E', '\u200F', '\u202A', '\u202B', '\u202C', '\u202D', '\u202E', '\u2066', '\u2067', '\u2068', '\u2069'];

    private static readonly string[] NameFields = ["legalFirstName", "legalMiddleName", "legalLastName"];

    [Fact]
    public async Task A_name_cannot_hold_a_character_that_turns_the_writing_direction()
    {
        await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_name_characters");
        var caller = service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await caller.OpenAsync();

        foreach (var field in NameFields)
        {
            foreach (var character in Turning)
            {
                var body = new Dictionary<string, object> { ["idempotencyKey"] = $"{field}-{(int)character}", [field] = $"Ya{character}pay" };
                var refused = await caller.PatchAsync(id, etag, body);
                Assert.True(refused.Status == HttpStatusCode.BadRequest, $"{field} U+{(int)character:X4}: {refused.Status}");
            }
        }

        var read = await caller.GetAsync(HcmDrafts.PathOf(id));
        Assert.Equal(1, read.Data.GetProperty("version").GetInt32());
        Assert.Equal(etag, read.Data.GetProperty("eTag").GetString());
    }

    [Fact]
    public async Task A_name_keeps_the_joiners_it_is_written_with()
    {
        await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_name_joiners");
        var caller = service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await caller.OpenAsync();
        const string name = "می\u200Cخ\u200Dو";

        var saved = await caller.PatchAsync(id, etag, new { idempotencyKey = "joiners", legalFirstName = name, legalMiddleName = name, legalLastName = name });

        Assert.Equal(HttpStatusCode.OK, saved.Status);
        var read = await caller.GetAsync(HcmDrafts.PathOf(id));
        foreach (var field in NameFields)
        {
            Assert.Equal(name, read.Data.GetProperty(field).GetString());
        }
    }

    [Fact]
    public async Task A_submission_key_with_a_control_character_is_refused()
    {
        await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_submit_key");
        var tenant = Guid.NewGuid();
        var caller = service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission, HcmDrafts.SubmitPermission);
        var (id, etag) = await caller.OpenAsync();
        var db = mongo.Client.GetDatabase("hcm_submit_key");
        var before = await db.DocumentAsync(HcmCollections.DraftSessions, id);

        var refused = await caller.SendAsync(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/submit", new { idempotencyKey = "send\nnow" }, etag);
        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal(before, await db.DocumentAsync(HcmCollections.DraftSessions, id));

        // A clean key gets the answer it gets today.
        var today = await caller.SendAsync(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/submit", new { idempotencyKey = "send" }, etag);
        Assert.Equal(HttpStatusCode.Conflict, today.Status);
        Assert.Contains("mod0251_lifecycle_activation_not_enabled", today.Body, StringComparison.Ordinal);
    }
}
