using System.Net;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28 P5 (F-6) — two FIRST calls at the same moment, over HTTP on the real controller, handlers and repositories,
/// with the production indexes on a test-owned replica set: two identical creates, and two follow-ups under one idempotency
/// key. A barrier makes the two calls meet where only the unique indexes can keep them apart.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class MeetingFirstCallsRaceMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private const string Meetings = "/api/v1/meetings";
    private const string Database = "diten_platform_tx_meeting_first_calls";
    private const string NotBoth = "iki çağrı bariyere ulaşmadı";
    private static readonly DateTimeOffset Past = new(2031, 6, 2, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Next = new(2031, 6, 9, 9, 0, 0, TimeSpan.Zero);
    private static readonly Guid Organizer = MeetingAccessHttpMongoHost.Organizer;
    private static readonly Guid Attendee = MeetingAccessHttpMongoHost.Attendee;

    private readonly DisposableMongoReplicaSet _mongo;

    public MeetingFirstCallsRaceMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    private async Task<MeetingAccessHttpMongoHost> StartAsync(MeetingRaceHooks hooks)
    {
        var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database, hooks);
        await PlatformSchemaManifest.ApplyAsync(host.Database, [SchemaProfile.Meetings]);
        return host;
    }

    [Fact]
    public async Task Two_identical_first_creates_at_the_same_moment_make_one_meeting_one_201_and_one_200_and_invite_once()
    {
        var barrier = new RaceBarrier(2);
        await using var host = await StartAsync(new MeetingRaceHooks { BeforeFindOrCreate = barrier.ArriveAsync });
        var body = host.CreateBody("Aynı anda açılan", Next, null, [Attendee]);

        var answers = await Task.WhenAll(
            host.PostAsync(Meetings, body, Organizer), host.PostAsync(Meetings, body, Organizer));

        Assert.True(barrier.Met, NotBoth);
        Assert.Equal(new[] { 200, 201 }, answers.Select(a => (int)a.Status).Order().ToArray());
        var meeting = Assert.Single(await host.MeetingsAsync());
        Assert.All(answers, a => Assert.Equal(meeting.Id, a.Data.GetProperty("id").GetGuid()));
        Assert.Equal(
            new[] { Organizer, Attendee }.Order().ToArray(),
            (await host.AttendeesOfAsync(meeting.Id)).Select(a => a.UserId).Order().ToArray());
        Assert.Single(host.Mail.Calls, c => c.Kind == "invite");
    }

    [Fact]
    public async Task Two_first_follow_ups_under_one_key_at_the_same_moment_carry_each_task_once_one_gets_the_409_and_its_retry_completes()
    {
        var barrier = new RaceBarrier(2);
        var sourceId = Guid.Empty;
        // Held only after the TARGET's lines were read (the source's are read first): both calls have then seen an empty target.
        await using var host = await StartAsync(new MeetingRaceHooks
        {
            AfterAgendaListed = (caller, meetingId) => meetingId == sourceId ? Task.CompletedTask : barrier.ArriveAsync(caller)
        });
        var (source, _) = await host.SeedSourceWithActionsAsync(Organizer, Past, "Kaynak", 3);
        sourceId = source.Id;
        var path = $"{Meetings}/{source.Id}/follow-up";
        var body = new Dictionary<string, object?>
        {
            ["startAt"] = Next, ["endAt"] = Next.AddHours(1), ["idempotencyKey"] = "key-two-first-calls"
        };

        var answers = await Task.WhenAll(host.PostAsync(path, body, Organizer), host.PostAsync(path, body, Organizer));

        Assert.True(barrier.Met, NotBoth);
        var refused = Assert.Single(answers, a => a.Status == HttpStatusCode.Conflict);
        Assert.Equal(MeetingReasonCodes.ConcurrencyConflict, refused.ReasonCode);
        var accepted = Assert.Single(answers, a => a.Status is HttpStatusCode.OK or HttpStatusCode.Created);
        var followUp = Assert.Single(await host.MeetingsAsync(), m => m.Id != source.Id);
        Assert.Equal(source.Id, followUp.FollowUpOfMeetingId);
        Assert.Equal(followUp.Id, accepted.Data.GetProperty("meetingId").GetGuid());
        var carried = (await host.AgendaLinesOfAsync(followUp.Id)).Where(l => l.CarriedFromMeetingId == source.Id).ToList();
        Assert.Equal(3, carried.Count);                                                  // one line per task, not two
        Assert.Equal(3, carried.Select(l => l.RecordLinkId).Distinct().Count());

        var retry = await host.PostAsync(path, body, Organizer);

        Assert.Equal(HttpStatusCode.OK, retry.Status);
        Assert.Equal(followUp.Id, retry.Data.GetProperty("meetingId").GetGuid());
        Assert.Equal(3, retry.Data.GetProperty("carriedAgendaItemCount").GetInt32());
        Assert.Single(await host.LinksBySourceAsync(source.Id), l => l.LinkType == RecordLinkTypes.FollowUp);
    }
}
