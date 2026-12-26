using System.Net;
using System.Xml.Linq;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Meetings.Handlers.QueryHandlers;
using Diten.Platform.Application.Features.Meetings.Queries;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Host = Diten.Platform.Application.Tests.Meetings.MeetingAccessHttpMongoHost;
using Matrix = Diten.Platform.Application.Tests.Meetings.MeetingWriteMatrixHttpMongoTests;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S30 (DL-30) — who may manage a meeting, over HTTP (real controller, real handlers, real Mongo). "Manages" is the
/// organizer, a platform actor, or a holder of <c>platform.meetings.manage-all</c>; <c>CanManage</c> adds the update key.
/// The nine managed commands and their data come from the S28 write matrix; no second copy is written here.
/// "Unchanged" means the database snapshot and the recorded mail count are what they were. A manage refusal is 403 AND
/// <c>MEETING_MANAGE_NOT_ALLOWED</c>, so that a 409 or a 400 cannot hide the result.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class MeetingManageRuleTests : IClassFixture<MeetingWriteMatrixFixture>
{
    private const string Meetings = "/api/v1/meetings";
    private static readonly DateTimeOffset Start = new(2031, 9, 1, 9, 0, 0, TimeSpan.Zero);

    private readonly Host _host;

    public MeetingManageRuleTests(MeetingWriteMatrixFixture fixture) => _host = fixture.Host;

    private sealed record Person(Guid User, string[] Keys, bool ReadAll = false, Guid? Tenant = null);

    private static Person OrganizerWithUpdate => new(Host.Organizer, [MeetingPermissions.Read, MeetingPermissions.Update]);

    private static Person AttendeeWithUpdate => new(Host.Attendee, [MeetingPermissions.Read, MeetingPermissions.Update]);

    public static IEnumerable<object[]> ManagedRows()
        => Matrix.ManagedHandlers.Select(handler => new object[] { handler });

    public static IEnumerable<object[]> ManagedBy(params string[] cases)
        => Matrix.ManagedHandlers.SelectMany(handler => cases.Select(c => new object[] { handler, c }));

    // ── S30-1 — whoever does not manage is refused on all nine ───────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(ManagedBy), new object[] { new[] { "attendee", "read-all non-participant" } })]
    public async Task S30_1_Whoever_does_not_manage_is_refused_and_nothing_changes(string handler, string who)
    {
        var spec = SpecOf(handler);
        var person = who == "attendee"
            ? new Person(Host.Attendee, spec.Keys)
            : new Person(Host.Invitee, spec.Keys, ReadAll: true);
        var scenario = await PrepareAsync(spec, person.User);
        var before = await StateAsync();

        var answer = await SendAsync(person, spec.Request(_host, scenario));

        AssertManageRefused(answer);
        Assert.Equal(before, await StateAsync());
    }

    // ── S30-2 — the organizer (without manage-all) and a manage-all holder both succeed ──────────────────────

    [Theory]
    [MemberData(nameof(ManagedBy), new object[] { new[] { "organizer without manage-all", "manage-all holder" } })]
    public async Task S30_2_The_organizer_and_a_manage_all_holder_write_all_nine(string handler, string who)
    {
        var spec = SpecOf(handler);
        var person = who == "organizer without manage-all"
            ? new Person(Host.Organizer, spec.Keys)
            : new Person(Host.Stranger, [.. spec.Keys, MeetingPermissions.ManageAll], ReadAll: true);
        var scenario = await PrepareAsync(spec, person.User);

        var answer = await SendAsync(person, spec.Request(_host, scenario));

        Assert.True((int)answer.Status is >= 200 and < 300, $"{handler} / {who}: {(int)answer.Status} {answer.Body}");
        await spec.Wrote(_host, scenario, null);
    }

    // ── S30-3 — view (404) comes before manage (403); manage-all shows nothing and replaces no key ───────────

    [Theory]
    [MemberData(nameof(ManagedRows))]
    public async Task S30_3_a_A_manage_all_holder_who_cannot_view_gets_the_body_of_a_missing_meeting(string handler)
        => await AssertHiddenAsync(handler, new Person(Host.Stranger, [MeetingPermissions.Update, MeetingPermissions.ManageAll]));

    [Theory]
    [MemberData(nameof(ManagedRows))]
    public async Task S30_3_b_An_update_holder_who_cannot_view_gets_404_not_403(string handler)
        => await AssertHiddenAsync(handler, new Person(Host.Stranger, [MeetingPermissions.Update]));

    [Theory]
    [MemberData(nameof(ManagedRows))]
    public async Task S30_3_c_Manage_all_and_read_all_without_the_update_key_are_403(string handler)
    {
        var spec = SpecOf(handler);
        var person = new Person(Host.Stranger, [MeetingPermissions.ManageAll], ReadAll: true);
        var scenario = await PrepareAsync(spec, person.User);
        var before = await StateAsync();

        var answer = await SendAsync(person, spec.Request(_host, scenario));

        Assert.Equal(HttpStatusCode.Forbidden, answer.Status);
        Assert.Equal(before, await StateAsync());
    }

    [Theory]
    [MemberData(nameof(ManagedRows))]
    public async Task S30_3_d_Every_key_in_another_tenant_is_404(string handler)
        => await AssertHiddenAsync(handler, new Person(
            Host.Stranger, [MeetingPermissions.Update, MeetingPermissions.ManageAll], ReadAll: true, Tenant: Host.OtherTenant));

    // ── S30-4 — CanManage says what the same person's update attempt says ────────────────────────────────────

    private static readonly IReadOnlyDictionary<string, (Person Person, bool CanManage, HttpStatusCode Update)> People =
        new Dictionary<string, (Person, bool, HttpStatusCode)>
        {
            ["organizer"] = (OrganizerWithUpdate, true, HttpStatusCode.OK),
            ["organizer without update"] = (new Person(Host.Organizer, [MeetingPermissions.Read]), false, HttpStatusCode.Forbidden),
            ["attendee"] = (AttendeeWithUpdate, false, HttpStatusCode.Forbidden),
            ["read-all non-participant"] = (
                new Person(Host.Invitee, [MeetingPermissions.Read, MeetingPermissions.Update], ReadAll: true),
                false, HttpStatusCode.Forbidden),
            ["attendee with manage-all"] = (
                new Person(Host.Attendee, [MeetingPermissions.Read, MeetingPermissions.Update, MeetingPermissions.ManageAll]),
                true, HttpStatusCode.OK),
            ["manage-all non-participant"] = (
                new Person(Host.Stranger, [MeetingPermissions.Read, MeetingPermissions.Update, MeetingPermissions.ManageAll], ReadAll: true),
                true, HttpStatusCode.OK),
            ["manage-all non-participant without update"] = (
                new Person(Host.Stranger, [MeetingPermissions.Read, MeetingPermissions.ManageAll], ReadAll: true),
                false, HttpStatusCode.Forbidden)
        };

    public static IEnumerable<object[]> PeopleRows() => People.Keys.Select(name => new object[] { name });

    [Theory]
    [MemberData(nameof(PeopleRows))]
    public async Task S30_4_CanManage_equals_what_the_same_persons_update_attempt_answers(string who)
    {
        var (person, canManage, expected) = People[who];
        var spec = SpecOf("UpdateMeeting");
        var scenario = await PrepareAsync(spec, person.User);

        var read = await ReadAsync(person, scenario.Meeting.Id);
        var before = await StateAsync();
        var update = await SendAsync(person, spec.Request(_host, scenario));

        Assert.Equal(canManage, CanManageOf(read));
        Assert.Equal(expected, update.Status);
        if (expected == HttpStatusCode.OK)
        {
            await spec.Wrote(_host, scenario, null);
        }
        else
        {
            Assert.Equal(before, await StateAsync());
        }
    }

    // ── S30-7 — only GET /{id} fills CanManage ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task S30_7_The_create_answer_and_its_replay_say_CanManage_false()
    {
        var keys = new[] { MeetingPermissions.Create, MeetingPermissions.Read, MeetingPermissions.Update };
        var body = _host.CreateBody("Yeni toplantı " + Guid.NewGuid().ToString("N")[..8], Start.AddDays(40), Host.Organizer);

        var created = await _host.SendAsync(HttpMethod.Post, Meetings, body, Host.Organizer, keys);
        var replayed = await _host.SendAsync(HttpMethod.Post, Meetings, body, Host.Organizer, keys);

        Assert.Equal(HttpStatusCode.Created, created.Status);
        Assert.Equal(HttpStatusCode.OK, replayed.Status);
        Assert.False(CanManageOf(created));
        Assert.False(CanManageOf(replayed));
        // The same person on the same meeting manages it: the two answers above are false because they are not filled.
        var id = created.Data.GetProperty("id").GetGuid();
        Assert.True(CanManageOf(await ReadAsync(OrganizerWithUpdate, id)));
    }

    // ── S30-8 — manage (403) comes before state (409) ────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(ManagedBy), new object[] { new[] { nameof(MeetingLifecycle.Cancelled), nameof(MeetingLifecycle.Completed) } })]
    public async Task S30_8_A_caller_who_cannot_manage_gets_the_403_never_the_409(string handler, string state)
    {
        var spec = SpecOf(handler);
        var lifecycle = Enum.Parse<MeetingLifecycle>(state);

        // The organizer meets the state rule over the same setup, so the 409 is really there to be hidden.
        var organizers = await PrepareAsync(spec, Host.Organizer, lifecycle);
        var organizerAnswer = await SendAsync(new Person(Host.Organizer, spec.Keys), spec.Request(_host, organizers));
        Assert.Equal(HttpStatusCode.Conflict, organizerAnswer.Status);

        var scenario = await PrepareAsync(spec, Host.Attendee, lifecycle);
        var before = await StateAsync();

        var answer = await SendAsync(new Person(Host.Attendee, spec.Keys), spec.Request(_host, scenario));

        AssertManageRefused(answer);
        Assert.Equal(before, await StateAsync());
    }

    // ── S30-9 — manage (403) comes before the field rules and the child-record lookups ───────────────────────

    [Theory]
    [InlineData("update ending before it starts", "UpdateMeeting", HttpStatusCode.BadRequest)]
    [InlineData("reassign to an ineligible organizer", "ReassignMeetingOrganizer", HttpStatusCode.BadRequest)]
    [InlineData("reorder with a missing line", "ReorderAgenda", HttpStatusCode.BadRequest)]
    [InlineData("remove a person who is not on the meeting", "RemoveMeetingAttendee", HttpStatusCode.NotFound)]
    [InlineData("update a line that does not exist", "UpdateAgendaItem", HttpStatusCode.NotFound)]
    [InlineData("delete a line that does not exist", "DeleteAgendaItem", HttpStatusCode.NotFound)]
    public async Task S30_9_A_caller_who_cannot_manage_gets_the_403_on_a_flawed_request(
        string flaw, string handler, HttpStatusCode organizerGets)
    {
        var spec = SpecOf(handler);
        var scenario = await PrepareAsync(spec, Host.Attendee);
        var id = scenario.Meeting.Id;
        var version = scenario.Meeting.Version;
        var call = flaw switch
        {
            "update ending before it starts" => new Matrix.Call(HttpMethod.Put, $"{Meetings}/{id}", new
            {
                title = "Yeni başlık", meetingTypeId = _host.TypeId, startAt = Start, endAt = Start.AddHours(-1),
                location = (string?)null, description = (string?)null, expectedVersion = version
            }),
            "reassign to an ineligible organizer" => new Matrix.Call(
                HttpMethod.Post, $"{Meetings}/{id}/reassign-organizer",
                new { newOrganizerUserId = Host.Outsider, expectedVersion = version }),
            "reorder with a missing line" => new Matrix.Call(
                HttpMethod.Put, $"{Meetings}/{id}/agenda/order", new { orderedAgendaItemIds = new[] { scenario.Lines[0].Id } }),
            "remove a person who is not on the meeting" => new Matrix.Call(
                HttpMethod.Delete, $"{Meetings}/{id}/attendees/{Guid.NewGuid()}", null),
            "update a line that does not exist" => new Matrix.Call(
                HttpMethod.Put, $"{Meetings}/{id}/agenda/{Guid.NewGuid()}", new { text = "Değişen madde", expectedVersion = 1 }),
            "delete a line that does not exist" => new Matrix.Call(
                HttpMethod.Delete, $"{Meetings}/{id}/agenda/{Guid.NewGuid()}", null),
            _ => throw new ArgumentOutOfRangeException(nameof(flaw), flaw, null)
        };
        var before = await StateAsync();

        var answer = await SendAsync(new Person(Host.Attendee, spec.Keys), call);

        AssertManageRefused(answer);
        Assert.Equal(before, await StateAsync());
        // The flaw is real: the organizer, who is past the manage rule, meets it.
        Assert.Equal(organizerGets, (await SendAsync(new Person(Host.Organizer, spec.Keys), call)).Status);
        Assert.Equal(before, await StateAsync());
    }

    // ── S30-10 — a platform actor manages (handler level: the tenant route answers it 403 before the controller) ─

    [Fact]
    public async Task S30_10_A_platform_actor_who_is_no_party_writes_and_reads_CanManage_true()
    {
        var spec = SpecOf("UpdateMeeting");
        var scenario = await PrepareAsync(spec, Host.Stranger);
        using var scope = _host.ScopeFor(Host.Stranger, "platform_admin");
        var services = scope.ServiceProvider;
        var meetings = services.GetRequiredService<IMeetingRepository>();
        var attendees = services.GetRequiredService<IMeetingAttendeeRepository>();
        var types = services.GetRequiredService<IMeetingTypeRepository>();
        var currentUser = services.GetRequiredService<ICurrentUserContext>();
        var permissions = new FakeActorPermissionContext { IsPlatformActor = true };   // no key at all
        var update = new UpdateMeetingHandler(
            meetings, new MeetingWriteAccess(meetings, attendees, currentUser, permissions), types, attendees, currentUser, _host.Mail);

        var written = await update.Handle(
            new UpdateMeetingCommand(scenario.Meeting.Id, new UpdateMeetingRequest(
                "Yeni başlık", _host.TypeId, Start, Start.AddHours(2), null, null, scenario.Meeting.Version), "corr-s30-10"),
            CancellationToken.None);
        var read = await new GetMeetingByIdHandler(
                meetings, types, attendees, services.GetRequiredService<IAgendaItemRepository>(), currentUser, permissions,
                services.GetRequiredService<IUserDisplayNameResolver>())
            .Handle(new GetMeetingByIdQuery(scenario.Meeting.Id, "corr-s30-10"), CancellationToken.None);

        Assert.True(written.IsSuccessful, $"{written.StatusCode} {written.ReasonCode}");
        await spec.Wrote(_host, scenario, null);
        Assert.True(read.Data!.CanManage);
    }

    // ── S30-11 — manage-all grants no visibility ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task S30_11_A_manage_all_holder_who_cannot_view_neither_reads_lists_nor_updates()
    {
        var start = new DateTimeOffset(2032, 5, 5, 9, 0, 0, TimeSpan.Zero);
        var meeting = await _host.SeedMeetingAsync(Host.Organizer, start, "Gizli toplantı " + Guid.NewGuid().ToString("N")[..8]);
        var holder = new Person(Host.Stranger, [MeetingPermissions.Read, MeetingPermissions.Update, MeetingPermissions.ManageAll]);
        var list = new Matrix.Call(HttpMethod.Get, $"{Meetings}?fromUtc=2032-05-05T00:00:00Z&toUtc=2032-05-06T00:00:00Z", null);
        var before = await StateAsync();

        var read = await ReadAsync(holder, meeting.Id);
        var listed = await SendAsync(holder, list);
        var update = await SendAsync(holder, new Matrix.Call(HttpMethod.Put, $"{Meetings}/{meeting.Id}", new
        {
            title = "Yeni başlık", meetingTypeId = _host.TypeId, startAt = start, endAt = start.AddHours(2),
            location = (string?)null, description = (string?)null, expectedVersion = 1
        }));

        Assert.Equal(HttpStatusCode.NotFound, read.Status);
        Assert.Equal(HttpStatusCode.OK, listed.Status);
        Assert.DoesNotContain(meeting.Id.ToString(), listed.Body, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(HttpStatusCode.NotFound, update.Status);
        Assert.Equal(before, await StateAsync());
        // The list really would name it: its organizer's list over the same window does.
        var organizers = await SendAsync(OrganizerWithUpdate, list);
        Assert.Contains(meeting.Id.ToString(), organizers.Body, StringComparison.OrdinalIgnoreCase);
    }

    // ── S30-14 — the two new texts are the pack's (§24.45), in all seven languages ───────────────────────────

    private static readonly IReadOnlyDictionary<string, (string ManageNotAllowed, string ManageAll)> Texts =
        new Dictionary<string, (string, string)>
        {
            ["en"] = ("Only the organizer or an authorized manager can change this meeting.", "Manage all"),
            ["tr"] = ("Bu toplantıyı yalnız düzenleyen ya da yetkili yönetici değiştirebilir.", "Tümünü yönet"),
            ["fr"] = ("Seul l'organisateur ou un responsable autorisé peut modifier cette réunion.", "Tout gérer"),
            ["es"] = ("Solo el organizador o un responsable autorizado puede cambiar esta reunión.", "Gestionar todo"),
            ["zh"] = ("只有组织者或获授权的管理者可以更改此会议。", "管理全部"),
            ["ar"] = ("لا يمكن تغيير هذا الاجتماع إلا للمنظم أو لمدير مخوّل.", "إدارة الكل"),
            ["ru"] = ("Изменить совещание может только организатор или уполномоченный руководитель.", "Управлять всеми")
        };

    public static IEnumerable<object[]> Languages() => Texts.Keys.Select(language => new object[] { language });

    [Theory]
    [MemberData(nameof(Languages))]
    public void S30_14_The_new_texts_are_the_packs_texts(string language)
    {
        var views = Path.Combine(RepoRoot(), "frontend", "Diten.Web", "Resources", "Views");

        Assert.Equal(
            Texts[language].ManageNotAllowed,
            ResxValue(Path.Combine(views, "Meetings", $"MeetingsIndex.{language}.resx"), "ErrorManageNotAllowed"));
        Assert.Equal(
            Texts[language].ManageAll,
            ResxValue(
                Path.Combine(views, "Governance", "RoleAssignments", $"RoleAssignmentsIndex.{language}.resx"),
                "ActionVerb_ManageAll"));
    }

    // ── S30-15 — CanManage does not carry the meeting's state ────────────────────────────────────────────────

    [Theory]
    [InlineData(MeetingLifecycle.Cancelled)]
    [InlineData(MeetingLifecycle.Completed)]
    public async Task S30_15_CanManage_is_the_same_on_a_cancelled_or_completed_meeting(MeetingLifecycle state)
    {
        var scenario = await PrepareAsync(SpecOf("UpdateMeeting"), Host.Organizer, state);

        Assert.True(CanManageOf(await ReadAsync(OrganizerWithUpdate, scenario.Meeting.Id)));
        Assert.False(CanManageOf(await ReadAsync(AttendeeWithUpdate, scenario.Meeting.Id)));
    }

    // ── plumbing ─────────────────────────────────────────────────────────────────────────────────────────────

    private static Matrix.Spec SpecOf(string handler) => Matrix.Handlers.Single(h => h.Name == handler);

    private Task<Matrix.Scenario> PrepareAsync(Matrix.Spec spec, Guid caller, MeetingLifecycle? lifecycle = null)
        => Matrix.PrepareOnAsync(_host, spec, caller, lifecycle: lifecycle);

    private Task<Host.Result> SendAsync(Person person, Matrix.Call call, string correlation = "corr-s30")
        => _host.SendAsync(
            call.Method, call.Path, call.Body, person.User, person.Keys, person.ReadAll, correlation, person.Tenant);

    private Task<Host.Result> ReadAsync(Person person, Guid meetingId)
        => SendAsync(person, new Matrix.Call(HttpMethod.Get, $"{Meetings}/{meetingId}", null));

    private static bool CanManageOf(Host.Result answer) => answer.Data.GetProperty("canManage").GetBoolean();

    /// <summary>What "nothing changed" compares: the database snapshot and the number of recorded mails.</summary>
    private async Task<(string Database, int Mails)> StateAsync() => (await _host.SnapshotAsync(), _host.Mail.Calls.Count);

    private static void AssertManageRefused(Host.Result answer)
    {
        Assert.Equal(HttpStatusCode.Forbidden, answer.Status);
        Assert.Equal(MeetingReasonCodes.ManageNotAllowed, answer.ReasonCode);
    }

    /// <summary>404, byte for byte what an id that does not exist answers, and nothing changed.</summary>
    private async Task AssertHiddenAsync(string handler, Person person)
    {
        var spec = SpecOf(handler);
        var scenario = await PrepareAsync(spec, person.User);
        var hiddenCall = spec.Request(_host, scenario);
        var missingCall = hiddenCall with
        {
            Path = hiddenCall.Path.Replace(scenario.Meeting.Id.ToString(), Guid.NewGuid().ToString(), StringComparison.Ordinal)
        };
        var before = await StateAsync();

        var hidden = await SendAsync(person, hiddenCall);
        var missing = await SendAsync(person, missingCall);

        Assert.Equal(HttpStatusCode.NotFound, hidden.Status);
        Assert.Equal(spec.NotFound.Code, hidden.ReasonCode);
        Assert.Equal(missing.Body, hidden.Body);
        Assert.Equal(before, await StateAsync());
    }

    private static string ResxValue(string path, string name)
        => XDocument.Load(path).Root!.Elements("data").Single(e => (string?)e.Attribute("name") == name).Element("value")!.Value;

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Resources")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the repo root (frontend/Diten.Web/Resources) from the test output directory.");
    }
}
