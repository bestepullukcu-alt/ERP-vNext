using System.Net;
using System.Text;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Organization;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28 P5 (F-4, F-5) — the report over HTTP and its export: what a reader may not see appears neither in the answer
/// nor in the log, and another tenant sees nothing of this one.
/// S53 P2 (DL-53) — the export is closed over HTTP (404 for every company user, 403 as before for a platform user), so what
/// the FILE holds is measured by sending <see cref="ExportMeetingReportQuery"/> through <c>IMediator</c>.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class MeetingReportAccessHttpMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private const string Report = "/api/v1/meetings/report";
    private const string Period = "?from=2031-09-01T00:00:00Z&to=2031-10-01T00:00:00Z";
    private const string Database = "diten_platform_tx_meeting_report_access";
    private const string RowCountHeader = "X-Meeting-Report-Export-Row-Count";
    // S30 is not in this branch: the key is a plain claim value here.
    private const string ManageAll = "platform.meetings.manage-all";
    // ASCII on purpose: a JSON answer escapes other letters, and a scan of its text would then find nothing.
    private const string DecisionText = "S53-published-decision";
    private const string MeetingTitle = "S53-reported-meeting";
    private static readonly DateTimeOffset From = new(2031, 9, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset To = new(2031, 10, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset InPeriod = new(2031, 9, 10, 9, 0, 0, TimeSpan.Zero);
    private static readonly Guid Organizer = MeetingAccessHttpMongoHost.Organizer;
    private static readonly Guid Attendee = MeetingAccessHttpMongoHost.Attendee;
    private static readonly string[] ReadOnly = [MeetingPermissions.Read];
    private static readonly string[] ReadAndReadAll = [MeetingPermissions.Read, MeetingPermissions.ReadAll];

    private static readonly string[] ExportPaths = new[] { "meetings", "decisions", "actions" }
        .SelectMany(dataset => new[] { "csv", "json" }, (dataset, format) => $"{Report}/export{Period}&dataset={dataset}&format={format}")
        .ToArray();

    /// <summary>S53 R-1's company users. Every token carries <c>platform.meetings.read</c>; the manage-all holder is
    /// measured on a meeting it attends (the key alone widens nothing).</summary>
    private static readonly (string Name, Guid UserId, string[] Permissions, string ActorType)[] CompanyUsers =
    [
        ("read only", MeetingAccessHttpMongoHost.Attendee, new[] { MeetingPermissions.Read }, "tenant_user"),
        ("read-all", MeetingAccessHttpMongoHost.Stranger, new[] { MeetingPermissions.Read, MeetingPermissions.ReadAll }, "tenant_user"),
        ("manage-all", MeetingAccessHttpMongoHost.Colleague, new[] { MeetingPermissions.Read, ManageAll }, "tenant_user"),
        ("company admin", MeetingAccessHttpMongoHost.Invitee, new[]
        {
            MeetingPermissions.Read, MeetingPermissions.Create, MeetingPermissions.Update, MeetingPermissions.Delete,
            MeetingPermissions.BulkDelete, MeetingPermissions.MinutesWrite, MeetingPermissions.MinutesPublish,
            MeetingPermissions.TypesManage, MeetingPermissions.ReadAll, MeetingPermissions.SeriesManage, ManageAll
        }, "tenant_user")
    ];

    private readonly DisposableMongoReplicaSet _mongo;

    public MeetingReportAccessHttpMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    [Fact]
    public async Task Every_export_address_answers_404_to_every_company_user_while_the_report_still_gives_them_its_rows()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (meeting, task) = await SeedThreeDatasetsAsync(host);

        foreach (var user in CompanyUsers)
        {
            foreach (var path in ExportPaths)
            {
                var file = await host.SendAsync(
                    HttpMethod.Get, path, null, user.UserId, user.Permissions, actorType: user.ActorType);

                Assert.True(file.Status == HttpStatusCode.NotFound, $"{user.Name} {path}: {(int)file.Status}");
            }

            // R-2, the positive control: the same user reads the report and its three sections.
            var report = await host.SendAsync(
                HttpMethod.Get, Report + Period, null, user.UserId, user.Permissions, actorType: user.ActorType);

            Assert.True(report.Status == HttpStatusCode.OK, $"{user.Name}: {(int)report.Status} {report.Body}");
            Assert.Contains(
                report.Data.GetProperty("meetings").EnumerateArray(), r => r.GetProperty("id").GetGuid() == meeting.Id);
            Assert.Contains(
                report.Data.GetProperty("decisions").EnumerateArray(), r => r.GetProperty("text").GetString() == DecisionText);
            Assert.Contains(
                report.Data.GetProperty("actions").EnumerateArray(), r => r.GetProperty("taskId").GetGuid() == task.Id);
        }

        foreach (var path in ExportPaths)
        {
            var platform = await host.SendAsync(
                HttpMethod.Get, path, null, Organizer, ReadAndReadAll, actorType: "platform_admin");

            Assert.True(platform.Status == HttpStatusCode.Forbidden, $"platform user {path}: {(int)platform.Status}");
        }
    }

    /// <summary>S53 R-1 — apart from the status on purpose: whatever the status is, no row and no file header leaves.</summary>
    [Fact]
    public async Task No_export_address_answers_with_a_row_or_a_file_header()
    {
        await using var host = await MeetingAccessHttpMongoHost.StartAsync(_mongo, Database);
        var (meeting, task) = await SeedThreeDatasetsAsync(host);
        var users = CompanyUsers.Append(("platform user", Organizer, ReadAndReadAll, "platform_admin"));

        foreach (var (name, userId, permissions, actorType) in users)
        {
            foreach (var path in ExportPaths)
            {
                var answer = await host.SendAsync(HttpMethod.Get, path, null, userId, permissions, actorType: actorType);

                Assert.DoesNotContain("Content-Disposition", answer.HeaderNames, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain(RowCountHeader, answer.HeaderNames, StringComparison.OrdinalIgnoreCase);
                foreach (var row in new[] { meeting.Id.ToString(), task.Id.ToString(), DecisionText, MeetingTitle })
                {
                    Assert.False(answer.Body.Contains(row, StringComparison.OrdinalIgnoreCase), $"{name} {path}: a row left");
                }
            }
        }
    }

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

        // The report, over HTTP.
        var position = host.Logs.Position;
        var answer = await host.SendAsync(HttpMethod.Get, Report + Period, null, Attendee, ReadOnly, email: S28Pii.Email);
        Assert.True(answer.Status == HttpStatusCode.OK, $"report: {(int)answer.Status} {answer.Body}");
        AssertMasked(answer.Body, position);

        foreach (var format in new[] { "csv", "json" })
        {
            var closed = await host.SendAsync(
                HttpMethod.Get, $"{Report}/export{Period}&dataset=actions&format={format}", null, Attendee, ReadOnly,
                email: S28Pii.Email);
            Assert.True(closed.Status == HttpStatusCode.NotFound, $"{format}: {(int)closed.Status}");

            // The file, with the read permission only: a read-all holder is rightly shown the hidden title.
            position = host.Logs.Position;
            var file = await FileAsync(host, "actions", format, Attendee, ReadOnly);
            AssertMasked(file, position);
        }

        void AssertMasked(string body, int logPosition)
        {
            // The rows are there (an empty report would hold no title either), the readable one unmasked.
            Assert.Contains(unreadable.Id.ToString(), body, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("readable-task", body, StringComparison.Ordinal);
            Assert.DoesNotContain(S28Pii.Title, body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(S28Pii.Description, body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(S28Pii.Place, body, StringComparison.OrdinalIgnoreCase);
            S28Pii.AssertAbsentFromLog(host.Logs, logPosition);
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
            var closed = await host.SendAsync(
                HttpMethod.Get, $"{Report}/export{Period}&dataset={dataset}&format=csv", null, Organizer, ReadOnly, readAll: true,
                tenant: MeetingAccessHttpMongoHost.OtherTenant);
            Assert.True(closed.Status == HttpStatusCode.NotFound, $"{dataset}: {(int)closed.Status}");

            var export = await FileAsync(host, dataset, "csv", Organizer, ReadAndReadAll, MeetingAccessHttpMongoHost.OtherTenant);
            var exportInA = await FileAsync(host, dataset, "csv", Organizer, ReadAndReadAll);

            foreach (var absent in new[] { meeting.Id.ToString(), task.Id.ToString(), "tenant-A-" })
            {
                Assert.DoesNotContain(absent, export, StringComparison.OrdinalIgnoreCase);
            }

            Assert.Contains(
                dataset == "meetings" ? own.Id.ToString() : ownTask.Id.ToString(), export, StringComparison.OrdinalIgnoreCase);
            Assert.Contains(
                dataset == "meetings" ? meeting.Id.ToString() : task.Id.ToString(), exportInA, StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>The file the export handler builds for this reader, as text. Each call opens its own scope and closes it
    /// (the scope's claims, tenant context and e-mail are the reader's).</summary>
    private static async Task<string> FileAsync(
        MeetingAccessHttpMongoHost host, string dataset, string format, Guid userId, string[] permissions, Guid? tenant = null)
    {
        using var scope = host.ScopeFor(userId, "tenant_user", tenant, permissions, S28Pii.Email);
        var answer = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(
            new ExportMeetingReportQuery(From, To, null, null, dataset, format, null, Guid.NewGuid().ToString("N")));

        Assert.True(answer.IsSuccessful && answer.Data is not null, $"{dataset} {format}: {answer.StatusCode}");
        return Encoding.UTF8.GetString(answer.Data!.Content);
    }

    /// <summary>One meeting of the period with a decision in PUBLISHED minutes and an action: a row in all three datasets,
    /// attended by the read-only and manage-all users.</summary>
    private static async Task<(Meeting Meeting, TaskItem Task)> SeedThreeDatasetsAsync(MeetingAccessHttpMongoHost host)
    {
        var meeting = await host.SeedMeetingAsync(
            Organizer, InPeriod, MeetingTitle, Attendee, MeetingAccessHttpMongoHost.Colleague);
        await host.Database.GetCollection<MeetingMinutesVersion>(PlatformCollections.MeetingMinutesVersions).InsertOneAsync(
            new MeetingMinutesVersion
            {
                TenantId = MeetingAccessHttpMongoHost.Tenant, MeetingId = meeting.Id, VersionNumber = 1,
                Status = MinutesStatus.Published, PublishedAtUtc = InPeriod.AddHours(2), PublishedByUserId = Organizer,
                Decisions = [new MinutesDecision { Code = "D-1", Text = DecisionText }]
            });
        var task = await TaskAsync(host, "S53 aksiyon", MeetingAccessHttpMongoHost.HomeUnit);
        await LinkAsync(host, meeting.Id, task.Id, RecordLinkTypes.BornFromMeeting);
        return (meeting, task);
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
