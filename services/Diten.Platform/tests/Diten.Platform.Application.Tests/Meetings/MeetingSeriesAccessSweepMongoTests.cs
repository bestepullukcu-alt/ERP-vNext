using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Meetings.RecordLinks;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Features.Notifications;
using Diten.Platform.Application.Features.Notifications.Services;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using Diten.Platform.Infrastructure.Settings;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

using Task = System.Threading.Tasks.Task;

/// <summary>
/// MOD-0357 S28-11 (P4) — the series rows of the access matrix, at HANDLER level on a REAL database in the shape of
/// <see cref="MeetingSeriesSweepEndToEndMongoTests"/>: the sweep has no endpoint, so the REAL
/// <see cref="GenerateDueMeetingSeriesHandler"/> drives the REAL create and follow-up handlers over the real repositories, with
/// no user behind it (the signed-in id is empty) and the series organizer as the marker's acting identity. The warnings the
/// handler logs are captured on a test logger. Six situations (the pack's S28-11 rows):
/// <list type="number">
///   <item><b>attack</b> — a <c>series-manage</c> holder who cannot view the last generated meeting: the occurrence is made
///     unchained, nothing is read or carried from the source, exactly one warning.</item>
///   <item><b>legitimate hand-over</b> — the new organizer is an attendee of the last meeting: two occurrences, the second
///     chained to the first.</item>
///   <item><b>true organizer</b> — as today: the meeting holds the organizer and the series attendees and no one else.</item>
///   <item><b>collision</b> — the five values already name a meeting the organizer cannot view: <c>failed</c>, nothing written,
///     the claim marker stays, and the next occurrence chains from the same source again.</item>
///   <item><b>unlinked cancelled or completed follow-up</b> — the colliding meeting follows the source but has no link and has
///     left <c>Scheduled</c>: <c>failed</c>.</item>
///   <item><b>unchained fallback</b> — a failed create is <c>failed</c> and the marker stays; a series whose last meeting is
///     deleted carries on unchained.</item>
/// </list>
/// </summary>
[Trait("Category", "Mongo")]
public sealed class MeetingSeriesAccessSweepMongoTests : IAsyncLifetime
{
    private static readonly DateTimeOffset First = new(2031, 3, 3, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Second = First.AddDays(7);

    private readonly Guid _organizer = Guid.NewGuid();   // the series organizer
    private readonly Guid _alice = Guid.NewGuid();
    private readonly Guid _bob = Guid.NewGuid();
    private readonly Guid _victim = Guid.NewGuid();      // organizes a meeting the series organizer is not part of
    private readonly Guid _other = Guid.NewGuid();

    private MongoIntegrationHarness _harness = null!;
    private MeetingRepository _meetings = null!;
    private MeetingTypeRepository _types = null!;
    private MeetingAttendeeRepository _attendees = null!;
    private MeetingSeriesRepository _series = null!;
    private AgendaItemRepository _agenda = null!;
    private RecordLinkRepository _links = null!;
    private TaskItemRepository _tasks = null!;
    private readonly FakeEligibilityMediator _eligibility = new();
    private readonly CapturingLogger _log = new();
    private Guid _typeId;

    public async Task InitializeAsync()
    {
        _harness = await MongoIntegrationHarness.CreateAsync(SchemaProfile.Meetings, SchemaProfile.WorkflowWorkCenter);
        _meetings = new MeetingRepository(_harness.DbContext, _harness.TenantContext);
        _types = new MeetingTypeRepository(_harness.DbContext, _harness.TenantContext);
        _attendees = new MeetingAttendeeRepository(_harness.DbContext, _harness.TenantContext);
        _series = new MeetingSeriesRepository(_harness.DbContext, _harness.TenantContext);
        _agenda = new AgendaItemRepository(_harness.DbContext, _harness.TenantContext);
        _links = new RecordLinkRepository(_harness.DbContext, _harness.TenantContext);
        _tasks = new TaskItemRepository(
            _harness.DbContext, _harness.TenantContext, new TaskTransitionRepository(_harness.DbContext, _harness.TenantContext));
        _eligibility.EligibleUserIds.UnionWith([_organizer, _alice, _bob, _victim, _other]);
        _typeId = (await _types.CreateAsync(new MeetingType
        {
            TenantId = _harness.TenantId, Name = "S28-11 " + Guid.NewGuid(), CreatedBy = "test"
        })).Id;
    }

    public async Task DisposeAsync()
    {
        var tenant = _harness.TenantId;
        await _harness.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).DeleteManyAsync(x => x.TenantId == tenant);
        await _harness.Database.GetCollection<MeetingAttendee>(PlatformCollections.MeetingAttendees).DeleteManyAsync(x => x.TenantId == tenant);
        await _harness.Database.GetCollection<MeetingType>(PlatformCollections.MeetingTypes).DeleteManyAsync(x => x.TenantId == tenant);
        await _harness.Database.GetCollection<MeetingSeries>(PlatformCollections.MeetingSeries).DeleteManyAsync(x => x.TenantId == tenant);
        await _harness.Database.GetCollection<AgendaItem>(PlatformCollections.MeetingAgendaItems).DeleteManyAsync(x => x.TenantId == tenant);
        await _harness.Database.GetCollection<RecordLink>(PlatformCollections.MeetingRecordLinks).DeleteManyAsync(x => x.TenantId == tenant);
        await _harness.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).DeleteManyAsync(x => x.TenantId == tenant);
        await _harness.DisposeAsync();
    }

    // ── 1. attack ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Attack_a_series_organizer_who_cannot_view_the_last_meeting_gets_an_unchained_occurrence_with_nothing_from_the_source_and_one_warning()
    {
        var source = await MeetingAsync("Başkasının toplantısı", _victim, [_victim, _other]);
        await OpenActionAsync(source);
        var series = await SeriesAsync(source.Id);
        var sourceBefore = await StateOfAsync(source.Id);

        var result = await RunAsync(First);

        Assert.Equal((1, 0), (result.MeetingsGenerated, result.Failed));
        var created = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id));
        Assert.Null(created.FollowUpOfMeetingId);                                    // not chained
        Assert.Equal(_organizer, created.OrganizerUserId);
        Assert.Empty(await _agenda.ListByMeetingIdAsync(created.Id));                // nothing carried from the source
        Assert.Empty(await _links.ListBySourceAsync([created.Id]));                  // no link to the source's tasks
        Assert.Equal(sourceBefore, await StateOfAsync(source.Id));                   // the source is untouched
        Assert.Equal(created.Id, (await _series.GetByIdAsync(series.Id))!.LastGeneratedMeetingId);
        var warning = Assert.Single(_log.Warnings);
        Assert.Contains("meetings.series.chain_broken", warning, StringComparison.Ordinal);
    }

    // ── 2. legitimate hand-over ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Hand_over_a_new_organizer_who_attends_the_last_meeting_chains_the_next_occurrence_and_that_one_chains_the_following()
    {
        var source = await MeetingAsync("Önceki düzenleyenin toplantısı", _victim, [_victim, _organizer]);
        await OpenActionAsync(source);
        await SeriesAsync(source.Id);

        var one = await RunAsync(First);
        var firstOccurrence = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id));
        var two = await RunAsync(Second);

        Assert.Equal((1, 0), (one.MeetingsGenerated, one.Failed));
        Assert.Equal(source.Id, firstOccurrence.FollowUpOfMeetingId);                // chained: the organizer attends the source
        Assert.Single(await _agenda.ListByMeetingIdAsync(firstOccurrence.Id));       // and the open action came with it
        Assert.Equal((1, 0), (two.MeetingsGenerated, two.Failed));
        var secondOccurrence = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id && m.Id != firstOccurrence.Id));
        Assert.Equal(firstOccurrence.Id, secondOccurrence.FollowUpOfMeetingId);      // the organizer organizes the first one
        Assert.Empty(_log.Warnings);
    }

    /// <summary>S28 P5 A1 — the pack's own hand-over: the new organizer neither organizes nor attends the last meeting.</summary>
    [Fact]
    public async Task Hand_over_a_new_organizer_who_is_not_on_the_last_meeting_gets_one_unchained_occurrence_and_the_following_one_chains_from_it()
    {
        var source = await MeetingAsync("Önceki düzenleyenin toplantısı", _victim, [_victim, _other]);
        await OpenActionAsync(source);
        var series = await SeriesAsync(source.Id);

        var one = await RunAsync(First);

        Assert.Equal((1, 0), (one.MeetingsGenerated, one.Failed));
        var firstOccurrence = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id));
        Assert.Null(firstOccurrence.FollowUpOfMeetingId);                                       // unchained
        Assert.Empty(await _agenda.ListByMeetingIdAsync(firstOccurrence.Id));                   // no carried line
        Assert.DoesNotContain(                                                                  // no follow-up link from the source
            await _links.ListBySourceAsync([source.Id]), l => l.LinkType == RecordLinkTypes.FollowUp);
        var warning = Assert.Single(_log.Warnings);
        Assert.Contains("meetings.series.chain_broken", warning, StringComparison.Ordinal);
        Assert.Equal(firstOccurrence.Id, (await _series.GetByIdAsync(series.Id))!.LastGeneratedMeetingId);

        var two = await RunAsync(Second);

        Assert.Equal((1, 0), (two.MeetingsGenerated, two.Failed));
        var secondOccurrence = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id && m.Id != firstOccurrence.Id));
        Assert.Equal(firstOccurrence.Id, secondOccurrence.FollowUpOfMeetingId);
        var link = Assert.Single(await _links.ListBySourceAsync([firstOccurrence.Id]), l => l.LinkType == RecordLinkTypes.FollowUp);
        Assert.Equal(secondOccurrence.Id, link.TargetRecordId);
        Assert.Single(_log.Warnings);                                                           // no new warning
    }

    // ── 3. true organizer ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task True_organizer_the_occurrence_holds_the_organizer_and_the_series_attendees_and_no_one_else()
    {
        var source = await MeetingAsync("Düzenleyenin toplantısı", _organizer, [_organizer, _alice]);
        await SeriesAsync(source.Id, attendees: [_alice, _bob]);

        var result = await RunAsync(First);

        Assert.Equal((1, 0), (result.MeetingsGenerated, result.Failed));
        var created = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id));
        Assert.Equal(source.Id, created.FollowUpOfMeetingId);
        Assert.Equal(
            new[] { _organizer, _alice, _bob }.Order().ToArray(),
            (await _attendees.ListByMeetingIdAsync(created.Id)).Select(a => a.UserId).Order().ToArray());
        Assert.DoesNotContain(
            (await _harness.Database.GetCollection<MeetingAttendee>(PlatformCollections.MeetingAttendees)
                .Find(a => a.TenantId == _harness.TenantId).ToListAsync()),
            a => a.UserId == _victim || a.UserId == _other);
        Assert.Empty(_log.Warnings);
    }

    // ── 4. collision ─────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Collision_a_hidden_meeting_with_the_five_values_fails_the_occurrence_writes_nothing_keeps_the_marker_and_the_next_occurrence_chains_from_the_same_source()
    {
        var source = await MeetingAsync("Kaynak", _organizer);
        await OpenActionAsync(source);
        var series = await SeriesAsync(source.Id);
        var squatter = await MeetingAsync("Başkasının", _other, key: KeyOf(series, Second));
        var before = await CountsAsync();

        var result = await RunAsync(First);

        Assert.Equal((0, 1), (result.MeetingsGenerated, result.Failed));
        Assert.Equal(before, await CountsAsync());                                    // no meeting, attendee, line, link or task written
        var stored = (await _series.GetByIdAsync(series.Id))!;
        Assert.Equal(MeetingSeriesSchedule.ProcessInstanceId(series.Id, Second), stored.LastProcessInstanceId);   // the marker stays
        Assert.Equal(source.Id, stored.LastGeneratedMeetingId);
        Assert.Contains(_log.Warnings, w => w.Contains("meetings.series.generate_failed", StringComparison.Ordinal));

        var next = await RunAsync(Second.AddDays(7));

        Assert.Equal((1, 0), (next.MeetingsGenerated, next.Failed));
        var created = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id && m.Id != squatter.Id));
        Assert.Equal(source.Id, created.FollowUpOfMeetingId);                          // chained from the same source again
    }

    /// <summary>S28 P5 A2 — the pack's own collision: a meeting the series organizer made by hand, visible to them, with the five
    /// values of the next occurrence and no <c>FollowUpOfMeetingId</c>.</summary>
    [Fact]
    public async Task Collision_the_organizers_own_manual_meeting_with_the_five_values_that_is_no_follow_up_fails_the_occurrence_and_stays_as_it_was()
    {
        var source = await MeetingAsync("Kaynak", _organizer);
        await OpenActionAsync(source);
        var series = await SeriesAsync(source.Id);
        var manual = await _meetings.CreateAsync(new Meeting
        {
            TenantId = _harness.TenantId, Title = series.Name, MeetingTypeId = _typeId, StartAt = Second,
            EndAt = Second.AddMinutes(series.DurationMinutes), OrganizerUserId = _organizer,
            IdempotencyKey = KeyOf(series, Second), CreatedBy = "test"
        });
        await _attendees.CreateAsync(new MeetingAttendee
        {
            TenantId = _harness.TenantId, MeetingId = manual.Id, UserId = _organizer, CreatedBy = "test"
        });
        await OpenActionAsync(manual);                                                // rows and a link of its own to compare
        var manualBefore = await RawOfAsync(manual.Id);
        var before = await CountsAsync();

        var result = await RunAsync(First);

        Assert.Equal((0, 1), (result.MeetingsGenerated, result.Failed));
        Assert.Equal(manualBefore, await RawOfAsync(manual.Id));                      // meeting, rows and links, raw
        Assert.Equal(before, await CountsAsync());
        Assert.Equal(source.Id, (await _series.GetByIdAsync(series.Id))!.LastGeneratedMeetingId);

        var next = await RunAsync(Second.AddDays(7));

        Assert.Equal((1, 0), (next.MeetingsGenerated, next.Failed));
        var created = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id && m.Id != manual.Id));
        Assert.Equal(source.Id, created.FollowUpOfMeetingId);                          // chained from the same source
    }

    // ── 5. an unlinked cancelled or completed follow-up in the way ───────────────────────────────────────

    [Theory]
    [InlineData(MeetingLifecycle.Cancelled)]
    [InlineData(MeetingLifecycle.Completed)]
    public async Task Collision_with_an_unlinked_cancelled_or_completed_follow_up_of_the_source_fails_the_occurrence(MeetingLifecycle state)
    {
        var source = await MeetingAsync("Kaynak", _organizer);
        var series = await SeriesAsync(source.Id);
        var inTheWay = await MeetingAsync("Yolda", _organizer, key: KeyOf(series, Second), followUpOf: source.Id);
        await _harness.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).UpdateOneAsync(
            m => m.Id == inTheWay.Id, Builders<Meeting>.Update.Set(m => m.Lifecycle, state));
        var before = await CountsAsync();

        var result = await RunAsync(First);

        Assert.Equal((0, 1), (result.MeetingsGenerated, result.Failed));
        Assert.Equal(before, await CountsAsync());
        Assert.Equal(
            MeetingSeriesSchedule.ProcessInstanceId(series.Id, Second),
            (await _series.GetByIdAsync(series.Id))!.LastProcessInstanceId);
    }

    // ── 6. the unchained fallback ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Fallback_a_create_that_fails_is_failed_and_the_marker_stays()
    {
        var source = await MeetingAsync("Başkasının toplantısı", _victim, [_victim, _other]);
        var series = await SeriesAsync(source.Id);
        await MeetingAsync("Çakışan", _other, key: KeyOf(series, Second));    // the unchained create meets a hidden meeting
        var before = await CountsAsync();

        var result = await RunAsync(First);

        Assert.Equal((0, 1), (result.MeetingsGenerated, result.Failed));
        Assert.Equal(before, await CountsAsync());
        Assert.Equal(
            MeetingSeriesSchedule.ProcessInstanceId(series.Id, Second),
            (await _series.GetByIdAsync(series.Id))!.LastProcessInstanceId);
    }

    [Fact]
    public async Task Fallback_a_series_whose_last_meeting_was_deleted_carries_on_unchained()
    {
        var source = await MeetingAsync("Silinecek", _organizer);
        await OpenActionAsync(source);
        var series = await SeriesAsync(source.Id);
        await _harness.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).UpdateOneAsync(
            m => m.Id == source.Id, Builders<Meeting>.Update.Set(m => m.IsDeleted, true));

        var result = await RunAsync(First);

        Assert.Equal((1, 0), (result.MeetingsGenerated, result.Failed));
        var created = Assert.Single((await _meetings.ListAsync()).Where(m => m.Id != source.Id));
        Assert.Null(created.FollowUpOfMeetingId);
        Assert.Empty(await _agenda.ListByMeetingIdAsync(created.Id));
        Assert.Equal(created.Id, (await _series.GetByIdAsync(series.Id))!.LastGeneratedMeetingId);
        Assert.Single(_log.Warnings, w => w.Contains("meetings.series.chain_broken", StringComparison.Ordinal));
        _ = series;
    }

    // ── harness ──────────────────────────────────────────────────────────────────────────────────────────

    private async Task<GenerateDueMeetingSeriesResponse> RunAsync(DateTimeOffset now)
    {
        var response = await new SweepMediator(this).Send(new GenerateDueMeetingSeriesCommand(now, 100, "corr-s28-11"), CancellationToken.None);
        Assert.True(response.IsSuccessful, string.Join("; ", response.Errors));
        return response.Data!;
    }

    private async Task<Meeting> MeetingAsync(
        string title, Guid organizer, Guid[]? attendees = null, string? key = null, Guid? followUpOf = null)
    {
        var meeting = await _meetings.CreateAsync(new Meeting
        {
            TenantId = _harness.TenantId, Title = title, MeetingTypeId = _typeId, StartAt = First, EndAt = First.AddHours(1),
            OrganizerUserId = organizer, IdempotencyKey = key ?? Guid.NewGuid().ToString("N"), FollowUpOfMeetingId = followUpOf,
            CreatedBy = "test"
        });
        foreach (var userId in (attendees ?? []).Prepend(organizer).Distinct())
        {
            await _attendees.CreateAsync(new MeetingAttendee
            {
                TenantId = _harness.TenantId, MeetingId = meeting.Id, UserId = userId, CreatedBy = "test"
            });
        }

        return meeting;
    }

    /// <summary>An open action of the meeting, anchored by an agenda line, the way the follow-up carry reads it.</summary>
    private async Task OpenActionAsync(Meeting meeting)
    {
        var task = await _tasks.CreateAsync(new TaskItem
        {
            TenantId = _harness.TenantId, OrganizationUnitId = Guid.NewGuid(), Title = "Açık iş",
            AssignmentTarget = TaskAssignmentTarget.Person, AssigneeUserId = meeting.OrganizerUserId,
            CreatedByUserId = meeting.OrganizerUserId, Lifecycle = TaskLifecycle.Open
        });
        var link = await new RecordLinkService(_links, _harness.TenantContext, new FakeCurrentUserContext(meeting.OrganizerUserId)).AddLinkAsync(
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, meeting.Id),
            new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, task.Id),
            RecordLinkTypes.Agenda, ct: CancellationToken.None);
        await _agenda.CreateAsync(new AgendaItem
        {
            TenantId = _harness.TenantId, MeetingId = meeting.Id, Text = "satır", SortOrder = 0, RecordLinkId = link.Id
        });
    }

    /// <summary>A weekly series whose first occurrence (<see cref="First"/>) was already generated as <paramref name="lastMeetingId"/>,
    /// so the next due one is <see cref="Second"/>.</summary>
    private async Task<MeetingSeries> SeriesAsync(Guid lastMeetingId, IReadOnlyList<Guid>? attendees = null)
        => await _series.CreateAsync(new MeetingSeries
        {
            TenantId = _harness.TenantId,
            Name = "Haftalık " + Guid.NewGuid().ToString("N")[..6],
            MeetingTypeId = _typeId,
            Frequency = MeetingSeriesFrequency.Weekly,
            Interval = 1,
            StartsAt = First,
            DurationMinutes = 60,
            OrganizerUserId = _organizer,
            AttendeeUserIds = attendees?.ToList() ?? [],
            LeadTimeDays = 10,
            ChainAsFollowUp = true,
            IsActive = true,
            LastGeneratedAt = First,
            LastGeneratedMeetingId = lastMeetingId,
            CreatedBy = "test"
        });

    /// <summary>The idempotency key the occurrence's create or follow-up will resolve to (the five values).</summary>
    private static string KeyOf(MeetingSeries series, DateTimeOffset start)
        => new MeetingIdempotencyKeyResolver().Resolve(
            series.OrganizerUserId, series.MeetingTypeId, start, start.AddMinutes(series.DurationMinutes), series.Name);

    private async Task<string> StateOfAsync(Guid meetingId)
    {
        var attendees = await _attendees.ListByMeetingIdAsync(meetingId);
        var lines = await _agenda.ListByMeetingIdAsync(meetingId);
        var links = await _links.ListBySourceAsync([meetingId]);
        // Each list is joined on its own: given the three lists themselves, Join would write their type names.
        return string.Join(
            ";",
            string.Join(",", attendees.Select(a => a.UserId).Order()),
            string.Join(",", lines.Select(l => $"{l.Id}:{l.Version}").Order()),
            string.Join(",", links.Select(l => l.Id).Order()));
    }

    /// <summary>Every document that belongs to the meeting (itself, its attendee rows and lines, the links from or to it) as
    /// the database holds it.</summary>
    private async Task<string> RawOfAsync(Guid meetingId)
    {
        var id = MongoDB.Bson.BsonBinaryData.Create(meetingId);
        var filter = Builders<MongoDB.Bson.BsonDocument>.Filter;
        var reads = new[]
        {
            (PlatformCollections.MeetingMeetings, filter.Eq("_id", id)),
            (PlatformCollections.MeetingAttendees, filter.Eq("MeetingId", id)),
            (PlatformCollections.MeetingAgendaItems, filter.Eq("MeetingId", id)),
            (PlatformCollections.MeetingRecordLinks, filter.Or(filter.Eq("SourceRecordId", id), filter.Eq("TargetRecordId", id)))
        };
        var text = new System.Text.StringBuilder();
        foreach (var (name, where) in reads)
        {
            var documents = await _harness.Database.GetCollection<MongoDB.Bson.BsonDocument>(name).Find(where).ToListAsync();
            Assert.NotEmpty(documents);   // a filter that found nothing would compare two empty texts
            foreach (var document in documents.OrderBy(d => d["_id"].ToString(), StringComparer.Ordinal))
            {
                text.Append(name).Append(':').Append(MongoDB.Bson.BsonExtensionMethods.ToJson(document)).Append('\n');
            }
        }

        return text.ToString();
    }

    private async Task<string> CountsAsync()
    {
        var counts = new List<long>();
        foreach (var name in new[]
        {
            PlatformCollections.MeetingMeetings, PlatformCollections.MeetingAttendees, PlatformCollections.MeetingAgendaItems,
            PlatformCollections.MeetingRecordLinks, PlatformCollections.TaskItems
        })
        {
            counts.Add(await _harness.Database.GetCollection<MongoDB.Bson.BsonDocument>(name).CountDocumentsAsync(
                Builders<MongoDB.Bson.BsonDocument>.Filter.Eq("TenantId", MongoDB.Bson.BsonBinaryData.Create(_harness.TenantId))));
        }

        return string.Join(",", counts);
    }

    /// <summary>MediatR's job in production: routes each command to its REAL handler, with no user (the signed-in id is empty).</summary>
    private sealed class SweepMediator(MeetingSeriesAccessSweepMongoTests host) : IMediator
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
        {
            var noUser = new FakeCurrentUserContext(Guid.Empty);
            object result = request switch
            {
                GenerateDueMeetingSeriesCommand cmd => new GenerateDueMeetingSeriesHandler(
                    host._series, TestWriteAccess.For(host._meetings, host._attendees, noUser), this, host._log).Handle(cmd, ct),
                CreateMeetingCommand cmd => new CreateMeetingHandler(
                    host._meetings, TestWriteAccess.For(host._meetings, host._attendees, noUser), host._types, host._attendees,
                    host._harness.TenantContext, noUser, new MeetingIdempotencyKeyResolver(), host._eligibility,
                    new MeetingInviteMailer(
                        new SilentDispatchAdapter(), new SilentRecipients(), host._harness.TenantContext,
                        Options.Create(new AuthServiceOptions()), NullLogger<MeetingInviteMailer>.Instance,
                        new FakeWorkingHoursProvider())).Handle(cmd, ct),
                ScheduleFollowUpMeetingCommand cmd => new ScheduleFollowUpMeetingHandler(
                    host._meetings, TestWriteAccess.For(host._meetings, host._attendees, noUser), host._agenda, host._tasks,
                    new RecordLinkService(host._links, host._harness.TenantContext, noUser),
                    host._harness.TenantContext, new MeetingIdempotencyKeyResolver(), noUser, this).Handle(cmd, ct),
                GetTaskAssignmentPersonLookupQuery query => host._eligibility.Send(query, ct),
                _ => throw new NotSupportedException($"SweepMediator does not route {request.GetType().Name}.")
            };
            return (Task<TResponse>)result;
        }

        public Task<object?> Send(object request, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Send<TRequest>(TRequest request, CancellationToken ct = default) where TRequest : IRequest => throw new NotSupportedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken ct = default) => throw new NotSupportedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Publish(object notification, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken ct = default) where TNotification : INotification => throw new NotSupportedException();
    }

    private sealed class SilentDispatchAdapter : INotificationEventDispatchAdapter
    {
        public Task<Response<NotificationDispatchDto>> DispatchByEventCodeAsync(
            NotificationEventDispatchRequest request, CancellationToken ct = default)
            => Task.FromResult(Response<NotificationDispatchDto>.Success());
    }

    private sealed class SilentRecipients : ITaskNotificationRecipientResolver
    {
        public Task<IReadOnlyList<TaskNotificationRecipient>> ResolveAsync(
            IReadOnlyCollection<Guid> userIds, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<TaskNotificationRecipient>>([]);
    }

    /// <summary>Records the formatted text of every warning the handler logs.</summary>
    private sealed class CapturingLogger : ILogger<GenerateDueMeetingSeriesHandler>
    {
        public List<string> Warnings { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning)
            {
                Warnings.Add(formatter(state, exception));
            }
        }
    }
}
