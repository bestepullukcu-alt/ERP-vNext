using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Tests.Persistence;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Matrix = Diten.Platform.Application.Tests.Meetings.MeetingWriteMatrixHttpMongoTests;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28 P5 B1 — the platform actor's <c>read-all</c> half of S28-5 on the 15 write handlers, at handler level over real
/// Mongo. The tenant route answers a platform actor 403 before the controller (K-21), so the command is sent through the
/// host's own <c>IMediator</c>, in a scope whose claims say <c>platform_admin</c>, for a user who is no party of the meeting
/// and holds no <c>read-all</c> key; the permission context is the production <c>ClaimsActorPermissionContext</c>. Each row
/// first sends the same command as the same user with <c>tenant_user</c> (the handler's 404, nothing written).
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class MeetingWriteMatrixHandlerMongoTests : IClassFixture<MeetingWriteMatrixFixture>
{
    private static readonly DateTimeOffset Start = new(2031, 9, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly Guid Caller = MeetingAccessHttpMongoHost.Stranger;

    private readonly MeetingAccessHttpMongoHost _host;

    public MeetingWriteMatrixHandlerMongoTests(MeetingWriteMatrixFixture fixture) => _host = fixture.Host;

    private sealed record Answer(bool IsSuccessful, int Status, string? ReasonCode, IReadOnlyList<string> Errors, Guid? TaskId);

    [Theory]
    [MemberData(nameof(Matrix.HandlerRows), MemberType = typeof(Matrix))]
    public async Task A_platform_actor_who_is_no_party_writes_what_the_same_user_as_a_tenant_user_is_refused(string handler)
    {
        var spec = Matrix.Handlers.Single(h => h.Name == handler);
        var scenario = await Matrix.PrepareOnAsync(_host, spec, Caller);
        var snapshot = await _host.SnapshotAsync();

        var asTenantUser = await SendAsync("tenant_user", handler, scenario);

        Assert.False(asTenantUser.IsSuccessful);
        Assert.Equal((404, spec.NotFound.Code), (asTenantUser.Status, asTenantUser.ReasonCode));
        Assert.Equal(snapshot, await _host.SnapshotAsync());

        var asPlatformActor = await SendAsync("platform_admin", handler, scenario);

        Assert.True(
            asPlatformActor.IsSuccessful,
            $"{handler}: {asPlatformActor.Status} {asPlatformActor.ReasonCode} {string.Join("; ", asPlatformActor.Errors)}");
        await spec.Wrote(_host, scenario, asPlatformActor.TaskId);
    }

    private async Task<Answer> SendAsync(string actorType, string handler, Matrix.Scenario s)
    {
        using var scope = _host.ScopeFor(Caller, actorType);
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var id = s.Meeting.Id;
        const string corr = "corr-s28-b1";

        return handler switch
        {
            "UpdateMeeting" => await Of(mediator, new UpdateMeetingCommand(id, new UpdateMeetingRequest(
                "Yeni başlık", _host.TypeId, Start, Start.AddHours(2), null, null, s.Meeting.Version), corr)),
            "CancelMeeting" => await Of(mediator, new CancelMeetingCommand(
                id, new CancelMeetingRequest("Gerek kalmadı", s.Meeting.Version), corr)),
            "ReassignMeetingOrganizer" => await Of(mediator, new ReassignMeetingOrganizerCommand(
                id, new ReassignMeetingOrganizerRequest(MeetingAccessHttpMongoHost.Colleague, s.Meeting.Version), corr)),
            "AddMeetingAttendees" => await Of(mediator, new AddMeetingAttendeesCommand(
                id, new AddMeetingAttendeesRequest([MeetingAccessHttpMongoHost.Scheduler]), corr)),
            "RemoveMeetingAttendee" => await Of(mediator, new RemoveMeetingAttendeeCommand(
                id, MeetingAccessHttpMongoHost.Colleague, corr)),
            "AddAgendaItem" => await Of(mediator, new AddAgendaItemCommand(id, new AddAgendaItemRequest("Yeni madde"), corr)),
            "ReorderAgenda" => await Of(mediator, new ReorderAgendaCommand(
                id, new ReorderAgendaRequest(s.Lines.OrderByDescending(l => l.SortOrder).Select(l => l.Id).ToList()), corr)),
            "UpdateAgendaItem" => await Of(mediator, new UpdateAgendaItemCommand(
                id, s.Lines[0].Id, new UpdateAgendaItemRequest("Değişen madde", s.Lines[0].Version), corr)),
            "DeleteAgendaItem" => await Of(mediator, new DeleteAgendaItemCommand(id, s.Lines[0].Id, corr)),
            "SaveMinutesDraft" => await Of(mediator, new SaveMinutesDraftCommand(
                id, new SaveMinutesDraftRequest([], [new MinutesDecisionRequest("Karar", null)], null), corr)),
            "PublishMinutes" => await Of(mediator, new PublishMinutesCommand(id, new PublishMinutesRequest(s.Minutes!.Version), corr)),
            "CorrectPublishedMinutes" => await Of(mediator, new CorrectPublishedMinutesCommand(
                id, new CorrectPublishedMinutesRequest([], [new MinutesDecisionRequest("Düzeltilmiş karar", null)], "Yazım hatası"), corr)),
            "ScheduleFollowUpMeeting" => await Of(mediator, new ScheduleFollowUpMeetingCommand(id, new ScheduleFollowUpMeetingRequest(
                Start.AddDays(7), Start.AddDays(7).AddHours(1), null, null, null, null, null, null, "key-" + id.ToString("N")), corr)),
            "CreateTaskFromMeeting" => await Of(
                mediator,
                new CreateTaskFromMeetingCommand(id, new CreateTaskFromMeetingRequest(
                    "Toplantıdan çıkan iş", null, null, Start.AddDays(30), null, null, "task-key-1"), corr),
                data => data.TaskId),
            "LinkExistingTask" => await Of(mediator, new LinkExistingTaskCommand(
                id, new LinkExistingTaskRequest(s.Task!.Id, null), corr)),
            _ => throw new InvalidOperationException($"No command for {handler}: a handler added to the matrix needs a row here.")
        };
    }

    private static async Task<Answer> Of<T>(IMediator mediator, IRequest<Response<T>> command, Func<T, Guid>? taskId = null)
    {
        var response = await mediator.Send(command);
        return new Answer(
            response.IsSuccessful, response.StatusCode, response.ReasonCode, response.Errors.ToList(),
            taskId is not null && response.IsSuccessful && response.Data is { } data ? taskId(data) : null);
    }
}
