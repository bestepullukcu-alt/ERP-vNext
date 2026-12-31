using System.Globalization;
using System.Text;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Features.Notifications;
using Diten.Platform.Application.Features.Notifications.Services;
using Diten.Platform.Application.Features.WorkingHours;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Application.Tests.TimeEntry;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Organization;
using Diten.Platform.Domain.Entities.TimeEntry;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using Diten.Platform.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S29 — the time a meeting mail writes: the organizer's local time, the zone's id and that instant's offset.
/// The mailer and the calendar file builder are the real ones; only the dispatch adapter, the recipient resolver, the
/// working-hours provider and the log sink are doubles.
/// </summary>
public sealed class MeetingMailTimeTests
{
    private const string SecretTitle = "S29-GIZLI-BASLIK";
    private const string SecretPlace = "S29-GIZLI-YER";
    private const string SecretPerson = "S29-GIZLI-KISI";
    private const string SecretEmail = "s29-gizli@example.test";
    private const string TypeName = "MGMT-REVIEW";

    private static readonly Guid Tenant = TaskTestData.Tenant;
    private static readonly Guid Organizer = Guid.NewGuid();
    private static readonly Guid Actor = Guid.NewGuid();
    private static readonly Guid Invitee = Guid.NewGuid();
    private static readonly Guid SecondInvitee = Guid.NewGuid();

    private static readonly DateTimeOffset JanuaryStart = new(2027, 1, 12, 11, 0, 0, TimeSpan.Zero);
    private static readonly string[] AllMails = ["invite", "change", "cancel", "removed", "new-organizer"];

    internal sealed class CapturingAdapter : INotificationEventDispatchAdapter
    {
        public List<NotificationEventDispatchRequest> Requests { get; } = [];

        public Task<Response<NotificationDispatchDto>> DispatchByEventCodeAsync(
            NotificationEventDispatchRequest request, CancellationToken ct = default)
        {
            Requests.Add(request);
            return Task.FromResult(Response<NotificationDispatchDto>.Success());
        }
    }

    /// <summary>Resolves everyone, the organizer included: without the organizer's address no calendar file is built.</summary>
    internal sealed class Resolver : ITaskNotificationRecipientResolver
    {
        public Task<IReadOnlyList<TaskNotificationRecipient>> ResolveAsync(
            IReadOnlyCollection<Guid> userIds, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<TaskNotificationRecipient>>(userIds
                .Select(id => new TaskNotificationRecipient(
                    id, id == Invitee ? SecretEmail : $"{id:N}@example.test", SecretPerson))
                .ToList());
    }

    private sealed class ZoneProvider(TimeZoneInfo otherwise) : IWorkingHoursProvider
    {
        public Dictionary<Guid, TimeZoneInfo> ByUser { get; } = [];
        public Exception? Failure { get; set; }
        public CompanyTimeZoneSource Source { get; set; } = CompanyTimeZoneSource.TenantDefault;
        public List<(Guid UserId, DateOnly From, DateOnly To)> Calls { get; } = [];

        public Task<WorkingHoursResult> GetWorkingWindowsAsync(
            Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
        {
            Calls.Add((userId, from, to));
            return Failure is null
                ? Task.FromResult(new WorkingHoursResult(ByUser.GetValueOrDefault(userId, otherwise), [], Source))
                : Task.FromException<WorkingHoursResult>(Failure);
        }
    }

    private sealed class Harness
    {
        public Harness(TimeZoneInfo zone, Guid? tenantId = null)
        {
            Provider = new ZoneProvider(zone);
            var factory = LoggerFactory.Create(builder => builder.AddProvider(Logs));
            Mailer = new MeetingInviteMailer(
                Adapter, new Resolver(), new FakeTenantContext(tenantId ?? Tenant), Options.Create(new AuthServiceOptions()),
                factory.CreateLogger<MeetingInviteMailer>(), Provider);
        }

        public CapturingAdapter Adapter { get; } = new();
        public ZoneProvider Provider { get; }
        public MeetingLogCapture Logs { get; } = new();
        public MeetingInviteMailer Mailer { get; }
    }

    private static TimeZoneInfo Zone(string id) => TimeZoneInfo.FindSystemTimeZoneById(id);

    private static Meeting MakeMeeting(
        DateTimeOffset? start = null, DateTimeOffset? end = null, Guid? tenantId = null, Guid? organizer = null) => new()
    {
        TenantId = tenantId ?? Tenant, Title = SecretTitle, Location = SecretPlace, MeetingTypeId = Guid.NewGuid(),
        StartAt = start ?? JanuaryStart, EndAt = end ?? (start ?? JanuaryStart).AddHours(1),
        OrganizerUserId = organizer ?? Organizer, IdempotencyKey = Guid.NewGuid().ToString(), CreatedBy = "test"
    };

    private static MeetingAttendee Attendee(Meeting meeting, Guid userId) => new()
    { TenantId = meeting.TenantId, MeetingId = meeting.Id, UserId = userId, CreatedBy = "test" };

    /// <summary>One of the five mails to exactly one reader, and the request that reached the dispatch adapter.</summary>
    private static async Task<NotificationEventDispatchRequest> SendOneAsync(Harness harness, string mail, Meeting meeting)
    {
        var row = Attendee(meeting, Invitee);
        var before = harness.Adapter.Requests.Count;
        var result = mail switch
        {
            "invite" => await harness.Mailer.SendInviteAsync(meeting, TypeName, [row], Actor),
            "change" => await harness.Mailer.SendChangeAsync(meeting, TypeName, [row], Actor),
            "cancel" => await harness.Mailer.SendCancelAsync(meeting, TypeName, [row], Actor),
            "removed" => await harness.Mailer.SendRemovedAsync(meeting, TypeName, row, Actor),
            "new-organizer" => await harness.Mailer.SendOrganizerReassignedAsync(meeting, TypeName, meeting.OrganizerUserId, Actor),
            _ => throw new ArgumentOutOfRangeException(nameof(mail), mail, "Unknown mail.")
        };

        Assert.True(result.Sent);
        return Assert.Single(harness.Adapter.Requests.Skip(before));
    }

    private static string Variable(NotificationEventDispatchRequest request, string name) => (string)request.Variables[name]!;

    private static string Calendar(NotificationEventDispatchRequest request)
        => Encoding.UTF8.GetString(Assert.Single(request.Attachments!).Content);

    [Theory]
    [InlineData("invite")]
    [InlineData("change")]
    [InlineData("cancel")]
    public async Task S29_1_the_mail_writes_the_organizers_local_time_with_the_zone_and_the_offset(string mail)
    {
        var harness = new Harness(Zone("America/New_York"));   // everybody else's zone, the acting person's included
        harness.Provider.ByUser[Organizer] = Zone("Europe/Istanbul");

        var request = await SendOneAsync(harness, mail, MakeMeeting());

        Assert.Equal("2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)", Variable(request, "StartAt"));
        Assert.Equal("2027-01-12 15:00 (Europe/Istanbul, UTC+03:00)", Variable(request, "EndAt"));
        Assert.DoesNotContain(request.Variables.Values, value => value?.ToString()?.Contains("11:00") == true);
        var asked = Assert.Single(harness.Provider.Calls);
        Assert.Equal((Organizer, new DateOnly(2027, 1, 12), new DateOnly(2027, 1, 12)), asked);
    }

    [Theory]
    [InlineData("Europe/Madrid", 1, "2027-01-12 12:00 (Europe/Madrid, UTC+01:00)")]
    [InlineData("Europe/Madrid", 7, "2027-07-12 13:00 (Europe/Madrid, UTC+02:00)")]
    [InlineData("America/New_York", 1, "2027-01-12 06:00 (America/New_York, UTC-05:00)")]
    [InlineData("America/New_York", 7, "2027-07-12 07:00 (America/New_York, UTC-04:00)")]
    [InlineData("Asia/Kolkata", 1, "2027-01-12 16:30 (Asia/Kolkata, UTC+05:30)")]
    [InlineData("America/St_Johns", 1, "2027-01-12 07:30 (America/St_Johns, UTC-03:30)")]
    public async Task S29_2_the_offset_is_the_one_of_the_meetings_own_day(string zone, int month, string expected)
    {
        var harness = new Harness(Zone(zone));

        var request = await SendOneAsync(harness, "invite", MakeMeeting(new DateTimeOffset(2027, month, 12, 11, 0, 0, TimeSpan.Zero)));

        Assert.Equal(expected, Variable(request, "StartAt"));
    }

    [Fact]
    public async Task S29_2_a_meeting_that_crosses_midnight_carries_the_next_day_on_its_end()
    {
        var harness = new Harness(Zone("Europe/Madrid"));
        var start = new DateTimeOffset(2027, 1, 12, 22, 30, 0, TimeSpan.Zero);

        var request = await SendOneAsync(harness, "invite", MakeMeeting(start));

        Assert.Equal("2027-01-12 23:30 (Europe/Madrid, UTC+01:00)", Variable(request, "StartAt"));
        Assert.Equal("2027-01-13 00:30 (Europe/Madrid, UTC+01:00)", Variable(request, "EndAt"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task S29_3_with_no_zone_value_or_a_failing_provider_the_mail_goes_in_UTC(bool providerThrows)
    {
        var harness = new Harness(TimeZoneInfo.Utc);
        harness.Provider.Failure = providerThrows ? new InvalidOperationException("zone store down") : null;

        var request = await SendOneAsync(harness, "invite", MakeMeeting());

        Assert.Equal("2027-01-12 11:00 (UTC, UTC+00:00)", Variable(request, "StartAt"));
        Assert.Equal("2027-01-12 12:00 (UTC, UTC+00:00)", Variable(request, "EndAt"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task S29_3_the_create_still_answers_201_and_the_invitation_goes(bool providerThrows)
    {
        var harness = new Harness(TimeZoneInfo.Utc);
        harness.Provider.Failure = providerThrows ? new InvalidOperationException("zone store down") : null;
        var meetings = new FakeMeetingRepository { Tenant = Tenant };
        var attendees = new FakeMeetingAttendeeRepository { Tenant = Tenant };
        var types = new FakeMeetingTypeRepository { Tenant = Tenant };
        var type = new MeetingType { TenantId = Tenant, Name = TypeName };
        types.Seed(type);
        var mediator = new FakeEligibilityMediator();
        mediator.EligibleUserIds.Add(Organizer);
        mediator.EligibleUserIds.Add(Invitee);
        var handler = new CreateMeetingHandler(
            meetings, TestWriteAccess.For(meetings, attendees, new FakeCurrentUserContext(Organizer)), types, attendees,
            new FakeTenantContext(Tenant), new FakeCurrentUserContext(Organizer),
            new MeetingIdempotencyKeyResolver(), mediator, harness.Mailer);
        var create = new CreateMeetingRequest(
            SecretTitle, type.Id, JanuaryStart, JanuaryStart.AddHours(1), null, Organizer, null, null, [Invitee]);

        var response = await handler.Handle(new CreateMeetingCommand(create, "corr"), CancellationToken.None);

        Assert.Equal(201, response.StatusCode);
        Assert.Single(harness.Provider.Calls);
        var request = Assert.Single(harness.Adapter.Requests);
        Assert.Equal("2027-01-12 11:00 (UTC, UTC+00:00)", Variable(request, "StartAt"));
        Assert.True(response.Data!.InviteDelivery!.Sent);
    }

    [Theory]
    [InlineData("Europe/Istanbul")]
    [InlineData("Europe/Madrid")]
    [InlineData(null)]
    public async Task S29_6_the_calendar_file_of_all_five_mails_carries_the_exact_instant_in_UTC(string? zone)
    {
        foreach (var mail in AllMails)
        {
            var harness = new Harness(zone is null ? TimeZoneInfo.Utc : Zone(zone));
            harness.Provider.Failure = zone is null ? new InvalidOperationException("zone store down") : null;

            var calendar = Calendar(await SendOneAsync(harness, mail, MakeMeeting()));

            Assert.Contains("DTSTART:20270112T110000Z\r\n", calendar);
            Assert.Contains("DTEND:20270112T120000Z\r\n", calendar);
        }
    }

    [Theory]
    [InlineData("invite")]
    [InlineData("change")]
    [InlineData("cancel")]
    [InlineData("removed")]
    [InlineData("new-organizer")]
    public async Task S29_7_every_mail_writes_both_times_with_the_zone_and_each_instants_own_offset(string mail)
    {
        var harness = new Harness(Zone("Europe/Madrid"));
        // Madrid moves from UTC+01:00 to UTC+02:00 on 28 March 2027, between the start and the end.
        var meeting = MakeMeeting(
            new DateTimeOffset(2027, 3, 27, 12, 0, 0, TimeSpan.Zero), new DateTimeOffset(2027, 3, 29, 12, 0, 0, TimeSpan.Zero));

        var request = await SendOneAsync(harness, mail, meeting);

        Assert.Equal("2027-03-27 13:00 (Europe/Madrid, UTC+01:00)", Variable(request, "StartAt"));
        Assert.Equal("2027-03-29 14:00 (Europe/Madrid, UTC+02:00)", Variable(request, "EndAt"));
    }

    [Fact]
    public async Task S29_8_a_failing_provider_writes_exactly_one_warning_with_no_personal_value()
    {
        var harness = new Harness(Zone("Europe/Istanbul"));
        harness.Provider.Failure = new InvalidOperationException($"zone store failed for {SecretTitle} / {SecretEmail}");
        var meeting = MakeMeeting();
        var position = harness.Logs.Position;

        // Two recipient groups: the organizer's own variant, and two other people.
        var result = await harness.Mailer.SendInviteAsync(
            meeting, TypeName,
            [Attendee(meeting, Organizer), Attendee(meeting, Invitee), Attendee(meeting, SecondInvitee)], Actor);

        Assert.True(result.Sent);
        Assert.Equal(3, harness.Adapter.Requests.Count);
        Assert.Equal(2, harness.Adapter.Requests.Select(r => r.EventCode).Distinct().Count());
        Assert.Equal(1, harness.Logs.Position - position);
        var line = harness.Logs.Since(position);
        Assert.StartsWith("Warning ", line);
        Assert.Contains("meeting.invite.zone_unreadable", line);
        Assert.Contains("EventCode=platform.meetings.invite ", line);
        Assert.Contains($"MeetingId={meeting.Id}", line);
        Assert.Contains($"TenantId={Tenant}", line);
        Assert.Contains("ExceptionType=InvalidOperationException", line);
        foreach (var secret in new[] { SecretTitle, SecretPlace, SecretPerson, SecretEmail, "example.test", "zone store failed" })
        {
            Assert.DoesNotContain(secret, line, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task S29_8_a_zone_that_can_be_read_writes_no_line()
    {
        var harness = new Harness(Zone("Europe/Istanbul"));
        var position = harness.Logs.Position;

        await SendOneAsync(harness, "invite", MakeMeeting());

        Assert.Equal(position, harness.Logs.Position);
    }

    [Fact]
    public async Task S29_8_an_unreadable_answer_writes_the_zone_it_carries_and_exactly_one_warning()
    {
        var harness = new Harness(Zone("Europe/Istanbul"));
        harness.Provider.Source = CompanyTimeZoneSource.Unreadable;
        var meeting = MakeMeeting();
        var position = harness.Logs.Position;

        // Two recipient groups: the organizer's own variant, and two other people.
        var result = await harness.Mailer.SendInviteAsync(
            meeting, TypeName,
            [Attendee(meeting, Organizer), Attendee(meeting, Invitee), Attendee(meeting, SecondInvitee)], Actor);

        Assert.True(result.Sent);
        Assert.Equal(3, harness.Adapter.Requests.Count);
        Assert.All(harness.Adapter.Requests, request =>
            Assert.Equal("2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)", Variable(request, "StartAt")));
        Assert.Equal(1, harness.Logs.Position - position);
        var line = harness.Logs.Since(position);
        Assert.StartsWith("Warning ", line);
        Assert.Contains("meeting.invite.zone_unreadable", line);
        Assert.Contains("EventCode=platform.meetings.invite ", line);
        Assert.Contains($"MeetingId={meeting.Id}", line);
        Assert.Contains($"TenantId={Tenant}", line);
        Assert.Contains("ExceptionType=<none>", line);
        foreach (var secret in new[] { SecretTitle, SecretPlace, SecretPerson, SecretEmail, "example.test" })
        {
            Assert.DoesNotContain(secret, line, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task S29_8_a_UTC_fallback_answer_writes_UTC_and_no_line()
    {
        var harness = new Harness(TimeZoneInfo.Utc);
        harness.Provider.Source = CompanyTimeZoneSource.UtcFallback;
        var position = harness.Logs.Position;

        var request = await SendOneAsync(harness, "invite", MakeMeeting());

        Assert.Equal("2027-01-12 11:00 (UTC, UTC+00:00)", Variable(request, "StartAt"));
        Assert.Equal(position, harness.Logs.Position);
    }

    [Theory]
    [InlineData(CompanyTimeZoneSource.LegalEntity)]
    [InlineData(CompanyTimeZoneSource.TenantSetting)]
    [InlineData(CompanyTimeZoneSource.TenantDefault)]
    public async Task S29_8_a_zone_from_any_step_of_the_chain_writes_no_line(CompanyTimeZoneSource source)
    {
        var harness = new Harness(Zone("Europe/Istanbul"));
        harness.Provider.Source = source;
        var position = harness.Logs.Position;

        var request = await SendOneAsync(harness, "invite", MakeMeeting());

        Assert.Equal("2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)", Variable(request, "StartAt"));
        Assert.Equal(position, harness.Logs.Position);
    }

    [Fact]
    public async Task S29_8_a_cancelled_request_is_not_swallowed_by_the_zone_read()
    {
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var harness = new Harness(Zone("Europe/Istanbul"));
        harness.Provider.Failure = new OperationCanceledException(cancelled.Token);
        var meeting = MakeMeeting();
        var position = harness.Logs.Position;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => harness.Mailer.SendInviteAsync(
            meeting, TypeName, [Attendee(meeting, Invitee)], Actor, cancelled.Token));

        Assert.Empty(harness.Adapter.Requests);
        Assert.Equal(position, harness.Logs.Position);
    }

    [Fact]
    public async Task S29_T_the_zone_is_not_kept_between_operations_or_tenants()
    {
        var organizer = Guid.NewGuid();   // this row's own: a zone remembered by organizer id would cross to the second tenant
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var inTenantA = new Harness(Zone("Europe/Istanbul"), tenantA);
        var inTenantB = new Harness(Zone("Europe/Madrid"), tenantB);

        var fromA = await SendOneAsync(inTenantA, "invite", MakeMeeting(tenantId: tenantA, organizer: organizer));
        var fromB = await SendOneAsync(inTenantB, "invite", MakeMeeting(tenantId: tenantB, organizer: organizer));

        Assert.Equal("2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)", Variable(fromA, "StartAt"));
        Assert.Equal("2027-01-12 12:00 (Europe/Madrid, UTC+01:00)", Variable(fromB, "StartAt"));
        Assert.Equal(tenantA, fromA.TenantId);
        Assert.Equal(tenantB, fromB.TenantId);
        Assert.Single(inTenantA.Provider.Calls);
        Assert.Single(inTenantB.Provider.Calls);
    }

    [Fact]
    public async Task S29_3_a_provider_that_times_out_while_the_request_is_live_does_not_stop_the_mail()
    {
        var harness = new Harness(Zone("Europe/Istanbul"));
        harness.Provider.Failure = new TaskCanceledException("zone read timed out");
        var meeting = MakeMeeting();
        var position = harness.Logs.Position;
        using var live = new CancellationTokenSource();

        var result = await harness.Mailer.SendInviteAsync(meeting, TypeName, [Attendee(meeting, Invitee)], Actor, live.Token);

        Assert.True(result.Sent);
        Assert.Equal("2027-01-12 11:00 (UTC, UTC+00:00)", Variable(Assert.Single(harness.Adapter.Requests), "StartAt"));
        Assert.Equal(1, harness.Logs.Position - position);
        var line = harness.Logs.Since(position);
        Assert.Contains("meeting.invite.zone_unreadable", line);
        Assert.Contains("ExceptionType=TaskCanceledException", line);
    }

    [Fact]
    public async Task S29_1_a_start_given_with_an_offset_is_the_same_instant_in_the_mail_and_the_calendar_file()
    {
        var harness = new Harness(Zone("Europe/Istanbul"));
        var start = new DateTimeOffset(2027, 1, 12, 14, 0, 0, TimeSpan.FromHours(3));

        var request = await SendOneAsync(harness, "invite", MakeMeeting(start));

        Assert.Equal("2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)", Variable(request, "StartAt"));
        Assert.Equal("2027-01-12 15:00 (Europe/Istanbul, UTC+03:00)", Variable(request, "EndAt"));
        Assert.Contains("DTSTART:20270112T110000Z\r\n", Calendar(request));
        Assert.Contains("DTEND:20270112T120000Z\r\n", Calendar(request));
    }

    [Theory]
    [InlineData("nobody-invited")]
    [InlineData("removed-themself")]
    public async Task S29_1_an_operation_with_nobody_to_tell_reads_no_zone(string operation)
    {
        var harness = new Harness(Zone("Europe/Istanbul"));
        harness.Provider.Failure = new InvalidOperationException("zone store down");   // a read would leave a line
        var meeting = MakeMeeting();
        var position = harness.Logs.Position;

        var result = operation == "nobody-invited"
            ? await harness.Mailer.SendInviteAsync(meeting, TypeName, [], Actor)
            : await harness.Mailer.SendRemovedAsync(meeting, TypeName, Attendee(meeting, Invitee), Invitee);

        Assert.Equal(MeetingInviteDeliveryResult.NoRecipients, result);
        Assert.Empty(harness.Adapter.Requests);
        Assert.Empty(harness.Provider.Calls);
        Assert.Equal(position, harness.Logs.Position);
    }

    [Fact]
    public async Task S29_7_the_times_are_written_the_same_under_another_culture()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
            Assert.NotEqual("2027", JanuaryStart.ToString("yyyy"));   // this culture does write another year
            var harness = new Harness(Zone("Europe/Istanbul"));

            var request = await SendOneAsync(harness, "invite", MakeMeeting());

            Assert.Equal("2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)", Variable(request, "StartAt"));
            Assert.Equal("2027-01-12 15:00 (Europe/Istanbul, UTC+03:00)", Variable(request, "EndAt"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}

/// <summary>
/// MOD-0357 S29 — the same mail with the real working-hours provider behind it. The tenant record and the company's time
/// setting are read from a real MongoDB through their real repositories; only the org chart and the calendar are stubs.
/// </summary>
[Trait("Category", "Mongo")]
public sealed class MeetingMailTimeMongoTests : IAsyncLifetime
{
    private const string SecretTitle = "S29-GIZLI-BASLIK";
    private const string SecretPlace = "S29-GIZLI-YER";
    private const string SecretPerson = "S29-GIZLI-KISI";
    private const string SecretEmail = "s29-gizli@example.test";

    private static readonly DateTimeOffset JanuaryStart = new(2027, 1, 12, 11, 0, 0, TimeSpan.Zero);

    private readonly Guid _organizer = Guid.NewGuid();
    private readonly Guid _actor = Guid.NewGuid();
    private readonly Guid _invitee = Guid.NewGuid();
    private readonly Guid _legalEntity = Guid.NewGuid();   // the same id in both tenants: only the tenant filter tells them apart
    private readonly List<MongoIntegrationHarness> _tenants = [];

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        foreach (var harness in _tenants)
        {
            await harness.Database.GetCollection<Tenant>(PlatformCollections.Tenants)
                .DeleteManyAsync(Builders<Tenant>.Filter.Eq(x => x.Id, harness.TenantId));
            await harness.Database.GetCollection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings)
                .DeleteManyAsync(Builders<LegalEntityTimeSetting>.Filter.Eq(x => x.TenantId, harness.TenantId));
            await harness.DisposeAsync();
        }
    }

    /// <summary>One tenant: its record with <paramref name="tenantZone"/> and its company's written zone.</summary>
    private async Task<MongoIntegrationHarness> SeedTenantAsync(string tenantZone, string companyZone)
    {
        var harness = await MongoIntegrationHarness.CreateAsync(SchemaProfile.TimeEntry);
        _tenants.Add(harness);
        var id = harness.TenantId;
        await harness.Database.GetCollection<Tenant>(PlatformCollections.Tenants).InsertOneAsync(new Tenant
        {
            Id = id, Code = "T" + id.ToString("N"), Slug = "t-" + id.ToString("N"), Name = "Mail time tenant",
            DisplayName = "Mail time tenant", Domain = id.ToString("N") + ".example",
            DefaultTimezone = tenantZone, Settings = new TenantSettings { Timezone = tenantZone }
        });
        await harness.Database.GetCollection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings)
            .InsertOneAsync(new LegalEntityTimeSetting { TenantId = id, LegalEntityId = _legalEntity, TimeZoneId = companyZone });
        return harness;
    }

    /// <summary>The real provider and the real mailer in that tenant; the organizer's primary seat is in the company.</summary>
    private (MeetingInviteMailer Mailer, MeetingMailTimeTests.CapturingAdapter Adapter, MeetingLogCapture Logs) MailerIn(
        MongoIntegrationHarness harness)
    {
        var unit = Guid.NewGuid();
        var position = Guid.NewGuid();
        var provider = new WorkingHoursProvider(
            new TenantRegistryRepository(harness.DbContext, harness.TenantContext),
            harness.TenantContext,
            new FakePositionAssignmentRepository(new PositionAssignment
            {
                TenantId = TaskTestData.Tenant, UserId = _organizer, PositionId = position,
                EffectiveFrom = new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero), AssignmentType = AssignmentType.Primary
            }),
            new FakePositionRepository(new Position
            {
                Id = position, TenantId = TaskTestData.Tenant, Code = "P-S29", Name = "Seat", OrganizationUnitId = unit
            }),
            new FakeOrganizationUnitRepository(new OrganizationUnit
            {
                Id = unit, TenantId = TaskTestData.Tenant, Code = "U-S29", Name = "Office", LegalEntityId = _legalEntity
            }),
            new StubWorkingCalendar(),
            Array.Empty<IWorkingHoursRing>(),
            new LegalEntityTimeSettingRepository(harness.DbContext, harness.TenantContext));

        var adapter = new MeetingMailTimeTests.CapturingAdapter();
        var logs = new MeetingLogCapture();   // the mailer's own log: the provider's lines do not reach it
        var factory = LoggerFactory.Create(builder => builder.AddProvider(logs));
        var mailer = new MeetingInviteMailer(
            adapter, new MeetingMailTimeTests.Resolver(), harness.TenantContext, Options.Create(new AuthServiceOptions()),
            factory.CreateLogger<MeetingInviteMailer>(), provider);
        return (mailer, adapter, logs);
    }

    private async Task<(Meeting Meeting, NotificationEventDispatchRequest Request)> InviteAsync(
        MongoIntegrationHarness harness, MeetingInviteMailer mailer, MeetingMailTimeTests.CapturingAdapter adapter)
    {
        var meeting = new Meeting
        {
            TenantId = harness.TenantId, Title = SecretTitle, Location = SecretPlace, MeetingTypeId = Guid.NewGuid(),
            StartAt = JanuaryStart, EndAt = JanuaryStart.AddHours(1), OrganizerUserId = _organizer,
            IdempotencyKey = Guid.NewGuid().ToString(), CreatedBy = "test"
        };
        var row = new MeetingAttendee
        { TenantId = harness.TenantId, MeetingId = meeting.Id, UserId = _invitee, CreatedBy = "test" };

        var result = await mailer.SendInviteAsync(meeting, "MGMT-REVIEW", [row], _actor);

        Assert.True(result.Sent);
        return (meeting, Assert.Single(adapter.Requests));
    }

    [Fact]
    public async Task S29_8_the_real_provider_with_an_unknown_company_zone_writes_the_tenants_time_and_one_warning()
    {
        var harness = await SeedTenantAsync("Europe/Istanbul", "Mars/Olympus_Mons");
        var (mailer, adapter, logs) = MailerIn(harness);
        var position = logs.Position;

        var (meeting, request) = await InviteAsync(harness, mailer, adapter);

        Assert.Equal("2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)", (string)request.Variables["StartAt"]!);
        Assert.Equal("2027-01-12 15:00 (Europe/Istanbul, UTC+03:00)", (string)request.Variables["EndAt"]!);
        Assert.Equal(1, logs.Position - position);
        var line = logs.Since(position);
        Assert.StartsWith("Warning ", line);
        Assert.Contains("meeting.invite.zone_unreadable", line);
        Assert.Contains("EventCode=platform.meetings.invite ", line);
        Assert.Contains($"MeetingId={meeting.Id}", line);
        Assert.Contains($"TenantId={harness.TenantId}", line);
        Assert.Contains("ExceptionType=<none>", line);
        foreach (var secret in new[] { SecretTitle, SecretPlace, SecretPerson, SecretEmail, "example.test", "Olympus" })
        {
            Assert.DoesNotContain(secret, line, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task S29_T_two_tenants_with_one_organizer_id_each_write_their_own_companys_time()
    {
        // Both tenants' own zone is a third one: a company value that is not read would show it.
        var first = await SeedTenantAsync("America/New_York", "Europe/Madrid");
        var second = await SeedTenantAsync("America/New_York", "Europe/Istanbul");
        var inFirst = MailerIn(first);
        var inSecond = MailerIn(second);

        var (_, fromFirst) = await InviteAsync(first, inFirst.Mailer, inFirst.Adapter);
        var (_, fromSecond) = await InviteAsync(second, inSecond.Mailer, inSecond.Adapter);

        Assert.Equal("2027-01-12 12:00 (Europe/Madrid, UTC+01:00)", (string)fromFirst.Variables["StartAt"]!);
        Assert.Equal("2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)", (string)fromSecond.Variables["StartAt"]!);
        Assert.Equal(first.TenantId, fromFirst.TenantId);
        Assert.Equal(second.TenantId, fromSecond.TenantId);
        Assert.Equal(0, inFirst.Logs.Position);
        Assert.Equal(0, inSecond.Logs.Position);
    }
}
