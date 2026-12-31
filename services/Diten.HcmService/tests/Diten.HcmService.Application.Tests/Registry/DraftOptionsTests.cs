using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-23 and AC-57 — the units and free positions a draft may be given, and who would be above it.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftOptionsTests(HcmReplicaSetFixture mongo)
{
    private static readonly string[] Owner = [HcmDrafts.DraftPermission, Wide];
    private static readonly DateOnly Start = new(2027, 3, 1);
    private static readonly Guid Company = Guid.NewGuid();
    private static readonly Guid Ours = Guid.NewGuid();

    private static object UnitRow(Guid id, string name, Guid? company = null, bool archived = false, string status = "Active",
        string from = "2020-01-01T00:00:00+00:00", string? to = null)
        => new { id, name, legalEntityId = company ?? Company, isArchived = archived, status, effectiveFrom = from, effectiveTo = to };

    private static object PositionRow(Guid id, string name, Guid? unit = null, bool archived = false, string status = "Active",
        string from = "2020-01-01T00:00:00+00:00", string? to = null, Guid? reportsTo = null)
        => new { id, name, organizationUnitId = unit ?? Ours, reportsToPositionId = reportsTo, isArchived = archived, status, effectiveFrom = from, effectiveTo = to };

    private static object AssignmentRow(Guid position, Guid user, string type = "Primary", bool cancelled = false, string? to = null)
        => new { id = Guid.NewGuid(), positionId = position, userId = user, assignmentType = type, isCancelled = cancelled, effectiveFrom = "2020-01-01T00:00:00+00:00", effectiveTo = to };

    private static async Task<(EmployeeDraftSession Draft, HcmResult Options)> AskAsync(RegistryWorld world, Guid? unit = null, Guid? position = null)
    {
        var draft = await world.AddDraftAsync("Yapay", "Aday", unit: unit ?? Ours, position: position, legalEntity: Company, start: Start);
        return (draft, await world.Caller(Owner).SendAsync(HttpMethod.Get, $"{HcmDrafts.PathOf(draft.Id)}/options"));
    }

    private static string[] Names(HcmResult result, string list)
        => result.Data.GetProperty(list).GetProperty("items").EnumerateArray().Select(item => item.GetProperty("name").GetString()!).ToArray();

    private static string State(HcmResult result, string list) => result.Data.GetProperty(list).GetProperty("state").GetString()!;

    [Fact]
    public async Task Only_open_units_of_the_company_are_offered()
    {
        await using var world = new RegistryWorld(mongo, "hcm_opt_units");
        world.Upstream.Returns(FakeUpstream.Units, new[]
        {
            UnitRow(Ours, "Açık"),
            UnitRow(Guid.NewGuid(), "Başka şirket", company: Guid.NewGuid()),
            UnitRow(Guid.NewGuid(), "Arşivli", archived: true),
            UnitRow(Guid.NewGuid(), "Pasif", status: "Inactive"),
            UnitRow(Guid.NewGuid(), "Sonra açılacak", from: "2027-03-02T00:00:00+00:00"),
            UnitRow(Guid.NewGuid(), "Başlangıç günü açılan", from: "2027-03-01T00:00:00+00:00"),
            UnitRow(Guid.NewGuid(), "Bitişli", to: "2030-01-01T00:00:00+00:00")
        });

        var (_, result) = await AskAsync(world);

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.Equal(["Açık", "Başlangıç günü açılan"], Names(result, "units"));
    }

    [Fact]
    public async Task A_position_that_is_closed_elsewhere_or_taken_is_not_offered_and_the_manager_is_named()
    {
        await using var world = new RegistryWorld(mongo, "hcm_opt_positions");
        var ids = Enumerable.Range(0, 16).Select(_ => Guid.NewGuid()).ToArray();
        var (free, held, legacyHeld, assigned, sameEmail, unknownUser, cancelled, secondary, endedBefore, endedOnStart, boss, mixed)
            = (ids[0], ids[1], ids[2], ids[3], ids[4], ids[5], ids[6], ids[7], ids[8], ids[9], ids[10], ids[11]);
        var (mine, other) = (Guid.NewGuid(), Guid.NewGuid());
        world.Upstream.Returns(FakeUpstream.Units, new[] { UnitRow(Ours, "Birim") });
        world.Upstream.Returns(FakeUpstream.Positions, new[]
        {
            PositionRow(free, "Boş", reportsTo: boss),
            PositionRow(held, "Dolu"),
            PositionRow(legacyHeld, "Eski kayıtla dolu"),
            PositionRow(ids[12], "Arşivli", archived: true),
            PositionRow(ids[13], "Frozen", status: "Frozen"),
            PositionRow(ids[14], "Bitişli", to: "2030-01-01T00:00:00+00:00"),
            PositionRow(ids[15], "Başka birim", unit: Guid.NewGuid()),
            PositionRow(assigned, "Elle atanmış"),
            PositionRow(sameEmail, "Aynı e-postaya atanmış"),
            PositionRow(unknownUser, "Kimliği bilinmeyene atanmış"),
            PositionRow(cancelled, "İptal edilmiş atama"),
            PositionRow(secondary, "İkincil atama"),
            PositionRow(endedBefore, "Başlangıçtan önce biten atama"),
            PositionRow(endedOnStart, "Başlangıç günü biten atama"),
            PositionRow(boss, "Yönetici", unit: Guid.NewGuid()),
            PositionRow(mixed, "Aynı e-posta ve başkası")
        });
        world.Upstream.Returns(FakeUpstream.Assignments, new[]
        {
            AssignmentRow(assigned, other),
            AssignmentRow(sameEmail, mine),
            AssignmentRow(unknownUser, Guid.NewGuid()),
            AssignmentRow(cancelled, other, cancelled: true),
            AssignmentRow(secondary, other, type: "Acting"),
            AssignmentRow(endedBefore, other, to: "2027-02-28T00:00:00+00:00"),
            AssignmentRow(endedOnStart, other, to: "2027-03-01T00:00:00+00:00"),
            AssignmentRow(mixed, mine),
            AssignmentRow(mixed, other)
        });
        world.Upstream.Answers[FakeUpstream.Contacts] = (200, JsonSerializer.Serialize(new[]
        {
            new { id = mine, displayName = "Ben", email = "IS.Adresi@example.test" },
            new { id = other, displayName = "Başkası", email = "baska@example.test" }
        }));
        await world.AddEmployeeAsync("E-1", "Dolu", "Koltuk", position: held);
        var (_, legacy) = await world.AddEmployeeAsync("E-2", "Eski", "Kayıt", position: legacyHeld);
        await world.Db.GetCollection<BsonDocument>(HcmCollections.EmploymentRecords).UpdateOneAsync(
            new BsonDocument("_id", legacy.Id.ToString("D")),
            new BsonDocument { { "$set", new BsonDocument("EmploymentStatus", "active") }, { "$unset", new BsonDocument("IsOpen", "") } });
        await world.AddEmployeeAsync("E-3", "Yapay", "Yönetici", position: boss);

        var (_, result) = await AskAsync(world, position: free);

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.Equal(
            ["Aynı e-postaya atanmış", "Başlangıçtan önce biten atama", "Boş", "İkincil atama", "İptal edilmiş atama"],
            Names(result, "positions"));
        var marked = result.Data.GetProperty("positions").GetProperty("items").EnumerateArray()
            .Where(item => item.GetProperty("assignedToSameEmail").GetBoolean())
            .Select(item => item.GetProperty("id").GetGuid());
        Assert.Equal([sameEmail], marked);
        Assert.Equal("Yapay Yönetici", result.Data.GetProperty("manager").GetProperty("name").GetString());
    }

    [Theory]
    [InlineData(FakeUpstream.Units, 403, "units", "forbidden", "platform.organization-units.read")]
    [InlineData(FakeUpstream.Positions, 403, "positions", "forbidden", "platform.positions.read")]
    [InlineData(FakeUpstream.Assignments, 403, "positions", "forbidden", "platform.position-assignments.read")]
    [InlineData(FakeUpstream.Units, 503, "units", "unavailable", "platform.organization-units.read")]
    [InlineData(FakeUpstream.Assignments, 503, "positions", "unavailable", "platform.position-assignments.read")]
    public async Task A_refused_or_missing_read_is_said_and_never_an_empty_list(string path, int status, string list, string state, string permission)
    {
        await using var world = new RegistryWorld(mongo, "hcm_opt_states");
        world.Upstream.Returns(FakeUpstream.Units, new[] { UnitRow(Ours, "Birim") });
        world.Upstream.Returns(FakeUpstream.Positions, new[] { PositionRow(Guid.NewGuid(), "Boş") });
        world.Upstream.Fails(path, status);

        var (_, result) = await AskAsync(world);

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.Equal(state, State(result, list));
        Assert.Equal(permission, result.Data.GetProperty(list).GetProperty("permission").GetString());
        Assert.Empty(Names(result, list));
    }

    [Theory]
    [InlineData("taken", true)]
    [InlineData("closed", true)]
    [InlineData("other-company", false)]
    [InlineData("units-unreadable", false)]
    [InlineData("positions-unreadable", false)]
    public async Task The_saved_position_is_named_also_when_it_is_not_offered(string kind, bool named)
    {
        await using var world = new RegistryWorld(mongo, "hcm_opt_selected");
        var (saved, theirs) = (Guid.NewGuid(), Guid.NewGuid());
        world.Upstream.Returns(FakeUpstream.Units, new[] { UnitRow(Ours, "Birim"), UnitRow(theirs, "Onların", company: Guid.NewGuid()) });
        world.Upstream.Returns(FakeUpstream.Positions, new[]
        {
            PositionRow(saved, "Kayıtlı pozisyon", unit: kind == "other-company" ? theirs : Ours, status: kind == "closed" ? "Frozen" : "Active")
        });
        if (kind == "taken")
        {
            await world.AddEmployeeAsync("E-1", "Dolu", "Koltuk", position: saved);
        }

        if (kind.EndsWith("-unreadable", StringComparison.Ordinal))
        {
            world.Upstream.Fails(kind == "units-unreadable" ? FakeUpstream.Units : FakeUpstream.Positions, 403);
        }

        var (_, result) = await AskAsync(world, position: saved);

        Assert.Equal(HttpStatusCode.OK, result.Status);
        var positions = result.Data.GetProperty("positions");
        if (named)
        {
            Assert.Empty(positions.GetProperty("items").EnumerateArray());
        }

        var selected = positions.TryGetProperty("selected", out var given) && given.ValueKind != JsonValueKind.Null
            ? $"{given.GetProperty("id").GetGuid()} {given.GetProperty("name").GetString()}"
            : null;
        Assert.Equal(named ? $"{saved} Kayıtlı pozisyon" : null, selected);
    }

    [Fact]
    public async Task Only_the_owner_is_answered_and_nothing_is_written()
    {
        await using var world = new RegistryWorld(mongo, "hcm_opt_owner");
        var draft = await world.AddDraftAsync("Yapay", "Aday");
        var before = await world.RawAsync(HcmCollections.DraftSessions, draft.Id);

        var other = await world.Service.Caller(world.Tenant, Guid.NewGuid(), Owner).SendAsync(HttpMethod.Get, $"{HcmDrafts.PathOf(draft.Id)}/options");
        Assert.Equal(HttpStatusCode.NotFound, other.Status);
        Assert.Empty(world.Upstream.Requests);

        var mine = await world.Caller(Owner).SendAsync(HttpMethod.Get, $"{HcmDrafts.PathOf(draft.Id)}/options");
        Assert.Equal(HttpStatusCode.OK, mine.Status);
        Assert.Equal("needsCompany", State(mine, "units"));
        Assert.Equal("needsUnit", State(mine, "positions"));
        Assert.Equal(before, await world.RawAsync(HcmCollections.DraftSessions, draft.Id));
        Assert.Equal(0, await world.Db.CountAsync(HcmCollections.ChangeHistory, world.Tenant));
        Assert.Empty(await world.Db.AuditRowsAsync(world.Tenant));
    }
}
