using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Meetings.RecordLinks;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MediatR;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28-10 (review 09 F-56) — "carry first, link last", on the REAL handlers, the REAL Mongo repositories and a
/// database whose schema is built from the manifest (so the carried-line unique index exists exactly when the manifest
/// declares it). The source has three open actions. Only the agenda repository is wrapped, to cut a call off or to hold
/// two calls at the same point.
/// </summary>
[Trait("Category", "Mongo")]
public sealed class MeetingFollowUpCarryMongoTests : IAsyncLifetime
{
    private static readonly Guid Organizer = Guid.Parse("28282828-0000-4000-8000-0000000d0001");
    private static readonly DateTimeOffset NextWeek = new(2031, 6, 2, 9, 0, 0, TimeSpan.Zero);
    private const string Key = "follow-up-key-1";

    private MongoIntegrationHarness _harness = null!;
    private MeetingRepository _meetings = null!;
    private MeetingTypeRepository _types = null!;
    private MeetingAttendeeRepository _attendees = null!;
    private AgendaItemRepository _agenda = null!;
    private RecordLinkRepository _links = null!;
    private readonly FakeEligibilityMediator _eligibility = new();
    private Meeting _source = null!;
    private readonly List<Guid> _taskIds = [];
    private FakeTaskItemRepository _tasks = null!;

    public async Task InitializeAsync()
    {
        _harness = await MongoIntegrationHarness.CreateIsolatedAsync("s28_carry", SchemaProfile.Meetings);
        _meetings = new MeetingRepository(_harness.DbContext, _harness.TenantContext);
        _types = new MeetingTypeRepository(_harness.DbContext, _harness.TenantContext);
        _attendees = new MeetingAttendeeRepository(_harness.DbContext, _harness.TenantContext);
        _agenda = new AgendaItemRepository(_harness.DbContext, _harness.TenantContext);
        _links = new RecordLinkRepository(_harness.DbContext, _harness.TenantContext);
        _eligibility.EligibleUserIds.Add(Organizer);

        var type = await _types.CreateAsync(new MeetingType { TenantId = _harness.TenantId, Name = "Yönetim " + Guid.NewGuid().ToString("N")[..6] });
        _source = await _meetings.CreateAsync(new Meeting
        {
            TenantId = _harness.TenantId, Title = "Kaynak", MeetingTypeId = type.Id,
            StartAt = NextWeek.AddDays(-7), EndAt = NextWeek.AddDays(-7).AddHours(1),
            OrganizerUserId = Organizer, IdempotencyKey = Guid.NewGuid().ToString("N")
        });

        // Three open actions, each anchored by an agenda line with its own SortOrder.
        var linkService = new RecordLinkService(_links, _harness.TenantContext, new FakeCurrentUserContext(Organizer));
        var tasks = new List<TaskItem>();
        for (var i = 0; i < 3; i++)
        {
            var task = new TaskItem
            {
                Id = Guid.NewGuid(), TenantId = _harness.TenantId, Title = "İş " + i,
                AssignmentTarget = TaskAssignmentTarget.Person, AssigneeUserId = Organizer, CreatedByUserId = Organizer,
                OrganizationUnitId = Guid.NewGuid(), Lifecycle = TaskLifecycle.Open
            };
            tasks.Add(task);
            _taskIds.Add(task.Id);
            var link = await linkService.AddLinkAsync(
                new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, _source.Id),
                new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, task.Id),
                RecordLinkTypes.Agenda);
            await _agenda.CreateAsync(new AgendaItem
            {
                TenantId = _harness.TenantId, MeetingId = _source.Id, Text = "satır " + i, SortOrder = i, RecordLinkId = link.Id
            });
        }

        _tasks = new FakeTaskItemRepository(tasks.ToArray());
    }

    public async Task DisposeAsync()
    {
        var tenant = _harness.TenantId;
        await Delete<Meeting>(PlatformCollections.MeetingMeetings, tenant);
        await Delete<MeetingType>(PlatformCollections.MeetingTypes, tenant);
        await Delete<MeetingAttendee>(PlatformCollections.MeetingAttendees, tenant);
        await Delete<AgendaItem>(PlatformCollections.MeetingAgendaItems, tenant);
        await Delete<RecordLink>(PlatformCollections.MeetingRecordLinks, tenant);
        await _harness.DisposeAsync();
    }

    private Task Delete<T>(string collection, Guid tenant) where T : Diten.Platform.Common.Persistence.TenantScopedEntity
        => _harness.Database.GetCollection<T>(collection).DeleteManyAsync(Builders<T>.Filter.Eq(x => x.TenantId, tenant));

    // ── the rows ─────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>The source has three open actions; a wrapper throws on the second carried-line insert of the first call,
    /// so that call fails after the meeting and ONE carried line exist, with NO follow-up link. The retry with the same
    /// idempotency key reaches the completion through the create replay, skips the line already carried, writes the other
    /// two and then the link, and answers 200 with count 3. A third call is answered by the link and writes nothing.
    /// Sabotage: drop the line-level skip → the retry's first insert meets the unique index and this row goes red.
    /// Sabotage: write the follow-up link before the carry → the retry is answered by the link with count 1 and goes red.</summary>
    [Fact]
    public async Task A_carry_cut_off_in_the_middle_is_completed_by_the_retry_and_each_task_has_exactly_one_line()
    {
        var cutOff = new FaultingAgendaStore(_agenda) { ThrowOnTryCreateNumber = 2 };
        var first = await Assert.ThrowsAsync<InvalidOperationException>(() => Handler(cutOff).Handle(Command(), CancellationToken.None));
        Assert.Contains("cut off", first.Message, StringComparison.Ordinal);

        var meeting = Assert.Single(await FollowUpsAsync());
        Assert.Equal(1, (await CarriedLinesAsync(meeting.Id)).Count);
        Assert.Equal(0, await FollowUpLinkCountAsync(meeting.Id));

        var retry = await Handler(_agenda).Handle(Command(), CancellationToken.None);

        Assert.True(retry.IsSuccessful);
        Assert.Equal(200, retry.StatusCode);
        Assert.Equal(meeting.Id, retry.Data!.MeetingId);
        Assert.Equal(3, retry.Data.CarriedAgendaItemCount);
        await AssertOneLinePerTaskAsync(meeting.Id);
        Assert.Equal(1, await FollowUpLinkCountAsync(meeting.Id));

        var before = await CountsAsync(meeting.Id);
        var third = await Handler(_agenda).Handle(Command(), CancellationToken.None);

        Assert.Equal(200, third.StatusCode);
        Assert.Equal(meeting.Id, third.Data!.MeetingId);
        Assert.Equal(3, third.Data.CarriedAgendaItemCount);
        Assert.Equal(before, await CountsAsync(meeting.Id));
    }

    /// <summary>The same cut-off first call; two retries are held by a barrier in their wrappers until both have read the
    /// existing carried lines, then released. Exactly one meets the unique index and answers 409
    /// <c>MEETING_CONCURRENCY_CONFLICT</c> writing no link; the other answers 200 with count 3 and writes the link. No task
    /// has two lines; a further retry answers 200 with count 3 from the link.
    /// Sabotage: drop the index from the manifest → both retries write the same line and the failure is "two lines for
    /// one task" (not an error elsewhere).</summary>
    [Fact]
    public async Task Two_completions_at_once_leave_one_line_per_task_one_wins_and_the_other_gets_409()
    {
        var cutOff = new FaultingAgendaStore(_agenda) { ThrowOnTryCreateNumber = 2 };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Handler(cutOff).Handle(Command(), CancellationToken.None));
        var meeting = Assert.Single(await FollowUpsAsync());

        var rendezvous = new Rendezvous(2);
        var one = new FaultingAgendaStore(_agenda) { HoldMeetingId = meeting.Id, HoldAt = rendezvous };
        var two = new FaultingAgendaStore(_agenda) { HoldMeetingId = meeting.Id, HoldAt = rendezvous };

        var answers = await Task.WhenAll(
            Task.Run(() => Handler(one).Handle(Command(), CancellationToken.None)),
            Task.Run(() => Handler(two).Handle(Command(), CancellationToken.None)));

        // The storage guarantee first: one carried line per task, whoever won.
        await AssertOneLinePerTaskAsync(meeting.Id);

        var winner = Assert.Single(answers, a => a.IsSuccessful);
        var loser = Assert.Single(answers, a => !a.IsSuccessful);
        Assert.Equal(200, winner.StatusCode);
        Assert.Equal(meeting.Id, winner.Data!.MeetingId);
        Assert.Equal(3, winner.Data.CarriedAgendaItemCount);
        Assert.Equal(409, loser.StatusCode);
        Assert.Equal(MeetingReasonCodes.ConcurrencyConflict, loser.ReasonCode);
        Assert.Equal("The meeting changed meanwhile; reload and retry.", loser.Errors[0]);
        Assert.Equal(1, await FollowUpLinkCountAsync(meeting.Id)); // the loser wrote none

        var before = await CountsAsync(meeting.Id);
        var later = await Handler(_agenda).Handle(Command(), CancellationToken.None);
        Assert.Equal(200, later.StatusCode);
        Assert.Equal(3, later.Data!.CarriedAgendaItemCount);
        Assert.Equal(before, await CountsAsync(meeting.Id));
    }

    // ── harness ──────────────────────────────────────────────────────────────────────────────────────────

    private ScheduleFollowUpMeetingCommand Command()
        => new(_source.Id, new ScheduleFollowUpMeetingRequest(NextWeek, NextWeek.AddHours(1), null, null, null, null, null, null, Key), "corr");

    private ScheduleFollowUpMeetingHandler Handler(IAgendaItemRepository agenda)
    {
        var user = new FakeCurrentUserContext(Organizer);
        var writeAccess = TestWriteAccess.For(_meetings, _attendees, user);
        var mediator = new CreateOnlyMediator(new CreateMeetingHandler(
            _meetings, writeAccess, _types, _attendees, _harness.TenantContext, user, new MeetingIdempotencyKeyResolver(),
            _eligibility, new FakeMeetingInviteMailer()));
        return new ScheduleFollowUpMeetingHandler(
            _meetings, writeAccess, agenda, _tasks, new RecordLinkService(_links, _harness.TenantContext, user),
            _harness.TenantContext, new MeetingIdempotencyKeyResolver(), user, mediator);
    }

    private async Task<List<Meeting>> FollowUpsAsync()
        => (await _meetings.ListAsync()).Where(m => m.FollowUpOfMeetingId == _source.Id).ToList();

    private async Task<IReadOnlyList<AgendaItem>> CarriedLinesAsync(Guid meetingId)
        => (await _agenda.ListByMeetingIdAsync(meetingId)).Where(a => a.CarriedFromMeetingId == _source.Id).ToList();

    private async Task<long> FollowUpLinkCountAsync(Guid meetingId)
        => (await _links.ListBySourceAsync([_source.Id]))
            .LongCount(l => l.LinkType == RecordLinkTypes.FollowUp && l.TargetRecordId == meetingId);

    /// <summary>(carried lines, agenda links of the target, follow-up links) — what a call that writes nothing must leave alone.</summary>
    private async Task<(int Lines, int AgendaLinks, long FollowUpLinks)> CountsAsync(Guid meetingId)
        => ((await CarriedLinesAsync(meetingId)).Count,
            (await _links.ListBySourceAsync([meetingId])).Count(l => l.LinkType == RecordLinkTypes.Agenda),
            await FollowUpLinkCountAsync(meetingId));

    private async Task AssertOneLinePerTaskAsync(Guid meetingId)
    {
        var lines = await CarriedLinesAsync(meetingId);
        var links = (await _links.ListBySourceAsync([meetingId])).Where(l => l.LinkType == RecordLinkTypes.Agenda).ToList();
        Assert.Equal(3, lines.Count);
        // each carried line's agenda link points at a different one of the three tasks
        var targets = lines.Select(a => links.Single(l => l.Id == a.RecordLinkId).TargetRecordId).Order().ToList();
        Assert.Equal(_taskIds.Order().ToList(), targets);
    }

    private sealed class CreateOnlyMediator(CreateMeetingHandler create) : IMediator
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
            => request is CreateMeetingCommand command
                ? (Task<TResponse>)(object)create.Handle(command, ct)
                : throw new NotSupportedException($"CreateOnlyMediator does not route {request.GetType().Name}.");

        public Task<object?> Send(object request, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Send<TRequest>(TRequest request, CancellationToken ct = default) where TRequest : IRequest => throw new NotSupportedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken ct = default) => throw new NotSupportedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Publish(object notification, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken ct = default) where TNotification : INotification => throw new NotSupportedException();
    }

    /// <summary>Holds each of <paramref name="parties"/> callers at the same point until all have arrived.</summary>
    private sealed class Rendezvous(int parties)
    {
        private readonly TaskCompletionSource _all = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _arrived;

        public async Task ArriveAsync()
        {
            if (Interlocked.Increment(ref _arrived) == parties)
            {
                _all.TrySetResult();
            }

            await _all.Task.WaitAsync(TimeSpan.FromSeconds(30));
        }
    }

    /// <summary>The real agenda repository, except that it can throw on the Nth carried-line insert (a call cut off) and can
    /// hold its caller, once, right after it has read the lines of one meeting (two calls that both read before either
    /// writes).</summary>
    private sealed class FaultingAgendaStore(IAgendaItemRepository inner) : IAgendaItemRepository
    {
        private int _tryCreates;
        private int _held;

        public int? ThrowOnTryCreateNumber { get; init; }
        public Guid? HoldMeetingId { get; init; }
        public Rendezvous? HoldAt { get; init; }

        public Task<AgendaItem> CreateAsync(AgendaItem item, CancellationToken ct = default) => inner.CreateAsync(item, ct);

        public Task<AgendaItem?> TryCreateAsync(AgendaItem item, CancellationToken ct = default)
            => Interlocked.Increment(ref _tryCreates) == ThrowOnTryCreateNumber
                ? throw new InvalidOperationException("The first call was cut off at its second carried line.")
                : inner.TryCreateAsync(item, ct);

        public Task<AgendaItem?> GetByIdAsync(Guid id, CancellationToken ct = default) => inner.GetByIdAsync(id, ct);

        public async Task<IReadOnlyList<AgendaItem>> ListByMeetingIdAsync(Guid meetingId, CancellationToken ct = default)
        {
            var lines = await inner.ListByMeetingIdAsync(meetingId, ct);
            if (HoldAt is not null && meetingId == HoldMeetingId && Interlocked.Exchange(ref _held, 1) == 0)
            {
                await HoldAt.ArriveAsync();
            }

            return lines;
        }

        public Task<bool> UpdateAsync(AgendaItem item, int expectedVersion, CancellationToken ct = default) => inner.UpdateAsync(item, expectedVersion, ct);

        public Task DeleteAsync(Guid id, CancellationToken ct = default) => inner.DeleteAsync(id, ct);
    }
}
