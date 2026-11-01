using System.Net;
using System.Text.Json;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Enums.Meetings;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28-10 (P2) — the create path, measured over HTTP on the real <c>MeetingsController</c>, the real handlers,
/// real repositories and a test-owned replica set (<see cref="MeetingAccessHttpMongoHost"/>): the create replay (200 for
/// who can view, one fixed 409 body for who cannot), the <c>FollowUpOfMeetingId</c> 404, the creator rule in its
/// four create states plus the follow-up endpoint, and the proof that the two command-only parameters cannot be set from
/// a request body. Every refusal is followed by a count of what the database holds.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class MeetingCreatePathHttpMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private const string Meetings = "/api/v1/meetings";
    private const string Database = "diten_platform_tx_meeting_create_path";
    private static readonly DateTimeOffset Day = new(2031, 3, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly Guid Organizer = MeetingAccessHttpMongoHost.Organizer;
    private static readonly Guid Attendee = MeetingAccessHttpMongoHost.Attendee;
    private static readonly Guid Stranger = MeetingAccessHttpMongoHost.Stranger;
    private static readonly Guid Invitee = MeetingAccessHttpMongoHost.Invitee;
    private static readonly Guid Colleague = MeetingAccessHttpMongoHost.Colleague;

    private readonly DisposableMongoReplicaSet _mongo;

    public MeetingCreatePathHttpMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    private static void AssertSameCounts(
        IReadOnlyDictionary<string, long> before, IReadOnlyDictionary<string, long> after, int mailBefore, int mailAfter)
    {
        Assert.Equal(before.OrderBy(p => p.Key).ToList(), after.OrderBy(p => p.Key).ToList());
        Assert.Equal(mailBefore, mailAfter);
    }

    // ── create replay (S28-10, pack "create replay" row) ────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_non_viewer_who_sends_the_five_key_values_of_an_existing_meeting_gets_the_fixed_409_and_the_organizer_gets_200()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        const string title = "Gizli yönetim gözden geçirmesi";
        var created = await host.PostAsync(Meetings, host.CreateBody(title, Day, null, [Attendee]), Organizer);
        Assert.Equal(HttpStatusCode.Created, created.Status);
        var meetingId = created.Data.GetProperty("id").GetGuid();
        var before = await host.WriteCountsAsync();
        var mailBefore = host.Mail.Calls.Count;

        // The stranger holds `create`, names the organizer and the five values, and lists themself so the creator rule passes.
        var replayBody = host.CreateBody(title, Day, Organizer, [Stranger]);
        var first = await host.PostAsync(Meetings, replayBody, Stranger, correlationId: "corr-replay");
        var second = await host.PostAsync(Meetings, replayBody, Stranger, correlationId: "corr-replay");

        Assert.Equal(HttpStatusCode.Conflict, first.Status);
        Assert.Equal("MEETING_CREATE_CONFLICT", first.ReasonCode);
        Assert.Equal(first.Body, second.Body); // same bytes, with the same correlation header
        Assert.Equal(ConflictBody, first.Body);
        foreach (var leaked in new[] { meetingId.ToString(), title, "Katılımcı", "Organizatör", Attendee.ToString(), Organizer.ToString() })
        {
            Assert.DoesNotContain(leaked, first.Body, StringComparison.OrdinalIgnoreCase);
        }

        AssertSameCounts(before, await host.WriteCountsAsync(), mailBefore, host.Mail.Calls.Count);

        // The organizer sends the same request they made first: 200 and the meeting, nothing new written.
        var again = await host.PostAsync(Meetings, host.CreateBody(title, Day, null, [Attendee]), Organizer);
        Assert.Equal(HttpStatusCode.OK, again.Status);
        Assert.Equal(meetingId, again.Data.GetProperty("id").GetGuid());
        AssertSameCounts(before, await host.WriteCountsAsync(), mailBefore, host.Mail.Calls.Count);
    }

    /// <summary>The 409 body with a fixed correlation id: pinned, so any field a future change adds shows up here.</summary>
    private const string ConflictBody = """{"data":null,"statusCode":409,"isSuccessful":false,"errors":["A meeting with these details could not be created."],"reason_code":"MEETING_CREATE_CONFLICT","correlation_id":"corr-replay"}""";

    // ── FollowUpOfMeetingId (S28-10) ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_create_that_names_a_meeting_the_caller_cannot_view_is_404_byte_identical_to_an_id_that_does_not_exist()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var hidden = await host.SeedMeetingAsync(Organizer, Day, "Gizli", Attendee);
        var before = await host.WriteCountsAsync();
        var mailBefore = host.Mail.Calls.Count;

        var named = await host.PostAsync(
            Meetings, host.CreateBody("Devam", Day.AddDays(7), null, followUpOfMeetingId: hidden.Id), Stranger, correlationId: "corr-follow");
        var missing = await host.PostAsync(
            Meetings, host.CreateBody("Devam", Day.AddDays(7), null, followUpOfMeetingId: Guid.NewGuid()), Stranger, correlationId: "corr-follow");

        Assert.Equal(HttpStatusCode.NotFound, named.Status);
        Assert.Equal("MEETING_FOLLOW_UP_NOT_FOUND", named.ReasonCode);
        Assert.Equal(missing.Body, named.Body);
        Assert.DoesNotContain(hidden.Id.ToString(), named.Body, StringComparison.OrdinalIgnoreCase);
        AssertSameCounts(before, await host.WriteCountsAsync(), mailBefore, host.Mail.Calls.Count);

        // Positive control: a party of the named meeting may name it.
        var allowed = await host.PostAsync(
            Meetings, host.CreateBody("Devam", Day.AddDays(7), null, followUpOfMeetingId: hidden.Id), Attendee);
        Assert.Equal(HttpStatusCode.Created, allowed.Status);
    }

    // ── creator rule (S28-10, F-19) ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task The_creator_rule_over_HTTP_in_its_four_create_states()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var before = await host.WriteCountsAsync();

        // 1 — names another organizer, is not among the attendees, no read-all: 400, nothing exists.
        var refused = await host.PostAsync(Meetings, host.CreateBody("Kural 1", Day, Organizer, [Colleague]), Stranger);
        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal("MEETING_CREATOR_CANNOT_VIEW", refused.ReasonCode);
        Assert.Contains("Name yourself as organizer or attendee.", refused.Body, StringComparison.Ordinal);
        AssertSameCounts(before, await host.WriteCountsAsync(), 0, host.Mail.Calls.Count);

        // 2 — the same request with the creator added as an attendee: 201, and its retry gives 200 with the same id (K11).
        var withSelf = host.CreateBody("Kural 1", Day, Organizer, [Colleague, Stranger]);
        var created = await host.PostAsync(Meetings, withSelf, Stranger);
        var retry = await host.PostAsync(Meetings, withSelf, Stranger);
        Assert.Equal(HttpStatusCode.Created, created.Status);
        Assert.Equal(HttpStatusCode.OK, retry.Status);
        Assert.Equal(created.Data.GetProperty("id").GetGuid(), retry.Data.GetProperty("id").GetGuid());

        // 3 — a read-all creator who is not on the meeting: 201.
        var readAll = await host.PostAsync(Meetings, host.CreateBody("Kural 3", Day, Organizer, [Colleague]), Stranger, readAll: true);
        Assert.Equal(HttpStatusCode.Created, readAll.Status);

        // 4 — organizerUserId: null (what the create form sends) always passes.
        var self = await host.PostAsync(Meetings, host.CreateBody("Kural 4", Day, null), Stranger);
        Assert.Equal(HttpStatusCode.Created, self.Status);
    }

    [Fact]
    public async Task A_source_attendee_who_is_not_the_organizer_schedules_a_follow_up_with_no_attendees_and_gets_201()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var source = await host.SeedMeetingAsync(Organizer, Day.AddDays(-7), "Kaynak", Attendee);

        var response = await host.PostAsync(
            $"{Meetings}/{source.Id}/follow-up", FollowUpBody(Day, "key-attendee"), Attendee);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var newId = response.Data.GetProperty("meetingId").GetGuid();
        var created = (await host.MeetingsAsync()).Single(m => m.Id == newId);
        Assert.Equal(source.Id, created.FollowUpOfMeetingId);
        Assert.Equal(Organizer, created.OrganizerUserId); // the attendee is not on the new meeting; the rule was not applied
    }

    [Fact]
    public async Task A_scheduler_who_is_no_party_of_the_source_only_reaches_it_through_read_all_and_then_the_rule_passes_by_read_all()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var source = await host.SeedMeetingAsync(Organizer, Day.AddDays(-7), "Kaynak", Attendee);

        // Without read-all the source is not even visible (the follow-up handler's own 404).
        var hidden = await host.PostAsync($"{Meetings}/{source.Id}/follow-up", FollowUpBody(Day, "key-none"), Stranger);
        Assert.Equal(HttpStatusCode.NotFound, hidden.Status);
        Assert.Equal("MEETING_FOLLOW_UP_NOT_FOUND", hidden.ReasonCode);

        // With read-all the creator rule is still applied (non-party) and passes because read-all views everything.
        var viaReadAll = await host.PostAsync($"{Meetings}/{source.Id}/follow-up", FollowUpBody(Day, "key-readall"), Stranger, readAll: true);
        Assert.Equal(HttpStatusCode.Created, viaReadAll.Status);
    }

    // ── command-only parameters cannot be set from a body (S28-10, review 05 F-31) ──────────────────────────────────

    [Theory]
    [InlineData("preAcceptedUserId")]
    [InlineData("PreAcceptedUserId")]
    public async Task A_PreAcceptedUserId_in_the_body_of_a_create_is_ignored_the_invitee_stays_Pending_with_an_invite_item(string spelling)
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var body = host.CreateBody(
            "Davet " + spelling, Day, null, [Invitee], extra: new Dictionary<string, object?> { [spelling] = Invitee });

        var response = await host.PostAsync(Meetings, body, Organizer);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var meetingId = response.Data.GetProperty("id").GetGuid();
        var row = Assert.Single((await host.AttendeesOfAsync(meetingId)).Where(a => a.UserId == Invitee));
        Assert.Equal(InvitationResponse.Pending, row.InvitationResponse);
        var item = Assert.Single(await host.WorkItemsOfAsync(Invitee));
        Assert.Equal(WorkItemContract.IntentMeetingInvite, item.WorkIntent);
        Assert.Equal($"/Meetings/{meetingId}", item.Source.DeepLink);
    }

    [Theory]
    [InlineData("preAcceptedUserId")]
    [InlineData("PreAcceptedUserId")]
    public async Task A_PreAcceptedUserId_in_the_body_of_a_follow_up_is_ignored_the_invitee_stays_Pending(string spelling)
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var source = await host.SeedMeetingAsync(Organizer, Day.AddDays(-7), "Kaynak");
        var body = FollowUpBody(Day, "key-" + spelling, [Invitee], new Dictionary<string, object?> { [spelling] = Invitee });

        var response = await host.PostAsync($"{Meetings}/{source.Id}/follow-up", body, Organizer);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var newId = response.Data.GetProperty("meetingId").GetGuid();
        var row = Assert.Single((await host.AttendeesOfAsync(newId)).Where(a => a.UserId == Invitee));
        Assert.Equal(InvitationResponse.Pending, row.InvitationResponse);
        Assert.Single(await host.WorkItemsOfAsync(Invitee));
    }

    [Theory]
    [InlineData("requireCreatorCanView")]
    [InlineData("RequireCreatorCanView")]
    public async Task A_RequireCreatorCanView_false_in_the_body_does_not_switch_the_creator_rule_off(string spelling)
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var before = await host.WriteCountsAsync();
        var body = host.CreateBody(
            "Kural dışı", Day, Organizer, [Colleague], extra: new Dictionary<string, object?> { [spelling] = false });

        var response = await host.PostAsync(Meetings, body, Stranger);

        Assert.Equal(HttpStatusCode.BadRequest, response.Status);
        Assert.Equal("MEETING_CREATOR_CANNOT_VIEW", response.ReasonCode);
        AssertSameCounts(before, await host.WriteCountsAsync(), 0, host.Mail.Calls.Count);
    }

    private static Dictionary<string, object?> FollowUpBody(
        DateTimeOffset start, string idempotencyKey, IReadOnlyList<Guid>? attendees = null, IDictionary<string, object?>? extra = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["startAt"] = start,
            ["endAt"] = start.AddHours(1),
            ["attendeeUserIds"] = attendees,
            ["idempotencyKey"] = idempotencyKey
        };
        if (extra is not null)
        {
            foreach (var pair in extra)
            {
                body[pair.Key] = pair.Value;
            }
        }

        return body;
    }
}
