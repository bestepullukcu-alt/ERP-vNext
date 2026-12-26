using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-24, AC-90 and Ek-6, Ek-10 — cancelling a draft, by its owner and by the owner of the process.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftCancelTests(HcmReplicaSetFixture mongo)
{
    private const string CancelAny = "mod0251.employee.cancel-any-draft";
    private const string View = "mod0251.employee.view";
    private const string Why = "Yanlış kişi için açıldı";
    private const string Mine = "benim.adresim@example.test";
    private static readonly string[] Owner = [HcmDrafts.DraftPermission, Wide];
    private static readonly string[] ProcessOwner = [CancelAny, Wide];

    /// <summary>A caller whose token carries an e-mail under the name the token service writes, or none.</summary>
    private static HcmCaller As(RegistryWorld world, string[] permissions, Guid? user = null, string? email = Mine)
    {
        var claims = new List<Claim>
        {
            new("sub", (user ?? world.User).ToString("D")),
            new("tenant_id", world.Tenant.ToString("D"))
        };
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));
        if (email is not null)
        {
            claims.Add(new Claim("email", email));
        }

        return new HcmCaller(world.Service.CreateClient(), HcmTestToken.Create(world.Service.SigningKey, claims));
    }

    private static Task<HcmResult> CancelAsync(HcmCaller caller, Guid draftId, string? eTag, string? reason = Why, string key = "cancel", bool any = false)
        => caller.SendAsync(
            HttpMethod.Post,
            $"{HcmDrafts.PathOf(draftId)}/{(any ? "cancel-any" : "cancel")}",
            new { idempotencyKey = key, reason },
            eTag);

    private static string Code(HcmResult result)
    {
        using var body = JsonDocument.Parse(result.Body);
        return body.RootElement.GetProperty("errors")[0].GetString()!;
    }

    private static Task<BsonDocument> StoredAsync(RegistryWorld world, Guid draftId) => world.RawAsync(HcmCollections.DraftSessions, draftId);

    private static async Task<List<BsonDocument>> CancelRowsAsync(RegistryWorld world)
        => await world.Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory)
            .Find(new BsonDocument("EventCode", "hcm.employee-draft.cancelled")).ToListAsync();

    private static async Task<(BsonDocument Draft, int Rows, int Audit)> StateAsync(RegistryWorld world, Guid draftId)
        => (await StoredAsync(world, draftId),
            (await CancelRowsAsync(world)).Count,
            (await world.Db.AuditRowsAsync(world.Tenant)).Count(row => row.IsSuccess() && row["EventName"].AsString == "hcm.employee-draft.cancelled"));

    [Fact]
    public async Task The_owner_cancels_with_a_reason_that_reaches_the_history_and_not_the_audit_record()
    {
        await using var world = new RegistryWorld(mongo, "hcm_can_own");
        var draft = await world.AddDraftAsync("Yapay", "Aday");

        var cancelled = await CancelAsync(As(world, Owner), draft.Id, draft.ETag, $"  {Why}  ");

        Assert.True(cancelled.Status == HttpStatusCode.OK, $"{cancelled.Status}: {cancelled.Body}");
        Assert.Equal("Cancelled", cancelled.Data.GetProperty("requestStatus").GetString());
        var stored = await StoredAsync(world, draft.Id);
        Assert.Equal("Cancelled", stored["RequestStatus"].AsString);
        Assert.False(stored["IsOpen"].AsBoolean);
        Assert.False(stored["IsDeleted"].AsBoolean);
        Assert.Equal(cancelled.Data.GetProperty("eTag").GetString(), $"\"{stored["Version"].AsInt32}\"");
        var row = Assert.Single(await CancelRowsAsync(world));
        Assert.Equal(Why, row["ReasonText"].AsString);
        var change = Assert.Single(row["Changes"].AsBsonArray);
        Assert.Equal(("RequestStatus", "Draft", "Cancelled"), (change["Field"].AsString, change["OldValue"].AsString, change["NewValue"].AsString));
        var audit = Assert.Single(await world.Db.AuditRowsAsync(world.Tenant), r => r["EventName"].AsString == "hcm.employee-draft.cancelled");
        Assert.True(audit.IsSuccess());
        Assert.Equal("LifecycleTransition", audit["Operation"].AsString);
        Assert.DoesNotContain("Yanl", audit.ToJson(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("short")]
    [InlineData("long")]
    [InlineData("two lines")]
    public async Task Without_a_usable_reason_nothing_is_cancelled(string kind)
    {
        await using var world = new RegistryWorld(mongo, "hcm_can_reason");
        var draft = await world.AddDraftAsync("Yapay", "Aday");
        var before = await StateAsync(world, draft.Id);
        var reason = kind switch { "none" => null, "short" => " a ", "long" => new string('a', 501), _ => "bir\niki" };

        var refused = await CancelAsync(As(world, Owner), draft.Id, draft.ETag, reason);

        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal(before, await StateAsync(world, draft.Id));
    }

    [Theory]
    [InlineData(false, "no-permission", HttpStatusCode.Forbidden)]
    [InlineData(false, "one-company", HttpStatusCode.NotFound)]
    [InlineData(false, "not-owner", HttpStatusCode.NotFound)]
    [InlineData(false, "no-email", HttpStatusCode.Forbidden)]
    [InlineData(false, "hired", HttpStatusCode.Forbidden)]
    [InlineData(true, "no-permission", HttpStatusCode.Forbidden)]
    [InlineData(true, "one-company", HttpStatusCode.NotFound)]
    [InlineData(true, "no-email", HttpStatusCode.Forbidden)]
    [InlineData(true, "hired", HttpStatusCode.Forbidden)]
    public async Task Who_may_not_cancel_is_refused_even_with_the_current_version(bool any, string kind, HttpStatusCode expected)
    {
        await using var world = new RegistryWorld(mongo, "hcm_can_who");
        var draft = await world.AddDraftAsync("Yapay", "Aday", owner: any || kind == "not-owner" ? Guid.NewGuid() : world.User);
        var permissions = kind switch
        {
            // Every other permission of the surface, without the one this endpoint asks for.
            "no-permission" => any ? new[] { HcmDrafts.DraftPermission, View, Wide } : new[] { CancelAny, View, Wide },
            "one-company" => any ? new[] { CancelAny } : new[] { HcmDrafts.DraftPermission },
            _ => any ? ProcessOwner : Owner
        };
        var email = kind switch { "no-email" => null, "hired" => "IS.ADRESI@example.test", _ => Mine };
        var before = await StateAsync(world, draft.Id);

        var refused = await CancelAsync(As(world, permissions, email: email), draft.Id, draft.ETag, any: any);

        Assert.Equal(expected, refused.Status);
        Assert.Equal(before, await StateAsync(world, draft.Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task The_version_the_screen_read_is_required(bool any)
    {
        await using var world = new RegistryWorld(mongo, "hcm_can_version");
        var draft = await world.AddDraftAsync("Yapay", "Aday");
        var caller = As(world, any ? ProcessOwner : Owner);
        var before = await StateAsync(world, draft.Id);

        var missing = await CancelAsync(caller, draft.Id, null, any: any);
        var stale = await CancelAsync(caller, draft.Id, "\"999\"", key: "other", any: any);

        Assert.Equal(HttpStatusCode.BadRequest, missing.Status);
        Assert.Equal(HttpStatusCode.Conflict, stale.Status);
        Assert.Equal("HCM_CONFLICT", Code(stale));
        Assert.Equal(before, await StateAsync(world, draft.Id));
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("missing")]
    public async Task A_request_without_an_owner_is_nobodys_also_for_who_may_cancel_any(string kind)
    {
        await using var world = new RegistryWorld(mongo, $"hcm_can_old_{kind}");
        var draft = await world.AddDraftAsync("Yapay", "Eski", owner: Guid.Empty);
        if (kind == "missing")
        {
            await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions)
                .UpdateOneAsync(new BsonDocument("_id", draft.Id.ToString("D")), Builders<BsonDocument>.Update.Unset("OwnerUserId"));
        }

        var before = await StateAsync(world, draft.Id);
        var caller = As(world, ProcessOwner);

        var answered = await CancelAsync(caller, draft.Id, draft.ETag, any: true);
        var unknown = await CancelAsync(caller, Guid.NewGuid(), draft.ETag, any: true);

        Assert.Equal(HttpStatusCode.NotFound, answered.Status);
        Assert.Equal((unknown.Status, unknown.Body), (answered.Status, answered.Body));
        Assert.Equal(before, await StateAsync(world, draft.Id));
    }

    [Fact]
    public async Task The_process_owner_cancels_another_persons_draft_with_the_version_of_the_summary()
    {
        await using var world = new RegistryWorld(mongo, "hcm_can_any");
        var draft = await world.AddDraftAsync("Yapay", "Aday", owner: Guid.NewGuid());
        var caller = As(world, [CancelAny, View, Wide]);
        var summary = await caller.GetAsync($"{HcmDrafts.PathOf(draft.Id)}/summary");
        Assert.True(summary.Status == HttpStatusCode.OK, summary.Body);
        var eTag = summary.Data.GetProperty("eTag").GetString();
        Assert.Equal(draft.ETag, eTag);

        var cancelled = await CancelAsync(caller, draft.Id, eTag, any: true);

        Assert.True(cancelled.Status == HttpStatusCode.OK, cancelled.Body);
        Assert.Equal("Cancelled", (await StoredAsync(world, draft.Id))["RequestStatus"].AsString);
    }

    [Fact]
    public async Task A_second_cancellation_with_the_same_key_answers_again_and_with_a_new_key_conflicts()
    {
        await using var world = new RegistryWorld(mongo, "hcm_can_twice");
        var draft = await world.AddDraftAsync("Yapay", "Aday");
        var caller = As(world, Owner);
        var first = await CancelAsync(caller, draft.Id, draft.ETag);
        var after = await StateAsync(world, draft.Id);

        var again = await CancelAsync(caller, draft.Id, draft.ETag);
        var anew = await CancelAsync(caller, draft.Id, first.Data.GetProperty("eTag").GetString(), key: "new");

        Assert.Equal(HttpStatusCode.OK, again.Status);
        Assert.Equal(first.Data.GetProperty("eTag").GetString(), again.Data.GetProperty("eTag").GetString());
        Assert.Equal(HttpStatusCode.Conflict, anew.Status);
        Assert.Equal(after, await StateAsync(world, draft.Id));
        Assert.Equal((1, 1), (after.Rows, after.Audit));
    }

    [Theory]
    [InlineData(EmployeeDraftRequestStatus.PendingApproval)]
    [InlineData(EmployeeDraftRequestStatus.Approved)]
    public async Task A_request_that_is_not_a_draft_is_not_cancelled(EmployeeDraftRequestStatus status)
    {
        await using var world = new RegistryWorld(mongo, "hcm_can_status");
        var draft = await world.AddDraftAsync("Yapay", "Aday", status);
        var before = await StateAsync(world, draft.Id);

        var refused = await CancelAsync(As(world, ProcessOwner), draft.Id, draft.ETag, any: true);

        Assert.Equal(HttpStatusCode.Conflict, refused.Status);
        Assert.Equal(before, await StateAsync(world, draft.Id));
    }

    [Theory]
    [InlineData(false, "unreadable")]
    [InlineData(true, "unreadable")]
    [InlineData(false, "not text")]
    [InlineData(true, "not text")]
    public async Task A_draft_that_cannot_be_read_is_still_cancelled_and_keeps_its_stored_value(bool any, string kind)
    {
        await using var world = new RegistryWorld(mongo, "hcm_can_broken");
        var draft = await world.AddDraftAsync("Yapay", "Aday");
        BsonValue broken = kind == "not text" ? new BsonInt32(42) : new BsonString("bozuk");
        await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOneAsync(
            new BsonDocument("_id", draft.Id.ToString("D")),
            new BsonDocument("$set", new BsonDocument("Protected.DateOfBirth", broken)));
        var owner = As(world, [HcmDrafts.DraftPermission, View, Sensitive, CancelAny, Wide]);

        var read = await owner.GetAsync(any ? $"{HcmDrafts.PathOf(draft.Id)}/summary" : HcmDrafts.PathOf(draft.Id));

        Assert.Equal(HttpStatusCode.InternalServerError, read.Status);
        Assert.Equal("HCM_PROTECTED_FIELD_UNREADABLE", Code(read));
        Assert.Equal("Draft", read.Data.GetProperty("requestStatus").GetString());
        var cancelled = await CancelAsync(owner, draft.Id, read.Data.GetProperty("eTag").GetString(), any: any);
        Assert.True(cancelled.Status == HttpStatusCode.OK, $"{cancelled.Status}: {cancelled.Body}");
        var stored = await StoredAsync(world, draft.Id);
        Assert.Equal("Cancelled", stored["RequestStatus"].AsString);
        Assert.Equal(broken, stored["Protected"]["DateOfBirth"]);
    }
}
