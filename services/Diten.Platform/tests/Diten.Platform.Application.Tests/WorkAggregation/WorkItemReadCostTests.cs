using System.Diagnostics;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Organization;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Entities.Workflow;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Enums.Workflow;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;
using Xunit.Abstractions;

namespace Diten.Platform.Application.Tests.WorkAggregation;

/// <summary>
/// MOD-0024-FU01 §8 / AC-21 — what the read endpoints COST, at the level the pack names: MediatR <c>Send</c> through the
/// production pipeline and the production container registrations, over the real repositories on a real MongoDB. HTTP and
/// serialization are deliberately outside: the board writes every item and a page writes 25, and that difference would
/// hide the one being measured.
///
/// <para><b>Two sizes.</b> An ordinary run uses a small world and one round, and asserts the ANSWERS — which is what a
/// shared CI machine can state honestly. <c>WCN_READ_COST=1</c> runs the pack's world (200 tasks, 50 approvals, 50
/// invitations, 2 000 seats, 500 positions; 10 warm-ups, 100 consecutive requests) and prints p50/p95; those numbers go to
/// the slice's measurement record, and the threshold is asserted there.</para>
/// </summary>
public sealed class WorkItemReadCostTests(ITestOutputHelper output)
{
    private const string MeasureVariable = "WCN_READ_COST";

    private static readonly bool Measuring = Environment.GetEnvironmentVariable(MeasureVariable) == "1";

    private static readonly World Size = Measuring
        ? new World(Tasks: 200, Approvals: 50, Invitations: 50, Seats: 2_000, Positions: 500, WarmUps: 10, Rounds: 100)
        : new World(Tasks: 20, Approvals: 10, Invitations: 10, Seats: 20, Positions: 5, WarmUps: 0, Rounds: 1);

    [Fact]
    public async Task The_read_queries_answer_the_whole_board_through_the_production_pipeline()
    {
        await using var harness = await WorkItemReadWorld.StoreAsync();
        var me = Guid.NewGuid();
        await SeedAsync(harness, me);
        await using var services = WorkItemReadWorld.Container(harness, me);
        var total = Size.Tasks + Size.Approvals + Size.Invitations;

        var mine = await MeasureAsync(services, "mine", async mediator =>
        {
            var board = await mediator.Send(new GetMyWorkItemsQuery(false, new HashSet<string>(), "cost"));
            Assert.Empty(board.Data!.UnavailableSources);
            Assert.Equal(total, board.Data.Items.Count);
        });

        var page = await MeasureAsync(services, "mine/page", async mediator =>
        {
            var first = await mediator.Send(new GetMyWorkItemPageQuery(false, new HashSet<string>(), "cost"));
            Assert.Empty(first.Data!.UnavailableSources);
            Assert.Equal(Math.Min(total, WorkItemPageFilter.MaxPageSize), first.Data.Items.Count);
            Assert.Equal(total > WorkItemPageFilter.MaxPageSize, first.Data.NextCursor is not null);
        });

        var summary = await MeasureAsync(services, "mine/summary", async mediator =>
        {
            var counts = await mediator.Send(new GetMyWorkItemSummaryQuery(false, new HashSet<string>(), "cost"));
            Assert.Empty(counts.Data!.UnavailableSources);
            Assert.Equal(total, counts.Data.Tabs.Values.Sum());
        });

        AssertWithinBudget(page, mine);
        AssertWithinBudget(summary, mine);
    }

    /// <summary>
    /// §8 — a reader of the board may cost what the board costs: at most 1.10 of its p95, or 20 ms more, whichever is
    /// larger. Held against the same run's <c>mine</c>, and only when measuring: one sample is not a percentile.
    /// </summary>
    private static void AssertWithinBudget(Cost cost, Cost mine)
    {
        var allowed = TimeSpan.FromMilliseconds(
            Math.Max(mine.P95.TotalMilliseconds * 1.10, mine.P95.TotalMilliseconds + 20));
        Assert.True(!Measuring || cost.P95 <= allowed, $"p95 {cost.P95} is over the {allowed} the board allows.");
    }

    // ── measuring ────────────────────────────────────────────────────────────────────────────────────────────

    private async Task<Cost> MeasureAsync(ServiceProvider services, string name, Func<IMediator, Task> request)
    {
        var samples = new List<TimeSpan>(Size.Rounds);
        for (var round = 0; round < Size.WarmUps + Size.Rounds; round++)
        {
            // One scope per request, as one HTTP request has.
            await using var scope = services.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var clock = Stopwatch.StartNew();
            await request(mediator);
            clock.Stop();
            if (round >= Size.WarmUps)
            {
                samples.Add(clock.Elapsed);
            }
        }

        samples.Sort();
        var cost = new Cost(Percentile(samples, 0.50), Percentile(samples, 0.95));
        output.WriteLine(
            $"{name}: p50 {cost.P50.TotalMilliseconds:F1} ms, p95 {cost.P95.TotalMilliseconds:F1} ms "
            + $"({samples.Count} requests; {Size})");
        return cost;
    }

    private static TimeSpan Percentile(IReadOnlyList<TimeSpan> sorted, double percentile)
        => sorted[Math.Max(0, (int)Math.Ceiling(sorted.Count * percentile) - 1)];

    private sealed record Cost(TimeSpan P50, TimeSpan P95);

    private sealed record World(
        int Tasks, int Approvals, int Invitations, int Seats, int Positions, int WarmUps, int Rounds);

    // ── the world ────────────────────────────────────────────────────────────────────────────────────────────

    private static async Task SeedAsync(MongoIntegrationHarness harness, Guid me)
    {
        var tenant = harness.TenantId;
        var now = DateTimeOffset.UtcNow;
        var people = Enumerable.Range(0, Math.Max(1, Size.Seats - 1)).Select(_ => Guid.NewGuid()).Prepend(me).ToList();

        var unit = new OrganizationUnit
        {
            TenantId = tenant, Code = "COST", Name = "Deneme Birimi", LegalEntityId = Guid.NewGuid()
        };
        var positions = Enumerable.Range(0, Size.Positions).Select(i => new Position
        {
            TenantId = tenant, Code = $"COST-{i:D4}", Name = $"Deneme Pozisyonu {i}", OrganizationUnitId = unit.Id,
            Status = PositionStatus.Active
        }).ToList();
        var seats = Enumerable.Range(0, Size.Seats).Select(i => new PositionAssignment
        {
            TenantId = tenant, PositionId = positions[i % positions.Count].Id, UserId = people[i % people.Count],
            EffectiveFrom = now.AddDays(-30)
        }).ToList();
        await InsertAsync(harness, PlatformCollections.OrganizationUnits, [unit]);
        await InsertAsync(harness, PlatformCollections.Positions, positions);
        await InsertAsync(harness, PlatformCollections.PositionAssignments, seats);

        await InsertAsync(harness, PlatformCollections.TaskItems, Enumerable.Range(0, Size.Tasks).Select(i => new TaskItem
        {
            TenantId = tenant, Title = $"Deneme görevi {i}", AssignmentTarget = TaskAssignmentTarget.Person,
            AssigneeUserId = me, CreatedByUserId = people[i % people.Count], OrganizationUnitId = unit.Id,
            Lifecycle = i % 3 == 0 ? TaskLifecycle.Open : i % 3 == 1 ? TaskLifecycle.Planned : TaskLifecycle.InProgress,
            DueAt = i % 5 == 0 ? null : now.AddDays(i % 40 - 10)
        }));

        var instances = Enumerable.Range(0, Size.Approvals).Select(i => new WorkflowInstance
        {
            TenantId = tenant, TemplateId = Guid.NewGuid(), WorkflowTemplateId = Guid.NewGuid(),
            ObjectType = "deneme", ObjectId = $"D-{i}", ObjectRef = $"deneme|deneme|D-{i}"
        }).ToList();
        var snapshots = instances.Select(instance => new RuntimeAssignmentSnapshot
        {
            TenantId = tenant, WorkflowInstanceId = instance.Id, ResolverSource = "TEST",
            ResolvedPrincipalId = me.ToString(), CandidatePrincipalIds = [me.ToString()], TieBreakExplanation = "n/a"
        }).ToList();
        await InsertAsync(harness, PlatformCollections.WorkflowInstances, instances);
        await InsertAsync(harness, PlatformCollections.WorkflowRuntimeAssignmentSnapshots, snapshots);
        await InsertAsync(harness, PlatformCollections.ApprovalTasks, instances.Select((instance, i) => new ApprovalTask
        {
            TenantId = tenant, WorkflowInstanceId = instance.Id, Status = ApprovalTaskStatus.WaitingApproval,
            AssignmentSnapshotId = snapshots[i].Id, AssigneeRef = me.ToString(), DueAt = now.AddDays(i % 20)
        }));

        var type = new MeetingType { TenantId = tenant, Name = "Deneme toplantısı" };
        var meetings = Enumerable.Range(0, Size.Invitations).Select(i => new Meeting
        {
            TenantId = tenant, Title = $"Deneme toplantısı {i}", MeetingTypeId = type.Id,
            StartAt = now.AddDays(1 + i % 30), EndAt = now.AddDays(1 + i % 30).AddHours(1),
            OrganizerUserId = people[(i + 1) % people.Count], IdempotencyKey = $"cost-{i}"
        }).ToList();
        await InsertAsync(harness, PlatformCollections.MeetingTypes, [type]);
        await InsertAsync(harness, PlatformCollections.MeetingMeetings, meetings);
        await InsertAsync(harness, PlatformCollections.MeetingAttendees, meetings.Select(meeting => new MeetingAttendee
        {
            TenantId = tenant, MeetingId = meeting.Id, UserId = me
        }));
    }

    private static Task InsertAsync<T>(MongoIntegrationHarness harness, string collection, IEnumerable<T> documents)
        => harness.Database.GetCollection<T>(collection).InsertManyAsync(documents);
}
