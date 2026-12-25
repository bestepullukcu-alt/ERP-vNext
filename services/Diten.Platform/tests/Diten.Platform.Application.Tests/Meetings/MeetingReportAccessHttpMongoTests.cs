using System.Net;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Organization;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28 P5 (F-4, F-5) — the report and its export over HTTP: what a reader may not see appears neither in the answer
/// nor in the log, and another tenant sees nothing of this one.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class MeetingReportAccessHttpMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private const string Report = "/api/v1/meetings/report";
    private const string Period = "?from=2031-09-01T00:00:00Z&to=2031-10-01T00:00:00Z";
    private const string Database = "diten_platform_tx_meeting_report_access";
    private static readonly DateTimeOffset InPeriod = new(2031, 9, 10, 9, 0, 0, TimeSpan.Zero);
    private static readonly Guid Organizer = MeetingAccessHttpMongoHost.Organizer;
    private static readonly Guid Attendee = MeetingAccessHttpMongoHost.Attendee;
    private static readonly string[] ReadOnly = [MeetingPermissions.Read];

    private static readonly string[] Paths =
    [
        Report + Period,
        Report + "/export" + Period + "&dataset=actions&format=csv",
        Report + "/export" + Period + "&dataset=actions&format=json"
    ];

    private readonly DisposableMongoReplicaSet _mongo;

    public MeetingReportAccessHttpMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    [Fact]
    public async Task An_unreadable_tasks_title_and_a_hidden_current_meetings_title_are_in_no_report_no_export_and_no_log_line()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        host.SetDisplayName(Organizer, S28Pii.Person);
        host.SetDisplayName(Attendee, S28Pii.Person);
        var origin = await host.SeedMeetingAsync(Organizer, InPeriod, "Raporlanan toplantı", Attendee);
        // The meeting the unreadable task now sits on: the reader is not on it. Its title and its place are made-up values.
        var hidden = await host.SeedMeetingAsync(Organizer, InPeriod.AddDays(7), S28Pii.Description);
        var meetings = host.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings);
        await meetings.UpdateOneAsync(m => m.Id == hidden.Id, Builders<Meeting>.Update.Set(m => m.Location, S28Pii.Place));
        Assert.Equal(S28Pii.Place, (await meetings.Find(m => m.Id == hidden.Id).FirstAsync()).Location);
        // A task of a unit outside the reader's scope, tied to nobody who reads.
        var otherUnit = Guid.NewGuid();
        await host.Database.GetCollection<OrganizationUnit>(PlatformCollections.OrganizationUnits).InsertOneAsync(
            new OrganizationUnit
            {
                Id = otherUnit, TenantId = MeetingAccessHttpMongoHost.Tenant, Code = "DIGER", Name = "Diğer",
                LegalEntityId = Guid.NewGuid()
            });
        var unreadable = await TaskAsync(host, S28Pii.Title, otherUnit);
        var readable = await TaskAsync(host, "readable-task", MeetingAccessHttpMongoHost.HomeUnit);
        await LinkAsync(host, origin.Id, unreadable.Id, RecordLinkTypes.BornFromMeeting);
        await LinkAsync(host, origin.Id, readable.Id, RecordLinkTypes.BornFromMeeting);
        await LinkAsync(host, hidden.Id, unreadable.Id, RecordLinkTypes.Agenda);

        foreach (var path in Paths)
        {
            var position = host.Logs.Position;

            var answer = await host.SendAsync(HttpMethod.Get, path, null, Attendee, ReadOnly, email: S28Pii.Email);

            Assert.True(answer.Status == HttpStatusCode.OK, $"{path}: {(int)answer.Status} {answer.Body}");
            // The rows are there (an empty report would hold no title either), the readable one unmasked.
            Assert.Contains(unreadable.Id.ToString(), answer.Body, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("readable-task", answer.Body, StringComparison.Ordinal);
            Assert.DoesNotContain(S28Pii.Title, answer.Body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(S28Pii.Description, answer.Body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(S28Pii.Place, answer.Body, StringComparison.OrdinalIgnoreCase);
            S28Pii.AssertAbsentFromLog(host.Logs, position);
        }
    }

    [Fact]
    public async Task Another_tenants_read_all_holder_with_the_same_user_id_gets_none_of_this_tenants_meetings_or_tasks()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        await PlatformSchemaManifest.ApplyAsync(host.Database, [SchemaProfile.Meetings]);
        var meeting = await host.SeedMeetingAsync(Organizer, InPeriod, "tenant-A-meeting", Attendee);
        var task = await TaskAsync(host, "tenant-A-task", MeetingAccessHttpMongoHost.HomeUnit);
        await LinkAsync(host, meeting.Id, task.Id, RecordLinkTypes.BornFromMeeting);
        var bTypeId = await host.SeedOtherTenantAsync(Organizer);
        // B holds one meeting of its own, so B's answers are about B and not merely empty.
        var own = new Meeting
        {
            TenantId = MeetingAccessHttpMongoHost.OtherTenant, Title = "B kiracısının toplantısı", MeetingTypeId = bTypeId,
            StartAt = InPeriod, EndAt = InPeriod.AddHours(1), OrganizerUserId = Organizer,
            IdempotencyKey = Guid.NewGuid().ToString("N")
        };
        await host.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).InsertOneAsync(own);
        // B's report would be empty of actions whatever the filters did, as long as no link led out of B's meeting. So B has
        // one action of its own (the control), and two crafted links the tenant filters have to stop: B's own link to A's
        // task (the task read), and A's link from B's meeting to a task of B (the link read).
        var other = MeetingAccessHttpMongoHost.OtherTenant;
        var ownTask = await TaskAsync(host, "tenant-B-task", Guid.NewGuid(), other);
        var behindAsLink = await TaskAsync(host, "tenant-B-behind-a-link-of-A", Guid.NewGuid(), other);
        await LinkAsync(host, own.Id, ownTask.Id, RecordLinkTypes.BornFromMeeting, other);
        await LinkAsync(host, own.Id, task.Id, RecordLinkTypes.BornFromMeeting, other);
        await LinkAsync(host, own.Id, behindAsLink.Id, RecordLinkTypes.BornFromMeeting);

        // Positive control: the same request in tenant A gives the rows.
        var inA = await host.SendAsync(HttpMethod.Get, Report + Period, null, Organizer, ReadOnly, readAll: true);
        Assert.Equal(HttpStatusCode.OK, inA.Status);
        Assert.Equal(meeting.Id, Assert.Single(inA.Data.GetProperty("meetings").EnumerateArray()).GetProperty("id").GetGuid());
        Assert.Equal(task.Id, Assert.Single(inA.Data.GetProperty("actions").EnumerateArray()).GetProperty("taskId").GetGuid());

        var inB = await host.SendAsync(
            HttpMethod.Get, Report + Period, null, Organizer, ReadOnly, readAll: true, tenant: MeetingAccessHttpMongoHost.OtherTenant);

        Assert.Equal(HttpStatusCode.OK, inB.Status);
        Assert.Equal(own.Id, Assert.Single(inB.Data.GetProperty("meetings").EnumerateArray()).GetProperty("id").GetGuid());
        Assert.Equal(ownTask.Id, Assert.Single(inB.Data.GetProperty("actions").EnumerateArray()).GetProperty("taskId").GetGuid());

        foreach (var dataset in new[] { "meetings", "actions" })
        {
            var export = await host.SendAsync(
                HttpMethod.Get, $"{Report}/export{Period}&dataset={dataset}&format=csv", null, Organizer, ReadOnly, readAll: true,
                tenant: MeetingAccessHttpMongoHost.OtherTenant);
            var exportInA = await host.SendAsync(
                HttpMethod.Get, $"{Report}/export{Period}&dataset={dataset}&format=csv", null, Organizer, ReadOnly, readAll: true);

            Assert.True(export.Status == HttpStatusCode.OK, $"{dataset}: {(int)export.Status} {export.Body}");
            foreach (var absent in new[] { meeting.Id.ToString(), task.Id.ToString(), "tenant-A-" })
            {
                Assert.DoesNotContain(absent, export.Body, StringComparison.OrdinalIgnoreCase);
            }

            Assert.Contains(
                dataset == "meetings" ? meeting.Id.ToString() : task.Id.ToString(), exportInA.Body, StringComparison.OrdinalIgnoreCase);
        }
    }

    private static async Task<TaskItem> TaskAsync(MeetingAccessHttpMongoHost host, string title, Guid unit, Guid? tenant = null)
    {
        var task = new TaskItem
        {
            TenantId = tenant ?? MeetingAccessHttpMongoHost.Tenant, Title = title, AssignmentTarget = TaskAssignmentTarget.Person,
            AssigneeUserId = Organizer, CreatedByUserId = Organizer, OrganizationUnitId = unit, Lifecycle = TaskLifecycle.Open
        };
        await host.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).InsertOneAsync(task);
        return task;
    }

    private static Task LinkAsync(MeetingAccessHttpMongoHost host, Guid meetingId, Guid taskId, string linkType, Guid? tenant = null)
        => host.Database.GetCollection<RecordLink>(PlatformCollections.MeetingRecordLinks).InsertOneAsync(new RecordLink
        {
            TenantId = tenant ?? MeetingAccessHttpMongoHost.Tenant,
            SourceModuleCode = RecordLinkModuleCodes.Meetings, SourceRecordId = meetingId,
            TargetModuleCode = RecordLinkModuleCodes.Tasks, TargetRecordId = taskId,
            LinkType = linkType, CreatedByUserId = Organizer, CreatedBy = "test"
        });
}
