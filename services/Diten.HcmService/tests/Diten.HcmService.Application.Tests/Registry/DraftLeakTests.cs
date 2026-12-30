using System.Net;
using System.Security.Claims;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>
/// Ek-2 — every endpoint of the form is used with artificial values, with the other services answering and not answering.
/// The values are not in the log, in the audit record, in the answer of a refusal or in an address that was called.
/// </summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftLeakTests(HcmReplicaSetFixture mongo)
{
    private const string First = "Gizliad";
    private const string Last = "Gizlisoyad";
    private const string Born = "1971-03-09";
    private const string Work = "gizli.is@example.test";
    private const string Personal = "gizli.kisisel@example.test";
    private const string Phone = "+90 555 010 99 88";
    private const string Reason = "Gizlenecek gerekce";
    private static readonly string[] Values = [First, Last, Born, Work, Personal, "555 010 99 88", Reason];
    private static readonly Guid Company = Guid.NewGuid();
    private static readonly Guid Unit = Guid.NewGuid();
    private static readonly Guid Position = Guid.NewGuid();

    private static HcmCaller Me(RegistryWorld world)
    {
        var claims = new List<Claim>
        {
            new("sub", world.User.ToString("D")),
            new("tenant_id", world.Tenant.ToString("D")),
            new("email", "ekran.sahibi@example.test")
        };
        claims.AddRange(Everything.Append(HcmDrafts.DraftPermission).Append(HcmDrafts.SubmitPermission)
            .Select(permission => new Claim("permission", permission)));
        return new HcmCaller(world.Service.CreateClient(), HcmTestToken.Create(world.Service.SigningKey, claims));
    }

    private static void ServicesAnswer(RegistryWorld world)
    {
        world.Upstream.Returns($"/api/legal-entities/{Company:D}/lookup-validation", new { legalEntityId = Company, referenceable = true });
        world.Upstream.Returns(FakeUpstream.TimeZoneOf(world.Tenant) + $"?legalEntityId={Company:D}",
            new { tenantId = world.Tenant, legalEntityId = Company, timeZoneId = "UTC", source = "legal-entity" });
        world.Upstream.Returns(FakeUpstream.Units, new[] { new { id = Unit, name = "Birim", legalEntityId = Company, isArchived = false, status = "Active" } });
        world.Upstream.Returns(FakeUpstream.Positions, new[] { RegistryWorld.Position(Position, "Uzman") });
        world.Upstream.Returns(FakeUpstream.Assignments, Array.Empty<object>());
        world.Upstream.Returns(FakeUpstream.Contacts, Array.Empty<object>());
    }

    private static void ServicesDoNotAnswer(RegistryWorld world)
    {
        foreach (var path in world.Upstream.Answers.Keys.ToList())
        {
            world.Upstream.Fails(path, 503);
        }

        world.Directory.SearchStatus = 503;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task No_endpoint_of_the_form_lets_a_value_out(bool answering)
    {
        await using var world = new RegistryWorld(mongo, "hcm_leak");
        world.Directory.Add($"{First} {Last}");
        ServicesAnswer(world);
        if (!answering)
        {
            ServicesDoNotAnswer(world);
        }

        var answers = new List<HcmResult>();
        async Task<HcmResult> Ask(HttpMethod method, string path, object? body = null, string? ifMatch = null)
        {
            var answer = await Me(world).SendAsync(method, path, body, ifMatch);
            answers.Add(answer);
            return answer;
        }

        var (id, eTag) = await Me(world).OpenAsync();
        object Filled(string key) => new
        {
            idempotencyKey = key,
            legalEntityId = Company,
            organizationUnitId = Unit,
            positionId = Position,
            plannedStartDate = "2027-03-01",
            legalFirstName = First,
            legalLastName = Last,
            dateOfBirth = Born,
            workEmail = Work,
            personalEmail = Personal,
            mobilePhone = Phone
        };
        var saved = await Ask(HttpMethod.Patch, HcmDrafts.PathOf(id), Filled("fill"), eTag);
        Assert.True(saved.Status == HttpStatusCode.OK, $"{saved.Status}: {saved.Body}");
        var next = saved.Data.GetProperty("eTag").GetString()!;

        // A version that is gone, and a name that is not accepted: both are refused.
        await Ask(HttpMethod.Patch, HcmDrafts.PathOf(id), Filled("stale"), eTag);
        await Ask(HttpMethod.Patch, HcmDrafts.PathOf(id), new { idempotencyKey = "bad", legalFirstName = First + "\u202E", personalEmail = Personal }, next);
        Assert.Equal(HttpStatusCode.BadRequest, answers[^1].Status);
        await Ask(HttpMethod.Get, HcmDrafts.PathOf(id));
        await Ask(HttpMethod.Get, $"{HcmDrafts.PathOf(id)}/options");
        var check = await Ask(HttpMethod.Get, $"{HcmDrafts.PathOf(id)}/check");
        var seen = check.Data.GetProperty("candidates").EnumerateArray().Select(c => c.GetProperty("key").GetGuid()).ToArray();
        var decided = await Ask(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/similar-person-decision",
            new { idempotencyKey = "decide", decision = "DifferentPerson", seenCandidateKeys = seen }, next);
        Assert.True(decided.Status == (answering ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable), $"{decided.Status}: {decided.Body}");
        if (answering)
        {
            next = decided.Data.GetProperty("draft").GetProperty("eTag").GetString()!;
        }

        await Ask(HttpMethod.Get, $"{Employees}?search={First}");
        await Ask(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/submit", new { idempotencyKey = "submit" }, next);
        var cancelled = await Ask(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/cancel", new { idempotencyKey = "cancel", reason = Reason }, next);
        Assert.True(cancelled.Status == HttpStatusCode.OK, $"{cancelled.Status}: {cancelled.Body}");
        await Ask(HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/cancel-any", new { idempotencyKey = "again", reason = Reason }, next);

        Hold("log", world.Service.Logs.Text);
        Hold("audit record", string.Join('\n', (await world.Db.AuditRowsAsync(world.Tenant)).Select(row => row.ToJson())));
        Hold("refusals", string.Join('\n', answers.Where(answer => (int)answer.Status >= 400).Select(answer => answer.Body)));
        var addresses = world.Upstream.Requests.Select(request => request.Path + request.Query)
            .Concat(world.Directory.Searches.Concat(world.Directory.Tokens).Select(request => request.Url + request.Headers))
            .ToList();
        Assert.NotEmpty(addresses);
        Hold("addresses", Uri.UnescapeDataString(string.Join('\n', addresses)));
        var decisions = await world.Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory)
            .Find(new BsonDocument("EventCode", "hcm.employee-draft.similar-person-decided")).ToListAsync();
        Assert.Equal(answering ? 1 : 0, decisions.Count);
        Hold("decision event", string.Join('\n', decisions.Select(row => row.ToJson())));
    }

    private static void Hold(string where, string text)
    {
        foreach (var value in Values)
        {
            var at = text.IndexOf(value, StringComparison.OrdinalIgnoreCase);
            Assert.True(at < 0, $"{where} holds '{value}': {(at < 0 ? string.Empty : text.Substring(Math.Max(0, at - 120), Math.Min(240, text.Length - Math.Max(0, at - 120))))}");
        }
    }
}
