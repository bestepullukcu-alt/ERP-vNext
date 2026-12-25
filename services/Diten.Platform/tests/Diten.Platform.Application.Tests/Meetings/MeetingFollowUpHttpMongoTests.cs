using System.Net;
using System.Text.Json;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28-10 (P3) — the follow-up path over HTTP on the real controller, handlers and a test-owned replica set
/// (<see cref="MeetingAccessHttpMongoHost"/>): the create-replay decision tree (fixed 409, informative 409, completion,
/// lifecycle 409s, "link exists" 200), the scheduler as attendee (Q25), and the follow-up's own idempotency link checking its
/// target. The "first call cut off after <c>CreateMeetingCommand</c>" setup uses the host's fault hook: the next carried-line
/// insert throws, so the meeting exists and no follow-up link does.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class MeetingFollowUpHttpMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private const string Meetings = "/api/v1/meetings";
    private const string Database = "diten_platform_tx_meeting_follow_up";
    private static readonly DateTimeOffset Past = new(2031, 5, 5, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Next = new(2031, 5, 12, 9, 0, 0, TimeSpan.Zero);
    private const string SourceTitle = "Kaynak";
    private const string FollowUpTitle = "Kaynak (devam)"; // the handler's default: source title + " (devam)"

    private static readonly Guid Organizer = MeetingAccessHttpMongoHost.Organizer;
    private static readonly Guid Attendee = MeetingAccessHttpMongoHost.Attendee;
    private static readonly Guid Stranger = MeetingAccessHttpMongoHost.Stranger;
    private static readonly Guid Invitee = MeetingAccessHttpMongoHost.Invitee;
    private static readonly Guid Colleague = MeetingAccessHttpMongoHost.Colleague;
    private static readonly Guid Outsider = MeetingAccessHttpMongoHost.Outsider;

    private readonly DisposableMongoReplicaSet _mongo;

    public MeetingFollowUpHttpMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    private static string FollowUp(Guid sourceId) => $"{Meetings}/{sourceId}/follow-up";

    private static Dictionary<string, object?> Body(
        string key, IReadOnlyList<Guid>? attendees = null, Guid? organizer = null, IDictionary<string, object?>? extra = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["startAt"] = Next, ["endAt"] = Next.AddHours(1), ["attendeeUserIds"] = attendees,
            ["organizerUserId"] = organizer, ["idempotencyKey"] = key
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

    /// <summary>The fixed create-conflict body with a fixed correlation id: pinned bytes.</summary>
    private static string ConflictBody(string correlationId) =>
        "{\"data\":null,\"statusCode\":409,\"isSuccessful\":false,\"errors\":[\"A meeting with these details could not be created.\"],"
        + $"\"reason_code\":\"MEETING_CREATE_CONFLICT\",\"correlation_id\":\"{correlationId}\"}}";

    /// <summary>A meeting with the follow-up's five values (organizer is the source organizer), made through the API.</summary>
    private static async Task<Guid> ExistingWithTheFiveValuesAsync(MeetingAccessHttpMongoHost host, params Guid[] attendees)
    {
        var created = await host.PostAsync(Meetings, host.CreateBody(FollowUpTitle, Next, null, attendees), Organizer);
        Assert.Equal(HttpStatusCode.Created, created.Status);
        return created.Data.GetProperty("id").GetGuid();
    }

    private static async Task AssertWritesNothingAsync(
        MeetingAccessHttpMongoHost host, IReadOnlyDictionary<string, long> before, int mailBefore, Func<Task> act)
    {
        await act();
        Assert.Equal(before.OrderBy(p => p.Key).ToList(), (await host.WriteCountsAsync()).OrderBy(p => p.Key).ToList());
        Assert.Equal(mailBefore, host.Mail.Calls.Count);
    }

    // ── follow-up collision (review 03 F-24) ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_caller_who_cannot_view_the_existing_meeting_gets_the_fixed_409_and_nothing_is_written()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 2, Attendee);
        await ExistingWithTheFiveValuesAsync(host); // organizer only: the source attendee cannot view it
        var before = await host.WriteCountsAsync();
        var sourceLinks = (await host.LinksBySourceAsync(source.Id)).Count;

        await AssertWritesNothingAsync(host, before, host.Mail.Calls.Count, async () =>
        {
            var response = await host.PostAsync(FollowUp(source.Id), Body("key-hidden"), Attendee, correlationId: "corr-fu");

            Assert.Equal(HttpStatusCode.Conflict, response.Status);
            Assert.Equal("MEETING_CREATE_CONFLICT", response.ReasonCode);
            Assert.Equal(ConflictBody("corr-fu"), response.Body);
        });
        Assert.Equal(sourceLinks, (await host.LinksBySourceAsync(source.Id)).Count);
    }

    [Fact]
    public async Task A_caller_who_can_view_it_and_it_is_not_a_follow_up_of_the_source_gets_FOLLOW_UP_CONFLICT_with_only_the_id()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 2, Attendee);
        var existingId = await ExistingWithTheFiveValuesAsync(host, Attendee); // the attendee can view it, it follows nothing
        var before = await host.WriteCountsAsync();

        await AssertWritesNothingAsync(host, before, host.Mail.Calls.Count, async () =>
        {
            var response = await host.PostAsync(FollowUp(source.Id), Body("key-conflict"), Attendee);

            Assert.Equal(HttpStatusCode.Conflict, response.Status);
            Assert.Equal("MEETING_FOLLOW_UP_CONFLICT", response.ReasonCode);
            Assert.Contains("already exists and is not a follow-up of this meeting", response.Body, StringComparison.Ordinal);
            var data = response.Data;
            Assert.Equal(JsonValueKind.Object, data.ValueKind);
            var member = Assert.Single(data.EnumerateObject()); // K-12: `data` carries one member only
            Assert.Equal("meetingId", member.Name);
            Assert.Equal(existingId, member.Value.GetGuid());
        });
    }

    [Fact]
    public async Task A_first_call_cut_off_after_the_meeting_was_written_is_completed_by_the_retry_and_a_second_retry_writes_nothing()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 2);

        host.Fault.ThrowOnNextCarriedLine();
        var cutOff = await host.PostAsync(FollowUp(source.Id), Body("key-cut"), Organizer);
        Assert.True((int)cutOff.Status >= 500);
        var meeting = Assert.Single((await host.MeetingsAsync()).Where(m => m.FollowUpOfMeetingId == source.Id));
        Assert.Empty((await host.AgendaLinesOfAsync(meeting.Id)).Where(a => a.CarriedFromMeetingId == source.Id));
        Assert.DoesNotContain(await host.LinksBySourceAsync(source.Id), l => l.LinkType == RecordLinkTypes.FollowUp);

        var retry = await host.PostAsync(FollowUp(source.Id), Body("key-cut"), Organizer);

        Assert.Equal(HttpStatusCode.OK, retry.Status);
        Assert.Equal(meeting.Id, retry.Data.GetProperty("meetingId").GetGuid());
        Assert.Equal(2, retry.Data.GetProperty("carriedAgendaItemCount").GetInt32());
        Assert.Equal(2, (await host.AgendaLinesOfAsync(meeting.Id)).Count(a => a.CarriedFromMeetingId == source.Id));
        Assert.Single(await host.LinksBySourceAsync(source.Id), l => l.LinkType == RecordLinkTypes.FollowUp);

        var before = await host.WriteCountsAsync();
        await AssertWritesNothingAsync(host, before, host.Mail.Calls.Count, async () =>
        {
            var second = await host.PostAsync(FollowUp(source.Id), Body("key-cut"), Organizer);
            Assert.Equal(HttpStatusCode.OK, second.Status);
            Assert.Equal(meeting.Id, second.Data.GetProperty("meetingId").GetGuid());
            Assert.Equal(2, second.Data.GetProperty("carriedAgendaItemCount").GetInt32());
        });
    }

    [Theory]
    [InlineData(MeetingLifecycle.Cancelled, "MEETING_CANCELLED")]
    [InlineData(MeetingLifecycle.Completed, "MEETING_COMPLETED")]
    public async Task A_completion_on_a_cancelled_or_completed_meeting_is_the_lifecycle_409_and_writes_nothing(
        MeetingLifecycle lifecycle, string reasonCode)
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 2);
        host.Fault.ThrowOnNextCarriedLine();
        await host.PostAsync(FollowUp(source.Id), Body("key-life"), Organizer);
        var meeting = Assert.Single((await host.MeetingsAsync()).Where(m => m.FollowUpOfMeetingId == source.Id));
        await host.SetLifecycleAsync(meeting.Id, lifecycle);
        var before = await host.WriteCountsAsync();
        var sourceLinks = (await host.LinksBySourceAsync(source.Id)).Count;
        var targetLinks = (await host.LinksBySourceAsync(meeting.Id)).Count; // the cut-off call left its first agenda link

        await AssertWritesNothingAsync(host, before, host.Mail.Calls.Count, async () =>
        {
            var response = await host.PostAsync(FollowUp(source.Id), Body("key-life"), Organizer);

            Assert.Equal(HttpStatusCode.Conflict, response.Status);
            Assert.Equal(reasonCode, response.ReasonCode);
        });
        Assert.Equal(sourceLinks, (await host.LinksBySourceAsync(source.Id)).Count);
        Assert.Equal(targetLinks, (await host.LinksBySourceAsync(meeting.Id)).Count); // no agenda link written by the refused call
        Assert.Empty((await host.AgendaLinesOfAsync(meeting.Id)).Where(a => a.CarriedFromMeetingId == source.Id));
    }

    [Theory]
    [InlineData(MeetingLifecycle.Cancelled)]
    [InlineData(MeetingLifecycle.Completed)]
    public async Task A_link_written_by_another_call_answers_200_whatever_the_lifecycle_and_writes_nothing(MeetingLifecycle lifecycle)
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 2);
        var first = await host.PostAsync(FollowUp(source.Id), Body("key-first"), Organizer);
        Assert.Equal(HttpStatusCode.Created, first.Status);
        var meetingId = first.Data.GetProperty("meetingId").GetGuid();
        await host.SetLifecycleAsync(meetingId, lifecycle);
        var before = await host.WriteCountsAsync();

        await AssertWritesNothingAsync(host, before, host.Mail.Calls.Count, async () =>
        {
            // another idempotency key, the same five values: the create replay lands on the cancelled/completed follow-up
            var response = await host.PostAsync(FollowUp(source.Id), Body("key-other"), Organizer);

            Assert.Equal(HttpStatusCode.OK, response.Status);
            Assert.Equal(meetingId, response.Data.GetProperty("meetingId").GetGuid());
            Assert.Equal(2, response.Data.GetProperty("carriedAgendaItemCount").GetInt32());
        });
    }

    [Fact]
    public async Task A_cancelled_meeting_that_is_not_a_follow_up_of_the_source_is_FOLLOW_UP_CONFLICT_never_MEETING_CANCELLED()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1);
        var existingId = await ExistingWithTheFiveValuesAsync(host);
        await host.SetLifecycleAsync(existingId, MeetingLifecycle.Cancelled);
        var before = await host.WriteCountsAsync();

        await AssertWritesNothingAsync(host, before, host.Mail.Calls.Count, async () =>
        {
            var response = await host.PostAsync(FollowUp(source.Id), Body("key-cancelled"), Organizer);

            Assert.Equal(HttpStatusCode.Conflict, response.Status);
            Assert.Equal("MEETING_FOLLOW_UP_CONFLICT", response.ReasonCode);
        });
    }

    // ── no personal value in a refusal's log or body (S28 P5 D2) ─────────────────────────────────────────────

    [Theory]
    [InlineData("MEETING_CREATE_CONFLICT")]
    [InlineData("MEETING_FOLLOW_UP_CONFLICT")]
    [InlineData("MEETING_CONCURRENCY_CONFLICT")]
    public async Task A_follow_up_409_leaves_no_made_up_personal_value_and_no_index_error_in_the_log_or_the_answer(string reasonCode)
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        await PlatformSchemaManifest.ApplyAsync(host.Database, [SchemaProfile.Meetings]); // the carried-line unique index
        host.SetDisplayName(Organizer, S28Pii.Person);
        host.SetDisplayName(Attendee, S28Pii.Person);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, S28Pii.Title, 1, Attendee);
        await host.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).UpdateOneAsync(
            m => m.Id == source.Id,
            Builders<Meeting>.Update.Set(m => m.Description, S28Pii.Description).Set(m => m.Location, S28Pii.Place));
        var values = new Dictionary<string, object?> { ["description"] = S28Pii.Description, ["location"] = S28Pii.Place };
        if (reasonCode != "MEETING_CONCURRENCY_CONFLICT")
        {
            // A meeting with the follow-up's five values that follows nothing: hidden from the attendee, or visible to them.
            Guid[] attendees = reasonCode == "MEETING_CREATE_CONFLICT" ? [] : [Attendee];
            var existing = await host.SendAsync(
                HttpMethod.Post, Meetings, host.CreateBody(S28Pii.Title + " (devam)", Next, null, attendees, extra: values),
                Organizer, email: S28Pii.Email);
            Assert.Equal(HttpStatusCode.Created, existing.Status);
        }
        else
        {
            host.Fault.LoseNextCarriedLine(); // another call writes the line between this call's read and its write
        }

        var position = host.Logs.Position;

        var answer = await host.SendAsync(
            HttpMethod.Post, FollowUp(source.Id), Body("key-pii", extra: values), Attendee, email: S28Pii.Email);

        Assert.Equal((409, reasonCode), ((int)answer.Status, answer.ReasonCode));
        S28Pii.AssertAbsent(host.Logs, position, answer.Body);
        foreach (var mongoText in new[] { "E11000", "ux_meeting_agenda_items_tenant_meeting_carried_link" })
        {
            Assert.DoesNotContain(mongoText, host.Logs.Since(position), StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(mongoText, answer.Body, StringComparison.OrdinalIgnoreCase);
        }
    }

    // ── scheduler as attendee (owner answer Q25) ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_source_attendee_who_is_not_the_organizer_is_added_to_the_new_meeting_Accepted_and_gets_no_invitation_item()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1, Attendee);

        var response = await host.PostAsync(FollowUp(source.Id), Body("key-q25"), Attendee);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var newId = response.Data.GetProperty("meetingId").GetGuid();
        var rows = await host.AttendeesOfAsync(newId);
        Assert.Equal(2, rows.Count);
        Assert.Equal(InvitationResponse.Accepted, rows.Single(a => a.UserId == Organizer).InvitationResponse);
        Assert.Equal(InvitationResponse.Accepted, rows.Single(a => a.UserId == Attendee).InvitationResponse);

        var read = await host.SendAsync(HttpMethod.Get, $"{Meetings}/{newId}", null, Attendee);
        Assert.Equal(HttpStatusCode.OK, read.Status);

        // the invite mail is sent with the scheduler as the acting user: the mailer leaves the acting user out of its recipients
        var invite = Assert.Single(host.Mail.Calls, c => c.Kind == "invite" && c.MeetingId == newId);
        Assert.Equal(Attendee, invite.ActingUserId);

        Assert.DoesNotContain(await host.WorkItemsOfAsync(Attendee), item => item.Source.DeepLink == $"/Meetings/{newId}");
    }

    [Fact]
    public async Task The_source_organizer_who_stays_the_organizer_gets_one_attendee_row_as_today()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1, Attendee);

        var response = await host.PostAsync(FollowUp(source.Id), Body("key-organizer"), Organizer);

        var rows = await host.AttendeesOfAsync(response.Data.GetProperty("meetingId").GetGuid());
        Assert.Equal(Organizer, Assert.Single(rows).UserId);
    }

    [Fact]
    public async Task A_read_all_holder_who_is_no_party_of_the_source_is_not_added()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1, Attendee);

        var response = await host.PostAsync(FollowUp(source.Id), Body("key-readall"), Stranger, readAll: true);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var rows = await host.AttendeesOfAsync(response.Data.GetProperty("meetingId").GetGuid());
        Assert.Equal(Organizer, Assert.Single(rows).UserId);
    }

    [Fact]
    public async Task A_request_that_already_names_the_scheduler_gets_exactly_one_scheduler_row_Accepted()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1, Attendee);

        var response = await host.PostAsync(FollowUp(source.Id), Body("key-named", [Attendee]), Attendee);

        var rows = await host.AttendeesOfAsync(response.Data.GetProperty("meetingId").GetGuid());
        var row = Assert.Single(rows, a => a.UserId == Attendee);
        Assert.Equal(InvitationResponse.Accepted, row.InvitationResponse);
        Assert.Equal(2, rows.Count);
    }

    [Fact]
    public async Task A_retry_with_the_same_key_answers_200_from_the_follow_ups_own_link_and_adds_no_second_scheduler_row()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1, Attendee);
        var first = await host.PostAsync(FollowUp(source.Id), Body("key-retry"), Attendee);
        var newId = first.Data.GetProperty("meetingId").GetGuid();

        var retry = await host.PostAsync(FollowUp(source.Id), Body("key-retry"), Attendee);

        Assert.Equal(HttpStatusCode.OK, retry.Status);
        Assert.Equal(newId, retry.Data.GetProperty("meetingId").GetGuid());
        Assert.Equal(2, (await host.AttendeesOfAsync(newId)).Count);
    }

    [Fact]
    public async Task The_organizer_branch_of_the_party_rule_works_when_the_organizer_has_no_attendee_row_on_the_source()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1);
        await host.RemoveAttendeeRowAsync(source.Id, Organizer); // before S27-8 a reassigned organizer can have none

        var response = await host.PostAsync(FollowUp(source.Id), Body("key-branch", organizer: Colleague), Organizer);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var rows = await host.AttendeesOfAsync(response.Data.GetProperty("meetingId").GetGuid());
        Assert.Equal(InvitationResponse.Accepted, rows.Single(a => a.UserId == Colleague).InvitationResponse);
        Assert.Equal(InvitationResponse.Accepted, rows.Single(a => a.UserId == Organizer).InvitationResponse);
    }

    [Fact]
    public async Task A_non_party_who_lists_themself_gets_a_Pending_row_and_an_invitation_item()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1, Attendee);

        var response = await host.PostAsync(FollowUp(source.Id), Body("key-nonparty", [Stranger]), Stranger, readAll: true);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var newId = response.Data.GetProperty("meetingId").GetGuid();
        Assert.Equal(InvitationResponse.Pending, Assert.Single(await host.AttendeesOfAsync(newId), a => a.UserId == Stranger).InvitationResponse);
        var item = Assert.Single(await host.WorkItemsOfAsync(Stranger));
        Assert.Equal(WorkItemContract.IntentMeetingInvite, item.WorkIntent);
        Assert.Equal($"/Meetings/{newId}", item.Source.DeepLink);
    }

    [Fact]
    public async Task A_party_outside_the_eligibility_filter_still_gets_the_follow_up_with_its_link_and_lines_and_no_row()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 2, Outsider);

        var response = await host.PostAsync(FollowUp(source.Id), Body("key-outsider"), Outsider);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var newId = response.Data.GetProperty("meetingId").GetGuid();
        Assert.Single(await host.LinksBySourceAsync(source.Id), l => l.LinkType == RecordLinkTypes.FollowUp && l.TargetRecordId == newId);
        Assert.Equal(2, (await host.AgendaLinesOfAsync(newId)).Count(a => a.CarriedFromMeetingId == source.Id));
        Assert.DoesNotContain(await host.AttendeesOfAsync(newId), a => a.UserId == Outsider);
    }

    // ── the idempotency link checks its target (review 06 F-35) ───────────────────────────────────────────────

    [Fact]
    public async Task A_scheduler_removed_from_the_new_meeting_gets_the_fixed_409_on_retry_and_the_200_while_still_an_attendee()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 2, Attendee);
        var first = await host.PostAsync(FollowUp(source.Id), Body("key-target"), Attendee);
        Assert.Equal(HttpStatusCode.Created, first.Status);
        var newId = first.Data.GetProperty("meetingId").GetGuid();

        var stillAttendee = await host.PostAsync(FollowUp(source.Id), Body("key-target"), Attendee);
        Assert.Equal(HttpStatusCode.OK, stillAttendee.Status);
        Assert.Equal(newId, stillAttendee.Data.GetProperty("meetingId").GetGuid());
        Assert.Equal(2, stillAttendee.Data.GetProperty("carriedAgendaItemCount").GetInt32());

        await host.RemoveAttendeeRowAsync(newId, Attendee); // the new meeting's organizer removed them; they stay on the source
        var before = await host.WriteCountsAsync();

        await AssertWritesNothingAsync(host, before, host.Mail.Calls.Count, async () =>
        {
            var removed = await host.PostAsync(FollowUp(source.Id), Body("key-target"), Attendee, correlationId: "corr-target");

            Assert.Equal(HttpStatusCode.Conflict, removed.Status);
            Assert.Equal(ConflictBody("corr-target"), removed.Body);
            Assert.DoesNotContain(newId.ToString(), removed.Body, StringComparison.OrdinalIgnoreCase);
        });
    }

    // ── the command-only parameter cannot be set from the body (P2 completion, K-15) ─────────────────────────────

    [Theory]
    [InlineData("preAcceptedUserId")]
    [InlineData("PreAcceptedUserId")]
    public async Task Only_the_schedulers_own_row_is_Accepted_a_body_field_naming_an_invitee_changes_nothing(string spelling)
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, SourceTitle, 1, Attendee);
        var body = Body("key-body-" + spelling, [Invitee], extra: new Dictionary<string, object?> { [spelling] = Invitee });

        var response = await host.PostAsync(FollowUp(source.Id), body, Attendee);

        Assert.Equal(HttpStatusCode.Created, response.Status);
        var rows = await host.AttendeesOfAsync(response.Data.GetProperty("meetingId").GetGuid());
        Assert.Equal(InvitationResponse.Pending, rows.Single(a => a.UserId == Invitee).InvitationResponse);
        Assert.Equal(InvitationResponse.Accepted, rows.Single(a => a.UserId == Attendee).InvitationResponse);
        Assert.Equal(InvitationResponse.Accepted, rows.Single(a => a.UserId == Organizer).InvitationResponse);
        Assert.Single(await host.WorkItemsOfAsync(Invitee));
    }
}
