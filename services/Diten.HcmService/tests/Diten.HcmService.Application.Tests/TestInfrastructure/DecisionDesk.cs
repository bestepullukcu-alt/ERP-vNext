using System.Net;
using System.Text.Json;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>
/// One draft of the caller of a <see cref="RegistryWorld"/>, filled, checked and decided on through the endpoints. It keeps the
/// version that was answered last and every answer the owner got.
/// </summary>
internal sealed class DecisionDesk(RegistryWorld world)
{
    public const string WorkEmail = "is.adresi@example.test";
    public const string LegalEntities = "mdm.legal-entities.read";

    /// <summary>The owner without the permission for sensitive values.</summary>
    public static readonly string[] Owner = [HcmDrafts.DraftPermission, RegistryWorld.Wide, LegalEntities];

    public static readonly string[] OwnerSeesSensitive = [.. Owner, RegistryWorld.Sensitive];

    public static readonly Guid Company = Guid.NewGuid();
    public static readonly Guid Unit = Guid.NewGuid();
    public static readonly Guid Position = Guid.NewGuid();

    private string _eTag = string.Empty;
    private int _keys;

    public Guid Id { get; private set; }

    public string[] Permissions { get; set; } = Owner;

    public List<string> Bodies { get; } = [];

    /// <summary>The other services answer so that a complete draft without candidates is ready.</summary>
    public static void Arrange(RegistryWorld world)
    {
        world.Upstream.Returns($"/api/legal-entities/{Company:D}/lookup-validation", new { legalEntityId = Company, referenceable = true });
        world.Upstream.Returns(FakeUpstream.TimeZoneOf(world.Tenant) + $"?legalEntityId={Company:D}",
            new { tenantId = world.Tenant, legalEntityId = Company, timeZoneId = "Europe/Istanbul", source = "legal-entity" });
        world.Upstream.Returns(FakeUpstream.Units, new[] { new { id = Unit, name = "Birim", legalEntityId = Company, isArchived = false, status = "Active" } });
        world.Upstream.Returns(FakeUpstream.Positions, new[] { new { id = Position, name = "Pozisyon", organizationUnitId = Unit, isArchived = false, status = "Active" } });
    }

    /// <summary>A complete draft; nothing is missing but what is left out here.</summary>
    public static async Task<DecisionDesk> OpenAsync(RegistryWorld world, string? born = "1990-01-02", string key = "open")
    {
        Arrange(world);
        var desk = new DecisionDesk(world);
        (desk.Id, desk._eTag) = await world.Caller(Owner).OpenAsync(key);
        await desk.SaveAsync(new Dictionary<string, object?>
        {
            ["legalFirstName"] = "Ayşe",
            ["legalMiddleName"] = "Can",
            ["legalLastName"] = "Yılmaz",
            ["workEmail"] = WorkEmail,
            ["legalEntityId"] = Company,
            ["organizationUnitId"] = Unit,
            ["positionId"] = Position,
            ["plannedStartDate"] = "2027-03-01",
            ["workerType"] = "permanent",
            ["contractType"] = "indefinite",
            ["workMode"] = "full-time",
            ["dateOfBirth"] = born
        });
        return desk;
    }

    public async Task<HcmResult> TrySaveAsync(Dictionary<string, object?> fields)
    {
        var body = new Dictionary<string, object?>(fields) { ["idempotencyKey"] = $"save-{++_keys}" };
        return Keep(await world.Caller(Permissions).PatchAsync(Id, _eTag, body));
    }

    public Task<HcmResult> TrySaveAsync(string field, object? value) => TrySaveAsync(new Dictionary<string, object?> { [field] = value });

    public async Task<JsonElement> SaveAsync(Dictionary<string, object?> fields) => Answered(await TrySaveAsync(fields), result => result.Data);

    public Task<JsonElement> SaveAsync(string field, object? value) => SaveAsync(new Dictionary<string, object?> { [field] = value });

    /// <summary>Decides on the candidates the check shows now; without a chosen one it is a different person.</summary>
    public async Task<HcmResult> TryDecideAsync(Guid? chosen)
    {
        var seen = (await CheckAsync()).GetProperty("candidates").EnumerateArray().Select(candidate => candidate.GetProperty("key").GetGuid()).ToArray();
        return Keep(await world.Caller(Permissions).SendAsync(
            HttpMethod.Post,
            $"{HcmDrafts.PathOf(Id)}/similar-person-decision",
            new
            {
                idempotencyKey = $"decide-{++_keys}",
                decision = chosen is null ? "DifferentPerson" : "SamePerson",
                candidateKey = chosen,
                seenCandidateKeys = seen
            },
            _eTag));
    }

    public async Task<JsonElement> DecideAsync(Guid? chosen) => Answered(await TryDecideAsync(chosen), result => result.Data.GetProperty("draft"));

    public async Task<JsonElement> ReadAsync(string[]? permissions = null)
    {
        var read = await world.Caller(permissions ?? Permissions).GetAsync(HcmDrafts.PathOf(Id));
        return permissions is null ? Answered(Keep(read), result => result.Data) : read.Data;
    }

    public async Task<string> CheckBodyAsync(string[]? permissions = null)
    {
        var check = await world.Caller(permissions ?? Permissions).GetAsync($"{HcmDrafts.PathOf(Id)}/check");
        Assert.True(check.Status == HttpStatusCode.OK, $"{check.Status}: {check.Body}");
        if (permissions is null)
        {
            Keep(check);
        }

        return check.Body;
    }

    public async Task<JsonElement> CheckAsync(string[]? permissions = null)
    {
        using var body = JsonDocument.Parse(await CheckBodyAsync(permissions));
        return body.RootElement.GetProperty("data").Clone();
    }

    public async Task<string> StateAsync() => (await CheckAsync()).GetProperty("decision").GetProperty("state").GetString()!;

    public Task<BsonDocument> StoredAsync() => world.RawAsync(HcmCollections.DraftSessions, Id);

    /// <summary>Takes fields away beside the service, as in a draft that was written before they existed.</summary>
    public Task ForgetAsync(params string[] fields)
        => world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOneAsync(
            new BsonDocument("_id", Id.ToString("D")),
            new BsonDocument("$unset", new BsonDocument(fields.Select(field => new BsonElement(field, "")))));

    /// <summary>A former employee with the work e-mail of the draft: a candidate that can be linked.</summary>
    public static async Task<Employee> FormerAsync(RegistryWorld world, string number = "E-1", DateOnly? born = null, string last = "Çalışan", Guid? id = null)
        => (await world.AddEmployeeAsync(number, "Eski", last, status: EmploymentStatuses.Cancelled, workEmail: WorkEmail, id: id,
            values: new EmployeeSensitiveValues(born ?? new DateOnly(1960, 5, 6), $"{number.ToLowerInvariant()}@example.test", "+90 555 000 00 09"))).Employee;

    private HcmResult Keep(HcmResult result)
    {
        Bodies.Add(result.Body);
        if (result.Status != HttpStatusCode.OK)
        {
            return result;
        }

        var draft = result.Data.TryGetProperty("draft", out var decided) ? decided : result.Data;
        if (draft.TryGetProperty("eTag", out var eTag))
        {
            _eTag = eTag.GetString()!;
        }

        return result;
    }

    private static JsonElement Answered(HcmResult result, Func<HcmResult, JsonElement> part)
    {
        Assert.True(result.Status == HttpStatusCode.OK, $"{result.Status}: {result.Body}");
        return part(result);
    }
}
